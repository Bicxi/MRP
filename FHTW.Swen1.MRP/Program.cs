using FHTW.Swen1.MRP.Handlers;
using FHTW.Swen1.MRP.Server;

namespace FHTW.Swen1.MRP;


internal class Program
{
    static async Task Main(string[] args)
    {
        HttpRestServer server = new();
        server.RequestReceived += Handler.HandleEvent;
        await server.Run();
    }
}
