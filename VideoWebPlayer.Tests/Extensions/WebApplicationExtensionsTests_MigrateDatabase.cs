using System.Collections.Concurrent;
using Microsoft.AspNetCore.Builder;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using VideoWebPlayer.Data;
using VideoWebPlayer.Extensions;
using VideoWebPlayer.Services;
using Xunit;

namespace VideoWebPlayer.Tests.Extensions;

/// <summary>
/// Persistence end-to-end proof for the real application-start migration path: a database on the
/// predecessor migration is opened through <see cref="WebApplicationExtensions.MigrateDatabase"/> itself,
/// the pending migration is applied, existing rows survive and EF emits no model-warning events.
/// </summary>
public sealed class WebApplicationExtensionsTests_MigrateDatabase
{
    private const string PredecessorMigration = "20261028185914_AddProgramRuleValidity";
    private const string LatestMigration = "20261108204836_AddSetupTvSenderOnAir";

    [Fact]
    public async Task MigrateDatabase_PreMigrationDatabase_AppliesPendingMigrationPreservesDataAndLogsNoModelWarning()
    {
        var ct = TestContext.Current.CancellationToken;
        var connectionString = "Data Source=file:start-migration-predecessor?mode=memory&cache=shared";
        await using var keeperConnection = new SqliteConnection(connectionString);
        await keeperConnection.OpenAsync(ct);

        var initialOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connectionString)
            .Options;
        long channelId;
        long ruleId;
        await using (var initialDb = new ApplicationDbContext(initialOptions, new EventManager()))
        {
            var migrator = initialDb.Database.GetService<IMigrator>();
            await migrator.MigrateAsync(PredecessorMigration, ct);

            await initialDb.Database.ExecuteSqlRawAsync(
                "INSERT INTO \"Setups\" (\"DataVersion\", \"ApplicationTitle\", \"TvSenderEnabled\") VALUES (1, 'Altbestand', 1)", ct);

            var channel = new TVChannel
            {
                Name = "Bestandssender",
                CreatedAt = new DateTime(2026, 10, 28, 10, 0, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 10, 28, 10, 1, 0, DateTimeKind.Utc)
            };
            initialDb.TVChannels.Add(channel);
            await initialDb.SaveChangesAsync(ct);
            channelId = channel.Id;

            var rule = new ProgramRule
            {
                TVChannelId = channel.Id,
                Name = "Bestandsregel",
                RuleType = ProgramRuleType.SeriesFixedTime,
                Recurrence = ProgramRuleRecurrence.Weekly,
                DayOfWeek = DayOfWeek.Tuesday,
                TimeOfDay = new TimeOnly(21, 22),
                EpisodeCount = 2,
                MaterialType = ProgramRuleMaterialType.TVShow,
                MaterialId = 456,
                PlaceholderGrace = TimeSpan.FromMinutes(17),
                Priority = 8,
                IsActive = true,
                ValidityMode = ProgramRuleValidityMode.OneTime,
                ValidFrom = new DateOnly(2026, 11, 1),
                ValidTo = new DateOnly(2026, 11, 30),
                CreatedAt = new DateTime(2026, 10, 28, 10, 2, 0, DateTimeKind.Utc),
                UpdatedAt = new DateTime(2026, 10, 28, 10, 3, 0, DateTimeKind.Utc)
            };
            initialDb.ProgramRules.Add(rule);
            await initialDb.SaveChangesAsync(ct);
            ruleId = rule.Id;
        }

        var loggerProvider = new RecordingLoggerProvider();
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            Args = [],
            EnvironmentName = "Testing"
        });
        builder.Services.AddSingleton<EventManager>();
        builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlite(connectionString));
        builder.Services.AddSingleton<ILoggerProvider>(loggerProvider);
        await using var app = builder.Build();

        app.MigrateDatabase();

        var migrationIds = new List<string>();
        await using (var command = keeperConnection.CreateCommand())
        {
            command.CommandText = "SELECT \"MigrationId\" FROM \"__EFMigrationsHistory\" ORDER BY \"MigrationId\"";
            await using var reader = await command.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
                migrationIds.Add(reader.GetString(0));
        }

        Assert.Contains(LatestMigration, migrationIds);

        var verifyOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connectionString)
            .Options;
        await using var verifyDb = new ApplicationDbContext(verifyOptions, new EventManager());
        var setup = await verifyDb.Setups.AsNoTracking().SingleAsync(ct);
        Assert.Equal("Altbestand", setup.ApplicationTitle);
        Assert.True(setup.TvSenderEnabled);
        Assert.True(setup.TvSenderOnAir);

        var ruleAfter = await verifyDb.ProgramRules.AsNoTracking().SingleAsync(rule => rule.Id == ruleId, ct);
        Assert.Equal(channelId, ruleAfter.TVChannelId);
        Assert.Equal("Bestandsregel", ruleAfter.Name);
        Assert.Equal(new TimeOnly(21, 22), ruleAfter.TimeOfDay);
        Assert.Equal(2, ruleAfter.EpisodeCount);
        Assert.Equal(456, ruleAfter.MaterialId);
        Assert.Equal(TimeSpan.FromMinutes(17), ruleAfter.PlaceholderGrace);
        Assert.Equal(ProgramRuleValidityMode.OneTime, ruleAfter.ValidityMode);
        Assert.Equal(new DateOnly(2026, 11, 1), ruleAfter.ValidFrom);
        Assert.Equal(new DateOnly(2026, 11, 30), ruleAfter.ValidTo);
        var channelAfter = await verifyDb.TVChannels.AsNoTracking().SingleAsync(channel => channel.Id == channelId, ct);
        Assert.Equal("Bestandssender", channelAfter.Name);

        Assert.DoesNotContain(loggerProvider.Entries, entry => entry.EventId == RelationalEventId.PendingModelChangesWarning);
        Assert.DoesNotContain(loggerProvider.Entries, entry => entry.EventId == RelationalEventId.OldMigrationVersionWarning);
    }

    private sealed class RecordingLoggerProvider : ILoggerProvider
    {
        private readonly ConcurrentQueue<RecordedLogEntry> _entries = new();

        public IEnumerable<RecordedLogEntry> Entries => _entries;

        public ILogger CreateLogger(string categoryName) => new RecordingLogger(categoryName, _entries);

        public void Dispose()
        {
        }
    }

    private sealed class RecordingLogger(string categoryName, ConcurrentQueue<RecordedLogEntry> entries) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(
            LogLevel logLevel,
            EventId eventId,
            TState state,
            Exception? exception,
            Func<TState, Exception?, string> formatter)
            => entries.Enqueue(new RecordedLogEntry(categoryName, logLevel, eventId, formatter(state, exception)));
    }

    private sealed record RecordedLogEntry(string Category, LogLevel LogLevel, EventId EventId, string Message);
}
