using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Packets.Handshake;

namespace GameProtocolKit.Server.Handlers;

public static class ServerHandshakeHandlers
{
    public static void HandleHandshake(ServerboundHandshakeRequestPacket packet, PacketContext context)
    {
        var server = context.GetProtocolServer();
        server.Logger.Info($"Received handshake from connection, protocol version: {packet.ClientProtocolVersion}");

        context.SendPacket(new ClientboundHandshakeResponsePacket(GameProtocolKitConstants.PROTOCOL_VERSION));
    }
}
