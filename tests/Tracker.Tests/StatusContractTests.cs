using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Tracker.Api.Controllers;

namespace Tracker.Tests;

public sealed class StatusContractTests(WebApplicationFactory<TasksController> factory)
    : IClassFixture<WebApplicationFactory<TasksController>>
{
    private const string Route = "/api/tasks/30000000-0000-0000-0000-000000000001/status";

    [Fact]
    public async Task SwaggerListsTheThreeStatusNames()
    {
        using var client = factory.CreateClient();
        var document = await client.GetFromJsonAsync<JsonElement>("/swagger/v1/swagger.json");
        var schema = document.GetProperty("components").GetProperty("schemas").GetProperty("WorkStatus");

        Assert.Equal("string", schema.GetProperty("type").GetString());
        var names = schema.GetProperty("enum").EnumerateArray().Select(item => item.GetString());
        Assert.Equal(["Open", "InProgress", "Done"], names);
    }

    [Theory]
    [InlineData("Open")]
    [InlineData("InProgress")]
    [InlineData("Done")]
    [InlineData("open")]
    public async Task SingleStatusReachesController(string status)
    {
        using var client = factory.CreateClient();
        using var response = await client.PatchAsJsonAsync(Route, new { status });

        Assert.Equal(HttpStatusCode.NotImplemented, response.StatusCode);
    }

    [Theory]
    [InlineData("Open, InProgress")]
    [InlineData("Done, InProgress")]
    [InlineData("Done, Done")]
    [InlineData("Open,Done")]
    [InlineData("Unknown")]
    [InlineData("")]
    [InlineData("1")]
    [InlineData(1)]
    [InlineData(null)]
    public async Task InvalidStatusReturnsValidationProblem(object? status)
    {
        using var client = factory.CreateClient();
        using var response = await client.PatchAsJsonAsync(Route, new { status });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(problem.GetProperty("errors").TryGetProperty("$.status", out _));
    }
}
