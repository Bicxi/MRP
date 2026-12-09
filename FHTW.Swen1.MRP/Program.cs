using FHTW.Swen1.MRP.Handlers;
using FHTW.Swen1.MRP.Server;

namespace FHTW.Swen1.MRP;

internal class Program
{
    static void Main(string[] args)
    {
        HttpRestServer server = new();
        server.RequestReceived += Handler.HandleEvent;
        server.Run();
    }
}