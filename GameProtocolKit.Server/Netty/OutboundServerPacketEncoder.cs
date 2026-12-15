using DotNetty.Codecs;
using DotNetty.Transport.Channels;
using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Exceptions;
using GameProtocolKit.Protocol.Packets;
using Synesthesia.Utils.Types;

namespace GameProtocolKit.Server.Netty;

public class OutboundServerPacketEncoder(ProtocolServer protocolServer) : MessageToMessageEncoder<IPacket>
{
    protected override void Encode(IChannelHandlerContext context, IPacket message, List<object> output)
    {
        try
        {
            var type = message.GetType();

            if (!protocolServer.ClientboundPacketRegistry.HasType(type))
            {
                protocolServer.Logger.Error($"not in registry: {type.Name}");
                throw new UnknownPacketException(IEither<int, Type>.Right(type));
            }

            var id = protocolServer.ClientboundPacketRegistry.GetId(type);
            var serializer = protocolServer.ClientboundPacketRegistry.GetSerializer(type);

            var buffer = context.Allocator.Buffer();
            serializer.Write(buffer, message);

            output.Add(new WrappedPacket(id, buffer));
        }
        catch (Exception exception)
        {
            protocolServer.Logger.Exception(exception);
            _ = context.CloseAsync();
        }
    }
}
