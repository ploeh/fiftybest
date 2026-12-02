using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace Ploeh.FiftyBest;

public sealed class AliasDictionary(
    IReadOnlyDictionary<string, IReadOnlyCollection<string>> dict) :
    IReadOnlyDictionary<string, IReadOnlyCollection<string>>
{
    public static AliasDictionary Parse(IReadOnlyCollection<string> lines)
    {
        var dict = new Dictionary<string, IReadOnlyCollection<string>>();

        foreach (var line in lines)
            AddLine(dict, line);

        return new AliasDictionary(dict);
    }

    private const StringSplitOptions splitOptions =
        StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries;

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

    public static AliasDictionary Load(string fileName)
    {
        var lines = File.ReadAllLines(fileName);
        return Parse(lines);
    }

    public static AliasDictionary Empty { get; } =
        new AliasDictionary(new Dictionary<string, IReadOnlyCollection<string>>());

    public IEnumerable<string> Keys => dict.Keys;

    public IEnumerable<IReadOnlyCollection<string>> Values => dict.Values;

    public int Count => dict.Count;

    public IReadOnlyCollection<string> this[string key] => dict[key];

    public bool ContainsKey(string key)
    {
        return dict.ContainsKey(key);
    }

    public bool TryGetValue(
        string key,
        [MaybeNullWhen(false)] out IReadOnlyCollection<string> value)
    {
        return dict.TryGetValue(key, out value);
    }

    public IEnumerator<KeyValuePair<string, IReadOnlyCollection<string>>> GetEnumerator()
    {
        return dict.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return ((IEnumerable)dict).GetEnumerator();
    }
}