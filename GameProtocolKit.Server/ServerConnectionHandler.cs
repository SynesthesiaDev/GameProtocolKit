using DotNetty.Handlers.Tls;
using DotNetty.Transport.Channels;
using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Packets;

namespace GameProtocolKit.Server;

/// <summary>
/// This class is created per-connection, you may store player-specific information
/// in the class that inherits this! (But probably shouldn't use it as your main Player class)
/// </summary>
/// <param name="server"></param>
public abstract class ServerConnectionHandler(ProtocolServer server) : ConnectionHandler
{
    public override IChannelHandlerContext ChannelHandlerContext { get; set; } = null!;
    private PacketContext packetContext = null!;

    public readonly ProtocolServer ProtocolServer = server;

    protected override void ChannelRead0(IChannelHandlerContext ctx, WrappedPacket msg)
    {
        try
        {
            ProtocolServer.ServerboundPacketRegistry.ProcessPacket(msg, packetContext);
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

    public override void UserEventTriggered(IChannelHandlerContext context, object evt)
    {
        if (evt is TlsHandshakeCompletionEvent tls)
            Console.WriteLine(tls.IsSuccessful ? "TLS OK" : $"TLS failed: {tls.Exception}");

        base.UserEventTriggered(context, evt);
    }

    public override void ExceptionCaught(IChannelHandlerContext context, Exception exception)
    {
        Console.WriteLine($"Pipeline error: {exception}");
        context.CloseAsync();
    }

    /// <summary>
    /// Fires whenever the tcp client connects to the server.
    /// We should store the handler context and create packet context
    /// </summary>
    /// <param name="context"></param>
    public override void ChannelActive(IChannelHandlerContext context)
    {
        ChannelHandlerContext = context;
        packetContext = new PacketContext(this, ProtocolServer.Logger, ProtocolSide.Server);
        base.ChannelActive(context);
    }
}
