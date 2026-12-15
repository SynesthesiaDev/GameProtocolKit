using DotNetty.Codecs;
using DotNetty.Transport.Channels;
using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Exceptions;
using GameProtocolKit.Protocol.Packets;
using Synesthesia.Utils.Types;

namespace GameProtocolKit.Client.Netty;

public class OutboundClientPacketEncoder(ProtocolClient protocolClient) : MessageToMessageEncoder<IPacket>
{
    protected override void Encode(IChannelHandlerContext context, IPacket message, List<object> output)
    {
        try
        {
            var type = message.GetType();

            if (!protocolClient.ServerboundPacketRegistry.HasType(type))
            {
                protocolClient.Logger.Error($"not in registry: {type.Name}");
                throw new UnknownPacketException(IEither<int, Type>.Right(type));
            }

            var id = protocolClient.ServerboundPacketRegistry.GetId(type);
            var serializer = protocolClient.ServerboundPacketRegistry.GetSerializer(type);

            var buffer = context.Allocator.Buffer();
            serializer.Write(buffer, message);

            output.Add(new WrappedPacket(id, buffer));
        }
        catch (Exception exception)
        {
            protocolClient.Logger.Exception(exception);
            _ = context.CloseAsync();
        }
    }
}
