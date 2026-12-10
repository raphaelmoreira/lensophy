using System.Linq;

namespace Lensophy.Extension;

internal static class ContentAnalyseExtension
{
    /// <summary>
    /// The prompt is generated around a series of preparations, ranging from context to philosophical teachings.
    /// </summary>
    /// <param name="contentAnalyse">The content to be analyzed.</param>
    /// <param name="philosophers">The approaches to include in the prompt.</param>
    /// <returns>Prepare a properly suitable prompt.</returns>
    internal static string ToPreparedPrompt(this ContentAnalyse contentAnalyse, Philosopher philosophers = Philosopher.All)
    {
        var virtues = string.Join(" ", PhilosopherCatalog.Entries
            .Where(entry => (philosophers & entry.Philosopher) != 0)
            .Select(entry => Resource.Shared.ResourceManager.GetString(entry.ResourceKey, Resource.Shared.Culture)));
        var introduction = philosophers == Philosopher.All
            ? Resource.Shared.ConsideringFollowingVirtues
            : Resource.Shared.ResourceManager.GetString("ConsideringSelectedVirtues", Resource.Shared.Culture);
        var preparedPrompt = $"{string.Format(Resource.Shared.AnalyseTheMessage, contentAnalyse.Message)} " +
                             $"{introduction} " +
                             $"{virtues} " +
                             $"{Resource.Shared.SaitamaVirtue} " +
                             $"{Resource.Shared.RewriteMessage} " +
                             $"{string.Format(Resource.Shared.DoNotExceedMaxTokens, OpenAiConstant.MaxTokens)}";

        if (!string.IsNullOrWhiteSpace(contentAnalyse.Context))
        {
            preparedPrompt = $"{string.Format(Resource.Shared.ConsideringFollowingContext, contentAnalyse.Context)} " +
                             preparedPrompt;
        }
        
        return preparedPrompt;
    }
    
    internal static string ToModerationRequest(this ContentAnalyse contentAnalyse)
    {
        var json = "{" +
                   $"\"input\": {JsonSerializer.Serialize(contentAnalyse.Message)}" +
                   "}";

        return json;
    }

    internal static string ToCompletionChatRequest(this string content)
    {
        var json = "{" +
                   "\"max_tokens\": 256," +
                   "\"temperature\": 1, " +
                   "\"messages\": [" +
                   "{" +
                   $"\"content\": {JsonSerializer.Serialize(content)}," +
                   "\"role\": \"user\"" +
                   "}" +
                   "]," +
                   "\"model\": \"gpt-3.5-turbo\"" +
                   "}";

        return json;
    }
}