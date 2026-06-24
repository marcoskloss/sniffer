using PacketDotNet;
using PacketSniffer.Common.Enums;
using PacketSniffer.Resources;

namespace PacketSniffer.Builders
{
    internal static class IpSectionHelper
    {
        public static Dictionary<string, List<string>> Build(IPPacket ip, Protocols protocol)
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
