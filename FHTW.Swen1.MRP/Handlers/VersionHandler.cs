using System.Net;

using FHTW.Swen1.MRP.Server;

namespace FHTW.Swen1.MRP.Handlers;

internal class VersionHandler: Handler, IHandler
{
    public override bool Handle(HttpRestServerEventArgs args)
    {
        if((args.Method == HttpMethod.Get) && (args.Path == "/version"))
        {
            _ = args.Respond(HttpStatusCode.OK, new() { ["version"] = "1.0" });
            return true;
        }

        return false;
    }
}
