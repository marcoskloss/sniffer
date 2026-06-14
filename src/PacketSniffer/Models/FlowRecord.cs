namespace PacketSniffer.Models
{
    public class FlowRecord
    {
        public int FlowLabel { get; }
        public string Source { get; }
        public string Destination { get; }
        public int PacketCount { get; private set; }
        public DateTime FirstSeen { get; }
        public DateTime LastSeen { get; private set; }

        public string Duration
        {
            get
            {
                var diff = LastSeen - FirstSeen;
                return diff.TotalSeconds < 1 ? "<1s" : $"{diff.TotalSeconds:F0}s";
            }
        }

        public FlowRecord(int flowLabel, string source, string destination)
        {
            FlowLabel = flowLabel;
            Source = source;
            Destination = destination;
            PacketCount = 1;
            FirstSeen = DateTime.Now;
            LastSeen = FirstSeen;
        }

        public void IncrementPacket()
        {
            PacketCount++;
            LastSeen = DateTime.Now;
        }
    }
}
