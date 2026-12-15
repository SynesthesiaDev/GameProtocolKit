using DotNetty.Handlers.Tls;
using DotNetty.Transport.Channels;
using GameProtocolKit.Protocol.Packets;

namespace GameProtocolKit.Protocol;

public abstract class ConnectionHandler(ILoggerProxy logger) : SimpleChannelInboundHandler<WrappedPacket>
{
    public abstract IChannelHandlerContext ChannelHandlerContext { get; set; }

    public readonly ILoggerProxy Logger = logger;

    public abstract void Disconnect(string reason);

    public override void UserEventTriggered(IChannelHandlerContext context, object evt)
    {
        if (evt is TlsHandshakeCompletionEvent tls)
            Logger.Verbose(tls.IsSuccessful ? "TLS OK" : $"TLS failed: {tls.Exception}");

        base.UserEventTriggered(context, evt);
    }

    public override void ExceptionCaught(IChannelHandlerContext context, Exception exception)
    {
        Logger.Exception(exception);
        _ = context.CloseAsync();
    }
}
