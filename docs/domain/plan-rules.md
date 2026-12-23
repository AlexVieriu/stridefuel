# Training plan rules

How the engine turns race + km now + body into weekly km. All numbers are parameters. Paces: [golden-cases.md](golden-cases.md), P1–P14.
Source: **D** = the idea or limit comes from Daniels · **O** = our own number (estimate).

## Two calculators

| | Weekly km | The user sees |
|---|---|---|
| ✓ **Normal** (default) | The rules below; never above the growth limit | The plan |
| ⚠ **More km** | The user moves the peak up, to the More km limit | A warning: % above Normal, extra hours, injury risk |
| ⛔ **Too much / unsafe** | Blocked | Why, and what is possible: see [the form](#what-the-program-form-says) |

Pain or 2 missed weeks → back to Normal.

## Body limits

| BMI (weight ÷ height²) | What the engine does |
|---|---|
| Under 18.5 | Km stay as now, More km closed, message: see a doctor or dietitian first |
| Under 18.5 and under 13 km a week | Doctor's or dietitian's OK first, then run/walk, at most 13 km a week; only a 5 km until BMI 18.5 |
| 30 or more, when the weeks for a race start (preparation included) | More km closed for that race |
| 40 or more | Doctor's OK first, then the run/walk weeks |

The BMI steps are the usual health bands; what we do at each step is our own rule (O).

## Weeks: race block + preparation

| Race | Race block | With fewer weeks | From zero, at least |
|---|---|---|---|
| 5 km | 12 weeks | 4–11 = ✓ · under 4 = ⛔ | 12 weeks |
| 10 km | 12 | 4–11 = ⚠ · under 4 = ⛔ | 14 (with ⚠) |
| Half | 12 | ⛔ | 23 |
| Marathon | 16 | ⛔ | [Who can start](#who-can-start-a-marathon-plan) |

- **Race block** = the last weeks, counted back from the race.
- **Preparation** = the weeks before the block, not longer than the block. More time → the app adds a race or a test on the way:
  a half before a marathon, a 10 km before a half, a 5 km test before a 10 km.
- **Only if it costs nothing:** when the added race would lower the peak of the user's race, the app leaves it out.
  The preparation is then longer than the block.
- **From zero, or under 13 km a week:** 8 run/walk weeks first (minutes, 3 days a week), on top of the preparation.
  "At least" for 5 km = 8 + 4. For the others = the first weeks where the peak passes the smallest peak below (half: 20 reach 24.5 km, 23 reach 30).

The 8 run/walk weeks, the same 3 days a week (O). The total includes 10 min of easy walking. BMI under 18.5: week 8 = 11 + 1:

| Week | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 |
|---|---|---|---|---|---|---|---|---|
| Run + walk, min | 1 + 2 | 1 + 2 | 1.5 + 2 | 3 + 2 | 3 + 2 | 5 + 1 | 8 + 1 | 12 + 1 |
| Times | 6 | 8 | 8 | 5 | 6 | 5 | 3 | 3 |
| Total, min | 28 | 34 | 38 | 35 | 40 | 40 | 37 | 49 |

## Peak week (the most km in one week)

| Step | Rule | Source |
|---|---|---|
| First race | km now × 1.3 (Beginner) or × 1.5 (Intermediate, Advanced) × 1.05^(0.75 × weeks before the race block**) | O |
| First race = half | never under what someone from zero reaches at the same point, up to the smallest peak* | O |
| Next races | last peak × 1.4 (under 60 km) or × 1.3 | O |
| Normal limit | the table below × most run days picked (3 days 0.65 · 4 days 0.7 · 5 or more 1) | O |
| From zero, up to 10 km | at most 28 km. Half: the Normal limit. Marathon: the first-race rule, from 13 km | O |
| Level | From zero (run/walk) = the Beginner numbers. Beginner → Intermediate after 1,000 km (20 × km a week at sign-up + km in the plan) | O |
| Level for the limit | The level when the race block starts, also with only one race. Km counted before the app adds a race | O |
| Already above the table | Normal keeps the km now | O |
| More km limit | Normal × 1.2. After 2,000 km in the app: the higher of that and last peak × 1.4 (under 60 km) or × 1.3 | O |

| Race | Normal limit: Beginner / Intermediate / Advanced | More km, never above | ⛔ if the Normal peak is under |
|---|---|---|---|
| 5 km | 35 / 55 / 80 km | 80 km | – |
| 10 km | 40 / 65 / 95 km | 95 km | 15 km |
| Half | 55 / 80 / 105 km | 120 km | 30 km |
| Marathon | 75 / 90 / 105 km | 135 km | 50 km |

\* From 13 km a week: half = 15 weeks (23 from zero − 8 run/walk weeks).  
\*\* All the weeks from today to the race block, counted before the app adds a race on the way.

## Run days

The user picks the **most** run days (3–7). The km of the week decide how many are used, never more than picked.

| Km a week (Normal) | up to 40 | 41–63 | 64–100 | 101–115 | above 115 |
|---|---|---|---|---|---|
| Run days | 3 | 4 | 5 | 6 | 7 |

| Km a week (More km) | up to 19 | 20–40 | 41–64 | 65–115 | above 115 |
|---|---|---|---|---|---|
| Run days | 3 | 4 | 5 | 6 | 7 |

- **Minutes of a normal run (O):** at most 90 in Normal, 120 in More km (up to half a km more, from rounding). Not for the long run.
  1. Over it → one more run day, up to the days picked: one new day at a time, 3 weeks apart. It stays until the race.
  2. Still over it → fewer km that week, but never under the km a week now. A hard session gets fewer repeats.
  3. Example: woman, 70, 100 → 76 kg, marathon in week 54: 5 days = 63 km (before this rule: 78 km, runs up to 153 min), 7 days = 78 km.
- **From zero:** at most 4 days until the Normal plan adds up to 1,000 km (races included). After that week, up to the days picked.
  - A plan that stays under 1,000 km: 5, 6 and 7 can't be picked, and the form says why.
  - The peak limit × 0.7 (4 days) goes away only if the 1,000 km come before the race block starts.
  - Why: too many days at the start make people quit.
- **Already running more days?** The app keeps them: the most run days can't be fewer than the run days now, in Normal and More km.
  Under 20 km a week the plan uses at most 4, and the form says why: 13 km ÷ 5 = 2.6 km a run is too short.
- **With experience (O):** 6 or 7 picked → from week 130 of the plan, one more day every 4 weeks, up to the days picked.
  Same in Normal and More km. The weekly km don't change; the runs still average 4 km or more. Extra days = easy runs.
  Example: 7 picked, marathon in week 156: a plan with 4 days gets 5 (week 130), 6 (134) and 7 (138).
- **More km** has its own "most run days", with 6 as the default. Its days come earlier, because the km may grow
  only 1.6 km for each weekly run.
- **Easy km too long for the easy days?** The easy part of the hard sessions grows, not the number of days.

## From week to week

| Rule | Number | Source |
|---|---|---|
| Rhythm | 3 load weeks + 1 lighter week (88%) | O |
| Weekly growth cap | over the biggest of the last 3 weeks, at most: From zero 11% · Beginner 12% · Intermediate 13% · Advanced 14% | O |
| Growth limit (Normal) | hold 3 weeks, then + 1.6 km for each weekly run, at most + 16 km. From zero it starts at 13 km | D |
| After a race | km already reached before the race don't count for the Normal growth limit | O |
| Growth limit (More km) | first race: at most 20% above Normal · later races: one step (as above) every 4 weeks, never under Normal | O |
| Shape | preparation climbs to 80% of the peak, the race block goes from 80% to 100% | O |

## Sessions

| Session | Limit | Source |
|---|---|---|
| Long run | see [Long run](#long-run) | |
| Hard sessions a week | 2; only 1 for Beginner, under 4 run days, lighter and taper weeks; none in recovery weeks | O |
| From zero (first race) or BMI 30+ | 1 a week, always Threshold, only in the last 8 weeks | O |
| Which one, with 1 a week | Repetition → Interval from 8 weeks before the race (marathon 10) → Threshold in the last 5 weeks | O |
| Which one, with 2 a week | Repetition + Threshold → Interval + Threshold (same weeks as above) → Threshold + Interval in the last 5 | O |
| From 1 to 2 a week | the 2nd one starts 2 weeks or more after a new run day, never in the last 5 weeks before a race | O |
| The new 2nd session | for the first 3 weeks one of the two is always Threshold, the easiest to recover from | O |
| No hard session | when the easy runs of that week would be under 2.5 km | O |
| Threshold | 10% of the week, and 30 min (up to 64 km) · 36 (up to 113 km) · 45 (above) | D |
| Interval | 8% of the week, at most 10 km | D |
| Repetition | 5% of the week, at most 8 km | D |
| Length of a repeat | Threshold: one piece, from 8 km two equal parts · Repetition: 200 m | O |
| | Interval: 1 km · pace over 5:00 a km 800 m · over 6:15 600 m | O |
| Between repeats | easy jog: 400 m (Interval), 200 m (Repetition). Too tired → walk: hitting the paces matters most | O |
| Warm-up + cool-down on a hard day | 3 km + 2 km; under 30 km a week 1.5 km + 1 km | O |
| Race week | at most 4 runs, the race included | O |
| Rounding | every run to 0.5 km | O |
| Minutes of a run | from the VDOT of that week (P5), updated every week after the run/walk weeks | O |

## Long run

The longest of A, B and C, then the limits. Rounded down to 0.5 km.

| | Rule | When | Source |
|---|---|---|---|
| A | 30% of the week · from 64 km with 5 or more days 25% · with 3 days 40% | every week | D; the 40% and 4 days: O |
| B | 40% of the week (from 64 km 30%), at most 15.8 km (75% of a half) or the marathon limit of C | last 10 weeks before a half or marathon, load weeks | O |
| C | **a third of the week**, at most the km below | the same weeks as B | O, close to Sage's plans |

| C, at most | From zero, Beginner | Intermediate | Advanced |
|---|---|---|---|
| Half | 19 km | 24 km | 26 km |
| Marathon | 30 km | 32 km | 35 km |

| Limit | Number | Source |
|---|---|---|
| Growth | over the longest of the last 4 weeks: the same % as the weekly growth cap, or 1 km if that is more | O ([sources.md](sources.md)) |
| Time | 150 min | D |
| Time, last 10 weeks before a marathon | 180 min in load weeks, but never over 150 min two weeks in a row | O |

Example: Intermediate, 74 km a week, 5 days, before a half: A = 18.5 · B = 15.8 · C = 74 ÷ 3 = 24.7, at most 24 → **24 km**.

| Longest run, Normal, 5 run days | 10 km now | Peak week | Long run | Time |
|---|---|---|---|---|
| Beginner, 25 km a week now, half in week 24 | 1:00:00 | 50 km | 16.5 km | 115 min |
| Intermediate, 50 km now, half in week 16 | 45:00 | 80 km | 24 km | 134 min |
| Intermediate, 50 km now, marathon in week 24 | 45:00 | 90 km | 30 km | 165 min |
| Advanced, 70 km now, marathon in week 24 | 40:00 | 105 km | 35 km (weeks 19–21: 35, 30, 35) | 173 min |

30 km isn't forced: a slow runner reaches 180 min first, and a small week gives a shorter third.

## Around a race (% of the peak)

| Race | Weeks before | Race week, without the race | Weeks after | Next load week |
|---|---|---|---|---|
| 5 km, 10 km | – | 40% | 60% | 72% |
| Half | 65% | 40% | 45% · 65% | 72% |
| Marathon | 75% · 60% | 30% | 35% · 50% · 65% | 72% |
| **Half on the way** | 80% | 40% | 70% | 80% |

With More km, the next load week is at most 80%. After a half or marathon the weekly growth cap keeps it lower. All our own numbers (O).

**On the way** = a race before a bigger goal, chosen by the user or added by the app. It never lowers the km of the goal: the peak limit
comes from the goal race.

**Test race** = a race inside the race block of the next race (the last 16 weeks before a marathon, 12 before the others). All O.

- Automatic: the user adds the race, the app makes it a test race. Never a marathon, never longer than the goal: those stay official races.
- It takes the place of the hard sessions of that week. A half also takes the place of the long run. 5 and 10 km keep the warm-up and cool-down.
- No lighter weeks before it, no recovery weeks after it: the km of the week and the peak of the goal stay the same.
- Its time replaces the calculated VDOT (P10), so the paces change from that week.
- ⛔ in the last 3 weeks before a marathon (2 before the others), in the run/walk weeks and in recovery weeks.
- ⛔ when the biggest week before it is under the smallest peak for its distance ([table](#peak-week-the-most-km-in-one-week)).
- Example: Intermediate, 40 km a week now, marathon in week 24, 10 km in week 18: the peak stays 80 km. Week 18 (65 km) = 10 km race
  with 5 km warm-up and cool-down, 16 km long run, easy 11.5 + 11.5 + 11 km.

## Who can start a marathon plan

⛔ unless all three are true (our own numbers, O). Then the app offers a 10 km or a half first, or a later date.

1. **Enough time:** the Normal peak reaches the smallest peak ([table](#peak-week-the-most-km-in-one-week)).
2. **The user picks at least 4 run days.** With 3 days a Beginner's Normal limit is 75 × 0.65 = 49 km.
3. **BMI under 30** when the race block (the last 16 weeks) starts.

Fewest weeks for a Beginner with 4 or more run days:

| Km a week now | 0, or under 13 | 13 | 20 | 30 | 39 or more |
|---|---|---|---|---|---|
| Weeks | 54 (8 run/walk + 46) | 46 | 34 | 23 | 16 |

## What the program form says

Every ⛔ and ⚠ says why and what is possible instead.

| The user enters | Answer |
|---|---|
| A target weight that isn't under the weight now, with a weight-loss pace | ⛔ type a lower target, or choose "Keep weight" |
| Intermediate under 30 km a week now, or Advanced under 50 | ⛔ choose Beginner (or Intermediate). The race time still counts, so the paces stay right (O) |
| Beginner with more than 75 km a week now | ⛔ choose Intermediate, which needs a race or a test |
| Km a week now ÷ run days now over 20 (100 km ÷ 3 days = 33 km a run) | ⛔ check the km or the run days (from 13 km a week) |
| Last race faster than the world record for men or women ([sources.md](sources.md)) | ⛔ check the time |
| Age under 18 or over 90 · height under 130 or over 220 cm · over 140 km a week now (7 days × 20 km) | ⛔ |
| BMI over 45 (160 cm: 115.2 kg · 177 cm: 140.9 · 190 cm: 162.4) | ⛔ + the highest kg for this height. A doctor's OK doesn't open it (O) |
| BMI under 16 (177 cm: 50.2 kg) | ⛔ see a doctor first (O) |
| From zero, or under 13 km a week: can't walk 45 minutes without stopping | ⛔ walk first, then the run/walk weeks (O) |
| The minutes of a normal run keep the peak lower | ⚠ the peak + change: more run days (and their km), or a later race |
| Normal runs over the minutes because of the km a week now | ⚠ change: more run days |
| More run days picked than Normal uses | "✓ uses 5 of your 7 days: its km don't need more. Change: nothing." |
| More km closed by the BMI | The weight on the day the race weeks start, the limit in kg, and the first race date that opens it |
| Weeks since the race before, without its recovery weeks: fewer than the race block | ⚠ "only 8 weeks" · ⛔ when none are left |
| Too few weeks | ⛔ + the fewest weeks for this person + the race they can do on that date |
| Losing weight to a target under BMI 20 | ⛔ + the lowest allowed kg = 20 × height², rounded up |
| Losing weight to a target at BMI 20–22 | ⚠ below BMI 22, losing weight no longer raises the VDOT |
| Weight loss at the fast pace (1% a week) | ⚠ hard to keep: more hunger, worse sleep and training. 0.5% and 0.75% = ✓ |
| Weight loss that needs a deficit over 1,000 kcal a day (R5) | ⛔ + a slower pace (a later date or another target doesn't help) |
| Target weight not reached by race day | ⚠ + the kg they will really reach |
| Intermediate or Advanced without a race or test | ⛔ enter one, or choose Beginner: without it the app can't know the speed |
| A plan that reaches 7 run days | ⚠ no rest day + when it starts |
| A prediction that reaches the P6 limit | "The estimate stops at VDOT 55 (or your test + 3). Only your own test or race can show more." |
| No race or test yet (From zero, Beginner) | The speed the app estimates (P14) + "For a better prediction, run a 5 km race or test" |
| … and the 5 km time typed later | The start (or that plan week, P10) uses the real time; everything after it is calculated again |
| No race time | The realistic time + the next round time: the plan trains for that one (P11) |
| Race time (P7, P12) | ✓ realistic or ⚠ ambitious: the plan trains for it, + the realistic time and the weeks needed |
| Race time that is very hard | Strong ⚠ + what to change: More km, a later date or an easier time. Until then the plan trains as with no race time |
| Marathon under 3 h with a peak under 80 km | ⚠ "Your km are low for this time" + the number of days that allows 80 km or more |
| Race time that counts on losing weight | "This time depends on reaching X kg" + the time without the weight loss |
| Race time that needs a VDOT over 55 | ⛔ until: a test or race in the last 6 weeks + a medical check in the last 12 months. No race time: only ⚠ |

- **Why a very hard race time is ⚠, not ⛔:** the plan doesn't train for it, so the paces stay safe (P12, P13).
- **Weeks needed** = the first number of weeks where goal VDOT ÷ expected VDOT is ≤ 1.
- **Keeping the weight** is always allowed, also at BMI 18.5–20.
- **Why the pace, not a fixed number of kcal:** 700 kcal a day is 1.27% a week for 50 kg, but only 0.55% for 115 kg.
- **Source:** the prototype's form, except the fewest weeks, the ⚠ at the fast pace, the 80 km and the weight message (O).

Examples:

- Man, 178 cm, from zero, half in 12 weeks: "⛔ You need at least 23 weeks for a half. On your date you can run a 5 km."
- The same man, target 60 kg: "⛔ BMI 18.9 is too low. Choose at least 64 kg." (20 × 1.78² = 63.4)
- Ana, 10 km in 55:00, 8 weeks: "⚠ Very hard. Realistic: 59:57. You need about 32 weeks. For now the plan trains for 58:59."
  "To train for 55:00: 12 weeks or more, or an easier time: 57:10 or slower." (golden cases V6, V10: exactly 0.5 kg a week)
