using DotNetty.Buffers;

namespace GameProtocolKit.Protocol.Packets ;

public interface IProtocolSerializer
{
    object Read(IByteBuffer data);
    void Write(IByteBuffer buffer, object value);
}
