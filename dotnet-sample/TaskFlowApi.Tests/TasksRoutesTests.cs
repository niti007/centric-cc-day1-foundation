using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace TaskFlowApi.Tests;

// Ports tests/tasks.routes.test.ts.
public class TasksRoutesTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public TasksRoutesTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private HttpClient ClientAs(string? token = null)
    {
        var client = _factory.CreateClient();
        if (token is not null)
        {
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }
        return client;
    }

    [Fact]
    public async Task RejectsUnauthenticatedRequests()
    {
        var client = ClientAs();
        var response = await client.GetAsync("/tasks");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("UNAUTHENTICATED", body.GetProperty("error").GetProperty("code").GetString());
    }

    [Fact]
    public async Task ListsTasksForAnAuthenticatedUser()
    {
        var client = ClientAs("token-u1");
        var response = await client.GetAsync("/tasks");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(JsonValueKind.Array, body.GetProperty("items").ValueKind);
    }

    [Fact]
    public async Task CreatesATaskAndReturnsIt()
    {
        var client = ClientAs("token-u1");
        var response = await client.PostAsJsonAsync("/tasks", new
        {
            title = "New task",
            dueDate = "2026-07-01T00:00:00.000Z",
            cost = 5,
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("New task", body.GetProperty("title").GetString());
        Assert.Equal("u1", body.GetProperty("userId").GetString());
    }

    [Fact]
    public async Task RejectsTaskCreationWithoutATitle()
    {
        var client = ClientAs("token-u1");
        var response = await client.PostAsJsonAsync("/tasks", new
        {
            dueDate = "2026-07-01T00:00:00.000Z",
        });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("INVALID_FIELD", body.GetProperty("error").GetProperty("code").GetString());
    }

    [Fact]
    public async Task ReturnsNotFoundForUnknownTask()
    {
        var client = ClientAs("token-u1");
        var response = await client.GetAsync("/tasks/does-not-exist");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task ReturnsForbiddenWhenReadingAnotherUsersTask()
    {
        var client = ClientAs("token-u1");
        var response = await client.GetAsync("/tasks/t9"); // owned by u2
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
