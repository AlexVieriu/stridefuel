# ADR 0002: PostgreSQL, EF Core for writes, Dapper for heavy reads

- **Status:** Accepted
- **Date:** 2026-10-07 (confirmed 2026-10-13)

## Context

The data is relational (users, plans, sessions, activities, meals, ingredients). The server will run on a small VPS (4 GB RAM). Recipe and ingredient search must ignore diacritics ("branza" finds "brânză") and tolerate typos. I already know SQL Server well.

## Decision

- **PostgreSQL** for the server: free with no size limit, light on RAM, built-in `pg_trgm` (fuzzy matching) + `unaccent` (ignores diacritics), `jsonb` for flexible data (e.g. check-in answers).
- **EF Core** is the main data access (writes, aggregates, migrations).
- **Dapper** (hand-written SQL) for heavy reads **inside one module**, e.g. food search. The Today page is not one big query: each module reads its own tables (ADR 0001).
- **Business logic in C#**, not in the database. The database keeps data correct (UNIQUE, foreign keys, CHECK, NOT NULL) and does set-based work (aggregations, search).
- **SQLite only for a local store** (the phone's offline cache, with the mobile app). Never for the server and never for integration tests: those run on real Postgres via Testcontainers.

**Which tool does what** (example: Ana)

```
╭─────────────────────────────╮   uses   ╭─────────────────────────────╮  writes  ╭─────────────────────────────╮
│ SAVE: Ana logs a meal       │─────────►│ EF CORE: C# objects → SQL   │─────────►│ POSTGRESQL                  │
╰─────────────────────────────╯          ╰─────────────────────────────╯          │                             │
╭─────────────────────────────╮          ╭─────────────────────────────╮          │ also blocks bad data        │
│ HEAVY READ: search "branza" │─────────►│ DAPPER: SQL written by us   │─────────►│ (duplicates, empty values)  │
╰─────────────────────────────╯   uses   ╰─────────────────────────────╯  reads   ╰─────────────────────────────╯
```

## Alternatives considered

| Option | Why not |
|---|---|
| SQL Server Express | Free only up to 50 GB (SQL Server 2025); ~2 GB RAM on Linux; diacritic-insensitive fuzzy search is clumsier; little new to learn |
| SQLite on the server | Weak for parallel writes and the outbox |
| Stored procedures for business rules | Hard to test, version and refactor; ties the rules to one engine |

## Consequences

- ✅ Fixed cost, fast search without Elasticsearch, a second database engine learned next to SQL Server.
- ✅ Domain rules are plain C#: thousands of fast unit tests, golden tests from the prototype.
- ❌ Differences from SQL Server to learn: names without quotes become lowercase, so we use `snake_case`; text comparison is case-sensitive ('Ana' ≠ 'ana'); different query plans and locking.
- ❌ Two data-access styles (EF Core + Dapper) to keep consistent; Dapper SQL is not checked by the compiler, so it needs integration tests.

## Revisit when

Measured slow queries that indexes can't fix, or full-text needs beyond `pg_trgm` (then consider Postgres full-text search before any new engine). AI phase: `pgvector` for semantic search stays inside Postgres.
