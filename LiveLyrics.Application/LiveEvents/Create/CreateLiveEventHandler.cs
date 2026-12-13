using LiveLyrics.Application.Abstractions;
using LiveLyrics.Domain.Entities;

namespace LiveLyrics.Application.LiveEvents.Create;

public sealed class CreateLiveEventHandler(ILiveEventRepository repository)
{
    public async Task<CreateLiveEventResult> HandleAsync(CreateLiveEventCommand command, CancellationToken cancellationToken = default)
    {
        var liveEvent = LiveEvent.Create(command.Name);

        await repository.AddAsync(liveEvent, cancellationToken);

        return new CreateLiveEventResult(liveEvent.Id, liveEvent.Name, liveEvent.Status);
    }
}
