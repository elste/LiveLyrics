namespace LiveLyrics.Application.Abstractions;

public sealed record MpdPlaylist(string Name, DateTimeOffset? LastModified);
