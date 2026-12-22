using System;

namespace Invokable.Storages.Entities;

/// <summary>Persisted row of one job or global feature; the storage-internal representation of a <c>JobFeatureRecord</c>.</summary>
public class JobFeatureEntity
{
    /// <summary>Gets or sets the unique identifier of the feature entry.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the stable identifier of the job the feature belongs to, or <see langword="null"/> for a global feature.</summary>
    public string? JobId { get; set; }

    /// <summary>Gets or sets the key identifying the feature.</summary>
    public string FeatureKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the JSON configuration of the feature.</summary>
    public string ConfigJson { get; set; } = string.Empty;
}
