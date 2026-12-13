using GameProtocolKit.Protocol.Handlers;
using GameProtocolKit.Protocol.Packets.Handshake;

namespace GameProtocolKit.Client.Handlers;

public static class PacketHandlers
{
    public static void RegisterHandlers(ClientboundPacketRegistry packetRegistry)
    {
        packetRegistry.AddHandler<ClientboundHandshakeResponsePacket>(ClientHandshakeHandlers.HandleHandshake);
    }

}
