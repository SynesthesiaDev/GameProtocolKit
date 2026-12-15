using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Packets.Gameplay;

namespace GameProtocolKit.Server.Handlers;

public static class ServerGameplayHandlers
{
    public static void HandleKeepAliveResponse(ServerboundKeepAliveResponse packet, PacketContext context)
    {
        context.GetServerHandler().HandleKeepAlive(packet.Sequence);
    }
}
