using System.Text;
using GameProtocolKit.Client;
using GameProtocolKit.Protocol;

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
            .ConnectionHandlerConstructor(client => new ConnectionPlayer(client))
            .GameProtocolVersion(0)
            .Build();

        client.Start();
        Console.ReadLine();
    }
}

