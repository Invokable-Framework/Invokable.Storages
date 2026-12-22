using Invokable.Storages;
using Invokable.Storages.Records;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Invokable.Storages.Test;

public class JobFeatureStoreTests
{
    [Test]
    public async Task The_evolving_migrations_provision_the_schema_and_the_store_roundtrips()
    {
        var databaseFile = Path.Combine(Path.GetTempPath(), $"invokable-features-{Guid.NewGuid():N}.db");
        try
        {
            var optionsBuilder = new DbContextOptionsBuilder<StorageDbContext>();
            optionsBuilder.UseSqlite($"Data Source={databaseFile}");
            var factory = new PooledDbContextFactory<StorageDbContext>(optionsBuilder.Options);

            // The "old" application version: only the InitialCreate migration is applied.
            await using (var context = await factory.CreateDbContextAsync())
            {
                context.Database.Migrate("20261217150000_InitialCreate");
            }

            var featureStore = new JobFeatureStore(factory);

            // The "new" application version migrates to the current schema — the evolution applies on the existing database:
            await using (var context = await factory.CreateDbContextAsync())
            {
                await context.Database.MigrateAsync();
            }

            await featureStore.UpsertGlobalAsync("global-key", """{"days":7}""");
            await featureStore.ReplaceForJobAsync("job-1", new Dictionary<string, string> { ["retry"] = """{"max":3}""" });

            var globals = await featureStore.ReadGlobalsAsync();
            Assert.That(globals["global-key"], Is.EqualTo("""{"days":7}"""));

            var jobFeatures = await featureStore.ReadForJobAsync("job-1");
            Assert.That(jobFeatures["retry"], Is.EqualTo("""{"max":3}"""));

            // Replacing removes entries that are no longer supplied:
            await featureStore.ReplaceForJobAsync("job-1", new Dictionary<string, string>());
            Assert.That(await featureStore.ReadForJobAsync("job-1"), Is.Empty);
        }
        finally
        {
            File.Delete(databaseFile);
        }
    }

    [Test]
    public async Task Global_and_job_features_are_isolated()
    {
        var databaseFile = Path.Combine(Path.GetTempPath(), $"invokable-features-{Guid.NewGuid():N}.db");
        try
        {
            var optionsBuilder = new DbContextOptionsBuilder<StorageDbContext>();
            optionsBuilder.UseSqlite($"Data Source={databaseFile}");
            var factory = new PooledDbContextFactory<StorageDbContext>(optionsBuilder.Options);

            await using (var context = await factory.CreateDbContextAsync())
            {
                await context.Database.MigrateAsync();
            }

            var featureStore = new JobFeatureStore(factory);
            await featureStore.UpsertGlobalAsync("shared-key", "global-value");
            await featureStore.ReplaceForJobAsync("job-1", new Dictionary<string, string> { ["shared-key"] = "job-value" });

            var globals = await featureStore.ReadGlobalsAsync();
            Assert.That(globals["shared-key"], Is.EqualTo("global-value"));

            var jobFeatures = await featureStore.ReadForJobAsync("job-1");
            Assert.That(jobFeatures["shared-key"], Is.EqualTo("job-value"));
        }
        finally
        {
            File.Delete(databaseFile);
        }
    }

    [Test]
    public async Task UpsertForJobAsync_writes_one_key_without_touching_the_others()
    {
        var databaseFile = Path.Combine(Path.GetTempPath(), $"invokable-features-{Guid.NewGuid():N}.db");
        try
        {
            var optionsBuilder = new DbContextOptionsBuilder<StorageDbContext>();
            optionsBuilder.UseSqlite($"Data Source={databaseFile}");
            var factory = new PooledDbContextFactory<StorageDbContext>(optionsBuilder.Options);

            await using (var context = await factory.CreateDbContextAsync())
            {
                await context.Database.MigrateAsync();
            }

            var featureStore = new JobFeatureStore(factory);
            await featureStore.UpsertForJobAsync("job-1", "first-key", "first-value");
            await featureStore.UpsertForJobAsync("job-1", "second-key", "second-value");

            // The upsert updates only the addressed key:
            await featureStore.UpsertForJobAsync("job-1", "first-key", "first-updated");

            var jobFeatures = await featureStore.ReadForJobAsync("job-1");
            Assert.That(jobFeatures["first-key"], Is.EqualTo("first-updated"));
            Assert.That(jobFeatures["second-key"], Is.EqualTo("second-value"));
        }
        finally
        {
            File.Delete(databaseFile);
        }
    }
}
