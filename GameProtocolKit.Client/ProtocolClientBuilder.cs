using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Handlers;

namespace GameProtocolKit.Client;

public class ProtocolClientBuilder
{
    private ILoggerProxy logger = ConsoleLoggerProxy.INSTANCE;
    private Action<ClientboundPacketRegistry> clientPackets = _ => { };
    private Action<ServerboundPacketRegistry> serverPackets = _ => { };
    private string serverIp = "127.0.0.1";
    private int serverPort = 58730;
    private Func<ProtocolClient, ClientConnectionHandler> connectionConstructor = client => new ClientConnectionHandler(client);


    public ProtocolClientBuilder Logger(ILoggerProxy logProxy)
    {
        logger = logProxy;
        return this;
    }

    public ProtocolClientBuilder IpAddress(string ipAddress)
    {
        serverIp = ipAddress;
        return this;
    }

    public ProtocolClientBuilder Port(int port)
    {
        serverPort = port;
        return this;
    }

    public ProtocolClientBuilder ConnectionHandlerConstructor(Func<ProtocolClient, ClientConnectionHandler> constructor)
    {
        connectionConstructor = constructor;
        return this;
    }

    public ProtocolClientBuilder RegisterClientboundPackets(Action<ClientboundPacketRegistry> action)
    {
        clientPackets = action;
        return this;
    }

    public ProtocolClientBuilder RegisterServerboundPackets(Action<ServerboundPacketRegistry> action)
    {
        serverPackets = action;
        return this;
    }

    public ProtocolClient Build()
    {
        return new ProtocolClient(logger, clientPackets, serverPackets, serverIp, serverPort, connectionConstructor);
    }
}
