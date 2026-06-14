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
        private readonly FlowTracker _flowTracker;

        private SessionSummary SessionSummary { get; } = new();

        public PacketProcessor(
            IPacketBuilder<TcpPacket> tcpBuilder,
            IPacketBuilder<UdpPacket> udpBuilder,
            IPacketBuilder<IcmpV4Packet> icmpBuilder,
            IPacketBuilder<IcmpV6Packet> icmpv6Builder,
            IPacketBuilder<IPv6Packet> ipv6Builder,
            FlowTracker flowTracker)
        {
            _tcpBuilder = tcpBuilder;
            _udpBuilder = udpBuilder;
            _icmpBuilder = icmpBuilder;
            _icmpv6Builder = icmpv6Builder;
            _ipv6Builder = ipv6Builder;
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

            // Track IPv6 flows by Flow Label
            if (ip.Version == IPVersion.IPv6 && ip is IPv6Packet ipv6Flow)
            {
                _flowTracker.Track(
                    ipv6Flow.FlowLabel,
                    ipv6Flow.SourceAddress.ToString(),
                    ipv6Flow.DestinationAddress.ToString());
            }

            // Try transport-layer protocols first (works for both IPv4 and IPv6)
            var tcp = packet.Extract<TcpPacket>();
            if (tcp != null) { SessionSummary.IncrementTcp(); PacketParsed?.Invoke(_tcpBuilder.Build(ip, tcp));}

            var udp = packet.Extract<UdpPacket>();
            if (udp != null) { SessionSummary.IncrementUdp(); PacketParsed?.Invoke(_udpBuilder.Build(ip, udp));}

            // ICMPv4 (only for IPv4 packets)
            var icmpv4 = packet.Extract<IcmpV4Packet>();
            if (icmpv4 != null) { SessionSummary.IncrementIcmp(); PacketParsed?.Invoke(_icmpBuilder.Build(ip, icmpv4)); return; }

            // ICMPv6 (only for IPv6 packets)
            var icmpv6 = packet.Extract<IcmpV6Packet>();
            if (icmpv6 != null) { SessionSummary.IncrementIcmpv6(); PacketParsed?.Invoke(_icmpv6Builder.Build(ip, icmpv6));}

            // IPv6 fallback: IPv6 packet with unrecognized NextHeader
            if (ip.Version == IPVersion.IPv6 && ip is IPv6Packet ipv6)
            {
                SessionSummary.IncrementIpv6();
                PacketParsed?.Invoke(_ipv6Builder.Build(ip, ipv6));
            }

            // IPv4 with unrecognized protocol
            SessionSummary.IncrementOthers();
            return;
        }
    }
}
