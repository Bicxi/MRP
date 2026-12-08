namespace FHTW.Swen1.MRP.Handlers;

using FHTW.Swen1.MRP.Server;

public interface IHandler
{
    public bool Handle(HttpRestServerEventArgs args);
}
