# ADR 0003: Raw RabbitMQ.Client with our own outbox, relay and inbox

- **Status:** Accepted
- **Date:** 2026-10-07 (confirmed 2026-10-13)

## Context

Modules react to each other (a completed workout recalculates load and tomorrow's kcal). Watch webhooks must be answered within seconds and the follow-up work done later, at a pace the vendor's API allows. A message must never be lost when the broker is down, and a message delivered twice must change the data only once. Learning how messaging works underneath is also a goal of this project.

## Decision

- **RabbitMQ** as the broker, used through the plain `RabbitMQ.Client` library, no framework on top.
- **Transactional outbox:** the data change and the "message to send" are saved in the same database transaction.
- **Relay:** a `BackgroundService` reads the outbox and publishes with **publisher confirms**; marks a row sent only after the broker confirms.
- **Inbox:** each consumer records processed message IDs (UNIQUE) in the **same transaction** as the data change, so a redelivered message has no effect (idempotency).
- **Dead-letter queue** after a fixed number of retries, with an alert and a replay tool.
- Naming: `module.entity.event.v1` (e.g. `training.workout.completed.v1`).
- Starting point: eShop's `EventBus` + `IntegrationEventLogEF` (MIT), extended with the relay, confirms, inbox and dead-letter queue that eShop lacks (re-checked 2026-10-13).

**How a message travels** (example: Ana finishes a run)

```
╭────────────────────────╮         ╭────────────────────────╮         ╭────────────────────────╮         ╭────────────────────────╮
│ TRAINING               │  read   │ RELAY                  │ publish │ RABBITMQ               │ deliver │ NUTRITION              │
│ saves the run          │────────►│ checks the outbox      │────────►│ keeps the message      │────────►│ new ID → kcal + inbox  │
│ + a row in the outbox  │         │ every ~1 second        │◄confirm─│ in a queue             │         │ ID already seen → skip │
╰────────────────────────╯         ╰────────────────────────╯         ╰────────────────────────╯         ╰────────────────────────╯
            ▲                                  ▲                                                                     ▲
            │                                  │                                                                     │
  one transaction:                   marks the row "sent"                                                  fails N times → dead-letter
  both saved, or none                only after the confirm                                                queue + alert + replay
```

Full map with the tables: [messaging](../architecture/messaging.md).

## Alternatives considered

| Option | Why not |
|---|---|
| MassTransit | Licence change (commercial from v9); hides exactly what we want to learn |
| MediatR for in-process messaging | Licence change (v13 commercial); own decorators instead |
| Azure Service Bus | Cost and lock-in; doesn't fit a VPS |
| In-process events only | Lost on crash; no retries or pacing for the vendor APIs |

## Consequences

- ✅ The design loses nothing when the broker is down: outbox, confirms, idempotent consumers, dead-letter replay.
- ✅ No licence risk, no vendor lock-in.
- ❌ More code to write and test than a framework (retries, serialization, topology, monitoring of queue depth and outbox delay).
- ❌ Ordering is not guaranteed across messages; consumers must recompute from stored state, not from the message alone.

## Revisit when

The amount of hand-written messaging code becomes a maintenance burden, or a second team joins. Then reconsider a framework or a managed broker.
