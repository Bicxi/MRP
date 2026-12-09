namespace FHTW.Swen1.MRP.Server;

using System;
using System.Net;
using System.Threading.Tasks;

public sealed class HttpRestServer
{
    private readonly HttpListener _Listener;

    public event EventHandler<HttpRestServerEventArgs>? RequestReceived;

    public HttpRestServer(int port = 8080)
    {
        _Listener = new();
        _Listener.Prefixes.Add($"http://localhost:{port}/");
    }

    public bool Running { get; private set;}

    public void Stop()
    {
        Running = false;
        _Listener.Stop();
        _Listener.Close();
    }

    public void Run()
    {
        _Listener.Start();
        Running = true;

        while (Running)
        {
            HttpListenerContext context;

            try
            {
                context = _Listener.GetContext();
            }
            catch(HttpListenerException)
            {
                break;
            }
            catch (ObjectDisposedException)
            {
                break;
            }

            _ = Task.Run(() =>
            {
                try
                {
                    HttpRestServerEventArgs args = new(context);
                    RequestReceived?.Invoke(this, args);

                    if (!args.Responded)
                    {
                        args.Respond(HttpStatusCode.NotFound, new() { ["error"] = "Endpoint not found." });
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);

                    context.Response.StatusCode = 500;
                    context.Response.Close();
                }
            });
        }

        Running = false;
    }
}