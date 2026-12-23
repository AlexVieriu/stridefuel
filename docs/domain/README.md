# Domain rules

Target design, not built yet. Each rule is written in one file only; the others link to it. Reading order = the order the engine works in:

| # | Step | Where |
|---|---|---|
| 1 | What the user enters | [Inputs](#inputs), below |
| 2 | Fitness → race time, paces | [golden-cases.md](golden-cases.md): rules P1–P14, cases V1–V13 |
| 3 | Weekly km, run days, sessions, messages | [plan-rules.md](plan-rules.md) |
| 4 | Kcal of each day | [golden-cases.md](golden-cases.md): rules R1–R9, cases K1–K6 |
| 5 | Safety checks | [Safety rules](#safety-rules-property-tested), below |
| 6 | Where the numbers come from | [sources.md](sources.md) |

## Inputs

| The user enters | Used for |
|---|---|
| Sex, age, height, weight now | BMR + floor (R1, R8), BMI limits, weight (P6), first speed without a race (P14) |
| Target weight + pace (0.5, 0.75 or 1% a week) | Deficit (R5), weight on race day |
| Km a week now, run days now, level | First weeks, peak, fewest weeks |
| Last race or test: distance + time | VDOT (P1). None yet: an estimate (P14); the app recommends a 5 km race or test |
| Races: distance + date | Weeks, race blocks, races on the way |
| Most run days, for Normal and for More km | Run days, Normal limit |
| Race time (optional) | P7, P11–P13 |
| Doctor's or dietitian's OK, recent test, medical check | Open a ⛔ |

| Changes during the plan | Used for |
|---|---|
| Km done, weight, new test or race | P9, P6, P10 |
| Days without running | P4 |
| Pain, 2 missed weeks | Back to Normal |

## Engine

Pure C# library: no DB, no HTTP. All numbers are configurable parameters.

```
StrideFuel.Engine/
│
├─ Assessment/
│     FitnessAssessment (race result | 5 km test | estimate, P14) → Vdot
│     PacePredictor (Daniels / Gilbert: golden-cases.md, P1–P4)
│
├─ Zones/
│     PaceZones (VDOT: P3, P13)
│     later: PowerZones (FTP), SwimCss
│
├─ Planning/
│     PlanGenerator (✓ Normal | ⚠ More km | ⛔)
│     Periodization (preparation → race block → taper)
│     SessionLibrary
│     IntensityDistribution (80/20)
│     GoalFeasibility (P7, P11, P12)
│     Adaptation (missed / extra / illness)
│
├─ Load/
│     SessionLoad (session-RPE = minutes × RPE)
│     FitnessFatigueForm (CTL / ATL / TSB, V1.1)
│     AcuteChronicRatio (warning only, V1.1)
│
├─ Nutrition/
│     EnergyNeeds (BMR + activity)
│     GoalMode (WeightLoss | Performance | Maintenance)
│     DailyCarbs (g/kg per day type)
│     Protein / Fat floors
│     RaceFueling (g carbs/h, sodium, fluid)
│     CarbLoading
│     GutTraining
│
└─ Safety/
      Guards applied to EVERY output (see Safety rules)
```

| Area | Beginner | Advanced |
|---|---|---|
| Assessment | Estimate (P14), then a 5 km race or test | Race result → VDOT |
| Plan | Walk-run, deloads | Periodization, intervals, tempo, MP long runs |
| Zones | Run/walk: minutes + talk test, then pace | Pace |
| Load | Weekly volume cap, session-RPE | Same rules in V1; CTL / ATL / TSB chart from V1.1 (info only) |
| Nutrition | Weight-loss mode | Performance / maintenance mode |
| Fueling | Water + a little carbohydrate | 60–90 g carbs/h, carb loading, sodium |

## Safety rules (property-tested)

| Rule | Implementation |
|---|---|
| Screening | PAR-Q+ at sign-up; 18+ only |
| Calorie floor | Checked last on every day's kcal: [golden-cases.md](golden-cases.md), R8 |
| Target weight, weight-loss pace | [What the program form says](plan-rules.md#what-the-program-form-says); no deficit if underweight (BMI under 18.5) |
| Km by BMI, marathon entry | [Body limits](plan-rules.md#body-limits) · [Who can start](plan-rules.md#who-can-start-a-marathon-plan) |
| RED-S | Low energy availability → block deficit + warn |
| Load spikes | [Weekly growth cap](plan-rules.md#from-week-to-week); ACWR warning from V1.1 |
| Injury | Pain check-in → triage → reduce / pause plan |
| Disclaimer | Wellness app, not medical advice |

## Where the engine differs from the prototype (`ComeBack-430-RO.html`)

The golden cases follow the engine rules. Without this list, a test whose number differs from the prototype looks like a bug, when it's a fix.

| Rule | Prototype | Engine |
|---|---|---|
| Training paces | Easy 62–70%, Interval 97.5%, Repetition 106% of VDOT | Daniels: Easy 63.2–72.8%, Interval 98%, Repetition from Interval (P3) |
| VDOT after time off | −0.4% a week after 28 days, at most 8% | Daniels: −0.3% a day without running after day 5, at most 20% |
| Training gain | From the start VDOT for the whole plan; 0.12 after week 32 | From the VDOT at BMI 22, the same for every weight; 0.22 stays (P5) |
| Weight change | 65% of the weight ratio | Daniels: 100% (VDOT × kg before ÷ kg after), up to the P6 limit |
| Marathon time | Km don't count | Counts the peak km (P8) |
| Time the plan trains for | The goal, at most 3% over the expected VDOT | Next round time, or the user's time up to 6% (P11, P12) |
| Weekly km | One calculator, up to 104 weeks | ✓ Normal / ⚠ More km / ⛔, up to 3 years: [plan-rules.md](plan-rules.md) |
| NEAT (daily life factor) | 1.3 in weeks 1–12, then 1.35 | 1.3 for everyone, no switch (source still open) |
| Day kcal | Base ± fixed offsets: training +150, rest −200, long run +300 | Daily life + that day's own run (km × kg) − deficit |
| Deficit limit B | 850 (women) / 1,100 (men) | 1,000 for everyone; sex counts through the floor and the 32% limit |
| Program form: deficit too high | ⚠ from 500 / 700 kcal a day, blocks above limit B | ⚠ at the fast pace (1% a week), blocks above limit B |
| Deficit rounding | Nearest 10 (can pass a limit: 1,045.6 → 1,050) | Down to 10 (1,045.6 → 1,040); day kcal stay nearest 10, half away from zero |
| Days without a deficit | Every run of 90+ min | Only the longest run of the week, if 90+ min (R7) |
| Moving that day's deficit | Capped at 1,100 − deficit (men's limit, also for women) | Capped so no day passes min(1,000, 32% of maintenance) |
| Calorie floor | Fixed 1,400 / 1,700 (rest day 1,350 / 1,650), checked before the 90-min move | max(1,200 / 1,500, BMR), checked last |
