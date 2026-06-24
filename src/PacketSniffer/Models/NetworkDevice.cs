using System.Net.NetworkInformation;
using SharpPcap;

namespace PacketSniffer.Models
{
    internal class NetworkDevice
    {
        public ICaptureDevice CaptureDevice { get; private set; }
        public NetworkInterface? NetworkInterface { get; private set; }
        public string Description => CaptureDevice.Description;

        private NetworkDevice(ICaptureDevice captureDevice, NetworkInterface? networkInterface)
        {
            CaptureDevice = captureDevice;
            NetworkInterface = networkInterface;
        }

        public static NetworkDevice Create(ICaptureDevice captureDevice, NetworkInterface? networkInterface)
        {
            return new NetworkDevice(captureDevice, networkInterface);
        }
    }
}
