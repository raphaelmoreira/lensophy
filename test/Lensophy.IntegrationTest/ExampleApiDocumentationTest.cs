using System.Net;
using System.Text.Json;
using Lensophy.ExampleApi.Controllers;
using Microsoft.AspNetCore.Mvc.Testing;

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
}
