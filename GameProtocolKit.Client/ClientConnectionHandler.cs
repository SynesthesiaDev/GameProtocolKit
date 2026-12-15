using DotNetty.Transport.Channels;
using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Packets;
using GameProtocolKit.Protocol.Packets.Handshake;
using Synesthesia.Utils.Time;

namespace GameProtocolKit.Client;

public abstract class ClientConnectionHandler(ProtocolClient client) : ConnectionHandler(client.Logger)
{
    public readonly ProtocolClient ProtocolClient = client;
    private PacketContext packetContext = null!;

    public override IChannelHandlerContext ChannelHandlerContext { get; set; } = null!;

    public ConnectionPhase ConnectionPhase
    {
        get;
        private set
        {
            field = value;
            Logger.Verbose($"Connection phase switched to {field}");
        }
    } = ConnectionPhase.Handshake;

    public TimeSpan Ping { get; set; } = 0.Milliseconds;

    public void FinishHandshake()
    {
        ConnectionPhase = ConnectionPhase.Gameplay;
    }

    protected override void ChannelRead0(IChannelHandlerContext ctx, WrappedPacket msg)
    {
        try
        {
            ProtocolClient.ClientboundPacketRegistry.ProcessPacket(msg, packetContext, ConnectionPhase);
        }
        catch (Exception exception)
        {
            Logger.Error($"Failed to read packet ({exception})");
            Logger.Exception(exception);
        }
        finally
        {
            msg.Data.Release();
        }
    }

    public override void ChannelActive(IChannelHandlerContext context)
    {
        ChannelHandlerContext = context;
        packetContext = new PacketContext(this, ProtocolClient.Logger, ProtocolSide.Client);

        base.ChannelActive(context);
    }

    public override void Disconnect(string reason)
    {
        throw new NotSupportedException();
    }

    public virtual void OnConnected()
    {
        packetContext.SendPacket(new ServerboundHandshakeRequestPacket(GameProtocolKitConstants.PROTOCOL_VERSION, ProtocolClient.GameProtocolVersion));
    }
}
