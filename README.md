# Invokable.Storages

Persistence for [Invokable.Core](https://github.com/Invokable-Framework/Invokable.Core) — a small, extensible job-execution library for .NET. Stores job tasks and their journal entries durably with Entity Framework Core, with the database provider of your choice.

## Getting started

Reference Invokable.Storages together with the EF Core provider NuGet package of your choice (for example `Microsoft.EntityFrameworkCore.Sqlite`) and enable the storage in the Invokable configuration:

```csharp
services.AddInvokable(configure =>
{
	configure.UseStorage(db => db.UseSqlite("Data Source=invokable.db"));
});
```

Job tasks and journal entries are written through a buffered background writer — an execution never waits on the database. Reads use cache-first semantics: recent executions come from memory, while evicted and pre-restart history is loaded from the database.

## Status

Implemented: job tasks and journal entries are persisted through hand-written, provider-neutral migrations; reads merge the in-memory cache with the persisted history, so evicted and pre-restart executions stay visible in the dashboard and the REST API.
