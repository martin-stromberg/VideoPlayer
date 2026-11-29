using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace VideoWebPlayer.Data.Configurations
{
    /// <summary>
    /// EF Core configuration for <see cref="MovieCollection"/>.
    /// </summary>
    public sealed class MovieCollectionConfiguration : IEntityTypeConfiguration<MovieCollection>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<MovieCollection> builder)
        {
            // NFO-Datumsfelder ohne UTC-Semantik: Opt-out aus der zentralen UTC-Konvention.
            builder.Property(c => c.ReleaseDate).HasConversion((ValueConverter?)null);
            builder.Property(c => c.PremieredAt).HasConversion((ValueConverter?)null);
            builder.Property(c => c.EndedAt).HasConversion((ValueConverter?)null);
        }
    }
}
