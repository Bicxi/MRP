using System.Net;
using FHTW.Swen1.MRP.Server;
using Npgsql;

namespace FHTW.Swen1.MRP.Handlers;

public sealed class UserHandler : Handler, IHandler
{
    public override bool Handle(HttpRestServerEventArgs args)
    {
        if (args.Path != "/api/users/register")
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
            string username = args.Content["username"]?.GetValue<string>() ?? "";
            string password = args.Content["password"]?.GetValue<string>() ?? "";

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                _ = args.Respond(HttpStatusCode.BadRequest,
                    new() { ["error"] = "Username and password required." });

                return true;
            }

            if (username.Length < 3 || username.Length > 100)
            {
                _ = args.Respond(HttpStatusCode.BadRequest,
                    new() { ["error"] = "Username must have 3-100 characters." });

                return true;
            }

            if (password.Length < 6)
            {
                _ = args.Respond(HttpStatusCode.BadRequest,
                    new() { ["error"] = "Password must have at least 6 characters." });

                return true;
            }

            User user = new User{ UserName = username };

            user.SetPassword(password);
            user.Save();

            _ = args.Respond(HttpStatusCode.Created,
                new()
                {
                    ["message"] = "User registered successfully.",
                    ["username"] = user.UserName
                });
        }
        catch (PostgresException ex) when (ex.SqlState == "23505")
        {
            _ = args.Respond(HttpStatusCode.Conflict,
                new() { ["error"] = "Username already exists." });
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
