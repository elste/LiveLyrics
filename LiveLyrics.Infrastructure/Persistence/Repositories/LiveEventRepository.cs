using LiveLyrics.Application.Abstractions;
using LiveLyrics.Domain.Entities;
using LiveLyrics.Infrastructure.Persistence;

namespace LiveLyrics.Infrastructure.Persistence.Repositories;

public sealed class LiveEventRepository(LiveLyricsDbContext dbContext) : ILiveEventRepository
{
    public async Task AddAsync(LiveEvent liveEvent, CancellationToken cancellationToken = default)
    {
        await dbContext.LiveEvents.AddAsync(liveEvent, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
