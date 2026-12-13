using Ploeh.FiftyBest;

namespace Ploeh.FiftyBest.Tests;

public sealed class FiftyBestDataTests
{
    [Fact]
    public void Extended2013ListHasConsecutiveRanks()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Data");
        var data = FiftyBestData.Load(path);
        var entries = data.EntriesByYear[2013].OrderBy(e => e.Rank).ToArray();

        Assert.Equal(Enumerable.Range(1, 100), entries.Select(e => (int)e.Rank));
        Assert.Equal("Pierre Gagnaire", entries[50].Name.Name);
        Assert.Equal("Varvary", entries[99].Name.Name);
    }

    [Fact]
    public void YearEntriesKeepListedNames()
    {
        var actual = FiftyBestData.Parse(
            [
                (2013, ["12,Frantzén/Lindeberg,Stockholm,Sweden"]),
                (2019, ["16,Frantzén,Stockholm,Sweden"])
            ]);

        var e2013 = Assert.Single(actual.EntriesByYear[2013]);
        Assert.Equal("Frantzén/Lindeberg", e2013.Name.Name);
        var e2019 = Assert.Single(actual.EntriesByYear[2019]);
        Assert.Equal("Frantzén", e2019.Name.Name);
    }
}
