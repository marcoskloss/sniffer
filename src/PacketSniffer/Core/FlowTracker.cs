using PacketSniffer.Models;

namespace PacketSniffer.Core
{
    public class FlowTracker
    {
        private readonly Dictionary<string, FlowRecord> _flows = [];

        public event Action<FlowRecord>? FlowUpdated;

        public void Track(int flowLabel, string source, string destination)
        {
            var key = $"{flowLabel}|{source}|{destination}";

            if (_flows.TryGetValue(key, out var existing))
            {
                existing.IncrementPacket();

                FlowUpdated?.Invoke(existing);
            }
            else
            {
                var flow = FlowRecord.Create(flowLabel, source, destination);

                _flows[key] = flow;

                FlowUpdated?.Invoke(flow);
            }
        }

        public IReadOnlyCollection<FlowRecord> GetFlows() => _flows.Values;

        public void Reset() => _flows.Clear();
    }
}
