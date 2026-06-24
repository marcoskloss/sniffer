using PacketDotNet;
using PacketSniffer.Models;

namespace PacketSniffer.Builders.Abstractions
{
    public interface IPacketBuilder<TPacket> where TPacket : Packet
    {
        PacketRecord Build(IPPacket ip, TPacket packet);
    }
}
