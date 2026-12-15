using GameProtocolKit.Client.Handlers;
using GameProtocolKit.Client.Netty;
using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Handlers;
using Synesthesia.Utils.Tasks;

namespace GameProtocolKit.Client;

public class ProtocolClient : IDisposable
{
    public readonly ILoggerProxy Logger;
    public readonly ClientboundPacketRegistry ClientboundPacketRegistry;
    public readonly ServerboundPacketRegistry ServerboundPacketRegistry;

    public readonly string IpAddress;
    public readonly int Port;
    public readonly int GameProtocolVersion;

    public NettyClient? NettyClient { get; set; }

    public readonly Func<ProtocolClient, ClientConnectionHandler> ConnectionHandlerConstructor;

    public ProtocolClient(
        ILoggerProxy logger,
        Action<ClientboundPacketRegistry> registerClientPackets,
        Action<ServerboundPacketRegistry> registerServerPackets,
        string ipAddress,
        int port,
        Func<ProtocolClient, ClientConnectionHandler> connection,
        int gameProtocolVersion
    )
    {
        Logger = logger;
        IpAddress = ipAddress;
        Port = port;
        GameProtocolVersion = gameProtocolVersion;

        ClientboundPacketRegistry = new ClientboundPacketRegistry(Logger, ProtocolSide.Client);
        ServerboundPacketRegistry = new ServerboundPacketRegistry(Logger, ProtocolSide.Client);

        registerClientPackets.Invoke(ClientboundPacketRegistry);
        registerServerPackets.Invoke(ServerboundPacketRegistry);

        // Register default GameProtocolKit logic
        PacketHandlers.RegisterHandlers(ClientboundPacketRegistry);
        ConnectionHandlerConstructor = connection;
    }

    public static ProtocolClientBuilder Builder() => new ProtocolClientBuilder();

    public void Start()
    {
        NettyClient = new NettyClient(this);
        NettyClient.StartAsync().Join();
    }

    public void Dispose()
    {
        NettyClient?.Dispose();
    }
}
