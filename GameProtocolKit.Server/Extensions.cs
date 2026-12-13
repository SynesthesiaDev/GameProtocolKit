using GameProtocolKit.Protocol;

namespace GameProtocolKit.Server;

public static class Extensions
{

    public static ServerConnectionHandler AsServerHandler(this ConnectionHandler handler)
    {
        return (ServerConnectionHandler)handler;
    }

    extension(PacketContext packetContext)
    {
        public ServerConnectionHandler GetServerHandler()
        {
            return packetContext.ConnectionHandler.AsServerHandler();
        }

        public ProtocolServer GetProtocolServer()
        {
            return packetContext.GetServerHandler().ProtocolServer;
        }
    }
}
