using DotNetty.Transport.Channels;
using GameProtocolKit.Protocol.Packets.General;

namespace GameProtocolKit.Protocol;

public class PacketContext(ConnectionHandler connectionHandler, Action<string> logFunction, ProtocolSide side)
{
    public IChannelHandlerContext ChannelHandlerContext { get; } = connectionHandler.ChannelHandlerContext;

    public ConnectionHandler ConnectionHandler { get; } = connectionHandler;

    public void SendPacket(IPacket packet)
    {
        logFunction.Invoke($"({side.ToString()}) ← {packet.GetType().Name}");
        ChannelHandlerContext.Channel.WriteAndFlushAsync(packet);
    }

    public void Disconnect(string reason)
    {
        SendPacket(new ClientboundDisconnectPacket(reason));

        ChannelHandlerContext.CloseAsync();
        logFunction.Invoke($"({side.ToString()}) Connection closed with reason: {reason}");
    }
}
