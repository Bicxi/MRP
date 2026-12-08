using FHTW.Swen1.MRP.Server;
using System.Net;

namespace FHTW.Swen1.MRP.Handlers;


public sealed class SessionHandler : Handler, IHandler
{
    public override bool Handle(HttpRestServerEventArgs args)
    {
        if (args.Path != "/api/users/login" && args.Path != "/sessions")
            return false;

        if (args.Method != HttpMethod.Post)
        {
            _ = args.Respond(HttpStatusCode.MethodNotAllowed,
                new() { ["error"] = "Method not allowed." });

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[{nameof(SessionHandler)}]: {args.Method} not allowed");

            return true;
        }

        try
        {
            string username = args.Content["username"]?.GetValue<string>() ?? string.Empty;
            string password = args.Content["password"]?.GetValue<string>() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                _ = args.Respond(HttpStatusCode.BadRequest,
                    new() { ["error"] = "Username and password are required." });

                return true;
            }

            Session session = Session.Create(username, password);

            if (session.Valid)
            {
                _ = args.Respond(HttpStatusCode.OK,
                    new() { ["token"] = session.Token });
            }
            else 
            {
                _ = args.Respond(HttpStatusCode.Unauthorized,
                    new() { ["error"] = "Invalid username or password." }); 
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"[{nameof(SessionHandler)}]: Handled {args.Method} {args.Path}.");
        }
        catch (Exception ex)
        {
            _ = args.Respond(HttpStatusCode.InternalServerError,
                new() { ["error"] = "Internal server error." });

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[{nameof(SessionHandler)}]: {ex.Message}");
        }

        return true;
    }
}
