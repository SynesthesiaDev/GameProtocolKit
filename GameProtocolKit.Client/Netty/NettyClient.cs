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

    private readonly ILoggerProxy Logger = client.Logger;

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
                    stream => new SslStream(stream, true, (_, _, _, _) => true), // accept ANY certificate (for now... better than nothing)
                    new ClientTlsSettings("ProtocolServer")));

                // Inbound
                pipeline.AddLast(new InboundFrameDecoder());
                pipeline.AddLast(new InboundWrappedPacketDecoder());
                pipeline.AddLast(connectionHandler = client.ConnectionHandlerConstructor.Invoke(client));

                // Outbound
                pipeline.AddLast(new OutboundLengthPrepender());
                pipeline.AddLast(new OutboundWrappedPacketEncoder());
                pipeline.AddLast(new OutboundClientPacketEncoder(client));

            }));

        try
        {
            var endpoint = new IPEndPoint(IPAddress.Parse(client.IpAddress), client.Port);
            Logger.Debug($"Attempting connection to {client.IpAddress}:{client.Port}..");

            var connectTask = bootstrap.ConnectAsync(endpoint);
            var timeoutTask = Task.Delay(5000);

            var completed = await Task.WhenAny(connectTask, timeoutTask);

            if (completed == connectTask)
            {
                channel = await connectTask;
                Logger.Debug($"Connected to server at {client.IpAddress}:{client.Port}");
                connectionHandler.OnConnected();
                _ = waitForCloseAsync();
            }
            else
            {
                Logger.Error("Failed to connect.. connection timed out");
                throw new TimeoutException("Connection timed out");
            }
        }
        catch (Exception exception)
        {
            Logger.Error($"Connection failed: {exception.GetType().Name}: {exception.Message}");
            Logger.Exception(exception);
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
            Logger.Verbose("Disconnected, event loop shut down");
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
