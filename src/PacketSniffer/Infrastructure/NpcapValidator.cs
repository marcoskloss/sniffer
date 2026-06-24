using SharpPcap;

namespace PacketSniffer.Infrastructure
{
    public static class NpcapValidator
    {
        public static bool IsAvailable()
        {
            try
            {
                _ = CaptureDeviceList.Instance;
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
