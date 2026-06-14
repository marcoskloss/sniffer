using PacketDotNet;
using PacketSniffer.Resources;
using PacketSniffer.Builders.Abstractions;
using PacketSniffer.Core;
using PacketSniffer.Enums;
using PacketSniffer.Models;

namespace PacketSniffer.Builders
{
    public class TcpBuilder : IPacketBuilder<TcpPacket>
    {
        private readonly SeqTracker _seqTracker;

        public TcpBuilder(SeqTracker seqTracker)
        {
            _seqTracker = seqTracker;
        }

        public PacketRecord Build(IPPacket ip, TcpPacket tcp)
        {
            string? seqError = _seqTracker.Check(ip, tcp);

            string summary = string.Format(
                SnifferLabels.PortSummary,
                tcp.SourcePort,
                tcp.DestinationPort);

            var sections = BuildIpSection(ip, Protocols.TCP);

            sections[SnifferLabels.SectionTcpHeader] =
            [
                $"{SnifferLabels.SourcePort}: {tcp.SourcePort}",
                $"{SnifferLabels.DestinationPort}: {tcp.DestinationPort}",
                $"{SnifferLabels.SequenceNumber}: {tcp.SequenceNumber}",
                $"{SnifferLabels.AckNumber}: {tcp.AcknowledgmentNumber}",
                $"{SnifferLabels.WindowSize}: {tcp.WindowSize}"
            ];

            sections[SnifferLabels.SectionFlags] =
            [
                $"{SnifferLabels.FlagSyn}: {tcp.Synchronize}",
                $"{SnifferLabels.FlagAck}: {tcp.Acknowledgment}",
                $"{SnifferLabels.FlagFin}: {tcp.Finished}",
                $"{SnifferLabels.FlagRst}: {tcp.Reset}"
            ];

            if (seqError != null)
                sections[SnifferLabels.SectionSequenceError] = [seqError];

            return PacketRecord.Create(
                Protocols.TCP,
                ip.SourceAddress.ToString(),
                ip.DestinationAddress.ToString(),
                summary,
                sections);
        }

        private static Dictionary<string, List<string>> BuildIpSection(IPPacket ip, Protocols protocol)
        {
            if (ip.Version == IPVersion.IPv6 && ip is IPv6Packet ipv6)
            {
                return new Dictionary<string, List<string>>
                {
                    [SnifferLabels.SectionIpv6Header] =
                    [
                        $"{SnifferLabels.Version}: {ipv6.Version}",
                        $"{SnifferLabels.TrafficClass}: {ipv6.TrafficClass}",
                        $"{SnifferLabels.FlowLabel}: {ipv6.FlowLabel}",
                        $"{SnifferLabels.PayloadLength}: {ipv6.PayloadLength}",
                        $"{SnifferLabels.NextHeader}: {ipv6.NextHeader}",
                        $"{SnifferLabels.HopLimit}: {ipv6.HopLimit}",
                        $"{SnifferLabels.SourceAddress}: {ipv6.SourceAddress}",
                        $"{SnifferLabels.DestinationAddress}: {ipv6.DestinationAddress}"
                    ]
                };
            }

            return new Dictionary<string, List<string>>
            {
                [SnifferLabels.SectionIpHeader] =
                [
                    $"{SnifferLabels.IpSource}: {ip.SourceAddress}",
                    $"{SnifferLabels.IpDestination}: {ip.DestinationAddress}",
                    $"{SnifferLabels.Ttl}: {ip.TimeToLive}",
                    $"{SnifferLabels.Protocol}: {protocol}"
                ]
            };
        }
    }
}