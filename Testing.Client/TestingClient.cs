using System.Text;
using GameProtocolKit.Client;

namespace Testing.Client;

internal class TestingClient
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        var client = new ProtocolClient
        (
            Console.WriteLine,
            _ => {},
            _ => {},
            "127.0.0.1",
            32251,
            client => new ClientConnectionHandler(client)
        );

        client.Start();
        Console.ReadLine();
    }
}
