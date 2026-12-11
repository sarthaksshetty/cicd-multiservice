using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace DotnetApi.IntegrationTests;

public class ApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    public ApiTests(WebApplicationFactory<Program> factory) => _client = factory.CreateClient();

    [Fact]
    public async Task Health_ReturnsHealthy()
    {
        var res = await _client.GetAsync("/health");
        res.EnsureSuccessStatusCode();
        Assert.Equal("Healthy", await res.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task PostThenGet_ReturnsCreatedItem()
    {
        var post = await _client.PostAsJsonAsync("/api/items", new { name = "widget" });
        Assert.Equal(HttpStatusCode.Created, post.StatusCode);

        var items = await _client.GetFromJsonAsync<List<ItemDto>>("/api/items");
        Assert.Contains(items!, i => i.Name == "widget");
    }

    [Fact]
    public async Task Post_BlankName_ReturnsBadRequest()
    {
        var res = await _client.PostAsJsonAsync("/api/items", new { name = "" });
        Assert.Equal(HttpStatusCode.BadRequest, res.StatusCode);
    }

    private record ItemDto(int Id, string Name);
}
