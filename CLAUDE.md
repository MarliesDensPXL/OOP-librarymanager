# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build & Run Commands

```bash
# Build the entire solution
dotnet build LibraryManager.sln

# Build a specific project
dotnet build LibraryManager.Domain/LibraryManager.Domain.csproj

# Clean and rebuild
dotnet build --no-incremental LibraryManager.sln

# Restore NuGet packages
dotnet restore LibraryManager.sln
```

There are no test projects or runnable applications in the solution — it is a class library solution only.

## Architecture

Three-layer Clean Architecture with a strict dependency rule: outer layers depend on inner layers, never the reverse.

```
Domain  ←  Application  ←  Infrastructure
```

**Domain** (`LibraryManager.Domain`) — no external dependencies.
- `Entity` (abstract): base class with `Guid Id` for all entities.
- `ILoanable`: interface for loanable items (`IsAvailable`, `LoanedBy`, `DueDate`).
- `MediaItem` (abstract): inherits `Entity` + `ILoanable`; common properties (`Title`, `Year`, `Location`, `Genre`); computes `IsAvailable` from `DueDate` being null.
- `Book`, `Dvd`, `Game` (sealed): concrete media types with type-specific properties.
- `Member`: tracks `LoanedItems` collection; exposes `LoanItem()` / `ReturnItem()`.

**Application** (`LibraryManager.Application`) — defines contracts only, no implementations.
- `IBookApiClient`: async interface for fetching book data by ISBN.
- `BookResult`: DTO returned across layer boundaries.

**Infrastructure** (`LibraryManager.Infrastructure`) — references Application, implements its interfaces.
- `BookApiClient`: implements `IBookApiClient` via the Open Library API (`https://openlibrary.org/isbn/{isbn}.json`). Uses `HttpClient` injected through the constructor. Contains internal DTOs (`OpenLibraryBookDto`, `AuthorDto`) for JSON deserialization that are not exposed outside this layer.

## Key Conventions

- All domain entities derive from `Entity` and get a `Guid` identity.
- `IsAvailable` on `MediaItem` is a computed property — do not store it separately; it derives from `DueDate == null`.
- `Member.LoanedItems` is a read-only collection; mutate it only through `LoanItem()` / `ReturnItem()`.
- New media types must inherit from `MediaItem` (and should be sealed).
- New external integrations belong in Infrastructure and must be exposed to Application via an interface in `LibraryManager.Application.Abstractions`.
- `BookResult` and similar result types live in `LibraryManager.Application.Results`; they are plain data containers with no behavior.
- The Infrastructure layer uses `System.Net.Http.Json` and `System.Text.Json.Serialization` — no third-party HTTP or serialization libraries.
