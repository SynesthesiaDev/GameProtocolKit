using GameProtocolKit.Client.Handlers;
using GameProtocolKit.Client.Netty;
using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Handlers;
using Synesthesia.Utils.Tasks;

namespace GameProtocolKit.Client;

public class ProtocolClient : IDisposable
{
    public readonly Action<string> LogFunction;
    public readonly ClientboundPacketRegistry ClientboundPacketRegistry;
    public readonly ServerboundPacketRegistry ServerboundPacketRegistry;

    public readonly string IpAddress;
    public readonly int Port;

    public NettyClient? NettyClient { get; set; }

    public readonly Func<ProtocolClient, ClientConnectionHandler> ConnectionHandlerConstructor;

    public ProtocolClient(
        Action<string> logFunction,
        Action<ClientboundPacketRegistry> registerClientPackets,
        Action<ServerboundPacketRegistry> registerServerPackets,
        string ipAddress,
        int port,
        Func<ProtocolClient, ClientConnectionHandler> connection
    )
    {
        LogFunction = logFunction;
        IpAddress = ipAddress;
        Port = port;

        ClientboundPacketRegistry = new ClientboundPacketRegistry(LogFunction, ProtocolSide.Client);
        ServerboundPacketRegistry = new ServerboundPacketRegistry(LogFunction, ProtocolSide.Client);

        registerClientPackets.Invoke(ClientboundPacketRegistry);
        registerServerPackets.Invoke(ServerboundPacketRegistry);

        // Register default GameProtocolKit logic
        PacketHandlers.RegisterHandlers(ClientboundPacketRegistry);
        ConnectionHandlerConstructor = connection;
    }

    public void Start()
    {
        NettyClient = new NettyClient(this);
        NettyClient.StartAsync().Join();
    }

    public void Log(string message) => LogFunction.Invoke(message);

    public void Dispose()
    {
        NettyClient?.Dispose();
    }
}
