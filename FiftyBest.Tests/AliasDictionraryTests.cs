namespace Ploeh.FiftyBest.Tests;

public sealed class AliasDictionraryTests
{
    [Fact]
    public void ParseAliases()
    {
        string[] lines = [
            "Restaurant Frantzén,Frantzén/Lindeberg,Frantzén",
            "Michel Bras,,Bras, Bras Restaurant  "
            ];

        AliasDictionary actual = AliasDictionary.Parse(lines);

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

    [Fact]
    public void LoadFromFile()
    {
        var path = Path.Combine(Path.GetTempPath(), "aliases.txt");
        try
        {
            File.WriteAllLines(
                path,
                [
                    "Restaurant Frantzén,Frantzén/Lindeberg,Frantzén",
                    "Michel Bras,Bras,Bras Restaurant"
                ]);

            AliasDictionary actual = AliasDictionary.Load(path);

            Assert.Equal(
            ["Frantzén/Lindeberg", "Frantzén"],
            actual["Restaurant Frantzén"]);
            Assert.Equal(
                ["Restaurant Frantzén", "Frantzén"],
                actual["Frantzén/Lindeberg"]);
            Assert.Equal(
                ["Restaurant Frantzén", "Frantzén/Lindeberg"],
                actual["Frantzén"]);
            Assert.Equal(["Bras", "Bras Restaurant"], actual["Michel Bras"]);
            Assert.Equal(["Michel Bras", "Bras Restaurant"], actual["Bras"]);
            Assert.Equal(["Michel Bras", "Bras"], actual["Bras Restaurant"]);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
