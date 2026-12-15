using DotNetty.Transport.Channels;
using GameProtocolKit.Protocol.Packets.General;

namespace GameProtocolKit.Protocol;

public class PacketContext(ConnectionHandler connectionHandler, ILoggerProxy logger, ProtocolSide side)
{
    public IChannelHandlerContext ChannelHandlerContext { get; } = connectionHandler.ChannelHandlerContext;

    public ConnectionHandler ConnectionHandler { get; } = connectionHandler;

    public readonly ILoggerProxy Logger = logger;

    public void SendPacket(IPacket packet)
    {
        Logger.Verbose($"({side.ToString()}) ← {packet.GetType().Name}");
        _ = ChannelHandlerContext.Channel.WriteAndFlushAsync(packet);
    }

    public void Disconnect(string reason)
    {
        SendPacket(new ClientboundHandshakeDisconnectPacket(reason));

        _ = ChannelHandlerContext.CloseAsync();
        Logger.Verbose($"({side.ToString()}) Connection closed with reason: {reason}");
    }
}
