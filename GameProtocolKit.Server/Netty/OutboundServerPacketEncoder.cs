using DotNetty.Codecs;
using DotNetty.Transport.Channels;
using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Packets;

namespace GameProtocolKit.Server.Netty;

public class OutboundServerPacketEncoder(ProtocolServer protocolServer) : MessageToMessageEncoder<IPacket>
{
    protected override void Encode(IChannelHandlerContext context, IPacket message, List<object> output)
    {
        var type = message.GetType();
        var id = protocolServer.ClientboundPacketRegistry.GetId(type);
        var serializer = protocolServer.ClientboundPacketRegistry.GetSerializer(type);

        var buffer = context.Allocator.Buffer();
        serializer.Write(buffer, message);

        output.Add(new WrappedPacket(id, buffer));
    }
}
