using GameProtocolKit.Protocol.Handlers;
using GameProtocolKit.Protocol.Packets.Gameplay;
using GameProtocolKit.Protocol.Packets.Handshake;

namespace GameProtocolKit.Server.Handlers;

public static class PacketHandlers
{
    public static void RegisterHandlers(ServerboundPacketRegistry packetRegistry)
    {
        packetRegistry.AddHandler<ServerboundHandshakeRequestPacket>(ServerHandshakeHandlers.HandleHandshake);
        packetRegistry.AddHandler<ServerboundKeepAliveResponse>(ServerGameplayHandlers.HandleKeepAliveResponse);
    }
}
