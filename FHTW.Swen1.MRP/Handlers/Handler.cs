using System.Reflection;
using FHTW.Swen1.MRP.Server;

namespace FHTW.Swen1.MRP.Handlers;

public abstract class Handler: IHandler
{
    private static List<IHandler> _Handlers = _GetHandlers();

    private static List<IHandler> _GetHandlers()
    {
        List<IHandler> rval = new();

        foreach(Type instance in Assembly.GetExecutingAssembly().GetTypes()
                .Where(m => m.IsAssignableTo(typeof(IHandler)) && !m.IsAbstract))
        {
            try
            {
                IHandler? handler = (IHandler?)Activator.CreateInstance(instance);
                if(handler is not null) {  rval.Add(handler); }
            } 
            catch(Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Failed to create instance of {instance.Name}.");
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine(ex.ToString());
            }
        }

        return rval;
    }

    public static void HandleEvent(object? sender, HttpRestServerEventArgs args)
    {
        if (args.InvalidJson)
        {
            _ = args.Respond(System.Net.HttpStatusCode.BadRequest,
                new() { ["error"] = "Invalid JSON format." });

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Invalid JSON.");

            return;
        }

        foreach (IHandler instance in _Handlers)
        {
            instance.Handle(args);
            if(args.Responded)
                break;
        }
    }

    public abstract bool Handle(HttpRestServerEventArgs args);
}
