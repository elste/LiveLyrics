using LiveLyrics.Application.Abstractions;
using LiveLyrics.Mpd;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<MpdOptions>(builder.Configuration.GetSection("Mpd"));

builder.Services.AddSingleton<IMpdClient, MpdClient>();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/api/mpd/status", async (IMpdClient mpdClient, CancellationToken cancellationToken) =>
{
    try
    {
        var status = await mpdClient.GetStatusAsync(cancellationToken);
        return Results.Ok(status);
    }
    catch (MpdConnectionException exception)
    {
        return Results.Problem(
            title: "MPD non raggiungibile",
            detail: exception.Message,
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }
    catch (MpdCommandException exception)
    {
        return Results.Problem(
            title: "Comando MPD rifiutato",
            detail: exception.Message,
            statusCode: StatusCodes.Status502BadGateway);
    }
});

app.MapGet("/api/mpd/playlists", async (IMpdClient mpdClient, CancellationToken cancellationToken) =>
{
    try
    {
        var playlists = await mpdClient.GetPlaylistsAsync(cancellationToken);
        return Results.Ok(playlists);
    }
    catch (MpdConnectionException exception)
    {
        return Results.Problem(
            title: "MPD non raggiungibile",
            detail: exception.Message,
            statusCode: StatusCodes.Status503ServiceUnavailable);
    }
    catch (MpdCommandException exception)
    {
        return Results.Problem(
            title: "Comando MPD rifiutato",
            detail: exception.Message,
            statusCode: StatusCodes.Status502BadGateway);
    }
});

app.Run();
