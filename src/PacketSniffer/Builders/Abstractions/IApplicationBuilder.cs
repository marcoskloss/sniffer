using PacketDotNet;
using PacketSniffer.Models;

namespace PacketSniffer.Builders.Abstractions
{
    public interface IApplicationBuilder<TPacket> where TPacket : PacketDotNet.Packet
    {
        /// <summary>
        /// Tenta construir um PacketRecord de protocolo de aplicação.
        /// Retorna null se o payload não corresponder ao protocolo esperado.
        /// </summary>
        PacketRecord? TryBuild(IPPacket ip, TPacket packet);
    }
}
