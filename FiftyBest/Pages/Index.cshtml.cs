using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Ploeh.FiftyBest.Pages;

public class IndexModel(FiftyBestData data, AliasDictionary aliases) : PageModel
{
    public int LongestStreak { get; private set; }
    public int MostEntries { get; private set; }
    public IReadOnlyCollection<RestaurantId> StreakLeaders { get; private set; } = [];
    public IReadOnlyCollection<RestaurantId> EntryLeaders { get; private set; } = [];

    public void OnGet()
    {
        var top50 = data.Where(e => e.Rank <= 50);
        var years = top50.EntriesByYear.Keys.ReadOnly();
        var totals = (
            from r in top50.Restaurants
            group r by (r.Key.City, AliasKey(r.Key.Name.Name)) into history
            // Link to the most recent name that actually appears in the list.
            let id = history.MaxBy(r => r.Value.Last().Year).Key
            let rankings = history.SelectMany(r => r.Value)
                .OrderBy(r => r.Year).ReadOnly()
            let streaks = Streak.CreateMany(years, rankings)
            orderby id.Name.Name, id.City.Name, id.City.Country
            select new
            {
                Id = id,
                Entries = rankings.Count,
                Longest = streaks.Max(s => s.Count)
            }).ToList();

        if (totals.Count == 0)
            return;

        LongestStreak = totals.Max(r => r.Longest);
        MostEntries = totals.Max(r => r.Entries);
        StreakLeaders = totals.Where(r => r.Longest == LongestStreak)
            .Select(r => r.Id).ReadOnly();
        EntryLeaders = totals.Where(r => r.Entries == MostEntries)
            .Select(r => r.Id).ReadOnly();
    }

    private string AliasKey(string name)
    {
        if (!aliases.TryGetValue(name, out var others))
            return name;

        return others.Append(name).Min(StringComparer.Ordinal)!;
    }
}
