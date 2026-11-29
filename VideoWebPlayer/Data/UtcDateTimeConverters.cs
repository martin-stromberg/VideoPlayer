using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace VideoWebPlayer.Data
{
    /// <summary>
    /// Zentraler UTC-Konverter fuer nicht-nullable <see cref="DateTime"/>-Spalten.
    /// SQLite speichert DateTime als Text ohne Kind-Information, EF wuerde also
    /// <see cref="DateTimeKind.Unspecified"/> materialisieren — mehrdeutig fuer
    /// Verbraucher, die das Kind auswerten (DateTimeOffset-Konstruktion,
    /// ToUniversalTime(), Serialisierung), obwohl die Werte vertraglich UTC sind.
    /// Die Leseseite deklariert sie UTC; die Schreibseite bleibt Identitaet,
    /// sodass Speicherformat und Bestandsdaten unveraendert bleiben.
    /// Registriert ueber <c>Properties&lt;DateTime&gt;().HaveConversion&lt;UtcDateTimeConverter&gt;()</c>
    /// in <see cref="ApplicationDbContext.ConfigureConventions"/>.
    /// </summary>
    public sealed class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
    {
        /// <summary>
        /// Erstellt den Konverter (parameterlos, fuer <c>HaveConversion&lt;T&gt;()</c>).
        /// </summary>
        public UtcDateTimeConverter()
            : base(v => v, v => DateTime.SpecifyKind(v, DateTimeKind.Utc))
        {
        }
    }

    /// <summary>
    /// Nullable Variante von <see cref="UtcDateTimeConverter"/> fuer
    /// <see cref="DateTime"/>?-Spalten — EF Core wendet einen
    /// <c>ValueConverter&lt;DateTime, DateTime&gt;</c> nicht auf nullable Properties an.
    /// EF uebergibt <see langword="null"/> nie an Konverter; die Implementierung ist
    /// trotzdem null-sicher.
    /// </summary>
    public sealed class UtcNullableDateTimeConverter : ValueConverter<DateTime?, DateTime?>
    {
        /// <summary>
        /// Erstellt den Konverter (parameterlos, fuer <c>HaveConversion&lt;T&gt;()</c>).
        /// </summary>
        public UtcNullableDateTimeConverter()
            : base(v => v, v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc) : v)
        {
        }
    }
}
