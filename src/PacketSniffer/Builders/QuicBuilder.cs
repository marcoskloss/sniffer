using PacketDotNet;
using PacketSniffer.Builders.Abstractions;
using PacketSniffer.Common.Enums;
using PacketSniffer.Models;
using PacketSniffer.Resources;

namespace PacketSniffer.Builders
{
    public class QuicBuilder : IApplicationBuilder<UdpPacket>
    {
        private const int MinPayloadLength = 5;
        private const int MaxDcidLength = 20;
        private const byte HeaderFormMask = 0x80;  // bit 7 (MSB)
        private const byte FixedBitMask = 0x40;    // bit 6

        public PacketRecord? TryBuild(IPPacket ip, UdpPacket udp)
        {
            byte[] payload = udp.PayloadData;

            if (payload == null || payload.Length < MinPayloadLength)
                return null;

            if ((payload[0] & FixedBitMask) == 0)
                return null;

            bool isLongHeader = (payload[0] & HeaderFormMask) != 0;
            string headerForm = isLongHeader
                ? SnifferLabels.QuicHeaderLong
                : SnifferLabels.QuicHeaderShort;

            string summary = $":{udp.SourcePort} → :{udp.DestinationPort} [{headerForm}]";

            var sections = IpSectionHelper.Build(ip, Protocols.QUIC);

            sections[SnifferLabels.SectionUdpHeader] =
            [
                $"{SnifferLabels.SourcePort}: {udp.SourcePort}",
                $"{SnifferLabels.DestinationPort}: {udp.DestinationPort}",
                $"{SnifferLabels.Length}: {udp.Length}",
                $"{SnifferLabels.Checksum}: 0x{udp.Checksum:X4}"
            ];

            if (isLongHeader)
            {
                string version = $"0x{payload[1]:X2}{payload[2]:X2}{payload[3]:X2}{payload[4]:X2}";

                if (payload.Length < 6)
                    return null;

                int dcidLength = payload[5];

                if (dcidLength > MaxDcidLength)
                    return null;

                if (5 + 1 + dcidLength > payload.Length)
                    return null;

                string dcid = Convert.ToHexString(payload, 6, dcidLength).ToLowerInvariant();

                sections[SnifferLabels.SectionQuicHeader] =
                [
                    $"{SnifferLabels.QuicHeaderForm}: {headerForm}",
                    $"{SnifferLabels.QuicVersion}: {version}",
                    $"{SnifferLabels.QuicDcid}: {dcid}"
                ];
            }
            else
            {
                sections[SnifferLabels.SectionQuicHeader] =
                [
                    $"{SnifferLabels.QuicHeaderForm}: {headerForm}",
                    $"Nota: {SnifferLabels.QuicShortHeaderNote}"
                ];
            }

            return PacketRecord.Create(
                Protocols.QUIC,
                ip.SourceAddress.ToString(),
                ip.DestinationAddress.ToString(),
                summary,
                sections);
        }
    }
}
