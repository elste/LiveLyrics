namespace LiveLyrics.Application.Abstractions;

public sealed record MpdPlaybackStatus(
    string State,
    int? Volume,
    double? ElapsedSeconds,
    double? DurationSeconds,
    int? SongId,
    string? SongUri);
