# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.1.0] — planned

### Added

- `Invokable.Storages.Abstractions` — the provider-neutral record layer exchanged between the job runtime and a store, free of EF Core.
- `Invokable.Storages` — EF Core persistence for job tasks, journal entries, and features, with a buffered background writer for journals and cache-first reads that merge the in-memory cache with the persisted history.
