namespace PacketSniffer.Models
{
    public class SessionSummary
    {
        public int Tcp { get; private set; }
        public int Udp { get; private set; }
        public int Icmp { get; private set; }
        public int Icmpv6 { get; private set; }
        public int Ipv6 { get; private set; }
        public int Others { get; private set; }
        public int Total { get; private set; }

        public void IncrementTcp()
        {
            Tcp++;
            Total++;
        }

        public void IncrementUdp()
        {
            Udp++;
            Total++;
        }

        public void IncrementIcmp()
        {
            Icmp++;
            Total++;
        }

        public void IncrementIcmpv6()
        {
            Icmpv6++;
        }

        public void IncrementIpv6()
        {
            Ipv6++;
            Total++;
        }

        public void IncrementOthers()
        {
            Others++;
            Total++;
        }

        public void Reset() => Tcp = Udp = Icmp = Icmpv6 = Others = Total = 0;
    }
}