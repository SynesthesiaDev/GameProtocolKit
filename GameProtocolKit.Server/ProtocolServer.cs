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
    public readonly ILoggerProxy Logger;
    public readonly ClientboundPacketRegistry ClientboundPacketRegistry;
    public readonly ServerboundPacketRegistry ServerboundPacketRegistry;

    public readonly string IpAddress;
    public readonly int Port;
    public readonly int GameProtocolVersion;

    //TODO load from file if enabled
    public readonly X509Certificate2 Certificate = CryptoUtils.CreateCertificate();

    public readonly Func<ProtocolServer, ConnectionHandler> ConnectionHandlerConstructor;

    public NettyServer? NettyServer { get; private set; }

    public ProtocolServer(
        string ip,
        int port,
        ILoggerProxy logger,
        Action<ClientboundPacketRegistry> registerClientPackets,
        Action<ServerboundPacketRegistry> registerServerPackets,
        Func<ProtocolServer, ConnectionHandler> connection,
        int gameProtocolVersion
    )
    {
        Logger = logger;
        IpAddress = ip;
        Port = port;
        ConnectionHandlerConstructor = connection;
        GameProtocolVersion = gameProtocolVersion;

        ClientboundPacketRegistry = new ClientboundPacketRegistry(Logger, ProtocolSide.Server);
        ServerboundPacketRegistry = new ServerboundPacketRegistry(Logger, ProtocolSide.Server);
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

    public static ProtocolServerBuilder Builder() => new ProtocolServerBuilder();

    public void Dispose()
    {
        NettyServer?.Shutdown();
        NettyServer = null;
    }
}
