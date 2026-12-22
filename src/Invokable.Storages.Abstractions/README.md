# Invokable.Storages.Abstractions

The public storage contracts of [Invokable.Core](https://github.com/Invokable-Framework/Invokable.Core) — the store interfaces and records that decouple the job runtime from persistence:

- `IJobDefinitionStore`, `IJobFeatureStore`, `IJobTaskStore`, `IJobTaskJournalStore` — the SPI the runtime consumes optionally; a persistence extension implements them.
- `Invokable.Storages.Records` — the records transferred between the runtime and a store.

The namespace stays `Invokable.Storages` so the runtime and the persistence extension share one contract surface without referencing each other's implementation. The reference implementation lives in [Invokable.Storages](../Invokable.Storages/README.md) (Entity Framework Core); hosts bring the database provider of their choice.
