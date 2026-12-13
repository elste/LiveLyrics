using System.Net.Sockets;

namespace LiveLyrics.Mpd;

internal sealed class MpdConnection : IAsyncDisposable
{
    private readonly TcpClient _client;
    private readonly StreamReader _reader;
    private readonly StreamWriter _writer;

    private MpdConnection(TcpClient client, StreamReader reader, StreamWriter writer)
    {
        _client = client;
        _reader = reader;
        _writer = writer;
    }

    public StreamReader Reader => _reader;
    public StreamWriter Writer => _writer;

    public static async Task<MpdConnection> OpenAsync(MpdOptions options, CancellationToken cancellationToken)
    {
        var client = new TcpClient();

        try
        {
            await client.ConnectAsync(options.Host, options.Port, cancellationToken);

            var stream = client.GetStream();
            var reader = new StreamReader(stream);
            var writer = new StreamWriter(stream) { AutoFlush = true, NewLine = "\n" };

            var greeting = await reader.ReadLineAsync(cancellationToken);

            if (greeting is null || !greeting.StartsWith("OK MPD", StringComparison.Ordinal))
            {
                throw new InvalidOperationException($"Risposta iniziale MPD non valida: {greeting}");
            }

            return new MpdConnection(client, reader, writer);
        }
        catch (SocketException exception)
        {
            client.Dispose();
            throw new MpdConnectionException($"Impossibile connettersi a MPD su {options.Host}:{options.Port}.", exception);
        }
        catch
        {
            client.Dispose();
            throw;
        }
    }

    public ValueTask DisposeAsync()
    {
        _writer.Dispose();
        _reader.Dispose();
        _client.Dispose();

        return ValueTask.CompletedTask;
    }
}
