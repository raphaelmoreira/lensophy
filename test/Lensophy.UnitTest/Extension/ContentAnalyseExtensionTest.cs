using System.Globalization;
using System.Text.Json;
using FluentAssertions;
using Lensophy.Dto;
using Lensophy.Extension;
using Lensophy.Resource;
using Xunit;

namespace Lensophy.UnitTest.Extension;

public class ContentAnalyseExtensionTest
{
    [Theory]
    [InlineData("en-US", null)]
    [InlineData("en-US", "Some context")]
    [InlineData("pt-BR", null)]
    [InlineData("pt-BR", "Algum contexto")]
    [Trait("Extension", "ToPreparedPrompt")]
    public void Extension_ContentAnalyse_ToPreparedPrompt_Should_PreserveTheOriginalPrompt(string culture, string? context)
    {
        var originalCulture = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
            var content = new ContentAnalyse("I disagree.", context);
            var expected = $"{string.Format(Shared.AnalyseTheMessage, content.Message)} " +
                           $"{Shared.ConsideringFollowingVirtues} " +
                           $"{Shared.SocratesVirtue} {Shared.BuddhaVirtue} {Shared.ConfuciusVirtue} {Shared.AristotleVirtue} " +
                           $"{Shared.SaitamaVirtue} {Shared.RewriteMessage} " +
                           $"{string.Format(Shared.DoNotExceedMaxTokens, 256)}";
            if (context is not null)
            {
                expected = $"{string.Format(Shared.ConsideringFollowingContext, context)} {expected}";
            }

            content.ToPreparedPrompt().Should().Be(expected);
        }
        finally
        {
            CultureInfo.CurrentUICulture = originalCulture;
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("pt-BR")]
    public void PhilosopherCatalog_Should_HaveLocalizedTextForEveryEntry(string culture)
    {
        var resources = new System.Resources.ResourceManager(typeof(Shared))
            .GetResourceSet(CultureInfo.GetCultureInfo(culture), true, false);
        resources.Should().NotBeNull();
        PhilosopherCatalog.Entries.Should().NotBeEmpty().And.OnlyContain(entry =>
            !string.IsNullOrWhiteSpace(resources!.GetString(entry.ResourceKey)));
    }

    [Theory]
    [InlineData("en-US", "Aristotle's Virtue Ethics: use practical wisdom to find the mean between excess and deficiency")]
    [InlineData("pt-BR", "Ética das virtudes de Aristóteles: use a sabedoria prática para encontrar o justo meio entre o excesso e a falta")]
    [Trait("Extension", "ToPreparedPrompt")]
    public void Extension_ContentAnalyse_ToPreparedPrompt_Should_IncludeLocalizedAristotleVirtue(string culture, string expected)
    {
        var originalCulture = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(culture);
            var contentAnalyse = new ContentAnalyse("I disagree with your conclusion.", null);

            contentAnalyse.ToPreparedPrompt().Should().Contain(expected);
        }
        finally
        {
            CultureInfo.CurrentUICulture = originalCulture;
        }
    }

    public static TheoryData<string> MessagesWithCharactersToEscape => new()
    {
        "Great post!\nThanks for sharing.",
        "Windows line\r\nbreak",
        "Tab\tseparated",
        @"Saved in C:\temp\new",
        "Ends with a backslash \\",
        "She said \"hello\"",
        "Ação, opinião e coração"
    };

    [Theory]
    [MemberData(nameof(MessagesWithCharactersToEscape))]
    [Trait("Extension", "ToModerationRequest")]
    public void Extension_ContentAnalyse_ToModerationRequest_Should_BeValidJsonPreservingMessage(string message)
    {
        //arranges
        var contentAnalyse = new ContentAnalyse(message, null);

        //act
        var json = contentAnalyse.ToModerationRequest();

        //assert
        using var document = JsonDocument.Parse(json);
        document.RootElement.GetProperty("input").GetString().Should().Be(message);
    }

    [Theory]
    [MemberData(nameof(MessagesWithCharactersToEscape))]
    [Trait("Extension", "ToCompletionChatRequest")]
    public void Extension_String_ToCompletionChatRequest_Should_BeValidJsonPreservingContent(string content)
    {
        //act
        var json = content.ToCompletionChatRequest();

        //assert
        using var document = JsonDocument.Parse(json);
        document.RootElement.GetProperty("messages")[0].GetProperty("content").GetString().Should().Be(content);
    }
}
