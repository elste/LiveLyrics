using LiveLyrics.Mpd;

namespace LiveLyrics.Mpd.Tests;

public sealed class MpdResponseParserTests
{

    [Fact]
    public void Parse_PreservesRepeatedKeys()
    {
        var lines = new[]
        {
            "playlist: Rock",
            "Last-Modified: 2026-12-13T10:00:00Z",
            "playlist: Jazz",
            "Last-Modified: 2026-12-13T11:00:00Z"
        };

        var result = MpdResponseParser.Parse(lines);

        Assert.Equal(
            ["Rock", "Jazz"],
            result.GetValues("playlist"));
    }


    [Fact]
    public void Parse_ReturnsKeyValuePairs()
    {
        var lines = new[]
        {
            "state: play",
            "volume: 80",
            "elapsed: 12.5"
        };

        var result = MpdResponseParser.Parse(lines);


        Assert.Equal("play", result.GetString("state"));
        Assert.Equal(80, result.GetInt("volume"));
        Assert.Equal(12.5, result.GetDouble("elapsed"));
    }

    [Fact]
    public void Parse_IgnoresInvalidLines()
    {
        var lines = new[]
        {
            "state: play",
            "invalid line",
            "volume: 80"
        };

        var result = MpdResponseParser.Parse(lines);

        Assert.Equal("play", result.GetString("state"));
           Assert.Equal(80, result.GetInt("volume"));
           Assert.Null(result.GetString("invalid line"));
    }

    [Fact]
    public void Parse_IsCaseInsensitive()
    {
        var lines = new[]
        {
            "State: play"
        };

        var result = MpdResponseParser.Parse(lines);

        Assert.Equal("play", result.GetString("state"));
        Assert.Equal("play", result.GetString("STATE"));
    }
}
