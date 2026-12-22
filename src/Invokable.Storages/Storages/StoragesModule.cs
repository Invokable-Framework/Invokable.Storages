using Invokable.Configuration;
using Invokable.Configuration.Module;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System;
using System.Collections.Generic;

namespace Invokable.Storages;

/// <summary>Registers the Invokable storage: the database context, the store implementations, and the schema provisioning at startup.</summary>
public sealed class StoragesModule : IInvokableModule
{
    /// <summary>Creates the module.</summary>
    public StoragesModule()
    {
    }

    /// <inheritdoc />
    public string Name => "Invokable.Storages";

    /// <summary>Gets or sets the callback that configures the database provider and connection of the storage context.</summary>
    /// <remarks>The host brings the EF Core provider NuGet package of its choice, for example <c>db => db.UseSqlite("Data Source=invokable.db")</c>.</remarks>
    public Action<DbContextOptionsBuilder> ConfigureDbContext { get; set; } = _ => { };

    /// <summary>Gets the storage options of the module.</summary>
    public StoragesOptions Options { get; } = new();

    /// <summary>Gets the global features captured from the configuration builder; the dictionary is the live instance of the builder, so features attached after <c>UseStorage</c> are captured as well.</summary>
    public IReadOnlyDictionary<object, object?> CapturedGlobalFeatures { get; private set; } = new Dictionary<object, object?>();

    /// <inheritdoc />
    public void ConfigureServices(IServiceCollection services)
    {
        var dbContextOptionsBuilder = new DbContextOptionsBuilder<StorageDbContext>();
        ConfigureDbContext(dbContextOptionsBuilder);

        services.TryAddSingleton(Options);
        services.TryAddSingleton(dbContextOptionsBuilder.Options);
        services.TryAddSingleton<IDbContextFactory<StorageDbContext>>(new PooledDbContextFactory<StorageDbContext>(dbContextOptionsBuilder.Options));
        services.TryAddSingleton<IJobTaskStore, JobTaskStore>();
        services.TryAddSingleton<IJobTaskJournalStore, JobTaskJournalStore>();
        services.TryAddSingleton<IJobFeatureStore, JobFeatureStore>();        services.TryAddSingleton<IJobFeatureStore, JobFeatureStore>();
        services.TryAddSingleton<IJobDefinitionStore, JobDefinitionStore>();

        if (Options.AutoMigrate)
        {
            services.AddHostedService<StorageSchemaHostedService>();
        }
    }

    /// <inheritdoc />
    public void Configure(IInvokableConfigurationBuilder builder)
    {
        // The live dictionary reference keeps features visible that are attached after UseStorage.
        CapturedGlobalFeatures = builder.Features;
    }
}
