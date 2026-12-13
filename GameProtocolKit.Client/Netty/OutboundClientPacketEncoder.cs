using DotNetty.Codecs;
using DotNetty.Transport.Channels;
using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Packets;

namespace GameProtocolKit.Client.Netty;

public class OutboundClientPacketEncoder(ProtocolClient protocolClient) : MessageToMessageEncoder<IPacket>
{
    protected override void Encode(IChannelHandlerContext context, IPacket message, List<object> output)
    {
        var type = message.GetType();
        var id = protocolClient.ServerboundPacketRegistry.GetId(type);
        var serializer = protocolClient.ServerboundPacketRegistry.GetSerializer(type);

        var buffer = context.Allocator.Buffer();
        serializer.Write(buffer, message);

        output.Add(new WrappedPacket(id, buffer));
    }
}
