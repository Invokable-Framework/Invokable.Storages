using Invokable.Storages.Entities;
using Invokable.Storages.Records;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Invokable.Storages;

/// <summary>Entity Framework Core store for the operational definition state of jobs.</summary>
public sealed class JobDefinitionStore : IJobDefinitionStore
{
    private readonly IDbContextFactory<StorageDbContext> contextFactory;

    /// <summary>Creates the job definition store.</summary>
    /// <param name="contextFactory">Creates the database contexts.</param>
    public JobDefinitionStore(IDbContextFactory<StorageDbContext> contextFactory)
    {
        this.contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
    }

    /// <inheritdoc />
    public async Task UpsertAsync(JobDefinitionRecord record, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(record);

        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var entity = await context.JobDefinitions.FindAsync(new object[] { record.JobId }, cancellationToken);
        if (entity is null)
        {
            context.JobDefinitions.Add(new JobDefinitionEntity
            {
                JobId = record.JobId,
                Name = record.Name,
                Enabled = record.Enabled,
                LastSeenAt = record.LastSeenAt,
                MaxConcurrency = record.MaxConcurrency,
                MaxQueueDepth = record.MaxQueueDepth
            });
        }
        else
        {
            entity.Name = record.Name;
            entity.Enabled = record.Enabled;
            entity.LastSeenAt = record.LastSeenAt;
            entity.MaxConcurrency = record.MaxConcurrency;
            entity.MaxQueueDepth = record.MaxQueueDepth;
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<JobDefinitionRecord>> ReadAllAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var entities = await context.JobDefinitions.ToArrayAsync(cancellationToken);
        return entities.Select(entity => new JobDefinitionRecord(entity.JobId, entity.Name, entity.Enabled, entity.LastSeenAt, entity.MaxConcurrency, entity.MaxQueueDepth)).ToArray();
    }

    /// <inheritdoc />
    public async Task RemoveAsync(string jobId, CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var entity = await context.JobDefinitions.FindAsync(new object[] { jobId }, cancellationToken);
        if (entity is null)
        {
            return;
        }

        context.JobDefinitions.Remove(entity);
        await context.SaveChangesAsync(cancellationToken);
    }
}
