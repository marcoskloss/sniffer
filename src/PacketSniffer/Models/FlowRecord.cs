namespace PacketSniffer.Models
{
    public class FlowRecord
    {
        public int FlowLabel { get; private set; }
        public string Source { get; private set; }
        public string Destination { get; private set; }
        public int PacketCount { get; private set; }
        public DateTime FirstSeen { get; private set; }
        public DateTime LastSeen { get; private set; }
        public string Duration => GetDuration();

        private FlowRecord(int flowLabel, string source, string destination)
        {
            FlowLabel = flowLabel;
            Source = source;
            Destination = destination;
            PacketCount = 1;
            FirstSeen = DateTime.Now;
            LastSeen = FirstSeen;
        }

        public static FlowRecord Create(
            int flowLabel,
            string source,
            string destination)
        {
            return new FlowRecord(
                flowLabel,
                source,
                destination);
        }

        public void IncrementPacket()
        {
            PacketCount++;
            LastSeen = DateTime.Now;
        }

        private string GetDuration()
        {
            var duration = LastSeen - FirstSeen;

            return duration.TotalSeconds < 1
                ? "<1s"
                : $"{duration.TotalSeconds:F0}s";
        }
    }
}
