using Invokable;
using Invokable.Service;
using Invokable.Storages;
using Invokable.Storages.Entities;
using Invokable.Storages.Records;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Invokable.Storages;

/// <summary>Entity Framework Core store for journal entries; appends are issued by the buffered background writer of the core journal service.</summary>
public sealed class JobTaskJournalStore : IJobTaskJournalStore
{
    private readonly IDbContextFactory<StorageDbContext> contextFactory;
    private readonly ILogger<JobTaskJournalStore> logger;

    /// <summary>Creates the journal store.</summary>
    /// <param name="contextFactory">Creates the database contexts.</param>
    /// <param name="logger">The logger receiving diagnostics.</param>
    public JobTaskJournalStore(IDbContextFactory<StorageDbContext> contextFactory, ILogger<JobTaskJournalStore>? logger = null)
    {
        this.contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        this.logger = logger ?? NullLogger<JobTaskJournalStore>.Instance;
    }

    /// <inheritdoc />
    public async Task AppendAsync(JobTaskJournalRecord record, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(record);

        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        context.JournalEntries.Add(ToEntity(record));
        await context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<JobTaskJournalRecord>> ReadAsync(Guid jobTaskId, CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var entities = await context.JournalEntries
            .Where(entity => entity.JobTaskId == jobTaskId)
            .OrderBy(entity => entity.Timestamp)
            .ToArrayAsync(cancellationToken);

        return entities.Select(ToRecord).ToArray();
    }

    private static JournalEntryEntity ToEntity(JobTaskJournalRecord record)
    {
        return new JournalEntryEntity
        {
            Id = Guid.NewGuid(),
            JobTaskId = record.JobTaskId,
            JobId = record.JobId,
            Timestamp = record.Timestamp,
            Level = (int)record.Level,
            Message = record.Message,
            StackTrace = record.StackTrace
        };
    }

    private static JobTaskJournalRecord ToRecord(JournalEntryEntity entity)
    {
        return new JobTaskJournalRecord(
            entity.JobId,
            entity.JobTaskId,
            entity.Timestamp,
            (LogLevel)entity.Level,
            entity.Message,
            entity.StackTrace);
    }
}
