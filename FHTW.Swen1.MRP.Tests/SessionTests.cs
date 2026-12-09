using System.Net;
using System.Text;
using FHTW.Swen1.MRP.Handlers;
using FHTW.Swen1.MRP.Server;

namespace FHTW.Swen1.MRP.Tests;

public class SessionTests
{
    private static readonly HttpClient _client = StartServer(18082);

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
    public async Task Login_WithoutPassword_ReturnsBadRequest()
    {
        HttpResponseMessage response = await _client.PostAsync("/api/users/login",
            new StringContent("{\"username\":\"user1\",\"password\":\"\"}",
                Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateMedia_WithoutToken_ReturnsUnauthorized()
    {
        HttpResponseMessage response = await _client.PostAsync("/api/media",
            new StringContent("{\"title\":\"Inception\",\"mediaType\":\"MOVIE\",\"ageRestriction\":12,\"genres\":[\"sci-fi\"]}",
                Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}