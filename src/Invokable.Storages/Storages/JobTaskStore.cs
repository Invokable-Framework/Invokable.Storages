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
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Invokable.Storages;

/// <summary>Entity Framework Core store for job tasks; upserts write directly to the database and are awaited by the execution lifecycle.</summary>
public sealed class JobTaskStore : IJobTaskStore
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    private readonly IDbContextFactory<StorageDbContext> contextFactory;
    private readonly ILogger<JobTaskStore> logger;

    /// <summary>Creates the job task store.</summary>
    /// <param name="contextFactory">Creates the database contexts.</param>
    /// <param name="logger">The logger receiving diagnostics.</param>
    public JobTaskStore(IDbContextFactory<StorageDbContext> contextFactory, ILogger<JobTaskStore>? logger = null)
    {
        this.contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        this.logger = logger ?? NullLogger<JobTaskStore>.Instance;
    }

    /// <inheritdoc />
    public async Task UpsertAsync(JobTaskRecord record, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(record);

        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var entity = await context.JobTasks.FindAsync(new object[] { record.JobTaskId }, cancellationToken);
        if (entity is null)
        {
            context.JobTasks.Add(ToEntity(record));
        }
        else
        {
            context.Entry(entity).CurrentValues.SetValues(ToEntity(record));
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<JobTaskRecord>> ReadByJobAsync(string jobId, CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var entities = await context.JobTasks
            .Where(entity => entity.JobId == jobId)
            .OrderBy(entity => entity.SignalDate)
            .ToArrayAsync(cancellationToken);

        return entities.Select(ToRecord).ToArray();
    }

    private static JobTaskEntity ToEntity(JobTaskRecord record)
    {
        return new JobTaskEntity
        {
            JobTaskId = record.JobTaskId,
            JobId = record.JobId,
            SignalDate = record.SignalDate,
            StartDate = record.StartDate,
            EndDate = record.EndDate,
            Status = (int)record.Status,
            StatusMessage = record.StatusMessage,
            State = record.State,
            ResultJson = record.Result is null ? null : JsonSerializer.Serialize(record.Result, JsonOptions),
            ArgumentsJson = record.Arguments is null ? null : JsonSerializer.Serialize(record.Arguments, JsonOptions)
        };
    }

    private static JobTaskRecord ToRecord(JobTaskEntity entity)
    {
        return new JobTaskRecord(
            entity.JobTaskId,
            entity.JobId,
            entity.SignalDate,
            entity.StartDate,
            entity.EndDate,
            (JobTaskStatusEnum)entity.Status,
            entity.StatusMessage,
            entity.State,
            entity.ResultJson is null ? null : JsonSerializer.Deserialize<object>(entity.ResultJson, JsonOptions),
            entity.ArgumentsJson is null ? null : JsonSerializer.Deserialize<Dictionary<string, object?>>(entity.ArgumentsJson, JsonOptions));
    }
}
