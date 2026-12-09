using System.Net;
using System.Text;
using FHTW.Swen1.MRP.Handlers;
using FHTW.Swen1.MRP.Server;

namespace FHTW.Swen1.MRP.Tests;

public class UserTests
{
    private static readonly HttpClient _client = StartServer(18081);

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
    public async Task Register_WithShortPassword_ReturnsBadRequest()
    {
        HttpResponseMessage response = await _client.PostAsync("/api/users/register",
            new StringContent("{\"username\":\"user1\",\"password\":\"123\"}",
                Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Register_WithInvalidJson_ReturnsBadRequest()
    {
        HttpResponseMessage response = await _client.PostAsync("/api/users/register",
            new StringContent("{ this is not json", Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}