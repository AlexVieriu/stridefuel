# Architecture Decision Records

One file per big technical decision: context → decision → alternatives → consequences → revisit when.

| # | Decision | Status |
|---|---|---|
| [0001](0001-modular-monolith.md) | Modular monolith | Accepted |
| [0002](0002-postgresql-ef-core-dapper.md) | PostgreSQL, EF Core for writes, Dapper for heavy reads | Accepted |
| [0003](0003-rabbitmq-own-outbox-inbox.md) | Raw RabbitMQ.Client with own outbox, relay and inbox | Accepted |
| [0004](0004-duende-identity-bff-in-monolith.md) | Duende IdentityServer, BFF inside the monolith | Accepted |
| [0005](0005-activity-adapters-no-fit-files.md) | Activity data through source adapters, no FIT files | Accepted |
| [0006](0006-vps-docker-compose-operations.md) | Own PC, then EU VPS with Docker Compose (secrets, backups, deploy, monitoring) | Accepted |
| [0007](0007-valkey-caddy-shared-state.md) | Valkey for shared state across app copies; Caddy in front of 2 API copies | Accepted |
| [0008](0008-github-flow.md) | GitHub Flow: one branch per feature, squash merge, release tags | Accepted |
| [0009](0009-live-updates-notify-reload.md) | Live updates: notify + reload | Accepted |

**New ADR:** copy the structure of an existing one, use the next number, status "Proposed" until agreed.
