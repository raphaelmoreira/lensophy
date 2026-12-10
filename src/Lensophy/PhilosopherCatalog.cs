using Lensophy.Resource;

namespace Lensophy;

internal static class PhilosopherCatalog
{
    internal static IReadOnlyList<(string Name, string ResourceKey)> Entries { get; } =
        Array.AsReadOnly<(string, string)>(
        [
            ("Socrates", nameof(Shared.SocratesVirtue)),
            ("Buddha", nameof(Shared.BuddhaVirtue)),
            ("Confucius", nameof(Shared.ConfuciusVirtue)),
            ("Aristotle", nameof(Shared.AristotleVirtue))
        ]);
}
