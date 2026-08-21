using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace TaskFlowApi.Tests;

// A few analogous cases for /users, alongside the tasks-focused suite.
public class UsersRoutesTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public UsersRoutesTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task ListsUsersWithoutAuth()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/users");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(JsonValueKind.Array, body.GetProperty("items").ValueKind);
        Assert.True(body.GetProperty("items").GetArrayLength() >= 3);
    }

    [Fact]
    public async Task CreatesAUser()
    {
        var client = _factory.CreateClient();
        var response = await client.PostAsJsonAsync("/users", new
        {
            name = "New Person",
            email = "new@taskflow.dev",
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("New Person", body.GetProperty("name").GetString());
    }

    [Fact]
    public async Task ReturnsNotFoundForUnknownUser()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/users/does-not-exist");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
