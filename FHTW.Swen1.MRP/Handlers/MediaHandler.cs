
using System.Net;
using System.Text.Json;
using FHTW.Swen1.MRP.Repositories;
using FHTW.Swen1.MRP.Server;

namespace FHTW.Swen1.MRP.Handlers;

public class MediaHandler : Handler, IHandler
{
    private readonly MediaRepository _repository = new();
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public override bool Handle(HttpRestServerEventArgs args)
    {
        if (!args.Path.StartsWith("/api/media"))
            return false;

        try
        {
            if (args.Path == "/api/media")
            {
                if (args.Method == HttpMethod.Post)
                {
                    CreateMedia(args);
                    return true;
                }

                if (args.Method == HttpMethod.Get)
                {
                    GetAllMedia(args);
                    return true;
                }

                _ = args.Respond(HttpStatusCode.MethodNotAllowed);

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"[{nameof(SessionHandler)}]: {args.Method} not allowed");

                return true;
            }

            string[] parts = args.Path.Split('/', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 3 && int.TryParse(parts[2], out int id))
            {
                if (args.Method == HttpMethod.Get)
                {
                    GetMedia(args, id);
                    return true;
                }

                if (args.Method == HttpMethod.Put)
                {
                    UpdateMedia(args, id);
                    return true;
                }

                if (args.Method == HttpMethod.Delete)
                {
                    DeleteMedia(args, id);
                    return true;
                }
            }

            _ = args.Respond(HttpStatusCode.NotFound,
                new() { ["error"] = "Endpoint not found." });

            return true;
        }
        catch (JsonException)
        {
            _ = args.Respond(HttpStatusCode.BadRequest,
                new() { ["error"] = "Invalid JSON format." });

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[{nameof(SessionHandler)}]: Invalid JSON.");

            return true;
        }
        catch (System.Security.SecurityException)
{
    _ = args.Respond(HttpStatusCode.Forbidden,
        new() { ["error"] = "You are not allowed to modify this resource." });

    return true;
}
        catch (Exception ex)
        {
            _ = args.Respond(HttpStatusCode.InternalServerError,
                new() { ["error"] = "Internal server error." });

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[{nameof(SessionHandler)}]: {ex.Message}");

            return true;
        }
    }


    private void CreateMedia(HttpRestServerEventArgs args)
    {
        if (args.Session?.Valid != true || args.Session.User == null)
        {
            _ = args.Respond(HttpStatusCode.Unauthorized,
                new() { ["error"] = "Authentication required." });

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[{nameof(SessionHandler)}]: Auth required.");

            return;
        }

        Media? media = JsonSerializer.Deserialize<Media>(args.Body, _jsonOptions);

        if (media == null || !media.IsValid())
        {
            _ = args.Respond(HttpStatusCode.BadRequest,
                new() { ["error"] = "Invalid media data." });

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[{nameof(SessionHandler)}]: Invalid media data.");

            return;
        }

        int userId = Convert.ToInt32(((_IAtom)args.Session.User).ObjectID);
        media.MediaType = media.MediaType.ToUpperInvariant();
        media.CreatedBy = userId;

        media.BeginEdit(args.Session);
        media.Save();

        _ = args.Respond(HttpStatusCode.Created,
            JsonSerializer.SerializeToNode(media, _jsonOptions)!.AsObject());

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[{nameof(SessionHandler)}]: Media created.");
    }


    private void GetAllMedia(HttpRestServerEventArgs args)
    {
        IEnumerable<Media> media = _repository.GetAll();

        _ = args.Respond(HttpStatusCode.OK,
            new(){["media"] = JsonSerializer.SerializeToNode(media, _jsonOptions)});

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[{nameof(SessionHandler)}]: All media received.");
    }


    private void GetMedia(HttpRestServerEventArgs args, int id)
    {
        Media? media = _repository.Get(id);

        if (media == null)
        {
            _ = args.Respond(HttpStatusCode.NotFound,
                new() { ["error"] = "Media not found." });

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[{nameof(SessionHandler)}]: Media not found.");

            return;
        }

        _ = args.Respond(HttpStatusCode.OK,
            JsonSerializer.SerializeToNode(media, _jsonOptions)!.AsObject());

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[{nameof(SessionHandler)}]: Media found.");
    }


    private void UpdateMedia(HttpRestServerEventArgs args, int id)
    {
        if (args.Session?.Valid != true || args.Session.User == null)
        {
            _ = args.Respond(HttpStatusCode.Unauthorized,
                new() { ["error"] = "Authentication required." });

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[{nameof(SessionHandler)}]: Auth required.");

            return;
        }

        Media? existingMedia = _repository.Get(id);

        if (existingMedia == null)
        {
            _ = args.Respond(HttpStatusCode.NotFound,
                new() { ["error"] = "Media not found." });

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[{nameof(SessionHandler)}]: Media not found.");

            return;
        }

        int userId = Convert.ToInt32(((_IAtom)args.Session.User).ObjectID);

        if (existingMedia.CreatedBy != userId)
        {
            _ = args.Respond(HttpStatusCode.Forbidden,
                new() { ["error"] = "You cannot edit this media." });

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[{nameof(SessionHandler)}]: Editing forbidden.");

            return;
        }

        Media? updatedMedia = JsonSerializer.Deserialize<Media>(args.Body, _jsonOptions);

        if (updatedMedia == null || !updatedMedia.IsValid())
        {
            _ = args.Respond(HttpStatusCode.BadRequest,
                new() { ["error"] = "Invalid media data." });

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[{nameof(SessionHandler)}]: Media data invalid.");

            return;
        }

        existingMedia.Title = updatedMedia.Title;
        existingMedia.Description = updatedMedia.Description;
        existingMedia.MediaType = updatedMedia.MediaType.ToUpperInvariant();
        existingMedia.ReleaseYear = updatedMedia.ReleaseYear;
        existingMedia.Genres = updatedMedia.Genres;
        existingMedia.AgeRestriction = updatedMedia.AgeRestriction;

        existingMedia.BeginEdit(args.Session);
        existingMedia.Save();

        _ = args.Respond(HttpStatusCode.OK,
            JsonSerializer.SerializeToNode(updatedMedia, _jsonOptions)!.AsObject());

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[{nameof(SessionHandler)}]: Updated media.");
    }

    private void DeleteMedia(HttpRestServerEventArgs args, int id)
    {
        if (args.Session?.Valid != true || args.Session.User == null)
        {
            _ = args.Respond(HttpStatusCode.Unauthorized,
                new() { ["error"] = "Authentication required." });

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[{nameof(SessionHandler)}]: Auth required.");

            return;
        }

        Media? media = _repository.Get(id);

        if (media == null)
        {
            _ = args.Respond(HttpStatusCode.NotFound,
                new() { ["error"] = "Media not found." });

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[{nameof(SessionHandler)}]: Media not found.");

            return;
        }

        int userId = Convert.ToInt32(((_IAtom)args.Session.User).ObjectID);

        if (media.CreatedBy != userId)
        {
            _ = args.Respond(HttpStatusCode.Forbidden,
                new() { ["error"] = "You cannot delete this media." });

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"[{nameof(SessionHandler)}]: Deletion forbidden.");

            return;
        }

        media.BeginEdit(args.Session);
        media.Delete();

        _ = args.Respond(HttpStatusCode.OK,
            new() { ["message"] = "Media deleted successfully." });

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[{nameof(SessionHandler)}]: Deletion successfull.");
    }
}