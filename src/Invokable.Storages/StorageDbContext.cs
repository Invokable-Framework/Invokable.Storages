using Invokable.Storages.Entities;
using Microsoft.EntityFrameworkCore;

namespace Invokable.Storages;

/// <summary>Entity Framework Core context of the Invokable storage; the database provider is configured by the host application.</summary>
public class StorageDbContext : DbContext
{
    /// <summary>Creates the context with the supplied options.</summary>
    /// <param name="options">The database options configured by the host application.</param>
    public StorageDbContext(DbContextOptions<StorageDbContext> options)
        : base(options)
    {
    }

    /// <summary>Gets the persisted job tasks.</summary>
    public DbSet<JobTaskEntity> JobTasks => Set<JobTaskEntity>();

    /// <summary>Gets the persisted journal entries.</summary>
    public DbSet<JournalEntryEntity> JournalEntries => Set<JournalEntryEntity>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<JobTaskEntity>(entity =>
        {
            entity.ToTable("JobTasks");
            entity.HasKey(e => e.JobTaskId);
            entity.Property(e => e.JobTaskId).ValueGeneratedNever();
            entity.Property(e => e.JobId).IsRequired();
            entity.Property(e => e.StatusMessage).IsRequired();
            entity.HasIndex(e => e.JobId);
        });

        modelBuilder.Entity<JournalEntryEntity>(entity =>
        {
            entity.ToTable("JournalEntries");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.JobTaskId).IsRequired();
            entity.Property(e => e.JobId).IsRequired();
            entity.Property(e => e.Message).IsRequired();
            entity.HasIndex(e => new { e.JobTaskId, e.Timestamp });
        });
    }
}
