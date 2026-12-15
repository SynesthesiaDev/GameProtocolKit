using DotNetty.Transport.Channels;
using Faster.Map.Core;
using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Packets;
using GameProtocolKit.Protocol.Packets.Gameplay;
using GameProtocolKit.Protocol.Packets.Handshake;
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

    private long lastKeepAliveReceived = ProtocolUtils.Now();

    private readonly BlitzMap<int, long> keepAliveSequence = new BlitzMap<int, long>();
    private int keepAliveId;

    public void SendKeepAliveRequest()
    {
        var now = ProtocolUtils.Now();
        if ((now - lastKeepAliveReceived).Milliseconds > 10.Seconds)
        {
            packetContext.Disconnect("Timed out (Didn't respond for 10 sec)");
            return;
        }

        var seq = keepAliveId++;
        keepAliveSequence[seq] = ProtocolUtils.Now();
        packetContext.SendPacket(new ClientboundKeepAliveRequest(seq));
    }

    public void HandleKeepAlive(int sequence)
    {
        if(!keepAliveSequence.Get(sequence, out var timestamp)) return;

        var now = ProtocolUtils.Now();
        lastKeepAliveReceived = now;
        Ping = (now - timestamp).Milliseconds;
        keepAliveSequence.Remove(sequence);
    }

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

    public override void Disconnect(string reason)
    {
        IPacket packet = ConnectionPhase switch
        {
            ConnectionPhase.Handshake => new ClientboundHandshakeDisconnectPacket(reason),
            ConnectionPhase.Gameplay => new ClientboundGameplayDisconnectPacket(reason),
            _ => throw new ArgumentOutOfRangeException(nameof(ConnectionPhase))
        };

        Logger.Verbose($"(Server) Connection with {ChannelHandlerContext.Channel.RemoteAddress} closed with reason: {reason}");

        packetContext.SendPacket(packet);
        _ = ChannelHandlerContext.CloseAsync();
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
        ProtocolServer.Connections.Add(this);
        base.ChannelActive(context);
    }

    public override void ChannelInactive(IChannelHandlerContext context)
    {
        ProtocolServer.Connections.Remove(this);
        keepAliveSequence.Clear();
        base.ChannelInactive(context);
    }
}
