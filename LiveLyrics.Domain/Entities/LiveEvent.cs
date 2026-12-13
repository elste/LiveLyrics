namespace LiveLyrics.Domain.Entities;

public sealed class LiveEvent
{
    private LiveEvent()
    {
    }

    private LiveEvent(Guid id, string name)
    {
        Id = id;
        Name = name;
        Status = LiveEventStatus.Draft;
    }

    public Guid Id { get; private set; }

    public string Name { get; private set; } = null!;

    public LiveEventStatus Status { get; private set; }

    public static LiveEvent Create(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return new LiveEvent(Guid.NewGuid(), name.Trim());
    }
}
