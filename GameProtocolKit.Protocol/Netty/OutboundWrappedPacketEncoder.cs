using DotNetty.Codecs;
using DotNetty.Transport.Channels;
using GameProtocolKit.Protocol.Handlers;
using GameProtocolKit.Protocol.Packets;

namespace GameProtocolKit.Protocol.Netty;

public class OutboundWrappedPacketEncoder(ProtocolSide side, ILoggerProxy logger, ClientboundPacketRegistry clientPackets, ServerboundPacketRegistry serverPackets) : MessageToMessageEncoder<WrappedPacket>
{
    protected override void Encode(IChannelHandlerContext context, WrappedPacket message, List<object> output)
    {
        try
        {
            var outBuffer = context.Allocator.Buffer();
            WrappedPacket.CODEC.Write(outBuffer, message);
            output.Add(outBuffer);
        }
        catch (Exception exception)
        {
            logger.Exception(exception);
            _ = context.CloseAsync();
        }
    }
}
