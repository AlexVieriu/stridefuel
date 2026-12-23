# ADR 0001: Modular monolith

- **Status:** Accepted
- **Date:** 2026-10-07 (confirmed 2026-10-13)

## Context

StrideFuel is built by one developer, part time, with no budget. The product has clear areas (identity, athletes, training, nutrition, food, notifications) that talk to each other through events (a workout done changes tomorrow's kcal). Three references: `dotnet/eShop` (messaging, login, Aspire; uses 8+ microservices), Jason Taylor's `CleanArchitecture` (layers), Kamil Grzybek's `modular-monolith-with-ddd` (modules, one schema each).

## Decision

One main application (`StrideFuel.Api`), plus a separate login app (`StrideFuel.Identity`). The main application is split into **modules** with hard boundaries:

- Clean Architecture inside each module (Domain → Application → Infrastructure → API), CQRS-lite and DDD-lite.
- **One Postgres schema per module.** No module reads another module's tables.
- Background work that needs to scale alone (watch data fetch) can run as a separate worker process from the same codebase.
- Extract a service only on evidence: a metric + an ADR.

**How modules share data** (example: Training and Nutrition)

```
╭─────────────────────────────────── StrideFuel.Api = ONE running program (the "process") ────────────────────────────────────╮
│                                                                                                                             │
│  ╭──────────────────────╮ ① EVENT "WorkoutCompleted" (through RabbitMQ)                         ╭──────────────────────╮    │
│  │ TRAINING module      │──────────────────────────────────────────────────────────────────────►│ NUTRITION module     │    │
│  │ plan, runs           │                                                                       │ kcal, meals          │    │
│  ╰──────────────────────╯                                                                       ╰──────────────────────╯    │
│             ▲                                  ╭──────────────────────╮                                    ▲                │
│             ╰──────────────────────────────────│ TODAY page request   │────────────────────────────────────╯                │
│              ② C# CALL "today's workout?"      ╰──────────────────────╯  ② C# CALL "today's kcal?"                          │
╰─────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────────╯
   ③ FORBIDDEN: Nutrition runs  SELECT * FROM training.workouts
```

- **Event (the normal way):** Ana finishes a run → Training sends `WorkoutCompleted` → Nutrition recalculates tomorrow's kcal. Nutrition saves the data it needs in its own tables.
- **Direct C# call (when the user is waiting):** the Today page asks Training for the workout and Nutrition for the kcal, through their public interfaces (`*.Contracts`).
- **Forbidden:** reading another module's tables, for example Nutrition reading `training.workouts`.

## Alternatives considered

| Option | Why not |
|---|---|
| Microservices from day 1 (as eShop) | Operational cost (many deployments, networks, databases) and distributed bugs, for one developer. Solves scaling problems we don't have |
| Classic layered monolith (no module boundaries) | Becomes a "big ball of mud"; no practice in boundaries, events or extraction |

## Consequences

- ✅ One deploy, one database server, cheap hosting (ADR 0006), easy debugging.
- ✅ Still teaches the hard parts: boundaries, events, outbox / inbox (ADR 0003), architecture tests that check the C# references between modules (NetArchTest).
- ✅ Extraction later is a known path: the module already owns its schema and talks through events.
- ❌ The boundaries can be broken by mistake. Automatic tests catch forbidden C# references. SQL that reads another module's tables must be caught in code review.
- ❌ One process: a memory leak or crash in one module affects all.

## Revisit when

A metric shows one module needs to scale or deploy on its own. Then: extract that module, put YARP in front (see ADR 0004).
