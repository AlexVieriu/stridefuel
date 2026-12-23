# ADR 0006: Own PC, then an EU VPS with Docker Compose (secrets, backups, deploy, monitoring)

- **Status:** Accepted
- **Date:** 2026-10-07 (VPS for cost); 2026-10-13 (full operations design); 2026-12-17 (restore test runs on the EU server)

## Context

No budget (principle: Free). Health data must stay in the EU, with a data processing agreement from the host (GDPR Art. 9). One developer. The reference app, eShop, deploys to Azure Container Apps. The first stages have no real users.

## Decision

- **Hosting:** the developer's PC with Aspire until the first real user (a tunnel gives a public HTTPS URL for watch webhooks); then an **EU VPS** (~4 GB, ~€4–7/month; provider chosen before the beta) running **Docker Compose**, with Caddy in front (HTTPS; from the beta it balances 2 API copies, see ADR 0007). On the PC, the two-copies step runs Caddy as a container in the AppHost (sticky sessions for SignalR). No real users' health data ever on the PC.
- **Secrets:** .NET User Secrets on the PC; GitHub Actions secrets written at deploy into a root-only `.env`; **gitleaks** in CI.
- **Third-party tokens:** encrypted with ASP.NET Core Data Protection; key ring in Postgres, protected by a certificate backed up separately.
- **Backups:** nightly `pg_dump`, encrypted with `age`, sent off-site (Backblaze B2 / Hetzner Storage Box), kept 30 days; a **monthly automatic restore test** on the EU server, in a temporary Postgres container (GitHub Actions only starts it and sees "OK" or "failed"); an alert when there is no new backup in 26 h, or it is much smaller than the last one. RPO ≤ 24 h, RTO ≈ 1 h. After any real restore, everyone on the deleted-users list is deleted again. The `age` key that opens the backups: main copy in the developer's password manager, second copy on the server in a root-only file (for the restore test).
- **Deploy:** every PR = build, tests, gitleaks; CodeQL once the repo is public. Merge to `main` = images in GHCR tagged by commit → Trivy → manual approval → SSH: `.env`, migration bundle, `docker compose up` → wait for `/health` → automatic rollback; from the beta one API copy at a time, so a deploy has no downtime. Migrations follow expand → contract, with a 5 s `lock_timeout`. The app checks its settings at start; a wrong one fails `/health` and triggers the rollback.
- **Monitoring:** OpenTelemetry (Aspire dashboard on the PC); Sentry; an **external uptime check**; Prometheus + Grafana + Loki from the beta; Serilog structured logs with no health data.
- **Jobs:** Quartz.NET for timed jobs (one job every 15 min finds users by local time); the outbox relay is a `BackgroundService`.

```
A. A NEW VERSION GOES LIVE
╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮
│ 1. GITHUB: main         │  start   │ 2. GITHUB ACTIONS       │  waits   │ 3. THE DEVELOPER        │   SSH    │ 4. EU SERVER (VPS)      │
│ the PR is merged,       │─────────►│ builds the image, tag = │─────────►│ clicks "approve"        │─────────►│ new .env + migration,   │
│ all tests are green     │          │ commit; Trivy scans it  │          │                         │          │ new copy → /health      │
╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯
                                                                                                                            │
                                                                       /health FAILS? The old version comes back by itself ─╯

B. THE DATA IS COPIED EVERY NIGHT
╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮
│ 1. POSTGRES (VPS)       │   dump   │ 2. pg_dump + age        │  upload  │ 3. OTHER COMPANY        │ download │ 4. MONTHLY TEST         │
│ all the users' data     │─────────►│ one file, encrypted     │─────────►│ Backblaze / Hetzner     │─────────►│ restores the file:      │
│                         │          │ before it leaves        │          │ keeps it for 30 days    │          │ does it really work?    │
╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯
                                                                                       │
                                                                                       ╰─ NO NEW FILE IN 26 h, or much smaller? Alert.
```

- **VPS** (Virtual Private Server: a rented Linux machine): runs Caddy, the API, Postgres and RabbitMQ.
- **Image** (the app packed with everything it needs to run): the server only downloads it, so going back means starting the old one.
- **Migration** (a script that changes the database tables): runs before the new version starts.

## Alternatives considered

| Option | Why not |
|---|---|
| Azure | €50+/month once credits end |
| PaaS (Fly.io, Railway) | Unpredictable usage prices; RabbitMQ awkward; less to learn |
| Azure Key Vault on a VPS | Needs a stored secret to reach it ("secret zero"); no gain over GitHub secrets for one server |
| Coolify / Dokploy | Uses RAM, hides the pipeline |
| Manual deploys | Untraceable; builds on a small VPS |
| WAL-G continuous backup now | Overkill for a beta; planned for launch |
| Restore test on GitHub's runner | It opens real health data on a machine whose country we can't choose, and GitHub would need the key to all backups; both options are free |
| Hangfire | Paid features, community Postgres storage, jobs stored as serialized method calls |

## Consequences

- ✅ Tech cost ≈ €0 until the beta, ≈ €5–8/month in the beta.
- ✅ The host is replaceable: Compose file + backup restore. Recovery is part of the design: RPO / RTO, rollback, restore drills.
- ❌ Patching, backups and monitoring are our job.
- ❌ Single server: a VPS failure means downtime until restore (RTO ≈ 1 h).
- ❌ The restore test uses some server memory for a few minutes, and doesn't prove a rebuild on a new machine. Someone with root on the server could open the old backups too, but they could already read the live data.

## Revisit when

A second server or person → a vault; public launch or first paying user → WAL-G; full monitoring added → 8 GB VPS; a metric shows one server isn't enough → Container Apps / extraction.
