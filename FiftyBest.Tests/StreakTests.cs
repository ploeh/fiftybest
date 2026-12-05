using System.Linq;

namespace Ploeh.FiftyBest.Tests;

public sealed class StreakTests
{
    [Theory]
    [InlineData(
        new ushort[] { 2000, 2001, 2002 },
        new ushort[] { 2000, 2001, 2002 },
        new byte[] { 1, 2, 3 })]
    [InlineData(
        new ushort[] { 2000, 2001, 2002 },
        new ushort[] { 2000, 2001 }, // Not all years have rankings
        new byte[] { 3, 1 })]
    [InlineData(
        new ushort[] { 2019, 2021, 2022 }, // Coronavirus gap year
        new ushort[] { 2019, 2021 },
        new byte[] { 3, 3 })]
    [InlineData(
        new ushort[] { 2004, 2002, 2003 }, // Unsorted years are okay
        new ushort[] { 2004, 2003 }, // Unsorted ranking years are okay
        new byte[] { 3, 5 })]
    public void CreateSuccess(
        ushort[] years,
        ushort[] rankingYears,
        byte[] ranks)
    {
        var rankings =
            rankingYears.Zip(ranks, (y, r) => new Ranking(y, r)).ToArray();
        var actual = Streak.Create(years, rankings);
        Assert.Equal(rankings.OrderBy(r => r.Year), actual);
    }

    [Theory]
    [InlineData(
        new ushort[] { 2000, 2001, 2002, 2003, 2004 },
        new ushort[] { 2000, 2001,             2004 },
        new byte[] { 1, 2, 1 })]
    [InlineData(
        new ushort[] { 2003, 2004, 2002, 2000, 2001 }, // Unsorted years are okay
        new ushort[] { 2003, 2004,       2000, 2001 },
        new byte[] {40, 41, 3, 15 })]
    [InlineData(
        new ushort[] { 2019, 2021, 2022 }, // Coronavirus gap year
        new ushort[] { 2019,       2022 },
        new byte[] { 3, 50 })]
    public void CreateFailure(
        ushort[] years,
        ushort[] rankingYears,
        byte[] ranks)
    {
        var rankings =
            rankingYears.Zip(ranks, (y, r) => new Ranking(y, r)).ToArray();
        Assert.Throws<ArgumentException>(() => Streak.Create(years, rankings));
    }

    [Theory]
    [InlineData(
        new ushort[] { 2010, 2011, 2012 },
        new ushort[] { 2010, 2011, 2012 },
        new byte[] { 1, 1, 1 })]
    [InlineData(
        new ushort[] { 2011, 2010, 2012 }, // Unsorted years are okay
        new ushort[] { 2010, 2011 }, // Not all years have rankings
        new byte[] { 2, 48 })]
    [InlineData(
        new ushort[] { 2020, 2021, 2022 },
        new ushort[] { 2021 }, // Singleton
        new byte[] { 17 })]
    public void ConsecutiveYearsFormSingleStreak(
        ushort[] years,
        ushort[] rankingYears,
        byte[] ranks)
    {
        var rankings =
            rankingYears.Zip(ranks, (y, r) => new Ranking(y, r)).ToArray();

        var actual = Streak.CreateMany(years, rankings);

        var s = Assert.Single(actual);
        Assert.Equal(rankings.OrderBy(r => r.Year), s);
    }

    [Fact]
    public void YearOffTheListSplitsStreaks()
    {
        var years = Enumerable.Sequence<ushort>(2010, 2020, 1).ReadOnly();
        var rankings = new[]
        {
            new Ranking(2015, 30),
            new Ranking(2016, 25),
            new Ranking(2018, 20),
            new Ranking(2019, 15),
            new Ranking(2020, 11)
        };

        var actual = Streak.CreateMany(years, rankings);

        Assert.Equal(2, actual.Count);
    }
}
