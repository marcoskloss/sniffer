using SharpPcap;
using PacketDotNet;
using PacketSniffer.Builders.Abstractions;
using PacketSniffer.Models;

namespace PacketSniffer.Core
{
    public class PacketProcessor
    {
        public event Action<PacketRecord>? PacketParsed;

        private readonly IPacketBuilder<TcpPacket> _tcpBuilder;
        private readonly IPacketBuilder<UdpPacket> _udpBuilder;
        private readonly IPacketBuilder<IcmpV4Packet> _icmpBuilder;
        private readonly IPacketBuilder<IcmpV6Packet> _icmpv6Builder;
        private readonly IPacketBuilder<IPv6Packet> _ipv6Builder;
        private readonly IApplicationBuilder<TcpPacket> _httpBuilder;
        private readonly IApplicationBuilder<UdpPacket> _quicBuilder;
        private readonly FlowTracker _flowTracker;

        private static readonly HashSet<int> HttpPorts = [80, 8080];
        private const int QuicPort = 443;

        private SessionSummary SessionSummary { get; } = new();

        public PacketProcessor(
            IPacketBuilder<TcpPacket> tcpBuilder,
            IPacketBuilder<UdpPacket> udpBuilder,
            IPacketBuilder<IcmpV4Packet> icmpBuilder,
            IPacketBuilder<IcmpV6Packet> icmpv6Builder,
            IPacketBuilder<IPv6Packet> ipv6Builder,
            IApplicationBuilder<TcpPacket> httpBuilder,
            IApplicationBuilder<UdpPacket> quicBuilder,
            FlowTracker flowTracker)
        {
            _tcpBuilder = tcpBuilder;
            _udpBuilder = udpBuilder;
            _icmpBuilder = icmpBuilder;
            _icmpv6Builder = icmpv6Builder;
            _ipv6Builder = ipv6Builder;
            _httpBuilder = httpBuilder;
            _quicBuilder = quicBuilder;
            _flowTracker = flowTracker;
        }

        public void Reset()
        {
            SessionSummary.Reset();
            _flowTracker.Reset();
        }

        public void OnPacketArrival(object sender, PacketCapture e)
        {

            var raw = e.GetPacket();
            var packet = Packet.ParsePacket(raw.LinkLayerType, raw.Data);
            var ip = packet.Extract<IPPacket>();

            if (ip == null) { SessionSummary.IncrementOthers(); return; }

            if (ip.Version == IPVersion.IPv6 && ip is IPv6Packet ipv6Flow)
            {
                _flowTracker.Track(
                    ipv6Flow.FlowLabel,
                    ipv6Flow.SourceAddress.ToString(),
                    ipv6Flow.DestinationAddress.ToString());
            }

            var tcp = packet.Extract<TcpPacket>();
            if (tcp != null)
            {
                if (IsHttpPort(tcp))
                {
                    var httpRecord = _httpBuilder.TryBuild(ip, tcp);
                    if (httpRecord != null)
                    {
                        SessionSummary.IncrementHttp();
                        PacketParsed?.Invoke(httpRecord);
                    }
                }
                SessionSummary.IncrementTcp();
                PacketParsed?.Invoke(_tcpBuilder.Build(ip, tcp));
            }

            var udp = packet.Extract<UdpPacket>();
            if (udp != null)
            {
                if (IsQuicPort(udp))
                {
                    var quicRecord = _quicBuilder.TryBuild(ip, udp);
                    if (quicRecord != null)
                    {
                        SessionSummary.IncrementQuic();
                        PacketParsed?.Invoke(quicRecord);
                    }
                }
                SessionSummary.IncrementUdp();
                PacketParsed?.Invoke(_udpBuilder.Build(ip, udp));
            }

            var icmpv4 = packet.Extract<IcmpV4Packet>();
            if (icmpv4 != null) { SessionSummary.IncrementIcmp(); PacketParsed?.Invoke(_icmpBuilder.Build(ip, icmpv4));}

            var icmpv6 = packet.Extract<IcmpV6Packet>();
            if (icmpv6 != null) { SessionSummary.IncrementIcmpv6(); PacketParsed?.Invoke(_icmpv6Builder.Build(ip, icmpv6));}

            if (ip.Version == IPVersion.IPv6 && ip is IPv6Packet ipv6)
            {
                SessionSummary.IncrementIpv6();
                PacketParsed?.Invoke(_ipv6Builder.Build(ip, ipv6));
            }

            SessionSummary.IncrementOthers();
            return;
        }

        private static bool IsHttpPort(TcpPacket tcp) =>
            HttpPorts.Contains(tcp.SourcePort) || HttpPorts.Contains(tcp.DestinationPort);

        private static bool IsQuicPort(UdpPacket udp) =>
            udp.SourcePort == QuicPort || udp.DestinationPort == QuicPort;
    }
}
