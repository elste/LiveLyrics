using LiveLyrics.Domain.Entities;

namespace LiveLyrics.Domain.Tests.Entities;

public sealed class LiveEventTests
{
    [Fact]
    public void Create_CreatesDraftEvent()
    {
        var liveEvent = LiveEvent.Create("Concerto di dicembre");

        Assert.NotEqual(Guid.Empty, liveEvent.Id);
        Assert.Equal("Concerto di dicembre", liveEvent.Name);
        Assert.Equal(LiveEventStatus.Draft, liveEvent.Status);
    }

    [Fact]
    public void Create_RejectsEmptyName()
    {
        Assert.Throws<ArgumentException>(
            () => LiveEvent.Create(" "));
    }
}
