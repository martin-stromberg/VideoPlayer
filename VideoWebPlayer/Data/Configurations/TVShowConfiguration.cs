using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace VideoWebPlayer.Data.Configurations
{
    /// <summary>
    /// EF Core configuration for <see cref="TVShow"/>.
    /// </summary>
    public sealed class TVShowConfiguration : IEntityTypeConfiguration<TVShow>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<TVShow> builder)
        {
            // NFO-Datumsfelder ohne UTC-Semantik: Opt-out aus der zentralen UTC-Konvention.
            builder.Property(t => t.ReleaseDate).HasConversion((ValueConverter?)null);
            builder.Property(t => t.PremieredAt).HasConversion((ValueConverter?)null);
            builder.Property(t => t.EndedAt).HasConversion((ValueConverter?)null);
        }
    }
}
