using System.Net;
using System.Net.Security;
using DotNetty.Handlers.Tls;
using DotNetty.Transport.Bootstrapping;
using DotNetty.Transport.Channels;
using DotNetty.Transport.Channels.Sockets;
using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Netty;

namespace GameProtocolKit.Client.Netty;

public class NettyClient(ProtocolClient client) : IDisposable
{
    private IChannel channel = null!;
    private IEventLoopGroup group = null!;
    private ClientConnectionHandler connectionHandler = null!;

    private readonly ILoggerProxy logger = client.Logger;

    public async Task StartAsync()
    {
        group = new MultithreadEventLoopGroup();

        var bootstrap = new Bootstrap();
        bootstrap.Group(group)
            .Channel<TcpSocketChannel>()
            .Option(ChannelOption.TcpNodelay, true)
            .Handler(new ActionChannelInitializer<IChannel>(ch =>
            {
                var pipeline = ch.Pipeline;
                pipeline.AddLast("tls", new TlsHandler(
                    stream => new SslStream(stream, true, (_, _, _, _) => true), // accept ANY certificate (for now... better than nothing) TODO
                    new ClientTlsSettings("ProtocolServer")));

                // Inbound
                pipeline.AddLast(new InboundFrameDecoder(client.Logger));
                pipeline.AddLast(new InboundWrappedPacketDecoder(client.Logger));
                pipeline.AddLast(connectionHandler = client.ConnectionHandlerConstructor.Invoke(client));

                // Outbound
                pipeline.AddLast(new OutboundLengthPrepender(client.Logger));
                pipeline.AddLast(new OutboundWrappedPacketEncoder(ProtocolSide.Client, client.Logger, client.ClientboundPacketRegistry, client.ServerboundPacketRegistry));
                pipeline.AddLast(new OutboundClientPacketEncoder(client));

            }));

        try
        {
            var endpoint = new IPEndPoint(IPAddress.Parse(client.IpAddress), client.Port);
            logger.Debug($"Attempting connection to {client.IpAddress}:{client.Port}..");

            var connectTask = bootstrap.ConnectAsync(endpoint);
            var timeoutTask = Task.Delay(5000);

            var completed = await Task.WhenAny(connectTask, timeoutTask);

            if (completed == connectTask)
            {
                channel = await connectTask;
                logger.Debug($"Connected to server at {client.IpAddress}:{client.Port}");
                connectionHandler.OnConnected();
                _ = waitForCloseAsync();
            }
            else
            {
                logger.Error("Failed to connect.. connection timed out");
                throw new TimeoutException("Connection timed out");
            }
        }
        catch (Exception exception)
        {
            logger.Error($"Connection failed: {exception.GetType().Name}: {exception.Message}");
            logger.Exception(exception);
            await group.ShutdownGracefullyAsync();
            throw;
        }
    }

    private async Task waitForCloseAsync()
    {
        try
        {
            await channel.CloseCompletion;
        }
        finally
        {
            logger.Verbose("Disconnected, event loop shut down");
            Dispose();
        }
    }

    public void Dispose()
    {
        channel.CloseAsync();
        group.ShutdownGracefullyAsync();
        //client.OnDisconnected.Dispatch(client); //TODO
    }
}
