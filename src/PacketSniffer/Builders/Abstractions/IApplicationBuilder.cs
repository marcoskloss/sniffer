using PacketDotNet;
using PacketSniffer.Models;

namespace PacketSniffer.Builders.Abstractions
{
    public interface IApplicationBuilder<TPacket> where TPacket : Packet
    {
        PacketRecord? TryBuild(IPPacket ip, TPacket packet);
    }
}
