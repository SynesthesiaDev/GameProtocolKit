using DotNetty.Buffers;
using DotNetty.Codecs;
using DotNetty.Transport.Channels;
using GameProtocolKit.Protocol.Packets;

namespace GameProtocolKit.Protocol.Netty;

public class InboundWrappedPacketDecoder : ByteToMessageDecoder
{
    protected override void Decode(IChannelHandlerContext context, IByteBuffer input, List<object> output)
    {
        try
        {
            var packet = WrappedPacket.CODEC.Read(input);
            output.Add(packet);
        }
        catch (Exception exception)
        {
            context.FireExceptionCaught(exception);
        }
    }
}
