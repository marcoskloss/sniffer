using SharpPcap;
using PacketDotNet;
using PacketSniffer.Builders.Abstractions;
using PacketSniffer.Common.Constants;
using PacketSniffer.Models;

namespace PacketSniffer.Core
{
    public class PacketProcessor
    {
        public event Action<PacketRecord>? PacketParsed;

        public SessionSummary SessionSummary { get; private set; }

        private readonly IPacketBuilder<TcpPacket> _tcpBuilder;
        private readonly IPacketBuilder<UdpPacket> _udpBuilder;
        private readonly IPacketBuilder<IcmpV4Packet> _icmpBuilder;
        private readonly IPacketBuilder<IcmpV6Packet> _icmpv6Builder;
        private readonly IPacketBuilder<IPv6Packet> _ipv6Builder;
        private readonly IApplicationBuilder<TcpPacket> _httpBuilder;
        private readonly IApplicationBuilder<UdpPacket> _quicBuilder;
        private readonly FlowTracker _flowTracker;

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

            SessionSummary = SessionSummary.Create();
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

            if (ip == null)
            {
                SessionSummary.IncrementOthers();
                return;
            }

            TrackIpv6Flow(ip);

            var recognized =
                ProcessTcpPacket(packet, ip) |
                ProcessUdpPacket(packet, ip) |
                ProcessIcmpV4Packet(packet, ip) |
                ProcessIcmpV6Packet(packet, ip) |
                ProcessIpv6Packet(ip);

            if (!recognized)
                SessionSummary.IncrementOthers();
        }

        private void TrackIpv6Flow(IPPacket ip)
        {
            if (ip.Version != IPVersion.IPv6 || ip is not IPv6Packet ipv6)
                return;

            _flowTracker.Track(
                ipv6.FlowLabel,
                ipv6.SourceAddress.ToString(),
                ipv6.DestinationAddress.ToString());
        }

        private bool ProcessTcpPacket(Packet packet, IPPacket ip)
        {
            var tcp = packet.Extract<TcpPacket>();

            if (tcp == null)
                return false;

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

            return true;
        }

        private bool ProcessUdpPacket(Packet packet, IPPacket ip)
        {
            var udp = packet.Extract<UdpPacket>();

            if (udp == null)
                return false;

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

            return true;
        }

        private bool ProcessIcmpV4Packet(Packet packet, IPPacket ip)
        {
            var icmpv4 = packet.Extract<IcmpV4Packet>();

            if (icmpv4 == null)
                return false;

            SessionSummary.IncrementIcmp();
            PacketParsed?.Invoke(_icmpBuilder.Build(ip, icmpv4));

            return true;
        }

        private bool ProcessIcmpV6Packet(Packet packet, IPPacket ip)
        {
            var icmpv6 = packet.Extract<IcmpV6Packet>();

            if (icmpv6 == null)
                return false;

            SessionSummary.IncrementIcmpv6();
            PacketParsed?.Invoke(_icmpv6Builder.Build(ip, icmpv6));

            return true;
        }

        private bool ProcessIpv6Packet(IPPacket ip)
        {
            if (ip.Version != IPVersion.IPv6 || ip is not IPv6Packet ipv6)
                return false;

            SessionSummary.IncrementIpv6();
            PacketParsed?.Invoke(_ipv6Builder.Build(ip, ipv6));

            return true;
        }

        private static bool IsHttpPort(TcpPacket tcp)
        {
            return NetworkPorts.Http.Contains(tcp.SourcePort) ||
                   NetworkPorts.Http.Contains(tcp.DestinationPort);
        }

        private static bool IsQuicPort(UdpPacket udp)
        {
            return udp.SourcePort == NetworkPorts.Quic ||
                   udp.DestinationPort == NetworkPorts.Quic;
        }
    }
}
