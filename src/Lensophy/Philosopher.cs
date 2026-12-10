namespace Lensophy;

/// <summary>
/// The philosophical approaches available for rewriting a message.
/// </summary>
[Flags]
public enum Philosopher
{
    /// <summary>No approaches. Not a valid selection for rewriting.</summary>
    None = 0,
    /// <summary>Socrates's Triple Filter.</summary>
    Socrates = 1,
    /// <summary>Buddha's Right Speech.</summary>
    Buddha = 2,
    /// <summary>Confucius's Trusted Disciple.</summary>
    Confucius = 4,
    /// <summary>Aristotle's Virtue Ethics.</summary>
    Aristotle = 8,
    /// <summary>All available approaches.</summary>
    All = Socrates | Buddha | Confucius | Aristotle
}
