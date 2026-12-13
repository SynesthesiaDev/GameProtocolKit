using DotNetty.Transport.Channels;
using GameProtocolKit.Protocol.Packets;

namespace GameProtocolKit.Protocol;

public abstract class ConnectionHandler : SimpleChannelInboundHandler<WrappedPacket>
{
    public abstract IChannelHandlerContext ChannelHandlerContext { get; set; }
}
