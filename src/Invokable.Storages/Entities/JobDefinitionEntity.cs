using System;

namespace Invokable.Storages.Entities;

/// <summary>Persisted operational definition state of a job.</summary>
public class JobDefinitionEntity
{
    /// <summary>Gets or sets the stable identifier of the job.</summary>
    public string JobId { get; set; } = string.Empty;

    /// <summary>Gets or sets the display name of the job.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets whether the job accepts executions.</summary>
    public bool Enabled { get; set; }

    /// <summary>Gets or sets the moment the restore no longer found the job; a set timestamp marks the definition as orphaned.</summary>
    public DateTime? LastSeenAt { get; set; }
}
