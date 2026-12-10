using System.Globalization;
using System.Net;
using System.Text.Json;
using FluentAssertions;
using Lensophy.Dto;
using Lensophy.Extension;
using Lensophy.Resource;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Lensophy.UnitTest;

public class PhilosopherSelectionTest
{
    [Theory]
    [InlineData(null, null, Philosopher.All)]
    [InlineData(Philosopher.Buddha, null, Philosopher.Buddha)]
    [InlineData(Philosopher.Buddha, Philosopher.Aristotle | Philosopher.Socrates, Philosopher.Aristotle | Philosopher.Socrates)]
    [InlineData(Philosopher.Buddha, Philosopher.All, Philosopher.All)]
    public async Task AnalyseAsync_Should_UseTheEffectivePhilosophers(
        Philosopher? defaults, Philosopher? selection, Philosopher expected)
    {
        var originalCulture = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en-US");
            var services = new ServiceCollection();
            if (defaults is { } configured)
            {
                services.AddLensophy("test", options => options.Philosophers = configured);
            }
            else
            {
                services.AddLensophy("test");
            }

            var handler = new PromptCaptureHandler();
            services.AddHttpClient(nameof(LensophyService)).ConfigurePrimaryHttpMessageHandler(() => handler);
            using var provider = services.BuildServiceProvider();
            var service = provider.GetRequiredService<LensophyService>();
            var request = new ContentAnalyse("I disagree.", null) { Philosophers = selection };

            await service.AnalyseAsync(request, CancellationToken.None);

            var prompt = handler.Prompt!;
            prompt.Should().Contain(Shared.SaitamaVirtue).And.Contain(Shared.RewriteMessage);
            if (expected == Philosopher.All)
            {
                prompt.Should().Contain(Shared.ConsideringFollowingVirtues);
            }
            else
            {
                prompt.Should().Contain("Considering the following virtues:").And.NotContain(Shared.ConsideringFollowingVirtues);
            }

            var virtues = new[]
            {
                (Philosopher.Socrates, Shared.SocratesVirtue),
                (Philosopher.Buddha, Shared.BuddhaVirtue),
                (Philosopher.Confucius, Shared.ConfuciusVirtue),
                (Philosopher.Aristotle, Shared.AristotleVirtue)
            };
            foreach (var (philosopher, virtue) in virtues)
            {
                if ((expected & philosopher) != 0)
                {
                    prompt.Should().Contain(virtue);
                }
                else
                {
                    prompt.Should().NotContain(virtue);
                }
            }

            prompt.Should().Contain(string.Join(" ", virtues
                .Where(entry => (expected & entry.Item1) != 0)
                .Select(entry => entry.Item2)));
        }
        finally
        {
            CultureInfo.CurrentUICulture = originalCulture;
        }
    }

    [Theory]
    [InlineData(Philosopher.None)]
    [InlineData((Philosopher)17)]
    public void AddLensophy_Should_RejectInvalidDefaults(Philosopher philosophers)
    {
        var services = new ServiceCollection();
        var register = () => services.AddLensophy("test", options => options.Philosophers = philosophers);

        register.Should().Throw<ArgumentException>().WithParameterName(nameof(LensophyOptions.Philosophers));
    }

    [Theory]
    [InlineData(Philosopher.None)]
    [InlineData((Philosopher)17)]
    public async Task AnalyseAsync_Should_RejectInvalidRequestsBeforeMakingAnHttpCall(Philosopher philosophers)
    {
        var handler = new PromptCaptureHandler();
        using var client = new HttpClient(handler);
        var service = new LensophyService(client);
        var request = new ContentAnalyse("I disagree.", null) { Philosophers = philosophers };

        var analyse = () => service.AnalyseAsync(request, CancellationToken.None);

        (await analyse.Should().ThrowAsync<ArgumentException>()).WithParameterName(nameof(ContentAnalyse.Philosophers));
        handler.Calls.Should().Be(0);
    }

    private sealed class PromptCaptureHandler : HttpMessageHandler
    {
        public string? Prompt { get; private set; }
        public int Calls { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            request.Headers.Authorization.Should().NotBeNull();
            if (request.RequestUri!.AbsolutePath == "/v1/moderations")
            {
                return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{}") };
            }

            request.RequestUri.AbsolutePath.Should().Be("/v1/chat/completions");
            using var document = JsonDocument.Parse(await request.Content!.ReadAsStringAsync(cancellationToken));
            Prompt = document.RootElement.GetProperty("messages")[0].GetProperty("content").GetString();
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"choices":[{"message":{"content":"A constructive response."}}]}""")
            };
        }
    }
}
