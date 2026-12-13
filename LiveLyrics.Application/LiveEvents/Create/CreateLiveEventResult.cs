using LiveLyrics.Domain.Entities;

namespace LiveLyrics.Application.LiveEvents.Create;

public sealed record CreateLiveEventResult(Guid Id, string Name, LiveEventStatus Status);
