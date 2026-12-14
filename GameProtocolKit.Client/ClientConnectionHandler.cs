using DotNetty.Handlers.Tls;
using DotNetty.Transport.Channels;
using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Packets;
using GameProtocolKit.Protocol.Packets.Handshake;

namespace GameProtocolKit.Client;

public class ClientConnectionHandler(ProtocolClient client) : ConnectionHandler
{
    public override IChannelHandlerContext ChannelHandlerContext { get; set; } = null!;
    public readonly ProtocolClient ProtocolClient = client;

    private PacketContext packetContext = null!;

    protected override void ChannelRead0(IChannelHandlerContext ctx, WrappedPacket msg)
    {
        try
        {
            ProtocolClient.ClientboundPacketRegistry.ProcessPacket(msg, packetContext);
        }
        catch (Exception exception)
        {
            ProtocolClient.Logger.Error($"Failed to read packet ({exception})");
            ProtocolClient.Logger.Exception(exception);
        }
        finally
        {
            msg.Data.Release();
        }
    }

    public override void ChannelActive(IChannelHandlerContext context)
    {
        ChannelHandlerContext = context;
        packetContext = new PacketContext(this, client.Logger, ProtocolSide.Client);

        base.ChannelActive(context);
    }


    public override void UserEventTriggered(IChannelHandlerContext context, object evt)
    {
        if (evt is TlsHandshakeCompletionEvent tls)
            ProtocolClient.Logger.Verbose(tls.IsSuccessful ? "TLS OK" : $"TLS failed: {tls.Exception}");

        base.UserEventTriggered(context, evt);
    }

    public override void ExceptionCaught(IChannelHandlerContext context, Exception exception)
    {
        ProtocolClient.Logger.Exception(exception);
        context.CloseAsync();
    }

    public void OnConnected()
    {
        packetContext.SendPacket(new ServerboundHandshakeRequestPacket(GameProtocolKitConstants.PROTOCOL_VERSION));
    }
}
