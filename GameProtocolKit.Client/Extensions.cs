using GameProtocolKit.Protocol;

namespace GameProtocolKit.Client;

public static class Extensions
{

    public static ClientConnectionHandler AsClientHandler(this ConnectionHandler handler)
    {
        return (ClientConnectionHandler)handler;
    }

    extension(PacketContext packetContext)
    {
        public ClientConnectionHandler GetClientHandler()
        {
            return packetContext.ConnectionHandler.AsClientHandler();
        }

        public ProtocolClient GetProtocolClient()
        {
            return packetContext.GetClientHandler().ProtocolClient;
        }
    }
}
