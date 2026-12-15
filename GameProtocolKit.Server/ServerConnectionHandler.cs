using DotNetty.Transport.Channels;
using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Packets;
using Synesthesia.Utils.Time;

namespace GameProtocolKit.Server;

/// <summary>
/// This class is created per-connection, you may store player-specific information
/// in the class that inherits this! (But probably shouldn't use it as your main Player class)
/// </summary>
/// <param name="server"></param>
public abstract class ServerConnectionHandler(ProtocolServer server) : ConnectionHandler(server.Logger)
{
    private PacketContext packetContext = null!;
    public readonly ProtocolServer ProtocolServer = server;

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
            ProtocolServer.ServerboundPacketRegistry.ProcessPacket(msg, packetContext, ConnectionPhase);
        }
        catch (Exception exception)
        {
            ProtocolServer.Logger.Error($"Failed to read packet with id {msg.Id} ({exception})");
        }
        finally
        {
            msg.Data.Release();
        }
    }

    /// <summary>
    /// Fires whenever the tcp client connects to the server.
    /// We should store the handler context and create packet context
    /// </summary>
    /// <param name="context"></param>
    public override void ChannelActive(IChannelHandlerContext context)
    {
        ChannelHandlerContext = context;
        packetContext = new PacketContext(this, Logger, ProtocolSide.Server);
        base.ChannelActive(context);
    }
}
