using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace VideoWebPlayer.Data.Configurations
{
    /// <summary>
    /// EF Core configuration for <see cref="Movie"/>.
    /// </summary>
    public sealed class MovieConfiguration : IEntityTypeConfiguration<Movie>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<Movie> builder)
        {
            builder.Ignore(m => m.MediaItems);

            builder
                .HasOne(m => m.MovieCollection)
                .WithMany(mc => mc.Movies)
                .HasForeignKey(m => m.MovieCollectionId);

            // NFO-Datumsfelder ohne UTC-Semantik: Opt-out aus der zentralen UTC-Konvention.
            builder.Property(m => m.ReleaseDate).HasConversion((ValueConverter?)null);
            builder.Property(m => m.PremieredAt).HasConversion((ValueConverter?)null);
            builder.Property(m => m.EndedAt).HasConversion((ValueConverter?)null);
        }
    }
}
