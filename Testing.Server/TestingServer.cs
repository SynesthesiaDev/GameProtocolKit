using System.Text;
using GameProtocolKit.Server;

namespace Testing.Server;

internal class TestingServer
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        var server = ProtocolServer.Builder()
            .IpAddress("0.0.0.0")
            .Port(32251)
            .ConnectionHandlerConstructor(server => new ConnectionPlayer(server))
            .GameProtocolVersion(0)
            .Build();

        server.Start();
    }
}
