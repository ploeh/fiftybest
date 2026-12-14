using System.Globalization;

namespace Ploeh.FiftyBest;

public sealed class FiftyBestData
{
    private readonly IReadOnlyDictionary<RestaurantId, CityId> locationAliases;

    public IReadOnlyDictionary<ushort, IReadOnlyCollection<FiftyBestEntry>> EntriesByYear { get; }
    public IReadOnlyDictionary<RestaurantId, IReadOnlyCollection<Ranking>> Restaurants { get; }
    public IReadOnlyDictionary<CityId, IReadOnlyCollection<Restaurant>> Cities { get; }
    public IReadOnlyDictionary<string, IReadOnlyCollection<string>> Countries { get; }

    public FiftyBestData(
        IReadOnlyDictionary<ushort, IReadOnlyCollection<FiftyBestEntry>> entriesByYear)
        : this(entriesByYear, new Dictionary<RestaurantId, CityId>())
    {
    }

    private FiftyBestData(
        IReadOnlyDictionary<ushort, IReadOnlyCollection<FiftyBestEntry>> entriesByYear,
        IReadOnlyDictionary<RestaurantId, CityId> locationAliases)
    {
        EntriesByYear = entriesByYear;
        this.locationAliases = locationAliases;

        var rs =
            from kvp in entriesByYear
            let year = kvp.Key
            from entry in kvp.Value
            let k = ResolveLocation(new RestaurantId(
                new CityId(entry.Country, entry.City),
                entry.Name))
            let r = new Ranking(year, entry.Rank)
            group r by k into g
            select KeyValuePair.Create(
                g.Key,
                g.OrderBy(t => t.Year).ReadOnly());
        Restaurants = rs.ToDictionary();

        var cts =
            from kvp in Restaurants
            from ranking in kvp.Value
            let k = kvp.Key.City
            let v = new Restaurant(kvp.Key.Name, kvp.Value)
            group v by k into g
            orderby g.Key.Name
            select KeyValuePair.Create(
                g.Key,
                g.OrderBy(r => r.Name.Name).ReadOnly());
        Cities = cts.ToDictionary();

        var cos =
            from k in Cities.Keys.Distinct()
            group k.Name by k.Country into g
            orderby g.Key
            select KeyValuePair.Create(g.Key, g.Order().ReadOnly());
        Countries = cos.ToDictionary();
    }

    internal RestaurantId ResolveLocation(RestaurantId restaurant) =>
        locationAliases.TryGetValue(restaurant, out var city)
            ? restaurant with { City = city }
            : restaurant;

    internal CityId ResolveCity(CityId city)
    {
        // An existing city always wins over a location label used by one restaurant.
        if (Cities.ContainsKey(city))
            return city;

        var destinations = locationAliases
            .Where(pair => pair.Key.City == city &&
                Restaurants.ContainsKey(pair.Key with { City = pair.Value }))
            .Select(pair => pair.Value)
            .Distinct()
            .Take(2)
            .ToArray();
        return destinations is [var destination] ? destination : city;
    }

    public static FiftyBestData Parse(
        IReadOnlyCollection<(ushort Year, IReadOnlyCollection<string> Lines)> input) =>
        new(ParseEntries(input));

    private static Dictionary<ushort, IReadOnlyCollection<FiftyBestEntry>> ParseEntries(
        IReadOnlyCollection<(ushort Year, IReadOnlyCollection<string> Lines)> input)
    {
        return input
            .Select(t => KeyValuePair.Create(
                t.Year,
                t.Lines.Select(FiftyBestEntry.Parse).ReadOnly()))
            .ToDictionary();
    }

    public static FiftyBestData Load(string path)
    {
        var fileNames = Directory.GetFiles(path, "*.csv");
        var input = fileNames
            .Select(fileName => (
                ushort.Parse(
                    Path.GetFileNameWithoutExtension(fileName),
                    CultureInfo.InvariantCulture),
                File.ReadAllLines(fileName).ReadOnly()))
            .ReadOnly();
        var aliasesPath = Path.Combine(path, "location-aliases.txt");
        var aliases = new Dictionary<RestaurantId, CityId>();
        if (File.Exists(aliasesPath))
            foreach (var line in File.ReadLines(aliasesPath))
            {
                var parts = line.Split(',', StringSplitOptions.TrimEntries);
                if (parts is not [var country, var restaurant, var original, var canonical] ||
                    parts.Any(string.IsNullOrEmpty))
                    throw new FormatException($"Invalid restaurant location alias: {line}");

                var id = new RestaurantId(new CityId(country, original), new RestaurantName(restaurant));
                aliases.Add(id, new CityId(country, canonical));
            }
        return new FiftyBestData(ParseEntries(input), aliases);
    }
}
