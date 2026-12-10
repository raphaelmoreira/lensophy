namespace Lensophy.Extension;

/// <summary>
/// Extension methods to configure an <see cref="IServiceCollection"/> for <see cref="LensophyService"/>.
/// </summary>
public static class ServiceCollectionExtension
{
    /// <summary>
    /// Adds the <see cref="LensophyService"/> and configure the binding for <see cref="HttpClient"/> through the <see cref="IHttpClientFactory"/>.
    /// </summary>
    /// <param name="serviceCollection">The <see cref="IServiceCollection"/>.</param>
    /// <param name="secret">The OpenAI secret.</param>
    /// <exception cref="ArgumentNullException">If <c>serviceCollection</c> or <c>secret</c> are null or empty.</exception>
    public static void AddLensophy(this IServiceCollection serviceCollection, string secret) =>
        AddLensophy(serviceCollection, secret, static _ => { });

    /// <summary>
    /// Adds the <see cref="LensophyService"/> with defaults for rewriting messages.
    /// </summary>
    /// <param name="serviceCollection">The <see cref="IServiceCollection"/>.</param>
    /// <param name="secret">The OpenAI secret.</param>
    /// <param name="configure">Configures the default philosophical approaches.</param>
    /// <exception cref="ArgumentNullException">If any argument is null.</exception>
    /// <exception cref="ArgumentException">If the configuration selects no philosophers or contains unknown flags.</exception>
    public static void AddLensophy(this IServiceCollection serviceCollection, string secret, Action<LensophyOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(serviceCollection);
        ArgumentNullException.ThrowIfNull(secret);
        ArgumentNullException.ThrowIfNull(configure);
        
        var options = new LensophyOptions();
        configure(options);
        var philosophers = options.Philosophers;
        PhilosopherCatalog.EnsureValidSelection(philosophers, nameof(options.Philosophers));

        serviceCollection.AddHttpClient(nameof(LensophyService), httpClient =>
        {
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", secret);
        }).AddTypedClient(httpClient => new LensophyService(httpClient, philosophers));
    }
}