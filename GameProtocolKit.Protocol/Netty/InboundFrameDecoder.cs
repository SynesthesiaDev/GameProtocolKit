using DotNetty.Buffers;
using DotNetty.Codecs;
using DotNetty.Transport.Channels;

namespace GameProtocolKit.Protocol.Netty;

public class InboundFrameDecoder(ILoggerProxy logger) : ByteToMessageDecoder
{
    private const int header_length = sizeof(int);

    protected override void Decode(IChannelHandlerContext context, IByteBuffer input, List<object> output)
    {
        try
        {
            if (input.ReadableBytes < header_length) return;

            input.MarkReaderIndex();
            var length = input.ReadInt();

            if (length is <= 0 or > 1024 * 1024)
            {
                throw new CorruptedFrameException($"Illegal packet length: {length}");
            }

            if (input.ReadableBytes < length)
            {
                input.ResetReaderIndex();
                return;
            }

            output.Add(input.ReadRetainedSlice(length));
        }
        catch (Exception exception)
        {
            logger.Exception(exception);
            _ = context.CloseAsync();
        }
    }
}
