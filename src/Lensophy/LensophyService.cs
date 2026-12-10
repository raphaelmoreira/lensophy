namespace Lensophy;

/// <summary>
/// Provides a service for message analysis, returning a gentle suggestion if the content is offensive in any way.
/// </summary>
/// <remarks>A service account is required to use it.</remarks>
public sealed class LensophyService
{
    private readonly HttpClient _httpClient;
    private readonly Philosopher _philosophers;
    private const string ApplicationJsonMediaTypeRequest = "application/json";
    private const string AcceptHeaderRequest = "Accept";
    private const string OpenAiApiBaseUrl = "https://api.openai.com/v1/";
    private readonly JsonSerializerOptions _serializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    /// <summary>
    /// Initializes a new instance of the <see cref="LensophyService"/>.
    /// </summary>
    /// <param name="httpClient">The current HTTP instance.</param>
    /// <exception cref="ArgumentNullException">In case of <c>httpClient</c> is null or empty.</exception>
    /// <remarks><para>Lensophy handle the life cycle of <see cref="HttpClient"/> through the
    /// <a href="https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests?view=aspnetcore-7.0#basic-usage">IHttpClientFactory.</a>
    /// </para>
    /// <para>
    /// Therefore, avoid instantiating <see cref="LensophyService"/> directly, with a <c>new HttpClient()</c>. Consider
    /// register the dependency with <see cref="ServiceCollectionExtension.AddLensophy(IServiceCollection, string)"/> extension, unless
    /// you know how to use <see cref="IHttpClientFactory"/> properly.
    /// </para>
    /// <para>For curiosity, even when wrapped in a <c>using</c> scope, you may not have control over when the <see cref="HttpClient"/> is
    /// disposed, potentially leading to
    /// <a href="https://learn.microsoft.com/en-us/dotnet/architecture/microservices/implement-resilient-applications/use-httpclientfactory-to-implement-resilient-http-requests#issues-with-the-original-httpclient-class-available-in-net">more instances</a>
    /// than the Garbage Collector can release, resulting in a <see cref="SocketException"/> issue.</para>
    /// </remarks>
    public LensophyService(HttpClient httpClient) : this(httpClient, Philosopher.All)
    {
    }

    internal LensophyService(HttpClient httpClient, Philosopher philosophers)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        
        _httpClient = httpClient;
        _philosophers = philosophers;
        _httpClient.BaseAddress = new Uri(OpenAiApiBaseUrl);
        _httpClient.DefaultRequestHeaders.Add(AcceptHeaderRequest, ApplicationJsonMediaTypeRequest);
    }

    /// <summary>
    /// Analyze content based on the philosophical directives of
    /// <a href="https://raphaelmoreira.github.io/lensophy/articles/philosophy.html#socratess-triple-filter">Socrates</a>,
    /// <a href="https://raphaelmoreira.github.io/lensophy/articles/philosophy.html#buddhas-right-speech">Siddhartha Gautama</a>,
    /// <a href="https://raphaelmoreira.github.io/lensophy/articles/philosophy.html#confuciuss-trusted-disciple">Confucius</a> and
    /// <a href="https://raphaelmoreira.github.io/lensophy/articles/philosophy.html#aristotles-virtue-ethics">Aristotle</a>.
    /// </summary>
    /// <param name="contentAnalyse">The content to be analyzed.</param>
    /// <param name="cancellationToken">A cancellation token that can be used by other objects or threads to receive
    /// notice of cancellation.</param>
    /// <returns>The content already analyzed.</returns>
    /// <remarks>The per-message philosopher selection overrides the configured default.</remarks>
    /// <exception cref="ArgumentNullException">In case of <c>contentAnalyse</c> or <c>contentAnalyse.Message</c>
    /// are null or empty.</exception>
    /// <exception cref="ArgumentException">If the request selects no philosophers or contains unknown flags.</exception>
    public async Task<ContentAnalysed> AnalyseAsync(ContentAnalyse contentAnalyse, CancellationToken cancellationToken)
    {
        EnsureContract(contentAnalyse);
        var philosophers = contentAnalyse.Philosophers ?? _philosophers;
        PhilosopherCatalog.EnsureValidSelection(philosophers, nameof(ContentAnalyse.Philosophers));
        
        var moderationResponse = await IsHarmful(contentAnalyse);
        
        if(moderationResponse is null || moderationResponse.HasError)
        {
            var noChanges = $"{Resource.Shared.NoChanges} {contentAnalyse.Message}";
            var errorMessage = moderationResponse is null
                ? Resource.Shared.ServiceDidNotRespondAsExpected
                : moderationResponse.FullErrorMessage;
            
            return new ContentAnalysed(noChanges, false, errorMessage);
        }
        
        var data = contentAnalyse.ToPreparedPrompt(philosophers).ToCompletionChatRequest();
        var content = new StringContent(data, Encoding.UTF8, ApplicationJsonMediaTypeRequest);
        var responseMessage = 
            await _httpClient.PostAsync("chat/completions", content, cancellationToken);
        
        var responseContent = 
            await responseMessage.Content.ReadAsStringAsync(cancellationToken);

        var response = JsonSerializer.Deserialize<CompletionChatResponse>(responseContent, _serializerOptions);

        return response.ToContentAnalysed(moderationResponse.Flagged);
    }
    
    /// <summary>
    /// Check if the content is harmful using the moderation endpoint.
    /// </summary>
    /// <param name="contentAnalyse">The content to be analyzed.</param>
    /// <returns>Returns <c>true</c> if the content is considered harmful. Otherwise, <c>false</c>.</returns>
    /// <exception cref="ArgumentNullException">In case of <c>contentAnalyse</c> or <c>contentAnalyse.Message</c> are null or empty.</exception>
    private async Task<ModerationResponse?> IsHarmful(ContentAnalyse contentAnalyse)
    {
        var data = contentAnalyse.ToModerationRequest();
        var content = new StringContent(data, Encoding.UTF8, ApplicationJsonMediaTypeRequest);
        var responseMessage = await _httpClient.PostAsync("moderations", content);
        var responseContent = await responseMessage.Content.ReadAsStringAsync();

        var response = JsonSerializer.Deserialize<ModerationResponse>(responseContent, _serializerOptions);

        return response;
    }

    /// <summary>
    /// Check if the terms of use have been properly met.
    /// </summary>
    /// <param name="contentAnalyse">The content to be analyzed.</param>
    /// <exception cref="ArgumentNullException">In case of <c>contentAnalyse</c> or <c>contentAnalyse.Message</c> are null or empty.</exception>
    private static void EnsureContract(ContentAnalyse contentAnalyse)
    {
        ArgumentNullException.ThrowIfNull(contentAnalyse.Message);
    }
}