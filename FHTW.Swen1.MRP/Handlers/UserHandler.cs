using FHTW.Swen1.MRP.Repositories;
using FHTW.Swen1.MRP.Server;
using Npgsql;
using System.Net;
using System.Text.Json;

namespace FHTW.Swen1.MRP.Handlers;

public sealed class UserHandler: Handler, IHandler
{
    private readonly UserRepository _repository = new();
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };
    public override bool Handle(HttpRestServerEventArgs args)
    {
        if (!args.Path.StartsWith("/api/users/", StringComparison.OrdinalIgnoreCase))
            return false;

        try
        {
            if (args.Path == "/api/users/register")
            {
                if (args.Method == HttpMethod.Post)
                {
                    CreateUser(args);
                    return true;
                }

                args.Respond(HttpStatusCode.MethodNotAllowed, new() { ["error"] = "Method not allowed." });

                return true;
            }

            if (args.Path == "/api/users/login")
            {
                //Is handled in SessionHandler right now
                return false;
            }

            string[] parts = args.Path.Split('/', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 4 && int.TryParse(parts[2], out int id))
            {
                string subdomain = parts[3];

                if (subdomain == "profile")
                {
                    if (args.Method == HttpMethod.Get)
                    {
                        GetUser(args, id);
                        return true;
                    }

                    if (args.Method == HttpMethod.Put)
                    {
                        //UpdateUserFavorites(args, id);
                        //Update favorite media of a user, coming soon
                        Console.WriteLine($"[{nameof(SessionHandler)}]: Update favorites is coming soon.");
                        return true;
                    }

                    if (args.Method == HttpMethod.Delete)
                    {
                        DeleteUser(args, id);
                        return true;
                    }
                }

                if (subdomain == "ratings")
                {
                    if (args.Method == HttpMethod.Get)
                    {
                        //GetUserRatings(args, id);
                        Console.WriteLine($"[{nameof(SessionHandler)}]: Get user ratings is coming soon.");
                        return true;
                    }
                }

                if (subdomain == "favorites")
                {
                    if (args.Method == HttpMethod.Get)
                    {
                        //GetUserFavorites(args, id);
                        Console.WriteLine($"[{nameof(SessionHandler)}]: Get user favorites is coming soon.");
                        return true;
                    }
                }

                //if sub=recommendations will be added here
            }

            args.Respond(HttpStatusCode.NotFound, new() { ["error"] = "Endpoint not found." });

            return true;
        }
        catch (JsonException)
        {
            args.Respond(HttpStatusCode.BadRequest, new() { ["error"] = "Invalid JSON format." });

            return true;
        }
        catch (System.Security.SecurityException)
        {
            args.Respond(HttpStatusCode.Forbidden, new() { ["error"] = "You are not allowed to modify this user." });

            return true;
        }
        catch (Exception ex)
        {
            args.Respond(HttpStatusCode.InternalServerError, new() { ["error"] = "Internal server error: " + ex.Message });

            return true;
        }
    }



    private void CreateUser(HttpRestServerEventArgs args)
    {
        try
        {
            string username = args.Content["username"]?.GetValue<string>() ?? "";
            string password = args.Content["password"]?.GetValue<string>() ?? "";

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                args.Respond(HttpStatusCode.BadRequest, new() { ["error"] = "Username and password required." });

                return;
            }

            if (username.Length < 5 || username.Length > 50)
            {
                args.Respond(HttpStatusCode.BadRequest, new() { ["error"] = "Username must have 5-50 characters." });

                return;
            }

            if (password.Length < 6)
            {
                args.Respond(HttpStatusCode.BadRequest, new() { ["error"] = "Password must have at least 6 characters." });

                return;
            }

            User user = new User { UserName = username };

            user.SetPassword(password);
            user.Save();

            args.Respond(HttpStatusCode.Created,
                new()
                {
                    ["message"] = "User registered successfully.",
                    ["id"] = user.Id,
                    ["username"] = user.UserName
                });
        }
        catch (PostgresException ex) when (ex.SqlState == "23505")
        {
            args.Respond(HttpStatusCode.Conflict, new() { ["error"] = "Username already exists." });
        }
        catch (PostgresException ex) when (ex.SqlState == "23503")
        {
            args.Respond(HttpStatusCode.Conflict, new() { ["error"] = "User owns media entries and can't be deleted." });
        }
        catch (Exception ex)
        {

            args.Respond(HttpStatusCode.InternalServerError, new() { ["error"] = "Internal server error: " + ex.Message });
        }
    }

    private void GetUser(HttpRestServerEventArgs args, int id)
    {
        User? user = _repository.Get(id);

        if (user == null)
        {
            args.Respond(HttpStatusCode.NotFound, new() { ["error"] = "User not found." });

            return;
        }

        args.Respond(HttpStatusCode.OK, JsonSerializer.SerializeToNode(user, _jsonOptions)!.AsObject());

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[{nameof(SessionHandler)}]: User found.");
    }

    private void DeleteUser(HttpRestServerEventArgs args, int id)
    {
        if (args.Session?.Valid != true || args.Session.User == null)
        {
            args.Respond(HttpStatusCode.Unauthorized, new() { ["error"] = "Authentication required." });

            return;
        }

        User? user = _repository.Get(id);

        if (user == null)
        {
            args.Respond(HttpStatusCode.NotFound, new() { ["error"] = "User not found." });

            return;
        }

        int userId = Convert.ToInt32(((_IAtom)args.Session.User).ObjectID);

        if (id != userId)
        {
            args.Respond(HttpStatusCode.Forbidden, new() { ["error"] = "You cannot delete other users." });

            return;
        }

        user.BeginEdit(args.Session);
        user.Delete();

        args.Respond(HttpStatusCode.OK, new() { ["message"] = "User deleted successfully." });

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[{nameof(SessionHandler)}]: Deletion successfull.");
    }
}