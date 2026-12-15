
using GameProtocolKit.Client;

namespace Testing.Client;

public class ConnectionPlayer(ProtocolClient client) : ClientConnectionHandler(client)
{
}
