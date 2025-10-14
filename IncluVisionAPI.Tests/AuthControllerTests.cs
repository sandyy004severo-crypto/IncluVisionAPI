using System.Net;
using System.Net.Http.Json;
using System.Text.Json; // <— add
using IncluVisionAPI;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

public class AuthControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public AuthControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Login_ReturnsToken_WhenCredentialsValid()
    {
        var response = await _client.PostAsJsonAsync("/Auth/login", new { username = "admin", password = "123" });
        response.EnsureSuccessStatusCode();

        var doc = await response.Content.ReadFromJsonAsync<JsonDocument>();
        Assert.NotNull(doc);

        Assert.True(doc!.RootElement.TryGetProperty("token", out var tokenProp));
        var token = tokenProp.GetString();
        Assert.False(string.IsNullOrWhiteSpace(token));
    }

    [Fact]
    public async Task Login_Returns401_WhenCredentialsInvalid()
    {
        var response = await _client.PostAsJsonAsync("/Auth/login", new { username = "wrong", password = "nope" });
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
