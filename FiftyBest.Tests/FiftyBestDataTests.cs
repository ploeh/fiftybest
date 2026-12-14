using Ploeh.FiftyBest;
using Ploeh.FiftyBest.Pages;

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
    public void EtxebarriHasOneRankingHistoryWithoutChangingTheYearEntries()
    {
        var data = FiftyBestData.Load(Path.Combine(AppContext.BaseDirectory, "Data"));
        var name = new RestaurantName("Asador Etxebarri");
        var entry = Assert.Single(data.Restaurants, r => r.Key.Name == name);
        Assert.Equal(new CityId("Spain", "Axpe"), entry.Key.City);

        var source = from year in data.EntriesByYear
                     from row in year.Value
                     where row.Country == "Spain" && row.Name == name
                     orderby year.Key
                     select new Ranking(year.Key, row.Rank);
        Assert.Equal(source, entry.Value);
        Assert.Contains(data.EntriesByYear[2008], r =>
            r.Name == name && r.City == "Axte");
        Assert.DoesNotContain(new CityId("Spain", "Axte"), data.Cities.Keys);
        Assert.DoesNotContain(new CityId("Spain", "Atxondo"), data.Cities.Keys);
    }

    [Theory]
    [InlineData("Axte")]
    [InlineData("Atxondo")]
    [InlineData("Axpe")]
    public void ExistingEtxebarriLinksStillOpenTheFullHistory(string city)
    {
        var data = FiftyBestData.Load(Path.Combine(AppContext.BaseDirectory, "Data"));
        var cityPage = new CitiesModel(data);
        var restaurantPage = new RestaurantsModel(data, AliasDictionary.Empty);

        cityPage.OnGet("Spain", city);
        restaurantPage.OnGet("Spain", city, "Asador Etxebarri");

        Assert.Equal("Axpe", cityPage.City);
        Assert.Contains(cityPage.Restaurants, r => r.Name.Name == "Asador Etxebarri");
        Assert.Equal("Axpe", restaurantPage.City);
        Assert.Contains(new Ranking(2008, 44), restaurantPage.Rankings);
        Assert.Contains(new Ranking(2026, 1), restaurantPage.Rankings);
    }

    [Fact]
    public void ALocationAliasOnlyMovesTheNamedRestaurantInItsCountry()
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            File.WriteAllLines(Path.Combine(directory.FullName, "2025.csv"),
                [
                    "1,Example Bistro,Old Town,Spain",
                    "2,Other Cafe,Old Town,Spain",
                    "3,Example Bistro,Old Town,France"
                ]);
            File.WriteAllText(Path.Combine(directory.FullName, "location-aliases.txt"),
                "Spain,Example Bistro,Old Town,New Town");
            var data = FiftyBestData.Load(directory.FullName);
            var cityPage = new CitiesModel(data);

            cityPage.OnGet("Spain", "Old Town");

            Assert.Equal("Old Town", cityPage.City);
            Assert.Equal("Other Cafe", Assert.Single(cityPage.Restaurants).Name.Name);
            Assert.Contains(new RestaurantId(new CityId("Spain", "New Town"),
                new RestaurantName("Example Bistro")), data.Restaurants.Keys);
            Assert.Contains(new RestaurantId(new CityId("France", "Old Town"),
                new RestaurantName("Example Bistro")), data.Restaurants.Keys);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }
}
