using PacketDotNet;
using PacketSniffer.Resources;
using PacketSniffer.Builders.Abstractions;
using PacketSniffer.Common.Enums;
using PacketSniffer.Models;

namespace PacketSniffer.Builders
{
    public class ICMPv6Builder : IPacketBuilder<IcmpV6Packet>
    {
        private const int RouterSolicitationType = 133;
        private const int RouterAdvertisementType = 134;
        private const int NeighborSolicitationType = 135;
        private const int NeighborAdvertisementType = 136;

        public PacketRecord Build(IPPacket ip, IcmpV6Packet icmpv6)
        {
            var ipv6 = ip as IPv6Packet;
            var messageTypeName = GetMessageTypeName(icmpv6);
            var sections = new Dictionary<string, List<string>>
                {
                    [SnifferLabels.SectionIpv6Header] =
                    [
                        $"{SnifferLabels.Version}: {ipv6?.Version}",
                        $"{SnifferLabels.TrafficClass}: {ipv6?.TrafficClass}",
                        $"{SnifferLabels.FlowLabel}: {ipv6?.FlowLabel}",
                        $"{SnifferLabels.PayloadLength}: {ipv6?.PayloadLength}",
                        $"{SnifferLabels.NextHeader}: {ipv6?.NextHeader}",
                        $"{SnifferLabels.HopLimit}: {ipv6?.HopLimit}",
                        $"{SnifferLabels.SourceAddress}: {ipv6?.SourceAddress}",
                        $"{SnifferLabels.DestinationAddress}: {ipv6?.DestinationAddress}"
                    ],
                    [SnifferLabels.SectionIcmpv6Header] =
                    [
                        $"{SnifferLabels.Type}: {(int)icmpv6.Type}",
                        $"{SnifferLabels.MessageType}: {messageTypeName}",
                        $"{SnifferLabels.Code}: {icmpv6.Code}",
                        $"{SnifferLabels.Checksum}: 0x{icmpv6.Checksum:X4}"
                    ]
                };

                return PacketRecord.Create(
                    Protocols.ICMPv6,
                    ip.SourceAddress.ToString(),
                    ip.DestinationAddress.ToString(),
                    $"{messageTypeName} ({SnifferLabels.Code}: {icmpv6.Code})",
                    sections);
        }

        private static string GetMessageTypeName(IcmpV6Packet icmpv6)
        {
            var typeValue = (int)icmpv6.Type;

            return typeValue switch
            {
                RouterSolicitationType => SnifferLabels.RouterSolicitation,
                RouterAdvertisementType => SnifferLabels.RouterAdvertisement,
                NeighborSolicitationType => SnifferLabels.NeighborSolicitation,
                NeighborAdvertisementType => SnifferLabels.NeighborAdvertisement,
                _ => icmpv6.Type.ToString()
            };
        }
    }
}
