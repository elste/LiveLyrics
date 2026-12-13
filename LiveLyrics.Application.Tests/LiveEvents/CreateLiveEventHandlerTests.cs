using LiveLyrics.Application.Abstractions;
using LiveLyrics.Application.LiveEvents.Create;
using LiveLyrics.Domain.Entities;

namespace LiveLyrics.Application.Tests.LiveEvents;

public sealed class CreateLiveEventHandlerTests
{
    [Fact]
    public async Task HandleAsync_CreatesAndStoresLiveEvent()
    {
        var repository = new FakeLiveEventRepository();
        var handler = new CreateLiveEventHandler(repository);

        var result = await handler.HandleAsync(
            new CreateLiveEventCommand("Concerto di dicembre"));

        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal("Concerto di dicembre", result.Name);
        Assert.Equal(LiveEventStatus.Draft, result.Status);
        Assert.NotNull(repository.SavedEvent);
    }

    private sealed class FakeLiveEventRepository : ILiveEventRepository
    {
        public LiveEvent? SavedEvent { get; private set; }

        public Task AddAsync(LiveEvent liveEvent, CancellationToken cancellationToken = default)
        {
            SavedEvent = liveEvent;
            return Task.CompletedTask;
        }
    }
}
