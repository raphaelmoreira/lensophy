namespace Lensophy;

/// <summary>
/// Configures the default behavior of <see cref="LensophyService"/>.
/// </summary>
public sealed class LensophyOptions
{
    /// <summary>
    /// Gets or sets the default philosophical approaches for rewriting a message. Defaults to <see cref="Philosopher.All"/>.
    /// </summary>
    public Philosopher Philosophers { get; set; } = Philosopher.All;
}
