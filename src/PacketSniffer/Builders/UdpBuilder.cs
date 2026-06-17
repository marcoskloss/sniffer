using PacketDotNet;
using PacketSniffer.Resources;
using PacketSniffer.Builders.Abstractions;
using PacketSniffer.Enums;
using PacketSniffer.Models;

namespace PacketSniffer.Builders
{
    public class UdpBuilder : IPacketBuilder<UdpPacket>
    {
        public PacketRecord Build(IPPacket ip, UdpPacket udp)
        {
            string summary = $":{udp.SourcePort} → :{udp.DestinationPort}";

            var sections = BuildIpSection(ip, Protocols.UDP);

            sections[SnifferLabels.SectionUdpHeader] =
            [
                $"{SnifferLabels.SourcePort}: {udp.SourcePort}",
                $"{SnifferLabels.DestinationPort}: {udp.DestinationPort}",
                $"{SnifferLabels.Length}: {udp.Length}",
                $"{SnifferLabels.Checksum}: 0x{udp.Checksum:X4}"
            ];

            return PacketRecord.Create(
                Protocols.UDP,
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