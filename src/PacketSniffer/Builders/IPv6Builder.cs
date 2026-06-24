using PacketDotNet;
using PacketSniffer.Resources;
using PacketSniffer.Builders.Abstractions;
using PacketSniffer.Common.Enums;
using PacketSniffer.Models;

namespace PacketSniffer.Builders
{
    public class IPv6Builder : IPacketBuilder<IPv6Packet>
    {
        public PacketRecord Build(IPPacket ip, IPv6Packet packet)
        {
            var ipv6 = (IPv6Packet)ip;

            var sections = new Dictionary<string, List<string>>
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

            return PacketRecord.Create(
                Protocols.IPv6,
                ipv6.SourceAddress.ToString(),
                ipv6.DestinationAddress.ToString(),
                $"{SnifferLabels.NextHeader}: {ipv6.NextHeader}",
                sections);
        }
    }
}
