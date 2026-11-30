using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace VideoWebPlayer.Data.Configurations
{
    /// <summary>
    /// EF Core configuration for <see cref="Genre"/>.
    /// </summary>
    public sealed class GenreConfiguration : IEntityTypeConfiguration<Genre>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<Genre> builder)
        {
            // Reines Datumsfenster ohne UTC-Semantik: Opt-out aus der zentralen UTC-Konvention.
            builder.Property(g => g.StartDate).HasConversion((ValueConverter?)null);
            builder.Property(g => g.EndDate).HasConversion((ValueConverter?)null);
        }
    }
}
