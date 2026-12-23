# ADR 0005: Activity data through source adapters, no FIT files

- **Status:** Accepted
- **Date:** 2026-10-10 (adapters replace FIT upload); 2026-10-13 (no FIT reading); 2026-12-17 (Garmin in V1 if approved, COROS by polling first)

## Context

Completed runs drive the plan and the food targets. Product principle: **automate as much as possible; the user never handles files**. The first plan (2026-10-07) had users uploading FIT files from their watch; nobody does that. What each company allows (checked 2026-12-17):

| Company | Access |
|---|---|
| COROS | Self-service OAuth (the runner allows us to read their data), no application; no webhook, so we ask regularly. Partner API (webhook) only for a registered company with users |
| Polar | AccessLink: self-registration, webhooks; commercial terms still to confirm |
| Garmin | Program reopened on Oct 21, 2026. The Starter tier needs approval, sends data to us, limits the number of users |
| Apple, Samsung (and Garmin as backup) | Through Health Connect / Apple Health, readable only from a native phone app |
| Strava | Its terms block this use (see Alternatives) |

## Decision

- Every source has its own **adapter** that turns vendor data into one `CompletedActivity` (anti-corruption layer: vendor formats stop at the adapter).
- **V1:** one-tap "Done / Partial / Missed" + RPE + pain (works without a device); **COROS** (polling first, webhook with the Partner API), then **Polar** (webhook), then **Garmin** if it approves us. All server to server.
- **With the mobile app:** Health Connect / Apple Health in the React Native app (Samsung, Apple Watch, and Garmin if it refuses us); Suunto.
- **Later:** own GPS recording.
- **No FIT files:** the APIs return plain data, saved in Postgres: one row per run (summary + all heart-rate samples in one column). No file storage, no parser.
- One completion per planned workout; watch data replaces a manual tap but keeps its RPE. Without a device, load = minutes × RPE (session-RPE).

```
╭─────────────────────────╮           ╭─────────────────────────╮
│ ANA TAPS "DONE"         │    tap    │ ManualAdapter           │
│ + RPE, no watch needed  │──────────►│ planned run + RPE       │─────╮
╰─────────────────────────╯           ╰─────────────────────────╯     │
                                                                      │       ╭───────────────────────╮     ╭──────────────────────╮
╭─────────────────────────╮           ╭─────────────────────────╮     │       │ CompletedActivity     │     │ TRAINING MODULE      │
│ COROS CLOUD             │    JSON   │ CorosAdapter            │     │       │ one shape for all:    │ uses│ works the same for   │
│ e.g. sends 6000 metres  │──────────►│ COROS format → ours     │─────┼──────►│ 6 km, 36 min, source  │────►│ every source         │
╰─────────────────────────╯           ╰─────────────────────────╯     │       ╰───────────────────────╯     ╰──────────────────────╯
                                                                      │
╭─────────────────────────╮           ╭─────────────────────────╮     │
│ POLAR CLOUD             │    JSON   │ PolarAdapter            │     │
│ e.g. sends 6.0 km       │──────────►│ Polar format → ours     │─────╯
╰─────────────────────────╯           ╰─────────────────────────╯
```

- **Adapter** (a translator, like a travel plug): turns one company's format into ours.
- **CompletedActivity** (our own "finished run" object): has the same shape for every source.
- **RPE** (Rating of Perceived Exertion: how hard it felt, 1–10): gives the load without a watch, minutes × RPE.

## Alternatives considered

| Option | Why not |
|---|---|
| User FIT upload | Nobody uploads files manually; breaks the automation principle |
| Keep FIT parsing "just in case" | Builds something nobody may need; adds storage, orphan files and GDPR deletion work |
| Strava API | Its 2026 terms forbid combining its data with other user data (we need run + meals), caching it for more than 7 days, and using it with AI. It also mostly passes on data from other watches: we go to the source |
| Paid aggregators (Terra, Spike) | Cost; hides the integration work |

## Consequences

- ✅ Runs arrive by themselves; the engine never knows the source; a new watch brand is one new adapter.
- ✅ Simpler storage and GDPR deletion (rows only).
- ❌ V1 covers only COROS and Polar from the start; Garmin runners use one tap until Garmin approves us or the mobile app arrives.
- ❌ COROS by polling: a run arrives a few minutes late, and the number of users allowed without the Partner API isn't known yet.

## Revisit when

- Detailed data (laps, heart rate per second) comes only as FIT → an automatic converter inside that adapter, invisible to users.
- COROS approves us for the Partner API → webhook instead of polling.
- Garmin refuses us, or we reach its user limit → Health Connect / Apple Health, or the paid Enterprise tier.
