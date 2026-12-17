using Invokable.Storages.Records;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Invokable.Storages;

/// <summary>Migrates the storage schema and persists the global features at startup when <see cref="StoragesOptions.AutoMigrate"/> is enabled.</summary>
/// <remarks>Job features are persisted by the job service when it materializes; the materialization happens at the first resolution — after this service has migrated the schema.</remarks>
internal sealed class StorageSchemaHostedService : IHostedService
{
    private readonly IDbContextFactory<StorageDbContext> contextFactory;
    private readonly StoragesOptions options;
    private readonly StoragesModule module;
    private readonly IJobFeatureStore featureStore;
    private readonly ILogger<StorageSchemaHostedService> logger;

    /// <summary>Creates the schema hosted service.</summary>
    /// <param name="contextFactory">Creates the database contexts.</param>
    /// <param name="options">The storage options of the module.</param>
    /// <param name="module">The module carrying the captured global features.</param>
    /// <param name="featureStore">The store persisting the global features.</param>
    /// <param name="logger">The logger receiving diagnostics.</param>
    public StorageSchemaHostedService(IDbContextFactory<StorageDbContext> contextFactory, StoragesOptions options, StoragesModule module, IJobFeatureStore featureStore, ILogger<StorageSchemaHostedService>? logger = null)
    {
        this.contextFactory = contextFactory ?? throw new ArgumentNullException(nameof(contextFactory));
        this.options = options ?? throw new ArgumentNullException(nameof(options));
        this.module = module ?? throw new ArgumentNullException(nameof(module));
        this.featureStore = featureStore ?? throw new ArgumentNullException(nameof(featureStore));
        this.logger = logger ?? NullLogger<StorageSchemaHostedService>.Instance;
    }

    /// <inheritdoc />
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        if (!options.AutoMigrate)
        {
            return;
        }

        await using var context = await contextFactory.CreateDbContextAsync(cancellationToken);
        await context.Database.MigrateAsync(cancellationToken);

        foreach (var pair in module.CapturedGlobalFeatures)
        {
            if (pair.Key is Type featureType && pair.Value is not null)
            {
                var configJson = JsonSerializer.Serialize(pair.Value);
                await featureStore.UpsertGlobalAsync(featureType.FullName!, configJson, cancellationToken);
            }
        }

        logger.LogInformation("Invokable storage schema is up to date and global features are persisted.");
    }

    /// <inheritdoc />
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
