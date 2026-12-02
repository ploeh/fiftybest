using Ploeh.FiftyBest;

namespace Ploeh.FiftyBest.Tests;

public sealed class FiftyBestDataTests
{
    [Fact]
    public void YearEntriesKeepListedNames()
    {
        var actual = FiftyBestData.Parse(
            [
                (2013, ["12,Frantzén/Lindeberg,Stockholm,Sweden"]),
                (2019, ["16,Frantzén,Stockholm,Sweden"])
            ],
            ["Frantzén,Frantzén/Lindeberg,Restaurant Frantzén"]);

        var e2013 = Assert.Single(actual.EntriesByYear[2013]);
        Assert.Equal("Frantzén/Lindeberg", e2013.Name.Name);
        var e2019 = Assert.Single(actual.EntriesByYear[2019]);
        Assert.Equal("Frantzén", e2019.Name.Name);
    }
}
