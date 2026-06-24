namespace PacketSniffer.Models
{
    public class SessionSummary
    {
        public int Total { get; private set; }
        public int Tcp { get; private set; }
        public int Udp { get; private set; }
        public int Icmp { get; private set; }
        public int Icmpv6 { get; private set; }
        public int Ipv6 { get; private set; }
        public int Http { get; private set; }
        public int Quic { get; private set; }
        public int Others { get; private set; }

        private SessionSummary() { }

        public static SessionSummary Create()
        {
            return new SessionSummary();
        }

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
            Total++;
        }

        public void IncrementIpv6()
        {
            Ipv6++;
            Total++;
        }

        public void IncrementHttp()
        {
            Http++;
            Total++;
        }

        public void IncrementQuic()
        {
            Quic++;
            Total++;
        }

        public void IncrementOthers()
        {
            Others++;
            Total++;
        }

        public void Reset()
        {
            Tcp = Udp = Icmp = Icmpv6 = Ipv6 = Http = Quic = Others = Total = 0;
        }
    }
}
