using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Packets.Handshake;

namespace GameProtocolKit.Server.Handlers;

public static class ServerHandshakeHandlers
{
    public static void HandleHandshake(ServerboundHandshakeRequestPacket packet, PacketContext context)
    {
        var server = context.GetProtocolServer();

        server.Logger.Info($"Handshake from {context.ChannelHandlerContext.Channel.RemoteAddress}, protocol version: {packet.ProtocolKitVersion}, game version: {packet.GameProtocolVersion}");
        if (packet.GameProtocolVersion != server.GameProtocolVersion)
        {
            var message = packet.GameProtocolVersion > server.GameProtocolVersion
                ? "Server is running on older game version"
                : "Server is running on newer game version";

            context.Disconnect($"Game version mismatch. {message} (Server: {server.GameProtocolVersion}, You: {packet.GameProtocolVersion})");
            return;
        }

        if (packet.ProtocolKitVersion != GameProtocolKitConstants.PROTOCOL_VERSION)
        {
            var message = packet.ProtocolKitVersion > GameProtocolKitConstants.PROTOCOL_VERSION
                ? "Server is running on older protocol version"
                : "Server is running on newer protocol version";

            context.Disconnect($"Protocol version mismatch. {message} (Server: {GameProtocolKitConstants.PROTOCOL_VERSION}, You: {packet.ProtocolKitVersion})");
            return;
        }

        context.SendPacket(new ClientboundHandshakeResponsePacket(GameProtocolKitConstants.PROTOCOL_VERSION, server.GameProtocolVersion));
        context.GetServerHandler().FinishHandshake();
    }
}
