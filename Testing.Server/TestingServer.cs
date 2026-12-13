using System.Text;
using GameProtocolKit.Server;

namespace Testing.Server;

internal class TestingServer
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        var server = ProtocolServer.New()
            .Log(Console.WriteLine)
            .IpAddress("0.0.0.0")
            .Port(32251)
            .ConnectionHandlerConstructor(server => new ConnectionPlayer(server))
            .Build();

        server.Start();
    }
}
