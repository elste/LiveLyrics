namespace LiveLyrics.Mpd;

internal static class MpdResponseParser
{
    public static MpdResponse Parse(IEnumerable<string> lines)
    {
        var result = new List<MpdResponseItem>();

        foreach (var line in lines)
        {
            var separatorIndex = line.IndexOf(':');

            if (separatorIndex <= 0)
            {
                continue;
            }

            var key = line[..separatorIndex];
            var value = line[(separatorIndex + 1)..].TrimStart();

            result.Add(new MpdResponseItem(key, value));
        }

        return new MpdResponse(result);
    }
}
