using GameProtocolKit.Server;

namespace Testing.Server;

public class ConnectionPlayer(ProtocolServer server) : ServerConnectionHandler(server)
{
}
