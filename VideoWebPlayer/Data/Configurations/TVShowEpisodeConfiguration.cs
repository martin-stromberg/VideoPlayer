using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace VideoWebPlayer.Data.Configurations
{
    /// <summary>
    /// EF Core configuration for <see cref="TVShowEpisode"/>.
    /// </summary>
    public sealed class TVShowEpisodeConfiguration : IEntityTypeConfiguration<TVShowEpisode>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<TVShowEpisode> builder)
        {
            builder.Ignore(e => e.MediaItems);

            builder
                .HasOne(e => e.TVShowSeason)
                .WithMany(s => s.Episodes)
                .HasForeignKey(e => e.TVShowSeasonId);

            builder
                .HasOne(e => e.GeneratedBackgroundPicture)
                .WithMany()
                .HasForeignKey(e => e.GeneratedBackgroundPictureId);

            // NFO-Datumsfelder ohne UTC-Semantik: Opt-out aus der zentralen UTC-Konvention.
            builder.Property(e => e.ReleaseDate).HasConversion((ValueConverter?)null);
            builder.Property(e => e.PremieredAt).HasConversion((ValueConverter?)null);
            builder.Property(e => e.EndedAt).HasConversion((ValueConverter?)null);
        }
    }
}
