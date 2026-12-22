using Invokable.Storages.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Invokable.Storages;

/// <summary>Entity Framework Core store for job-scoped and global features.</summary>
public sealed class JobFeatureStore : IJobFeatureStore
{
    private readonly IDbContextFactory<StorageDbContext> contextFactory;

    /// <summary>Creates the job feature store.</summary>
    /// <param name="contextFactory">Creates the database contexts.</param>
    public JobFeatureStore(IDbContextFactory<StorageDbContext> contextFactory)
    {
        this.contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
    }

    /// <inheritdoc />
    public async Task ReplaceForJobAsync(string jobId, IReadOnlyDictionary<string, string> features, CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var existing = await context.JobFeatures
            .Where(entity => entity.JobId == jobId)
            .ToArrayAsync(cancellationToken);
        context.JobFeatures.RemoveRange(existing);

        foreach (var pair in features)
        {
            context.JobFeatures.Add(new JobFeatureEntity
            {
                Id = Guid.NewGuid(),
                JobId = jobId,
                FeatureKey = pair.Key,
                ConfigJson = pair.Value
            });
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task UpsertGlobalAsync(string featureKey, string configJson, CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var entity = await context.JobFeatures
            .SingleOrDefaultAsync(entity => entity.JobId == null && entity.FeatureKey == featureKey, cancellationToken);
        if (entity is null)
        {
            context.JobFeatures.Add(new JobFeatureEntity
            {
                Id = Guid.NewGuid(),
                JobId = null,
                FeatureKey = featureKey,
                ConfigJson = configJson
            });
        }
        else
        {
            entity.ConfigJson = configJson;
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task UpsertForJobAsync(string jobId, string featureKey, string configJson, CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var entity = await context.JobFeatures
            .SingleOrDefaultAsync(item => item.JobId == jobId && item.FeatureKey == featureKey, cancellationToken);
        if (entity is null)
        {
            context.JobFeatures.Add(new JobFeatureEntity
            {
                Id = Guid.NewGuid(),
                JobId = jobId,
                FeatureKey = featureKey,
                ConfigJson = configJson
            });
        }
        else
        {
            entity.ConfigJson = configJson;
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyDictionary<string, string>> ReadForJobAsync(string jobId, CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var entities = await context.JobFeatures
            .Where(entity => entity.JobId == jobId)
            .ToArrayAsync(cancellationToken);

        return entities.ToDictionary(entity => entity.FeatureKey, entity => entity.ConfigJson);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyDictionary<string, string>> ReadGlobalsAsync(CancellationToken cancellationToken = default)
    {
        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);

        var entities = await context.JobFeatures
            .Where(entity => entity.JobId == null)
            .ToArrayAsync(cancellationToken);

        return entities.ToDictionary(entity => entity.FeatureKey, entity => entity.ConfigJson);
    }
}
