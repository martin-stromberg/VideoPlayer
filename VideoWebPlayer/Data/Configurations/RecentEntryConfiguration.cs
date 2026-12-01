using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace VideoWebPlayer.Data.Configurations
{
    /// <summary>
    /// EF Core configuration for <see cref="RecentEntry"/>.
    /// </summary>
    public sealed class RecentEntryConfiguration : IEntityTypeConfiguration<RecentEntry>
    {
        /// <inheritdoc />
        public void Configure(EntityTypeBuilder<RecentEntry> builder)
        {
            // Hybrid-Spalte ohne UTC-Semantik (NFO-Datum oder UTC-Zeitstempel je nach Quelle):
            // Opt-out aus der zentralen UTC-Konvention.
            builder.Property(r => r.PublishedAt).HasConversion((ValueConverter?)null);
        }
    }
}
