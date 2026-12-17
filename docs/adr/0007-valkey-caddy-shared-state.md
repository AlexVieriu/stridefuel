# ADR 0007: Valkey for shared state across app copies; Caddy in front of 2 API copies

- **Status:** Accepted (2026-12-09); updated 2026-12-17: the push only says "Today changed" and the page reloads (ADR 0009)
- **Date:** 2026-11-10 (updated 2026-12-09)

## Context

StrideFuel runs 2 API copies behind Caddy (load balancer): if one fails the other serves, traffic is spread across both, and we deploy one copy at a time without taking the app down.

Data a copy keeps in its own memory is invisible to the other copy, so both copies need one shared place for it. Without it, three features break:

- **SignalR push:** the browser is connected to copy 1, so a push sent from copy 2 is lost.
- **Login rate limit:** each copy counts its own attempts, so a limit of 5 becomes 10 with 2 copies.
- **L1 cache:** a target change clears the cache on one copy only, so the other copy keeps serving the old targets.

```
                                                                          ╭─────────────────────────╮
                                                                          │ API COPY 1              │          ╭──────────────────────────╮
                                                                    ╭────►│ own memory (L1):        │  share   │ VALKEY: shared memory    │
╭─────────────────────────╮          ╭─────────────────────────╮    │     │ Today, for max 30 s     │─────────►│ · which copy has Ana     │
│ ANA'S BROWSER           │   open   │ CADDY                   │    │     ╰─────────────────────────╯          │ · login tries: 3 of 5    │
│ opens Today             │─────────►│ the front door (HTTPS)  │────┤                                          │ · Today, cached          │
╰─────────────────────────╯          │ keeps Ana on one copy   │    │                                          │ · calls left to COROS    │
                                     ╰─────────────────────────╯    │                                          │ · AI questions left      │
                                                                    │                                          ╰──────────────────────────╯
                                                                    │     ╭─────────────────────────╮                      ▲
                                                                    │     │ API COPY 2              │  share               │
                                                                    ╰────►│ own memory (L1):        │──────────────────────╯
                                                                          │ Today, for max 30 s     │
                                                                          ╰─────────────────────────╯

VALKEY IS DOWN? The app still works, only slower: the copies read from Postgres, where the real data is (users, runs, targets, sessions).
COPY 1 IS DOWN? Caddy sends Ana to copy 2.
```

- **Valkey** (a very fast store that keeps data in memory, a free version of Redis): holds only what both copies must share.
- **Caddy** (a load balancer: it splits requests between copies): keeps Ana on the same copy, because the live connection (SignalR) needs it.
- **L1** (a copy's own memory): the fastest place to read from. When the targets change, RabbitMQ tells every copy to erase its L1.

## Decision

| # | Choice | Picked | Why | Trade-off accepted |
|---|---|---|---|---|
| 1 | Shared store | Valkey | Fast: shared state is read from memory, not from Postgres on every request. Partly a learning choice: Valkey is Redis-compatible, and at 2 copies and few users Postgres alone could do most of this job | One more container to run (memory, CPU, monitoring); its data is lost on restart |
| 2 | What goes into Valkey | Backplane, rate-limit counters, HybridCache L2, output cache, COROS token bucket, AI quotas (AI phase); not sessions, locks, messaging | Nothing is gone for good: each item can be got back from its own source (Postgres, a reconnect, a refill), so a Valkey restart only makes things slower, the user sees no error | Sessions stay in Postgres: one more DB trip per request (< 1 ms), so a bit more time and a bit more load on the DB |
| 3 | Load balancer in front of the 2 copies | Caddy; from the two-copies step it runs as a container in the AppHost, so the PC setup matches the VPS | Least work for a solo dev: HTTPS certificates are automatic, ~5 lines of config, sticky sessions for SignalR built in, mature enough for production | Smaller community than nginx: fewer answers online when something breaks, so I lean on the official docs and debug alone for longer |
| 4 | Cache invalidation across copies | b + a: RabbitMQ fan-out (each copy has its own exclusive queue, deleted when its connection closes, bound to `TargetsChanged`, and erases its own L1), with a short L1 lifetime as the safety net; the SignalR push only says "Today changed"; the page reloads and skips the cache read (ADR 0009). The Today entry is invalidated by every event that changes Today (`TargetsChanged`, `WorkoutCompleted`, plan changes) | A good product: when a user changes goals or the plan, every copy must drop the old targets right away. Stays with RabbitMQ (ADR 0003) and reuses the event the outbox already publishes | One temporary queue per copy + a small consumer to build. A copy that briefly disconnects misses the message (covered by the L1 lifetime). |
| 5 | L1 lifetime value | 30 s | Only a safety net behind the fan-out; new values within 30 s are fine for a synced workout | If a copy misses the fan-out message, it can serve old targets for up to 30 s |
| 6 | Behaviour when Valkey is down (per use) | Fail open per use, closed where open is unsafe; health = Degraded. Open: cache → read Postgres; login rate limit → a local in-memory counter per copy (+ lockout in Postgres: login must call Identity with `lockoutOnFailure: true`); SignalR backplane → pushes across copies are lost, the next refresh shows the right data. Closed: COROS token bucket → fetch jobs wait in RabbitMQ ; AI quotas → no AI call over quota | Real users can always log in and always see correct data; the attacker still can't keep guessing a password non-stop. COROS and AI closed: a doubled call rate could get us blocked by COROS or run up the AI bill | Slower reads (Postgres); the login limit is weaker (5 tries become 10 with 2 copies); pushes across copies are lost until Valkey is back; new COROS workouts and AI answers over quota wait until Valkey is back |
| 7 | Persistence | None, disposable | Nothing in Valkey is the only copy: every item can be rebuilt from its own source (Postgres, a reconnect, a refill), so saving it to disk would protect nothing and only add work | After a restart everything is read from Postgres again: slower, more load on the DB; rate-limit counters start again from 0 |
| 8 | Memory limit and eviction policy | A generous safety ceiling from the two-copies step (when Valkey first runs); measure under real traffic on the VPS, then pick the real `maxmemory` + eviction policy | We don't know yet how much memory the app takes: put things in, see what uses the most, then decide the limit and what to throw away | Until measured, the ceiling is a guess; without any ceiling Valkey could take the whole VPS RAM and the OOM killer could stop Postgres. The eviction policy must never throw out rate-limit counters: they are small, and security comes first |

## Options considered

Every option found, with the reason it was kept or rejected. Add a row when a new option is found; log it in "Discovered later".

| # | Choice | Option | Kept or rejected, and why | Source |
|---|---|---|---|---|
| 1 | Shared store | Valkey | Kept: fast shared memory, Redis-compatible, open licence (BSD) | Design review |
| 1 | Shared store | Postgres for all shared state | Rejected: a DB trip for every counter and cache read; Microsoft has no Postgres backplane for SignalR, only small community packages exist. At our size it could work, but we want the official Redis package, and Valkey also does the counters and the cache | Design review |
| 1 | Shared store | Redis (same protocol; licence history) | Rejected: same tool, but its licence changed twice (2024, 2025); Valkey stays open | redis.io/legal/licenses (checked 2026-11-10) |
| 2 | What goes into Valkey | Backplane, rate-limit counters, HybridCache L2, output cache, COROS token bucket, AI quotas | Kept: all rebuildable, losing them only slows things | Design review |
| 2 | What goes into Valkey | Sessions | Rejected: must survive a restart and be revoked instantly → Postgres | Design review |
| 2 | What goes into Valkey | Messaging | Rejected: messages must not be lost → RabbitMQ | Design review |
| 3 | Load balancer | Caddy | Kept: automatic HTTPS, ~5 lines of config, sticky sessions built in | Design review; sticky sessions required even with the backplane: learn.microsoft.com/aspnet/core/signalr/scale (checked 2026-12-09) |
| 3 | Load balancer | nginx | Rejected: certbot + more config; cookie stickiness only in the paid nginx Plus | Design review |
| 3 | Sticky sessions on the PC | SignalR WebSockets-only + `SkipNegotiation` (no sticky sessions needed) | Rejected: Caddy in the AppHost keeps the PC setup the same as the VPS | learn.microsoft.com/aspnet/core/signalr/scale (checked 2026-12-09) |
| 3 | Load balancer | YARP (Microsoft's .NET proxy) | Rejected for now: a whole extra .NET app to build and run; look again on the trigger below | Design review |
| 4 | Cache invalidation | a) Short L1 lifetime only | Kept as the safety net only: alone, a user who changes goals sees old targets | Docs: `LocalCacheExpiration` (checked 2026-11-10); "the in-memory cache in other servers isn't affected": learn.microsoft.com/aspnet/core/performance/caching/hybrid (checked 2026-12-09) |
| 4 | Cache invalidation | b) Fan-out queue per copy (RabbitMQ) | Kept: every copy erases its L1 right away; stays with RabbitMQ and reuses the outbox event | Found 2026-11-10 (see below); exclusive queues: rabbitmq.com/docs/queues (checked 2026-12-09) |
| 4 | Cache invalidation | c) Valkey pub/sub (publish-subscribe) | Rejected: fire-and-forget, and against our own rule (Valkey is not used for messaging) | Found 2026-11-10 (see below) |
| 4 | Cache invalidation | d) No L1 for this data (Valkey only) | Rejected: a copy's own memory (L1) is faster (~0 ms vs ~1 ms to Valkey) and keeps serving for up to 30 s when Valkey is down, instead of every read going to Postgres. The gain is small for targets (10–20 reads a day); the same b + a pattern serves hotter data later | Found 2026-11-10 (see below) |
| 4 | Push vs invalidation race | Push carries the new targets / re-fetch skips L1 / accept the race | First kept: the push carries the new targets. Replaced 2026-12-17 by "notify + reload that skips the cache read" (ADR 0009) | Found 2026-12-09 (see below) |
| 5 | L1 lifetime | 15 s, 30 s, 60 s | 30 s kept: only a safety net; fine for a synced workout (15 s costs and gains almost nothing more) | Design review |
| 6 | Valkey down | Degraded, fail open per use | Kept: users can always log in and always see correct data | Design review |
| 6 | Valkey down | Fail closed per use | Rejected: nobody could log in while Valkey is down | Design review |
| 6 | Login rate limit when Valkey is down | Fail open, no counting | Rejected: an attacker could guess a password non-stop | Found 2026-12-09 (see below) |
| 6 | Login rate limit when Valkey is down | Fail open to a local in-memory counter (+ lockout in Postgres) | Kept: weaker (5 tries become 10 with 2 copies), but still protected | Found 2026-12-09 (see below) |
| 6 | COROS token bucket / AI quotas when Valkey is down | Fail closed (fetch jobs wait in RabbitMQ; no AI call over quota) | Kept: open would double the call rate (COROS block risk) or the AI bill | Found 2026-12-09 (see below) |
| 7 | Persistence | None (disposable) | Kept: nothing in Valkey is the only copy | Design review |
| 7 | Persistence | AOF (append-only file on disk) | Rejected: protects data that is already rebuildable | Design review |
| 7 | Persistence | Replica (second data copy) | Rejected for now: one more Valkey to run; look again on the trigger below | Design review |
| 8 | Memory and eviction | Memory limit + eviction policy | Kept, value open: safety ceiling from the two-copies step, measure and decide on the VPS; never evict rate-limit counters | Design review |

## Backplane packages found (decide at the two-copies step)

Checked 2026-12-17 on Microsoft's docs and the NuGet pages only. Not checked yet: code quality, downloads, how active each project is.

| Package | Needs | Good | Watch out |
|---|---|---|---|
| [`Microsoft.AspNetCore.SignalR.StackExchangeRedis`](https://learn.microsoft.com/en-us/aspnet/core/signalr/redis-backplane) **(favourite)** | Valkey | Official; Valkey is there anyway for counters and cache | The docs name only Redis: prove it works with Valkey in a test |
| [`PostgreSignalR`](https://www.nuget.org/packages/PostgreSignalR) 1.1.0 | Postgres | No extra server; code close to the official Redis one | Community project |
| [`Nodsoft.AspNetCore.SignalR.PostgreSQL`](https://www.nuget.org/packages/Nodsoft.AspNetCore.SignalR.PostgreSQL) 0.1.3 | Postgres | No extra server | Early version; for low to medium traffic (its own README) |
| [`SignalR.Backplane.EFCore`](https://www.nuget.org/packages/SignalR.Backplane.EFCore) 1.1.0 | Postgres or other databases | Works through EF Core | Community project; doesn't use Postgres LISTEN/NOTIFY |
| [`Cocoar.SignalARRR.Server.Backplane.Postgres`](https://www.nuget.org/packages/Cocoar.SignalARRR.Server.Backplane.Postgres/) 5.2.2 | Postgres | Keeps a list of connections in the database | Part of a bigger framework we don't use |

- **Not an option for us:** Azure SignalR Service (paid, Microsoft advises it for apps hosted on Azure).
- **Lost messages:** with Redis / Valkey, a message sent while the server is down is never sent again; Nodsoft's package warns about the same during a reconnect. So the page must reload after a reconnect (ADR 0009).
- **Sticky sessions** stay needed with the Redis package, so Caddy's job doesn't change.

## Discovered later

Log every option that appears after the first pass: date, where it came from, which choice it changes.

| Date | Option found | Where | Changes choice |
|---|---|---|---|
| 2026-11-10 | Fan-out queue per copy (RabbitMQ fan-out exchange) | Design review | #4 |
| 2026-11-10 | Valkey pub/sub as the broadcast | Design review | #4 |
| 2026-11-10 | No L1 for targets | Design review | #4 |
| 2026-11-10 | Redis 8 adds AGPLv3 as a third licence option (May 2025) | redis.io/legal/licenses, checked 2026-11-10 | #1 (licence facts only; Valkey stays) |
| 2026-12-09 | Local in-memory counter as the login rate-limit fallback | Design review | #6 |
| 2026-12-09 | Race: the SignalR push can beat the fan-out invalidation; fix = the push carries the new targets | Design review | #4 |
| 2026-12-09 | SignalR needs sticky sessions on the PC too: Caddy as a container in the AppHost (alternative: WebSockets-only + SkipNegotiation) | Design review | #3 |
| 2026-12-09 | COROS token bucket and AI quotas must fail closed (open doubles the call rate) | Design review | #6 |
| 2026-12-09 | Today holds plan + targets: also invalidate on `WorkoutCompleted` and plan changes; push payload built from Postgres / the event | Design review | #4 |
| 2026-12-17 | Community Postgres backplanes for SignalR exist (list above) | NuGet, Microsoft docs | #1 (Valkey stays the favourite; final pick at the two-copies step) |

## Consequences

- ✅ Any copy can push to any user: the backplane passes the push to the copy that holds the connection.
- ✅ One shared login counter: 5 tries in total; only when Valkey is down does it become 10.
- ✅ Both copies drop old targets right away: the RabbitMQ fan-out delivers the change to every copy.
- ✅ If one copy dies, or during a deploy, the other keeps serving: no downtime.
- ❌ Two more services to run: Valkey and Caddy.
- ❌ More code to build: a queue per copy + a consumer that erases that copy's L1, a push + reload (ADR 0009), a local counter for when Valkey is down.
- ❌ A fan-out message missed during a short disconnect is gone for good, so a copy may serve old targets for up to 30 s (the L1 lifetime).
- ❌ Valkey down: reads go to Postgres (slower), pushes across copies are lost, the login limit becomes 10, new COROS workouts and AI answers over quota wait (health = Degraded).
- 🔒 Valkey lives only on the internal Docker network: no port open to the internet.
- 🔒 A password (AUTH) is needed to connect, and an ACL blocks dangerous commands like `FLUSHALL`.
- 🔒 Keys hold IDs only (e.g. `targets:42`), never names or emails.
- 🔒 Short TTLs, and deleting an account removes all the user's keys.

## Revisit when

| # | When this happens | Then consider |
|---|---|---|
| 1 | The app has real traffic to measure | Re-check each Valkey use: keep what 2 copies need (SignalR backplane, rate limit); keep the cache uses (L2, output cache, COROS bucket) only where measured |
| 2 | Some data in Valkey must survive a restart | Decide on evidence: move that data to Postgres (preferred, Valkey stays disposable) or turn on AOF |
| 3 | Valkey downtime measurably hurts users | A replica (a spare Valkey with a live copy of the data) |
| 4 | First extracted service, or a gateway for the mobile app | First a gateway, then extract services: YARP in front (as eShop's `mobile-bff`); the cookie contract stays the same |
| 5 | Users report old targets, or logs show missed fan-out messages | Lower the L1 lifetime (30 s → 5 s), or drop L1 for targets (option d) |
| 6 | Memory measured under real traffic on the VPS | Set `maxmemory` + an eviction policy that never drops rate-limit counters |
| 7 | The two-copies step starts | Pick the backplane package from the list above, after a short test |
