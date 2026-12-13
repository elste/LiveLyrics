namespace LiveLyrics.Mpd;

internal static class MpdCommandFormatter
{
    public static string Quote(string value)
    {
        var escaped = value
            .Replace("\\", "\\\\")
            .Replace("\"", "\\\"");

        return $"\"{escaped}\"";
    }
}
