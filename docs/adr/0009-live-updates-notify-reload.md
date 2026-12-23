# ADR 0009: Live updates: notify + reload

- **Status:** Accepted
- **Date:** 2026-12-17
- **Supersedes:** the push content in ADR 0007, choice 4

## Context

The kcal are calculated in the background. Without a message, an open page keeps showing the old number.

## Decision

- The push says only "Today changed". Angular then calls `GET /api/today`.
- The reload skips reading the cache, because it may still have the old number. It reads Postgres and saves the new number in the cache.
- It takes a few milliseconds more, but only a small part of the requests are reloads, so it is affordable.

## Alternatives considered

| Option | Why not |
|---|---|
| The push carries the new numbers | If two pushes arrive in the wrong order, the old number stays on the screen. If the internet drops, the push is lost, so we need the reload anyway |

## Consequences

- ✅ The order of the pushes doesn't matter: each reload reads the last saved number from Postgres.
- ❌ More requests: each push causes one extra `GET /api/today`.

## Revisit when

The reloads hit Postgres so often that `GET /api/today` becomes slow (p95 over 200 ms, the performance budget). Then consider: the push carries the numbers plus a version, so the page ignores older ones.

Full flow: [messaging](../architecture/messaging.md), parts D and E.
