using System.Collections;

namespace Ploeh.FiftyBest;

/// <summary>
/// A streak is a run of rankings from consecutive lists.
/// </summary>
[System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Naming",
    "CA1710:Identifiers should have correct suffix",
    Justification = "A 'streak' is a domain concept, and this class represents that concept rather than a general-purpose reusable type.")]
public sealed class Streak : IReadOnlyCollection<Ranking>
{
    private readonly IReadOnlyCollection<Ranking> rankings;

    private Streak(IReadOnlyCollection<Ranking> rankings)
    {
        this.rankings = rankings;
    }


    public static Streak Create(
        IReadOnlyCollection<ushort> years,
        IReadOnlyCollection<Ranking> rankings)
    {
        return new Streak([.. rankings.OrderBy(r => r.Year)]);
    }

    public int Count => rankings.Count;

    public IEnumerator<Ranking> GetEnumerator()
    {
        return rankings.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return ((IEnumerable)rankings).GetEnumerator();
    }

    public override bool Equals(object? obj)
    {
        return obj is Streak other && rankings.SequenceEqual(other.rankings);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(rankings);
    }
}
