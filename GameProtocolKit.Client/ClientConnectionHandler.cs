using DotNetty.Transport.Channels;
using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Packets;
using GameProtocolKit.Protocol.Packets.Handshake;

namespace GameProtocolKit.Client;

public class ClientConnectionHandler(ProtocolClient client) : ConnectionHandler(client.Logger)
{
    public override IChannelHandlerContext ChannelHandlerContext { get; set; } = null!;
    public readonly ProtocolClient ProtocolClient = client;

    private PacketContext packetContext = null!;

    protected override void ChannelRead0(IChannelHandlerContext ctx, WrappedPacket msg)
    {
        try
        {
            ProtocolClient.ClientboundPacketRegistry.ProcessPacket(msg, packetContext);
        }
        catch (Exception exception)
        {
            Logger.Error($"Failed to read packet ({exception})");
            Logger.Exception(exception);
        }
        finally
        {
            msg.Data.Release();
        }
    }

    public override void ChannelActive(IChannelHandlerContext context)
    {
        ChannelHandlerContext = context;
        packetContext = new PacketContext(this, ProtocolClient.Logger, ProtocolSide.Client);

        base.ChannelActive(context);
    }

    public virtual void OnConnected()
    {
        packetContext.SendPacket(new ServerboundHandshakeRequestPacket(GameProtocolKitConstants.PROTOCOL_VERSION));
    }
}
