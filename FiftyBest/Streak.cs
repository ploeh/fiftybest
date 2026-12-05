using System.Collections;
using static System.Runtime.InteropServices.JavaScript.JSType;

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
        var indexedYears =
            years.Order().Index().ToDictionary(t => t.Item, t => t.Index);
        var rankingIndices = rankings
            .OrderBy(r => r.Year)
            .Select(r => indexedYears[r.Year]);
        // Check that the indices are consecutive by verifying that all
        // differences between adjacent indices are 1.
        var isStreak = rankingIndices
            .Zip(rankingIndices.Skip(1), (a, b) => b - a)
            .All(diff => diff == 1);

        if (!isStreak)
            throw new ArgumentException(
                "The rankings do not form a streak.",
                nameof(rankings));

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

    public static IReadOnlyCollection<Streak> CreateMany(
        ushort[] years,
        Ranking[] rankings)
    {
        return [Create(years, rankings)];
    }
}
