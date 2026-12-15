using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Handlers;

namespace GameProtocolKit.Server;

public class ProtocolServerBuilder
{
    private ILoggerProxy loggerProxy = ConsoleLoggerProxy.INSTANCE;
    private Action<ClientboundPacketRegistry> clientPackets = _ => { };
    private Action<ServerboundPacketRegistry> serverPackets = _ => { };
    private string serverIp = "0.0.0.0";
    private int serverPort = 58730;
    private int gameProtocolVersion = -1;
    private Func<ProtocolServer, ConnectionHandler>? connectionConstructor;

    public ProtocolServerBuilder GameProtocolVersion(int protocolVersion)
    {
        gameProtocolVersion = protocolVersion;
        return this;
    }

    public ProtocolServerBuilder Logger(ILoggerProxy logProxy)
    {
        loggerProxy = logProxy;
        return this;
    }

    public ProtocolServerBuilder IpAddress(string ipAddress)
    {
        serverIp = ipAddress;
        return this;
    }

    public ProtocolServerBuilder Port(int port)
    {
        serverPort = port;
        return this;
    }

    public ProtocolServerBuilder ConnectionHandlerConstructor(Func<ProtocolServer, ServerConnectionHandler> constructor)
    {
        connectionConstructor = constructor;
        return this;
    }

    public ProtocolServerBuilder RegisterClientboundPackets(Action<ClientboundPacketRegistry> action)
    {
        clientPackets = action;
        return this;
    }

    public ProtocolServerBuilder RegisterServerboundPackets(Action<ServerboundPacketRegistry> action)
    {
        serverPackets = action;
        return this;
    }

    public ProtocolServer Build()
    {
        if (gameProtocolVersion == -1) throw new ArgumentException("Game protocol version was not supplied");

        return connectionConstructor == null
            ? throw new ArgumentException("ConnectionHandler constructor was not supplied", nameof(connectionConstructor))
            : new ProtocolServer(serverIp, serverPort, loggerProxy, clientPackets, serverPackets, connectionConstructor, gameProtocolVersion);
    }
}

