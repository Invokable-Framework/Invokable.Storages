namespace Invokable.Configuration;

/// <summary>Configures the storage of Invokable.Storages.</summary>
public sealed class StoragesOptions
{
    /// <summary>Gets or sets a value indicating whether the database schema is created and migrated automatically at startup; the default is true.</summary>
    /// <remarks>The schema is provisioned through the migrations shipped with Invokable.Storages. They are written provider-neutrally (no database-specific column types), so they apply to the provider configured by the host.</remarks>
    public bool AutoMigrate { get; set; } = true;
}
