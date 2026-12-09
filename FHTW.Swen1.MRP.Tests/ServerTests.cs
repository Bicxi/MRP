using System.Net;
using FHTW.Swen1.MRP.Handlers;
using FHTW.Swen1.MRP.Server;

namespace FHTW.Swen1.MRP.Tests;

public class ServerTests
{
    private static readonly HttpClient _client = StartServer(18083);

    private static HttpClient StartServer(int port)
    {
        HttpRestServer server = new(port);
        server.RequestReceived += Handler.HandleEvent;

        Task run = Task.Run(() => server.Run());
        for (int i = 0; i < 100 && !server.Running && !run.IsFaulted; i++) { Thread.Sleep(20); }
        if (run.IsFaulted) { throw run.Exception!.GetBaseException(); }

        return new HttpClient { BaseAddress = new Uri($"http://localhost:{port}") };
    }

    [Fact]
    public async Task GetVersion_ReturnsOk()
    {
        HttpResponseMessage response = await _client.GetAsync("/version");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("version", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task UnknownPath_ReturnsNotFound()
    {
        HttpResponseMessage response = await _client.GetAsync("/api/doesnotexist");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}