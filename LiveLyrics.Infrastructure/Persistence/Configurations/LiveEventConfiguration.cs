using LiveLyrics.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LiveLyrics.Infrastructure.Persistence.Configurations;

public sealed class LiveEventConfiguration : IEntityTypeConfiguration<LiveEvent>
{
    public void Configure(EntityTypeBuilder<LiveEvent> builder)
    {
        builder.ToTable("LiveEvents");

        builder.HasKey(liveEvent => liveEvent.Id);

        builder.Property(liveEvent => liveEvent.Id)
            .ValueGeneratedNever();

        builder.Property(liveEvent => liveEvent.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(liveEvent => liveEvent.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30);
    }
}
