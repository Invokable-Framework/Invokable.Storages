using System;

namespace Invokable.Storages.Entities;

/// <summary>Persisted row of one job task; the storage-internal representation of a <c>JobTaskRecord</c>.</summary>
public class JobTaskEntity
{
    /// <summary>Gets or sets the unique identifier of the job task.</summary>
    public Guid JobTaskId { get; set; }

    /// <summary>Gets or sets the stable identifier of the job the task belongs to.</summary>
    public string JobId { get; set; } = string.Empty;

    /// <summary>Gets or sets the UTC time at which execution was requested.</summary>
    public DateTime SignalDate { get; set; }

    /// <summary>Gets or sets the UTC time at which execution began, if it started.</summary>
    public DateTime? StartDate { get; set; }

    /// <summary>Gets or sets the UTC time at which execution ended, if it finished.</summary>
    public DateTime? EndDate { get; set; }

    /// <summary>Gets or sets the current or final execution status.</summary>
    public int Status { get; set; }

    /// <summary>Gets or sets the status message of the execution.</summary>
    public string StatusMessage { get; set; } = string.Empty;

    /// <summary>Gets or sets the state of the execution, if the target method set one.</summary>
    public string? State { get; set; }

    /// <summary>Gets or sets the JSON representation of the value returned by the target method.</summary>
    public string? ResultJson { get; set; }

    /// <summary>Gets or sets the JSON representation of the effective argument values.</summary>
    public string? ArgumentsJson { get; set; }
}
