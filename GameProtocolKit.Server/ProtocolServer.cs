using System.Security.Cryptography.X509Certificates;
using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Crypto;
using GameProtocolKit.Protocol.Handlers;
using GameProtocolKit.Server.Handlers;
using GameProtocolKit.Server.Netty;
using Synesthesia.Utils.Tasks;

namespace GameProtocolKit.Server;

public class ProtocolServer : IDisposable
{
    public readonly Action<string> LogFunction;
    public readonly ClientboundPacketRegistry ClientboundPacketRegistry;
    public readonly ServerboundPacketRegistry ServerboundPacketRegistry;

    public readonly string IpAddress;
    public readonly int Port;

    //TODO load from file if enabled
    public readonly X509Certificate2 Certificate = CryptoUtils.CreateCertificate();

    public readonly Func<ProtocolServer, ConnectionHandler> ConnectionHandlerConstructor;

    public NettyServer? NettyServer { get; private set; }

    public ProtocolServer(
        string ip,
        int port,
        Action<string> logFunction,
        Action<ClientboundPacketRegistry> registerClientPackets,
        Action<ServerboundPacketRegistry> registerServerPackets,
        Func<ProtocolServer, ConnectionHandler> connection
    )
    {
        LogFunction = logFunction;
        IpAddress = ip;
        Port = port;
        ConnectionHandlerConstructor = connection;

        ClientboundPacketRegistry = new ClientboundPacketRegistry(LogFunction, ProtocolSide.Server);
        ServerboundPacketRegistry = new ServerboundPacketRegistry(LogFunction, ProtocolSide.Server);
        registerClientPackets.Invoke(ClientboundPacketRegistry);
        registerServerPackets.Invoke(ServerboundPacketRegistry);

        // Register default GameProtocolKit logic
        PacketHandlers.RegisterHandlers(ServerboundPacketRegistry);
    }

    public void Start()
    {
        NettyServer = new NettyServer(this);
        NettyServer.StartAsync().Join();
    }

    public void Log(string message) => LogFunction.Invoke(message);

    public static Builder New() => new Builder();

    public class Builder
    {
        private Action<string> logFunction = Console.WriteLine;
        private Action<ClientboundPacketRegistry> clientPackets = _ => { };
        private Action<ServerboundPacketRegistry> serverPackets = _ => { };
        private string serverIp = "0.0.0.0";
        private int serverPort = 58730;
        private Func<ProtocolServer, ConnectionHandler>? connectionConstructor;

        public Builder Log(Action<string> log)
        {
            logFunction = log;
            return this;
        }

        public Builder IpAddress(string ipAddress)
        {
            serverIp = ipAddress;
            return this;
        }

        public Builder Port(int port)
        {
            serverPort = port;
            return this;
        }

        public Builder ConnectionHandlerConstructor(Func<ProtocolServer, ConnectionHandler> constructor)
        {
            connectionConstructor = constructor;
            return this;
        }

        public Builder RegisterClientboundPackets(Action<ClientboundPacketRegistry> action)
        {
            clientPackets = action;
            return this;
        }

        public Builder RegisterServerboundPackets(Action<ServerboundPacketRegistry> action)
        {
            serverPackets = action;
            return this;
        }

        public ProtocolServer Build()
        {
            return connectionConstructor == null
                ? throw new ArgumentException($"ConnectionHandler constructor was not supplied", nameof(connectionConstructor))
                : new ProtocolServer(serverIp, serverPort, logFunction, clientPackets, serverPackets, connectionConstructor);
        }
    }

    public void Dispose()
    {
        NettyServer?.Shutdown();
        NettyServer = null;
    }
}
