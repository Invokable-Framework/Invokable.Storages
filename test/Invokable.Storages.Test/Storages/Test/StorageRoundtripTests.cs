using Invokable.Service;
using Invokable.Storages;
using Invokable.Storages.Records;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Invokable.Storages.Test;

public class StorageRoundtripTests
{
    [Test]
    public async Task Migrate_creates_the_schema_and_the_stores_roundtrip()
    {
        var databaseFile = Path.Combine(Path.GetTempPath(), $"invokable-storage-{Guid.NewGuid():N}.db");
        try
        {
            var optionsBuilder = new DbContextOptionsBuilder<StorageDbContext>();
            optionsBuilder.UseSqlite($"Data Source={databaseFile}");
            var factory = new PooledDbContextFactory<StorageDbContext>(optionsBuilder.Options);

            await using (var context = await factory.CreateDbContextAsync())
            {
                await context.Database.MigrateAsync();
            }

            var taskStore = new JobTaskStore(factory, NullLogger<JobTaskStore>.Instance);
            var journalStore = new JobTaskJournalStore(factory, NullLogger<JobTaskJournalStore>.Instance);

            var record = new JobTaskRecord(
                Guid.NewGuid(), "job-1", DateTime.UtcNow, DateTime.UtcNow, null,
                JobTaskStatusEnum.Running, "Executing job", "importing", new { value = 42 }, null);
            await taskStore.UpsertAsync(record);
            await taskStore.UpsertAsync(record with
            {
                Status = JobTaskStatusEnum.Completed,
                StatusMessage = "Job completed",
                EndDate = DateTime.UtcNow,
                Result = 42
            });

            await journalStore.AppendAsync(new JobTaskJournalRecord("job-1", record.JobTaskId, DateTime.UtcNow, Microsoft.Extensions.Logging.LogLevel.Information, "Job execution started.", null));
            await journalStore.AppendAsync(new JobTaskJournalRecord("job-1", record.JobTaskId, DateTime.UtcNow, Microsoft.Extensions.Logging.LogLevel.Error, "Job execution failed.", "System.Exception: boom"));

            var tasks = await taskStore.ReadByJobAsync("job-1");
            Assert.That(tasks, Has.Count.EqualTo(1), "The upsert must update the existing row instead of inserting a second one.");
            Assert.That(tasks[0].Status, Is.EqualTo(JobTaskStatusEnum.Completed));
            Assert.That(tasks[0].Result, Is.Not.Null);

            var entries = await journalStore.ReadAsync(record.JobTaskId);
            Assert.That(entries, Has.Count.EqualTo(2));
            Assert.That(entries[0].Message, Is.EqualTo("Job execution started."));
            Assert.That(entries[1].StackTrace, Does.Contain("boom"));
        }
        finally
        {
            File.Delete(databaseFile);
        }
    }

    [Test]
    public async Task History_survives_a_restart()
    {
        var databaseFile = Path.Combine(Path.GetTempPath(), $"invokable-storage-{Guid.NewGuid():N}.db");
        try
        {
            var optionsBuilder = new DbContextOptionsBuilder<StorageDbContext>();
            optionsBuilder.UseSqlite($"Data Source={databaseFile}");

            // Instance A — the first application run:
            var factoryA = new PooledDbContextFactory<StorageDbContext>(optionsBuilder.Options);
            await using (var context = await factoryA.CreateDbContextAsync())
            {
                await context.Database.MigrateAsync();
            }

            var taskStoreA = new JobTaskStore(factoryA, NullLogger<JobTaskStore>.Instance);
            var journalStoreA = new JobTaskJournalStore(factoryA, NullLogger<JobTaskJournalStore>.Instance);
            var record = new JobTaskRecord(
                Guid.NewGuid(), "job-1", DateTime.UtcNow, DateTime.UtcNow, DateTime.UtcNow,
                JobTaskStatusEnum.Completed, "Job completed", null, 42, null);
            await taskStoreA.UpsertAsync(record);
            await journalStoreA.AppendAsync(new JobTaskJournalRecord("job-1", record.JobTaskId, DateTime.UtcNow, LogLevel.Information, "Job execution started.", null));
            await journalStoreA.AppendAsync(new JobTaskJournalRecord("job-1", record.JobTaskId, DateTime.UtcNow, LogLevel.Information, "Job execution ended with status Completed.", null));

            // Instance B — the restarted application with an empty cache:
            var factoryB = new PooledDbContextFactory<StorageDbContext>(optionsBuilder.Options);
            var taskStoreB = new JobTaskStore(factoryB, NullLogger<JobTaskStore>.Instance);
            var journalStoreB = new JobTaskJournalStore(factoryB, NullLogger<JobTaskJournalStore>.Instance);

            var tasks = await taskStoreB.ReadByJobAsync("job-1");
            Assert.That(tasks, Has.Count.EqualTo(1));
            Assert.That(tasks[0].Status, Is.EqualTo(JobTaskStatusEnum.Completed));
            // The JSON roundtrip of an object-typed result loses the original CLR type — the value survives:
            Assert.That(System.Text.Json.JsonSerializer.Serialize(tasks[0].Result), Is.EqualTo("42"));

            var entries = await journalStoreB.ReadAsync(record.JobTaskId);
            Assert.That(entries.Select(entry => entry.Message), Is.EqualTo(new[]
            {
                "Job execution started.",
                "Job execution ended with status Completed."
            }));
        }
        finally
        {
            File.Delete(databaseFile);
        }
    }
}
