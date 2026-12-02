namespace Ploeh.FiftyBest.Tests;

public sealed class AliasesTests
{
    [Fact]
    public void ParseAliases()
    {
        string[] lines = [
            "Restaurant Frantzén,Frantzén/Lindeberg,Frantzén",
            "Michel Bras,,Bras, Bras Restaurant  "
            ];

        Aliases actual = Aliases.Parse(lines);

        Assert.Equal(
            ["Frantzén/Lindeberg", "Frantzén"],
            actual["Restaurant Frantzén"]);
        Assert.Equal(
            ["Restaurant Frantzén", "Frantzén"],
            actual["Frantzén/Lindeberg"]);
        Assert.Equal(
            ["Restaurant Frantzén","Frantzén/Lindeberg"],
            actual["Frantzén"]);
        Assert.Equal(["Bras", "Bras Restaurant"], actual["Michel Bras"]);
        Assert.Equal(["Michel Bras", "Bras Restaurant"], actual["Bras"]);
        Assert.Equal(["Michel Bras", "Bras"], actual["Bras Restaurant"]);
    }
}
