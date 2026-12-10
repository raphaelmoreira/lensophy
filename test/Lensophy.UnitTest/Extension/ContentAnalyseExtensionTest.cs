using System.Text.Json;
using FluentAssertions;
using Lensophy.Dto;
using Lensophy.Extension;
using Xunit;

namespace Lensophy.UnitTest.Extension;

public class ContentAnalyseExtensionTest
{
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
