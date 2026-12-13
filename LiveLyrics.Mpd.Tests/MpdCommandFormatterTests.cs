using LiveLyrics.Mpd;

namespace LiveLyrics.Mpd.Tests;

public sealed class MpdCommandFormatterTests
{
    [Fact]
    public void Quote_QuotesValue()
    {
        var result = MpdCommandFormatter.Quote("Test Playlist");

        Assert.Equal("\"Test Playlist\"", result);
    }

    [Fact]
    public void Quote_EscapesQuotes()
    {
        var result = MpdCommandFormatter.Quote("Live \"Acoustic\"");

        Assert.Equal("\"Live \\\"Acoustic\\\"\"", result);
    }

    [Fact]
    public void Quote_EscapesBackslashes()
    {
        var result = MpdCommandFormatter.Quote(@"Music\Live");

        Assert.Equal("\"Music\\\\Live\"", result);
    }
}
