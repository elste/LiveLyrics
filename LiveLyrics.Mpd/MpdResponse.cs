using System.Globalization;

namespace LiveLyrics.Mpd;

internal sealed class MpdResponse(IReadOnlyList<MpdResponseItem> items)
{
    public IReadOnlyList<MpdResponseItem> Items { get; } = items;

    public string? GetString(string key)
    {
        return Items.FirstOrDefault(item => string.Equals(item.Key, key, StringComparison.OrdinalIgnoreCase))?.Value;
    }

    public IReadOnlyList<string> GetValues(string key)
    {
        return Items
            .Where(item => string.Equals(item.Key, key, StringComparison.OrdinalIgnoreCase))
            .Select(item => item.Value)
            .ToArray();
    }

    public int? GetInt(string key)
    {
        return int.TryParse(GetString(key), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) ? result : null;
    }

    public double? GetDouble(string key)
    {
        return double.TryParse(GetString(key), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) ? result : null;
    }
}
