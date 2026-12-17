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
            ]);

        var e2013 = Assert.Single(actual.EntriesByYear[2013]);
        Assert.Equal("Frantzén/Lindeberg", e2013.Name.Name);
        var e2019 = Assert.Single(actual.EntriesByYear[2019]);
        Assert.Equal("Frantzén", e2019.Name.Name);
    }

    [Fact]
    public void KeepOnlyTop50()
    {
        var sut = FiftyBestData.Parse(
            [
                (2023, ["25,Belcanto,Lisbon,Portugal"]),
                (2024, ["30,Tim Raue,Berlin,Germany"]),
                (2026, ["100,Aponiente,El Puerto de Santa María,Spain"])
            ]);

        FiftyBestData actual = sut.Where(e => e.Rank <= 50);

        Assert.Empty(actual.EntriesByYear[2026]);
        Assert.Equal(
            ["Belcanto", "Tim Raue"],
            actual.Restaurants.Keys.Select(k => k.Name.Name));
        Assert.Equal(
            [new CityId("Germany", "Berlin"), new CityId("Portugal", "Lisbon")],
            actual.Cities.Keys);
        Assert.Equal(["Germany", "Portugal"], actual.Countries.Keys);
    }
}
