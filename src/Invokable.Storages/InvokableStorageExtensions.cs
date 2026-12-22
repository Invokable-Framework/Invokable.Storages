using Invokable.Configuration;
using Invokable.Configuration.Module;
using Invokable.Storages;
using Microsoft.EntityFrameworkCore;
using System;

/// <summary>Enables the storage of Invokable.Storages in an Invokable application.</summary>
public static class InvokableStorageExtensions
{
    /// <summary>Enables the persistent storage of job tasks and journal entries with the database provider of your choice.</summary>
    /// <param name="builder">The Invokable builder receiving the storage.</param>
    /// <param name="configureDbContext">A callback that configures the database provider and connection of the storage context, for example <c>db => db.UseSqlite("Data Source=invokable.db")</c>. The host application brings the EF Core provider NuGet package of its choice.</param>
    /// <param name="configure">An optional callback that configures the storage options.</param>
    /// <returns>The same builder, allowing additional registrations to be chained.</returns>
    public static IInvokableConfigurationBuilder UseStorage(
        this IInvokableConfigurationBuilder builder,
        Action<DbContextOptionsBuilder> configureDbContext,
        Action<StoragesOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(configureDbContext);

        return builder.AddInvokableModule<StoragesModule>(module =>
        {
            module.ConfigureDbContext = configureDbContext;
            if (configure is not null)
            {
                configure(module.Options);
            }
        });
    }
}
