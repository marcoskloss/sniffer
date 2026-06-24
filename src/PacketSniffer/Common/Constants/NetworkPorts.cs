namespace PacketSniffer.Common.Constants
{
    public static class NetworkPorts
    {
        public static readonly HashSet<int> Http = [80, 8080];
        public const int Quic = 443;
    }
}
