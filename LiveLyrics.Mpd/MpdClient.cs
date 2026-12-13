using System.Globalization;
using System.Net.Sockets;
using LiveLyrics.Application.Abstractions;
using Microsoft.Extensions.Options;
namespace LiveLyrics.Mpd;

public sealed class MpdClient(IOptions<MpdOptions> options) : IMpdClient
{
    private readonly MpdOptions _options = options.Value;
    public async Task<MpdPlaybackStatus> GetStatusAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await MpdConnection.OpenAsync(_options, cancellationToken);

        var status = await ExecuteCommandAsync("status", connection.Reader, connection.Writer, cancellationToken);
        var currentSong = await ExecuteCommandAsync("currentsong", connection.Reader, connection.Writer, cancellationToken);

        return new MpdPlaybackStatus(
            State: status.GetString("state") ?? "unknown",
            Volume: status.GetInt("volume"),
            ElapsedSeconds: status.GetDouble("elapsed"),
            DurationSeconds: status.GetDouble("duration"),
            SongId: currentSong.GetInt("Id"),
            SongUri: currentSong.GetString("file"));
    }

    private static async Task<MpdResponse> ExecuteCommandAsync(string command, StreamReader reader, StreamWriter writer, CancellationToken cancellationToken)
    {
        await writer.WriteLineAsync(command);

        var lines = new List<string>();

        while (true)
        {
            var line = await reader.ReadLineAsync(cancellationToken);

            if (line is null)
            {
                throw new IOException("La connessione MPD è stata chiusa.");
            }

            if (line == "OK")
            {
                return MpdResponseParser.Parse(lines);
            }

            if (line.StartsWith("ACK", StringComparison.Ordinal))
            {
                throw new MpdCommandException(command, $"MPD ha rifiutato il comando '{command}': {line}");
            }

            lines.Add(line);
        }
    }

    public async Task<IReadOnlyList<MpdPlaylist>> GetPlaylistsAsync(CancellationToken cancellationToken = default)
    {
        await using var connection = await MpdConnection.OpenAsync(_options, cancellationToken);

        var response = await ExecuteCommandAsync("listplaylists", connection.Reader, connection.Writer, cancellationToken);

        return ParsePlaylists(response);
    }

    private static IReadOnlyList<MpdPlaylist> ParsePlaylists(MpdResponse response)
    {
        var result = new List<MpdPlaylist>();

        string? name = null;
        DateTimeOffset? lastModified = null;

        foreach (var item in response.Items)
        {
            if (string.Equals(item.Key, "playlist", StringComparison.OrdinalIgnoreCase))
            {
                if (name is not null)
                {
                    result.Add(new MpdPlaylist(name, lastModified));
                }

                name = item.Value;
                lastModified = null;
                continue;
            }

            if (string.Equals(item.Key, "Last-Modified", StringComparison.OrdinalIgnoreCase) &&
                DateTimeOffset.TryParse(item.Value, out var parsedDate))
            {
                lastModified = parsedDate;
            }
        }

        if (name is not null)
        {
            result.Add(new MpdPlaylist(name, lastModified));
        }

        return result;
    }
}
