using DotNetty.Buffers;
using DotNetty.Codecs;
using DotNetty.Transport.Channels;

namespace GameProtocolKit.Protocol.Netty;

public class OutboundLengthPrepender(ILoggerProxy logger) : MessageToMessageEncoder<IByteBuffer>
{
    private const int header_length = sizeof(int);

    protected override void Encode(IChannelHandlerContext context, IByteBuffer message, List<object> output)
    {
        try
        {
            var bodyLength = message.ReadableBytes;

            var headerBuf = context.Allocator.Buffer(header_length);
            headerBuf.WriteInt(bodyLength);

            output.Add(headerBuf);
            output.Add(message.Retain());
        }
        catch (Exception exception)
        {
            logger.Exception(exception);
            _ = context.CloseAsync();
        }
    }
}
