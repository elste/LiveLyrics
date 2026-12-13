namespace LiveLyrics.Application.Abstractions;

public interface IMpdClient
{
    Task<MpdPlaybackStatus> GetStatusAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MpdPlaylist>> GetPlaylistsAsync(CancellationToken cancellationToken = default);
}
