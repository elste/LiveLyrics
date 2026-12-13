using System.Net;
using System.Net.Sockets;
using LiveLyrics.Application.Abstractions;
using LiveLyrics.Mpd;
using Microsoft.Extensions.Options;

namespace LiveLyrics.Application.Tests;

public sealed class MpdClientTests
{
    [Fact]
    public async Task GetStatusAsync_WhenMpdIsUnavailable_ThrowsConnectionException()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();

        var port = ((IPEndPoint)listener.LocalEndpoint).Port;

        listener.Stop();

        var options = Options.Create(new MpdOptions
        {
            Host = "127.0.0.1",
            Port = port
        });

        var client = new MpdClient(options);

        await Assert.ThrowsAsync<MpdConnectionException>(
            () => client.GetStatusAsync());
    }


    [Fact]
    public async Task GetStatusAsync_ReturnsPlaybackStatus()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();

        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        var serverTask = RunFakeMpdAsync(listener);

        var options = Options.Create(new MpdOptions { Host = "127.0.0.1", Port = port });
        var client = new MpdClient(options);

        var result = await client.GetStatusAsync();

        listener.Stop();
        await serverTask;

        Assert.Equal("play", result.State);
        Assert.Equal(80, result.Volume);
        Assert.Equal(12.5, result.ElapsedSeconds);
        Assert.Equal(210, result.DurationSeconds);
        Assert.Equal(42, result.SongId);
        Assert.Equal("Music/song.flac", result.SongUri);
    }

    [Fact]
    public async Task GetStatusAsync_WhenMpdRejectsCommand_ThrowsCommandException()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();

        var port = ((IPEndPoint)listener.LocalEndpoint).Port;
        var serverTask = RunFakeMpdWithAckAsync(listener);

        var options = Options.Create(new MpdOptions
        {
            Host = "127.0.0.1",
            Port = port
        });

        var client = new MpdClient(options);

        var exception = await Assert.ThrowsAsync<MpdCommandException>(
            () => client.GetStatusAsync());

        listener.Stop();
        await serverTask;

        Assert.Equal("status", exception.Command);
    }

    private static async Task RunFakeMpdWithAckAsync(TcpListener listener)
    {
        using var client = await listener.AcceptTcpClientAsync();
        await using var stream = client.GetStream();
        using var reader = new StreamReader(stream);
        using var writer = new StreamWriter(stream) { AutoFlush = true, NewLine = "\n" };

        await writer.WriteLineAsync("OK MPD 0.25");

        Assert.Equal("status", await reader.ReadLineAsync());

        await writer.WriteLineAsync(
            "ACK [5@0] {status} unknown command");
    }

    private static async Task RunFakeMpdAsync(TcpListener listener)
    {
        using var client = await listener.AcceptTcpClientAsync();
        await using var stream = client.GetStream();
        using var reader = new StreamReader(stream);
        using var writer = new StreamWriter(stream) { AutoFlush = true, NewLine = "\n" };

        await writer.WriteLineAsync("OK MPD 0.25");

        Assert.Equal("status", await reader.ReadLineAsync());

        await writer.WriteLineAsync("state: play");
        await writer.WriteLineAsync("volume: 80");
        await writer.WriteLineAsync("elapsed: 12.5");
        await writer.WriteLineAsync("duration: 210");
        await writer.WriteLineAsync("OK");

        Assert.Equal("currentsong", await reader.ReadLineAsync());

        await writer.WriteLineAsync("file: Music/song.flac");
        await writer.WriteLineAsync("Id: 42");
        await writer.WriteLineAsync("OK");
    }
}
