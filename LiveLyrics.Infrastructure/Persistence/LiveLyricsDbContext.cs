using LiveLyrics.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LiveLyrics.Infrastructure.Persistence;

public sealed class LiveLyricsDbContext(DbContextOptions<LiveLyricsDbContext> options) : DbContext(options)
{
    public DbSet<LiveEvent> LiveEvents => Set<LiveEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LiveLyricsDbContext).Assembly);
    }
}
