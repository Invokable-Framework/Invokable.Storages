# Invokable.Storages

[![CI](https://github.com/Invokable-Framework/Invokable.Storages/actions/workflows/ci.yml/badge.svg)](https://github.com/Invokable-Framework/Invokable.Storages/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/Invokable.Storages.svg)](https://www.nuget.org/packages/Invokable.Storages/)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

Persistence for [Invokable.Core](https://github.com/Invokable-Framework/Invokable.Core) — a small, extensible job-execution library for .NET. Stores job tasks and their journal entries durably with Entity Framework Core, with the database provider of your choice.

## Getting started

Install the package together with the EF Core provider NuGet package of your choice (for example `Microsoft.EntityFrameworkCore.Sqlite`):

```bash
dotnet add package Invokable.Storages
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
```

and enable the storage in the Invokable configuration:

```csharp
services.AddInvokable(configure =>
{
	configure.UseStorage(db => db.UseSqlite("Data Source=invokable.db"));
});
```

Journal entries are written through a buffered background writer — an execution never waits on the database. Job task upserts are awaited by the execution lifecycle, so a finished execution is immediately consistent in the database. Reads use cache-first semantics: recent executions come from memory, while evicted and pre-restart history is loaded from the database.

Job features and global features — the extension point for attaching configuration to jobs and the application — are persisted as well: an extension library hangs fluent methods on the builders and stores its configuration as a feature, with no persistence code of its own. See the [Features documentation](https://github.com/Invokable-Framework/Invokable.Core/blob/main/docs/features.md) for the full picture.

## Records and entities

Two model layers with distinct roles:

- **`Invokable.Storages.Records`** (part of the [`Invokable.Abstractions` package](https://github.com/Invokable-Framework/Invokable.Core)) — the records exchanged between the job runtime and a store: the contract layer, provider-neutral and free of EF Core.
- **`Entities/`** (this package) — the EF Core entities the `DbContext` maps to tables; internal to the persistence layer and translated from and to the records at the store boundary.

## Status

Implemented: job tasks and journal entries are persisted through hand-written, provider-neutral migrations; reads merge the in-memory cache with the persisted history, so evicted and pre-restart executions stay visible in the dashboard and the REST API.
