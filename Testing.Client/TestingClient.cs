using System.Text;
using GameProtocolKit.Client;
using GameProtocolKit.Protocol;
using GameProtocolKit.Protocol.Packets.General;
using GameProtocolKit.Protocol.Packets.Handshake;

namespace Testing.Client;

internal class TestingClient
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        var client = ProtocolClient.Builder()
            .Logger(ConsoleLoggerProxy.INSTANCE)
            .IpAddress("127.0.0.1")
            .Port(32251)
            .RegisterClientboundPackets(registry =>
            {
                registry.Register(ClientboundHandshakeResponsePacket.SERIALIZER);
                registry.Register(ClientboundDisconnectPacket.SERIALIZER);

                registry.AddHandler<ClientboundHandshakeResponsePacket>((packet, context) =>
                {
                    context.Logger.Verbose("got handshake response!");
                });
            })
            .RegisterServerboundPackets(registry => {})
            .Build();

        client.Start();
        Console.ReadLine();
    }
}

