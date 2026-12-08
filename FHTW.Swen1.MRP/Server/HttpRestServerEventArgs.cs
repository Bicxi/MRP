namespace FHTW.Swen1.MRP.Server;

using System.Net;
using System.Text;
using System.Text.Json.Nodes;

public class HttpRestServerEventArgs: EventArgs
{
    public HttpRestServerEventArgs(HttpListenerContext context)
    {
        Context = context;
        Method = HttpMethod.Parse(context.Request.HttpMethod);
        Path = context.Request.Url?.AbsolutePath ?? string.Empty;

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"Received: {Method} {Path}");

        if (context.Request.HasEntityBody)
        {
            using Stream input = context.Request.InputStream;
            using StreamReader reader = new(input, context.Request.ContentEncoding);
            Body = reader.ReadToEnd();

            try
            {
                Content = JsonNode.Parse(Body)?.AsObject() ?? new();
            }
            catch (System.Text.Json.JsonException)
            {
                Content = new();
                InvalidJson = true;
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(Body);
        }
        else
        {
            Body = string.Empty;
            Content = new();
        }
    }
    
    public HttpListenerContext Context { get; }
    public HttpMethod Method { get; }
    public string Path { get; }
    public string Body { get; }
    public JsonObject Content { get; }
    public bool InvalidJson { get; private set; } = false;
    public Session? Session
    {
        get
        {
            string token = Context.Request.Headers["Authorization"] ?? string.Empty;

            if(token.ToLower().StartsWith("bearer ")) 
            {
                token = token[7..].Trim();

                return Session.Get(token);
            }

            return null;
        }
    }

    public bool Responded { get; set; } = false;

    public async Task Respond(HttpStatusCode statusCode, JsonObject? content = null)
    {
        await RespondAsync((int) statusCode, content);
    }

    public async Task RespondAsync(int statusCode, JsonObject? content = null)
    {
        HttpListenerResponse response = Context.Response;
        response.StatusCode = statusCode;

        string rstr = content?.ToString() ?? string.Empty;

        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine($"Responding: {statusCode}: {rstr}");

        byte[] buffer = Encoding.UTF8.GetBytes(rstr);
        response.ContentLength64 = buffer.Length;
        response.ContentType = "application/json";

        await response.OutputStream.WriteAsync(buffer, 0, buffer.Length);

        response.Close();
        Responded = true;
    }
}

