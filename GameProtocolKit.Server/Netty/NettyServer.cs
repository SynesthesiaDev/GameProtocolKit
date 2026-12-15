using System.Net;
using DotNetty.Handlers.Tls;
using DotNetty.Transport.Bootstrapping;
using DotNetty.Transport.Channels;
using DotNetty.Transport.Channels.Sockets;
using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Netty;
using Synesthesia.Utils.Tasks;

namespace GameProtocolKit.Server.Netty;

public class NettyServer(ProtocolServer protocolServer)
{
    public readonly ProtocolServer ProtocolServer = protocolServer;

    private readonly MultithreadEventLoopGroup bossGroup = new MultithreadEventLoopGroup(1);
    private readonly MultithreadEventLoopGroup workerGroup = new MultithreadEventLoopGroup();

    public void Shutdown()
    {
        Task.WhenAll(
            bossGroup.ShutdownGracefullyAsync(),
            workerGroup.ShutdownGracefullyAsync()
        ).Then(() =>
        {
            ProtocolServer.Logger.Verbose("Netty server shutdown gracefully");
        });
    }

    public async Task StartAsync()
    {
        try
        {
            var bootstrap = new ServerBootstrap();
            bootstrap.Group(bossGroup, workerGroup)
                .Channel<TcpServerSocketChannel>()
                .ChildHandler(new ActionChannelInitializer<IChannel>(channel =>
                {
                    IChannelPipeline pipeline = channel.Pipeline;
                    pipeline.AddLast("tls", TlsHandler.Server(ProtocolServer.Certificate));

                    // Inbound
                    pipeline.AddLast(new InboundFrameDecoder(ProtocolServer.Logger));
                    pipeline.AddLast(new InboundWrappedPacketDecoder(ProtocolServer.Logger));
                    pipeline.AddLast(ProtocolServer.ConnectionHandlerConstructor.Invoke(ProtocolServer));

                    // Outbound
                    pipeline.AddLast(new OutboundLengthPrepender(ProtocolServer.Logger));
                    pipeline.AddLast(new OutboundWrappedPacketEncoder(ProtocolSide.Client, ProtocolServer.Logger, ProtocolServer.ClientboundPacketRegistry, ProtocolServer.ServerboundPacketRegistry));
                    pipeline.AddLast(new OutboundServerPacketEncoder(ProtocolServer));

                }));

            var endPoint = new IPEndPoint(IPAddress.Parse(ProtocolServer.IpAddress), ProtocolServer.Port);
            IChannel boundChannel = await bootstrap.BindAsync(endPoint);

            ProtocolServer.Logger.Info($"Server started with ip {ProtocolServer.IpAddress} and port {ProtocolServer.Port}");

            await boundChannel.CloseCompletion;
        }
        finally
        {
            await Task.WhenAll(
                bossGroup.ShutdownGracefullyAsync(),
                workerGroup.ShutdownGracefullyAsync()
            );
        }
    }
}
