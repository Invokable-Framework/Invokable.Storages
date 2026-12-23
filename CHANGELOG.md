# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.1.0] — planned

### Added

- `Invokable.Storages` — EF Core persistence for job tasks, journal entries, and features, with a buffered background writer for journals and cache-first reads that merge the in-memory cache with the persisted history. The store contracts — the store interfaces and the records in the `Invokable.Storages` namespaces — ship in the [`Invokable.Abstractions`](https://github.com/Invokable-Framework/Invokable.Core) package.
