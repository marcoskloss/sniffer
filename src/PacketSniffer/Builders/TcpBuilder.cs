using PacketDotNet;
using PacketSniffer.Resources;
using PacketSniffer.Builders.Abstractions;
using PacketSniffer.Common.Enums;
using PacketSniffer.Core;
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

            var sections = IpSectionHelper.Build(ip, Protocols.TCP);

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
    }
}