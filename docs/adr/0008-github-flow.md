# ADR 0008: GitHub Flow with squash merge

- **Status:** Accepted
- **Date:** 2026-11-03; updated 2026-12-17 (one branch per feature, what protects `main` today)

## Context

- I'm the only one working on the repo.
- Until the beta I only release (put a tag); no deploy yet. From the beta, I deploy when a feature is done and tested, not when a sprint ends.
- Today nothing on GitHub protects `main`: branch protection needs GitHub Pro or a public repo. Until the repo is public, a pre-push hook on my PC stops a direct push.

## Decision

- One long-lived branch: main.
- Each feature (Jira epic) gets its own branch, e.g. `feat/SF-1-stage-0` (type: feat, fix, chore, docs, refactor, test), deleted after the merge.
- Each small commit has its task key (SF-11). The PR page keeps them all, also after the branch is deleted.
- Changes reach main only through a PR with green CI.
- Merge type: squash merge (all branch commits become one commit on main).
- A release = a tag on main (v0.1.0).

```
╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮          ╭─────────────────────────╮
│ 1. BRANCH               │   push   │ 2. PULL REQUEST (PR)    │  green   │ 3. SQUASH MERGE         │   tag    │ 4. main                 │
│ feat/SF-1-stage-0       │─────────►│ CI: build, tests,       │─────────►│ I click "merge"         │─────────►│ 1 new commit            │
│ has many small commits  │          │ search for secrets      │          │ many commits → 1        │          │ + v0.1.0 = a release    │
╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯          ╰─────────────────────────╯
                                                  │
                                                  ╰─ RED? Fix it on the branch and push again.
```

- **Branch** (my own copy of the code to work on): `main` doesn't change while I work.
- **Squash merge** (all commits of a branch become one): `main` stays short and easy to read.
- **Tag** (a name on one commit, like `v0.1.0`): marks a release. A sprint leaves nothing in Git: it is only time.

## Alternatives considered

| Option | Why not |
|---|---|
| GitFlow (main + develop) | Extra layer; branch protection + CI already keep main safe; develop must be synced by hand |
| Push straight to main | Skips CI, so untested code reaches main and the next deploy |
| Normal merge commits | main fills with "wip" commits; one feature is hard to find or undo |
| Keep the old branches | The PR page already keeps every commit; after a year nobody knows which branch is alive |

## Consequences

- ✅ No develop branch to keep in sync with main.
- ✅ `main` reads as one commit per feature, with its tasks listed inside.
- ❌ Even a 1-line fix needs a branch + PR (a few extra minutes).
- ❌ Undoing that commit undoes the whole feature.

## Revisit when

- Someone else joins → smaller branches, one per task (1–3 days), because a colleague must review each one.
- The repo goes public → turn on branch protection for `main` and CodeQL in CI.
- I need to support two or more versions at the same time (e.g. app v1.2 and v1.3 in the stores) → add release branches (release/1.2) for fixes to the old version.
