using LiveLyrics.Application.Abstractions;
using LiveLyrics.Application.LiveEvents.Create;
using LiveLyrics.Contracts.LiveEvents;
using LiveLyrics.Infrastructure.Persistence;
using LiveLyrics.Infrastructure.Persistence.Repositories;
using LiveLyrics.Mpd;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<MpdOptions>(builder.Configuration.GetSection("Mpd"));

builder.Services.AddSingleton<IMpdClient, MpdClient>();

builder.Services.AddDbContext<LiveLyricsDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("LiveLyrics")));

builder.Services.AddScoped<ILiveEventRepository, LiveEventRepository>();

builder.Services.AddScoped<CreateLiveEventHandler>();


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

app.MapPost("/api/live-events", async (CreateLiveEventRequest request, CreateLiveEventHandler handler, CancellationToken cancellationToken) =>
{
    var command = new CreateLiveEventCommand(request.Name);
    var result = await handler.HandleAsync(command, cancellationToken);

    var response = new CreateLiveEventResponse(
        result.Id,
        result.Name,
        result.Status.ToString());

    return Results.Created($"/api/live-events/{result.Id}", response);
});


app.Run();
