using Ploeh.FiftyBest.Pages;

namespace Ploeh.FiftyBest.Tests;

public sealed class IndexModelTests
{
    [Fact]
    public void AllTiedRestaurantsAreListedForEachRecord()
    {
        var data = FiftyBestData.Parse([
            (2016, ["1,C,Lyon,France", "2,D,Lyon,France"]),
            (2017, ["1,C,Lyon,France", "2,D,Lyon,France",
                    "3,A,Rome,Italy", "51,A,Paris,France"]),
            (2018, ["1,B,Paris,France", "2,A,Paris,France"]),
            (2019, ["1,A,Paris,France", "2,B,Paris,France",
                    "3,D,Lyon,France", "4,C,Lyon,France"]),
            // No list was published in 2020.
            (2021, ["1,B,Paris,France", "2,A/B,Paris,France",
                    "3,C,Lyon,France", "4,D,Lyon,France"])]);
        var aliases = AliasDictionary.Parse(["A,A/B"]);
        var sut = new IndexModel(data, aliases);

        sut.OnGet();

        var paris = new CityId("France", "Paris");
        Assert.Equal(3, sut.LongestStreak);
        Assert.Equal(
            [new RestaurantId(paris, new RestaurantName("A/B")),
             new RestaurantId(paris, new RestaurantName("B"))],
            sut.StreakLeaders);
        var lyon = new CityId("France", "Lyon");
        Assert.Equal(4, sut.MostEntries);
        Assert.Equal(
            [new RestaurantId(lyon, new RestaurantName("C")),
             new RestaurantId(lyon, new RestaurantName("D"))],
            sut.EntryLeaders);
    }

    [Fact]
    public void NoTopFiftyEntriesProducesNoLeaders()
    {
        var data = FiftyBestData.Parse([(2021, ["51,A,Paris,France"])]);
        var sut = new IndexModel(data, AliasDictionary.Empty);

        sut.OnGet();

        Assert.Empty(sut.StreakLeaders);
        Assert.Empty(sut.EntryLeaders);
    }
}
