# Messaging: from a run to the updated page (outbox, RabbitMQ, inbox, live push)

Target design, not built yet. It shows the "two copies" step: 2 API copies behind Caddy.

**Example:** Ana (user 42) taps "Done" after a 6 km run. Tomorrow's target changes from 2,200 to 2,650 kcal.

## Why an outbox

```
WITHOUT OUTBOX
 API ──► INSERT workout ──► COMMIT ✅
     └─► publish "WorkoutCompleted" ──► ❌ broker down / crash → targets never recalculated
```

With the outbox, the run and its message are saved together, so the message can't be forgotten.

## The full flow, step by step

```
BEFORE: ANA OPENS THE PAGE  (so the app can reach her later)
╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮
│ O1. ANA'S BROWSER       │   open   │ O2. CADDY               │ forward  │ O3. API COPY 1          │subscribe │ O4. VALKEY              │
│ opens Today             │─────────►│ picks copy 1 and keeps  │─────────►│ keeps the connection    │─────────►│ remembers:              │
│ sees 2,200 kcal         │          │ Ana there               │          │ open (SignalR)          │          │ user:42 → copy 1        │
╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯

A. ANA TAPS "DONE"  (she waits for the answer, so only the save happens here)
╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮
│ 1. ANA'S BROWSER        │   POST   │ 2. CADDY                │ forward  │ 3. API COPY 1: TRAINING │   save   │ 4. POSTGRES             │
│ "Done" + RPE + pain     │─────────►│ the front door (HTTPS)  │─────────►│ logged in? else 401     │─────────►│ ONE transaction:        │
│ + session cookie        │          │ keeps Ana on copy 1     │          │ Ana's workout? else 404 │          │ run + day load          │
│ + X-CSRF header         │          │                         │          │ completes the workout   │          │ + outbox 77 "not sent"  │
╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯
       ▲           ▲                                                                   │                                    │
       │           ╰── 5. "200 OK": the page shows "Done" now ─────────────────────────╯                                    │
       │                                                                                                                    │
       ╰── CRASH before "200 OK"? Ana taps again. One completion per workout, so the run is saved only once ────────────────╯

B. THE RELAY SENDS MESSAGE 77  (every ~1 second, in the background)
╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮
│ 6. POSTGRES             │   read   │ 7. RELAY (copy 1 or 2)  │ publish  │ 8. RABBITMQ             │ confirm  │ 9. RELAY                │
│ outbox row 77:          │─────────►│ locks row 77, so the    │─────────►│ puts 77 in 2 queues:    │─────────►│ got the confirm         │
│ WorkoutCompleted        │          │ other relay skips it,   │          │ · Nutrition (step 10)   │          │ → marks row 77 "sent"   │
│ "not sent"              │          │ then publishes 77       │          │ · Training  (step 14)   │          │                         │
╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯
             ▲                                                                                                              │
             ╰── CRASH before step 9, or RabbitMQ is down? Row 77 is still "not sent" → repeat from step 6 ─────────────────╯

C. NUTRITION HANDLES MESSAGE 77
╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮
│ 10. RABBITMQ            │ deliver  │ 11. API COPY 2:         │ no, new  │ 12. POSTGRES            │  commit  │ 13. NUTRITION           │
│ queue: nutrition.       │─────────►│ NUTRITION               │─────────►│ ONE transaction:        │─────────►│ sends the ack           │
│ workout-completed       │          │ is 77 in the inbox?     │          │ target 2,650 + inbox 77 │          │ → RabbitMQ deletes 77   │
│ 77 waits here           │          │ yes → skip to step 13   │          │ + outbox 78 "not sent"  │          │                         │
╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯
       ▲           ▲                                                                   │                                    │
       │           ╰── FAILS N times? Dead-letter queue → alert → fix → replay ────────╯                                    │
       │                                                                                                                    │
       ╰── CRASH before the ack? RabbitMQ delivers 77 again → repeat from step 10 ──────────────────────────────────────────╯

   14. AT THE SAME TIME, TRAINING does the same with its own queue (training.plan-adaptation): recalculates the load and adapts the plan.

D. MESSAGE 78 "TargetsChanged" TELLS THE APP  (it left the outbox like 77: steps 6 → 9)
             ╭─ deliver ───────────────────────────────────────────────────────────────╮
             │                                                                         ▼
╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮
│ 15. RABBITMQ            │ deliver  │ 16. EVERY API COPY      │          │ 17. ONE API COPY        │ publish  │ 18. VALKEY              │
│ gives 78 to:            │─────────►│ deletes Ana's old Today │          │ sends "Today changed"   │─────────►│ knows which copy has    │
│ · every copy (step 16)  │          │ from its own memory     │          │ to the group user:42    │          │ Ana's open page         │
│ · one copy   (step 17)  │          │ (L1 cache)              │          │ (no numbers inside)     │          │ → passes it to copy 1   │
╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯
                                                  ▲                                                             ▲
                                                  ╰─ MISSED IT? The old value                                   ╰─ DOWN? The push is lost.
                                                     lives max 30 seconds                                          Ana sees 2,650 when
                                                                                                                   she opens Today again

E. THE PAGE UPDATES BY ITSELF
╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮
│ 19. API COPY 1          │   push   │ 20. ANA'S BROWSER       │   GET    │ 21. API COPY 1          │   read   │ 22. POSTGRES            │
│ holds Ana's open        │─────────►│ hears "Today changed"   │─────────►│ skips the cache, asks   │─────────►│ workout: done           │
│ connection (SignalR)    │          │ asks for Today again    │          │ Training + Nutrition    │          │ target: 2,650           │
│                         │          │ (through Caddy)         │          │                         │          │                         │
╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯
                                            ▲           ▲                                                                   │
                                            │           ╰── 23. answer: saved in the cache, 2,200 → 2,650 on the page ──────╯
                                            ╰── INTERNET DROPS? After the reconnect, the page waits 0–5 s, then repeats from step 20
```

- **The message pattern is always the same:** save + outbox → relay → RabbitMQ → inbox + save.
- **`WorkoutCompleted` also starts D and E**, because it changes Today too. The page may reload twice, which does no harm.
- The copy numbers are only an example: any copy can do any job.

## When the run comes from a watch

This replaces steps 1–5: Ana doesn't tap, the run arrives by itself.

```
START 1, COROS: WE ASK THEM  (polling)
╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮
│ W1. TIMER (any copy)    │   save   │ W2. POSTGRES            │  relay   │ W3. RABBITMQ            │ deliver  │ GO TO W4                │
│ every few minutes:      │─────────►│ 1 outbox row per person │─────────►│ queue: coros-fetch      │─────────►│                         │
│ who has a COROS watch?  │          │ "ask for Ana's runs"    │          │ the job waits here      │          │                         │
╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯

START 2, POLAR (later COROS too): THEY CALL US  (webhook)
╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮
│ X1. POLAR CLOUD         │   POST   │ X2. API COPY (any)      │   save   │ X3. POSTGRES            │  relay   │ X4. RABBITMQ            │
│ has Ana's run           │─────────►│ reached through Caddy   │─────────►│ ONE transaction:        │─────────►│ queue: polar-fetch      │
│ calls us (webhook)      │          │ is it really Polar?     │          │ notice "run arrived"    │          │ the job waits here      │
│                         │          │                         │          │ + outbox row "not sent" │          │ then GO TO W4           │
╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯
             ▲                                                                         │
             ╰── "200 OK" at once. No answer? Polar calls again (still 1 notice) ──────╯

BOTH STARTS CONTINUE HERE
╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮
│ W4. API COPY (any)      │   GET    │ W5. COROS / POLAR API   │   data   │ 4. POSTGRES             │  relay   │ THEN THE SAME FLOW      │
│ TRAINING takes the job  │─────────►│ gives the new runs:     │─────────►│ same save as "Done":    │─────────►│ B → C → D → E           │
│ respects their limits   │          │ km, time, heart rate    │          │ run + day load          │          │ (from step 6)           │
│                         │          │                         │          │ + outbox 77 "not sent"  │          │                         │
╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯
                                                  ▲                                    ▲
                                                  │                                    ╰─ RUN ALREADY SAVED? Same run id → skipped.
                                                  ╰─ THEY ARE DOWN? The job tries again, with longer and longer waits.
                                                     Ana can still tap "Done". If both arrive: 1 run, watch data + her RPE.
```

- **Polling** (we ask COROS again and again "anything new?"): needs no approval, but the run arrives a few minutes later.
- **Webhook** (they call our address when a run is ready): faster. Polar has it now; COROS only with its Partner API.
- **Garmin, if approved:** also calls us, and the call already holds the run's summary, so the GET in W4 isn't needed.

## Who picks what

| | Caddy | RabbitMQ | Valkey |
|---|---|---|---|
| Carries | HTTP requests from outside | Jobs and events inside the app | Live messages for SignalR |
| Picks | Which copy receives the request | Which copy does the job | Nobody: it passes to the copies that subscribed |

## What is inside the outbox and the inbox

```
╭────────────────────────────────────────────────────────────────────────────────────╮    ╭────────────────────────────────────────╮
│ outbox.messages = "messages to SEND"                                               │    │ inbox.messages = "messages HANDLED"    │
│ ────────────────────────────────────────────────────────────────────────────────── │    │ ────────────────────────────────────── │
│ id │ type             │ payload                 │ occurred_at │ processed_at       │    │ message_id │ consumer  │ processed_at  │
│ 77 │ WorkoutCompleted │ user 42, workout 501…   │ 10:00:00    │ 10:00:01 (sent)    │    │ 77         │ Nutrition │ 10:00:02      │
│ 78 │ TargetsChanged   │ user 42, tomorrow       │ 10:00:02    │ NULL (not sent)    │    │ 77         │ Training  │ 10:00:02      │
╰────────────────────────────────────────────────────────────────────────────────────╯    ╰────────────────────────────────────────╯
```

The payload values are examples; real IDs are UUIDs. The columns:

```
outbox.messages (id uuid PK, type text, payload jsonb, occurred_at, processed_at NULL,
                 attempts int, last_error text)  + partial index WHERE processed_at IS NULL
inbox.messages  (message_id uuid, consumer text, processed_at, PRIMARY KEY (message_id, consumer))
```

- The relay reads up to 50 unsent rows every ~1 s with `SELECT … FOR UPDATE SKIP LOCKED`: two relays never take the same row at the same time.
- RabbitMQ exchange: `stridefuel.events` (topic). Routing key: `training.workout.completed.v1`.
- Two queues get this message: `nutrition.workout-completed` and `training.plan-adaptation`.

## Other problems and fixes

| Problem | Fix |
|---|---|
| Out of order | Recalculate from current state |
| Busy days | Each consumer has a prefetch limit (messages handled at once), so background work doesn't slow down Today |
| Outbox growth | Nightly job deletes sent rows older than 7 days, in small batches; no long transactions; partitioning later |
| Polling cost | Partial index, batches; `LISTEN/NOTIFY` later |
| Format changes | Versioned event types |
| Debugging | Correlation IDs + OpenTelemetry |

Reasons: [ADR 0003](../adr/0003-rabbitmq-own-outbox-inbox.md) (outbox, inbox) · [ADR 0007](../adr/0007-valkey-caddy-shared-state.md) (Valkey, Caddy, 2 copies) · [ADR 0009](../adr/0009-live-updates-notify-reload.md) (notify + reload).
