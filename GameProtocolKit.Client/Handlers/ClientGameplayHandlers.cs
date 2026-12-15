using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Packets.Gameplay;

namespace GameProtocolKit.Client.Handlers;

public static class ClientGameplayHandlers
{
    public static void HandleKeepAliveRequest(ClientboundKeepAliveRequest request, PacketContext context)
    {
        context.SendPacket(new ServerboundKeepAliveResponse(request.Sequence));
    }
}
