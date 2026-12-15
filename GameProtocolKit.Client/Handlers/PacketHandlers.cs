using GameProtocolKit.Protocol.Handlers;
using GameProtocolKit.Protocol.Packets.Gameplay;
using GameProtocolKit.Protocol.Packets.Handshake;

namespace GameProtocolKit.Client.Handlers;

public static class PacketHandlers
{
    public static void RegisterHandlers(ClientboundPacketRegistry packetRegistry)
    {
        packetRegistry.AddHandler<ClientboundHandshakeResponsePacket>(ClientHandshakeHandlers.HandleHandshake);
        packetRegistry.AddHandler<ClientboundHandshakeDisconnectPacket>(ClientHandshakeHandlers.HandleDisconnect);

        packetRegistry.AddHandler<ClientboundKeepAliveRequest>(ClientGameplayHandlers.HandleKeepAliveRequest);
        packetRegistry.AddHandler<ClientboundGameplayDisconnectPacket>(ClientGameplayHandlers.HandleDisconnect);
    }
}
