using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace VideoWebPlayer.Data.Configurations
{
    /// <summary>
    /// EF Core configuration for <see cref="TVShowSeason"/>.
    /// </summary>
    public sealed class TVShowSeasonConfiguration : IEntityTypeConfiguration<TVShowSeason>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<TVShowSeason> builder)
        {
            builder
                .HasOne(s => s.TVShow)
                .WithMany(t => t.Seasons)
                .HasForeignKey(s => s.TVShowId);

            // NFO-Datumsfelder ohne UTC-Semantik: Opt-out aus der zentralen UTC-Konvention.
            builder.Property(s => s.ReleaseDate).HasConversion((ValueConverter?)null);
            builder.Property(s => s.PremieredAt).HasConversion((ValueConverter?)null);
            builder.Property(s => s.EndedAt).HasConversion((ValueConverter?)null);
        }
    }
}
