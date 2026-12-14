using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Packets.Handshake;

namespace GameProtocolKit.Client.Handlers;

public static class ClientHandshakeHandlers
{
    public static void HandleHandshake(ClientboundHandshakeResponsePacket clientboundHandshakeResponsePacket, PacketContext packetContext)
    {
        packetContext.Logger.Info($"Got handshake response from server, protocol version: {clientboundHandshakeResponsePacket.ServerProtocolVersion}");
    }


}
