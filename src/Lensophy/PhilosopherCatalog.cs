using Lensophy.Resource;

namespace Lensophy;

internal static class PhilosopherCatalog
{
    internal static IReadOnlyList<(Philosopher Philosopher, string ResourceKey)> Entries { get; } =
        Array.AsReadOnly<(Philosopher, string)>(
        [
            (Philosopher.Socrates, nameof(Shared.SocratesVirtue)),
            (Philosopher.Buddha, nameof(Shared.BuddhaVirtue)),
            (Philosopher.Confucius, nameof(Shared.ConfuciusVirtue)),
            (Philosopher.Aristotle, nameof(Shared.AristotleVirtue))
        ]);

    internal static void EnsureValidSelection(Philosopher philosophers, string paramName)
    {
        if (philosophers == Philosopher.None || (philosophers & ~Philosopher.All) != 0)
        {
            throw new ArgumentException("Select one or more supported philosophers.", paramName);
        }
    }
}
