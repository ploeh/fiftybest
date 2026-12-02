namespace Ploeh.FiftyBest;

public static class Aliases
{
    public static IReadOnlyDictionary<string, IReadOnlyCollection<string>> Parse(
        IReadOnlyCollection<string> lines)
    {
        var dict = new Dictionary<string, IReadOnlyCollection<string>>();

        foreach (var line in lines)
            AddLine(dict, line);

        return dict;
    }

    private const StringSplitOptions splitOptions = StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries;

    private static void AddLine(
        Dictionary<string, IReadOnlyCollection<string>> dict,
        string line)
    {
        var names = line.Split(',', splitOptions).ToHashSet();
        foreach (var name in names)
        {
            var aliases = names.Except([name]).ToList();
            dict[name] = aliases;
        }
    }
}