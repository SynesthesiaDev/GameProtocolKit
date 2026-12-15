using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Packets.General;
using GameProtocolKit.Protocol.Packets.Handshake;

namespace GameProtocolKit.Client.Handlers;

public static class ClientHandshakeHandlers
{
    public static void HandleHandshake(ClientboundHandshakeResponsePacket packet, PacketContext packetContext)
    {
        packetContext.Logger.Info($"Got handshake response from server, protocol version: {packet.ServerProtocolVersion}, game version: {packet.GameProtocolVersion}");
        packetContext.ConnectionHandler.AsClientHandler().FinishHandshake();

    }

    public static void HandleDisconnect(ClientboundHandshakeDisconnectPacket packet, PacketContext context)
    {
        context.Logger.Error($"Disconnected from server: {packet.Reason}");
    }
}
