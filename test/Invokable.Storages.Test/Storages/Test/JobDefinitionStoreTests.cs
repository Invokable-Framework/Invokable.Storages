using Invokable.Storages;
using Invokable.Storages.Records;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using NUnit.Framework;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Invokable.Storages.Test;

public class JobDefinitionStoreTests
{
    [Test]
    public async Task The_evolving_migrations_provision_the_schema_and_the_store_roundtrips()
    {
        var databaseFile = Path.Combine(Path.GetTempPath(), $"invokable-definitions-{Guid.NewGuid():N}.db");
        try
        {
            var optionsBuilder = new DbContextOptionsBuilder<StorageDbContext>();
            optionsBuilder.UseSqlite($"Data Source={databaseFile}");
            var factory = new PooledDbContextFactory<StorageDbContext>(optionsBuilder.Options);

            // The "old" application version: the schema exists without the definitions table.
            await using (var context = await factory.CreateDbContextAsync())
            {
                context.Database.Migrate("20261217160000_AddJobFeatures");
            }

            var store = new JobDefinitionStore(factory);

            // The "new" application version migrates to the current schema — the evolution applies on the existing database:
            await using (var context = await factory.CreateDbContextAsync())
            {
                await context.Database.MigrateAsync();
            }

            await store.UpsertAsync(new JobDefinitionRecord("job-1", "First name", true));

            // The upsert updates the persisted state of the same job instead of adding a second row:
            var stamp = new DateTime(2026, 12, 18, 12, 0, 0, DateTimeKind.Utc);
            await store.UpsertAsync(new JobDefinitionRecord("job-1", "Renamed job", false, stamp));

            // The runtime-changeable limits persist as part of the definition state:
            await store.UpsertAsync(new JobDefinitionRecord("job-1", "Limited job", true, null, 3, 5));

            var records = await store.ReadAllAsync();

            Assert.That(records.Count, Is.EqualTo(1));
            var record = records.Single();
            Assert.That(record.JobId, Is.EqualTo("job-1"));
            Assert.That(record.Name, Is.EqualTo("Limited job"));
            Assert.That(record.Enabled, Is.True);
            Assert.That(record.LastSeenAt, Is.Null);
            Assert.That(record.MaxConcurrency, Is.EqualTo(3));
            Assert.That(record.MaxQueueDepth, Is.EqualTo(5));

            // A null limit is a value of its own (unlimited executions, no queue):
            await store.UpsertAsync(new JobDefinitionRecord("job-1", "Unlimited job", true));
            record = (await store.ReadAllAsync()).Single();
            Assert.That(record.MaxConcurrency, Is.Null);
            Assert.That(record.MaxQueueDepth, Is.Null);

            // The removal clears the persisted state:
            await store.RemoveAsync("job-1");

            Assert.That((await store.ReadAllAsync()).Count, Is.EqualTo(0));
        }
        finally
        {
            File.Delete(databaseFile);
        }
    }
}
