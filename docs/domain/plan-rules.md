# Training plan rules

How the engine turns race + km now + body into weekly km. All numbers are parameters. Paces: [golden-cases.md](golden-cases.md), P1–P7.
Source: **D** = the idea or limit comes from Daniels · **O** = our own number (estimate).

## Two calculators

| | Weekly km | The user sees |
|---|---|---|
| ✓ **Normal** (default) | The rules below; never above the growth limit | The plan |
| ⚠ **More km** | The user moves the peak up, to the More km limit | A warning: % above Normal, extra hours, injury risk |
| ⛔ **Too much / unsafe** | Blocked | Why, and what is possible: a lower peak, a shorter race or a later date |

Pain or 2 missed weeks → back to Normal.

## Weeks: race block + preparation

- **Race block:** 12 weeks (10 km, 16 km, half) or 16 (marathon), counted back from the race. Shorter: 10 km 4–11 weeks = ⚠, under 4 = ⛔;
  16 km and half under 12 = ⛔; marathon under 16 = ⛔.
- **Preparation** = the weeks before the block, never longer than the block. More time → the app adds a race or a test on the way:
  a half before a marathon, a 10 km before a half or 16 km, a 5 km test before a 10 km.
- **From zero, or under 13 km a week:** 8 run/walk weeks first (minutes, 3 days a week), on top of the preparation.

## Peak week (the most km in one week)

| Step | Rule | Source |
|---|---|---|
| First race | km now × 1.3 (Beginner) or × 1.5 (Intermediate, Advanced) × 1.05^(0.75 × weeks before the race block*) | O |
| Next races | last peak × 1.4 (under 60 km) or × 1.3 | O |
| Normal limit | the table below × run days (3 days 0.65 · 4 days 0.7 · 5 or more 1) | O |
| From zero, up to 10 km | at most 28 km | O |
| Already above the table | Normal keeps the km now | O |
| More km limit | Normal × 1.2; after 2,000 km in the app: last peak × 1.4 (under 60 km) or × 1.3 | O |

| Race | Normal limit: Beginner / Intermediate / Advanced | More km, never above | ⛔ if the Normal peak is under |
|---|---|---|---|
| 5 km | 35 / 55 / 80 km | 80 km | – |
| 10 km | 40 / 65 / 95 km | 95 km | 15 km |
| Half | 55 / 75 / 105 km | 120 km | 30 km |
| Marathon | 75 / 90 / 105 km | 135 km | 50 km |

\* All the weeks from today to the race block, counted before the app adds a race on the way.
Distances between two rows: in proportion (16 km sits between 10 km and half).

## Who can start a marathon plan

⛔ unless all three are true (our own numbers, O). Then the app offers a 10 km or a half first, or a later date.

1. **Enough time:** the Normal peak reaches 50 km.
2. **At least 4 run days a week.** With 3 days the Normal limit is 75 × 0.65 = 49 km.
3. **BMI under 30** when the race block (the last 16 weeks) starts.

Fewest weeks for a Beginner with 4 or more run days:

| Km a week now | 0, or under 13 | 13 | 20 | 30 | 39 or more |
|---|---|---|---|---|---|
| Weeks | 54 (8 run/walk + 46) | 46 | 34 | 23 | 16 |

## From week to week

| Rule | Number | Source |
|---|---|---|
| Rhythm | 3 load weeks + 1 lighter week (88%) | O |
| Weekly growth cap | at most +12% over the biggest of the last 3 weeks | O |
| Growth limit (Normal) | hold 3 weeks, then + 1.6 km for each weekly run, at most + 16 km | D |
| Growth limit (More km, first race) | at most 20% above the Normal growth limit | O |
| Shape | preparation climbs to 80% of the peak, the race block goes from 80% to 100% | O |
| 7 run days | only above 100 km a week, with More km | O |

## Sessions

| Session | Limit | Source |
|---|---|---|
| Long run | 30% of the week (25% from 64 km), at most 150 min | D |
| Long run, last 10 weeks before 16 km or longer | 40% of the week (30% from 64 km), at most 150 min | O |
| Threshold | 10% of the week, and 30 min (up to 64 km) · 36 (up to 113 km) · 45 (above) | D |
| Interval | 8% of the week, at most 10 km | D |
| Repetition | 5% of the week, at most 8 km | D |
| Hard sessions a week | 2; only 1 for Beginner, under 4 run days, lighter and taper weeks | O |
| From zero (first race) or BMI 30+ | 1 a week, only in the last 8 weeks | O |

## Around a race (% of the peak)

| Race | Weeks before | Race week, without the race | Weeks after |
|---|---|---|---|
| 5 km, 10 km | – | 40% | 60% |
| 16 km, half | 65% | 40% | 45% · 65% |
| Marathon | 75% · 60% | 30% | 35% · 50% · 65% |
| **On the way** (16 km or half) | 80% | 40% | 70% |

**On the way** = a race before a bigger goal, chosen by the user or added by the app. It never lowers the km of the goal: the peak limit
comes from the goal race.

## Body limits (BMI = weight ÷ height²)

| BMI | What the engine does |
|---|---|
| Under 18.5 | Km stay as now, More km closed, message: see a doctor or dietitian first |
| 30 or more, at the start of a race block | More km closed |
| 40 or more | Doctor's OK first, then the run/walk weeks |

The BMI steps are the usual health bands; what we do at each step is our own rule (O).
