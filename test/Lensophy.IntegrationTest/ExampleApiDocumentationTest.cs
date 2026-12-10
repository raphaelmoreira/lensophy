using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Lensophy.ExampleApi.Controllers;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace Lensophy.IntegrationTest;

public class ExampleApiDocumentationTest
{
    [Fact]
    public async Task Scalar_ShouldPresentTheOpenApiDocumentForTheSampleEndpoint()
    {
        await using var factory = new WebApplicationFactory<SampleController>();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

        using var document = JsonDocument.Parse(await client.GetStringAsync("/openapi/v1.json"));
        document.RootElement.GetProperty("paths").GetProperty("/Sample")
            .TryGetProperty("post", out _).Should().BeTrue();

        using var response = await client.GetAsync("/scalar/v1");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var html = await response.Content.ReadAsStringAsync();
        html.Should().Contain("scalar.aspnetcore.js").And.Contain("openapi/v1.json");
    }

    [Fact]
    public async Task Sample_ShouldReturnBadRequestForAnInvalidPhilosopherSelection()
    {
        await using var factory = new WebApplicationFactory<SampleController>()
            .WithWebHostBuilder(builder => builder.ConfigureAppConfiguration((_, config) =>
                config.AddInMemoryCollection(new Dictionary<string, string?> { ["OpenAiConfig:Secret"] = "test" })));
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });

        using var response = await client.PostAsJsonAsync("/Sample", new { Message = "I disagree.", Philosophers = 0 });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        body.RootElement.GetProperty("errors").TryGetProperty("Philosophers", out _).Should().BeTrue();
    }
}
