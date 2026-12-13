using LiveLyrics.Domain.Entities;

namespace LiveLyrics.Application.Abstractions;

public interface ILiveEventRepository
{
    Task AddAsync(LiveEvent liveEvent, CancellationToken cancellationToken = default);
}
