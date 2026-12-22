# Domain rules

Target design, not built yet. Golden cases (known inputs → expected results): [golden-cases.md](golden-cases.md).

## Engine

Pure C# library: no DB, no HTTP. All numbers are configurable parameters.

```
StrideFuel.Engine/
│
├─ Assessment/
│     FitnessAssessment (walk/run test | race result | time trial) → Vdot
│     PacePredictor (Daniels / Gilbert, as in the prototype)
│
├─ Zones/
│     HeartRateZones (LTHR / HRmax)
│     PaceZones (VDOT)
│     later: PowerZones (FTP), SwimCss
│
├─ Planning/
│     PlanGenerator
│     Periodization (base → build → peak → taper)
│     SessionLibrary
│     IntensityDistribution (80/20)
│     GoalFeasibility
│     Adaptation (missed / extra / illness)
│
├─ Load/
│     SessionLoad (session-RPE = minutes × RPE; TRIMP when heart rate exists)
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
| Assessment | Walk/run test | Race result → VDOT |
| Plan | Walk-run, deloads | Periodization, intervals, tempo, MP long runs |
| Zones | Easy / moderate / hard | HR, pace, power |
| Load | Weekly volume cap, session-RPE | Prototype rules in V1; CTL / ATL / TSB chart from V1.1 (info only) |
| Nutrition | Weight-loss mode | Performance / maintenance mode |
| Fueling | Water + a little carbohydrate | 60–90 g carbs/h, carb loading, sodium |

## Safety rules (property-tested)

| Rule | Implementation |
|---|---|
| Screening | PAR-Q+ at sign-up; 18+ only |
| Calorie floor | Never below the higher of 1,200 kcal (women) / 1,500 (men) and BMR, checked last (see [Calorie floor](#calorie-floor)) |
| Weight goals | No goal below a healthy BMI; no deficit if underweight |
| RED-S | Low energy availability → block deficit + warn |
| Load spikes | Cap weekly increase (V1: max +12% vs the last 3 weeks); ACWR warning from V1.1 |
| Injury | Pain check-in → triage → reduce / pause plan |
| Disclaimer | Wellness app, not medical advice |

## Calorie floor

The lowest kcal we ever show = the higher of **1,200 (women) / 1,500 (men)** and **BMR** (kcal the body burns at rest, Mifflin-St Jeor).
It runs **last**, on each day's final number, after every other step (long-run move, carb loading). Sources: [sources.md](sources.md).

Worked numbers: [golden-cases.md](golden-cases.md) K1, K2 (Ana's rest days → 1,440), K5 (the 1,200 minimum), K6 (floor above maintenance).

- **Floor at or above maintenance** (kcal that keep the weight): no deficit + the message "Eating less isn't safe for you. Kcal stay steady."
- **Cost:** a slightly slower weight loss in some weeks; safety wins (plan §1.0).

## Where the engine differs from the prototype (`ComeBack-430-RO.html`)

The golden cases follow the engine rules. Without this list, a test whose number differs from the prototype looks like a bug, when it's a fix.

| Rule | Prototype | Engine |
|---|---|---|
| Calorie floor | Fixed 1,400 / 1,700 (rest day 1,350 / 1,650), checked before the 90-min move | max(1,200 / 1,500, BMR), checked last |
| NEAT (daily life factor) | 1.3 in weeks 1–12, then 1.35 | 1.3 for everyone, no switch (source still open, plan §17) |
| Day kcal | Base ± fixed offsets: training +150, rest −200, long run +300 | Daily life + that day's own run (km × kg) − deficit |
| Deficit limit B | 850 (women) / 1,100 (men) | 1,000 for everyone; sex counts through the floor and the 32% limit |
| Program form: deficit too high | Blocks a pace above 850 / 1,100 kcal a day | Blocks a pace above 1,000 kcal a day |
| Moving a 90-min day's deficit | Capped at 1,100 − deficit (men's limit, also for women) | Capped so no day passes min(1,000, 32% of maintenance) |
| Deficit rounding | Nearest 10 (can pass a limit: 1,045.6 → 1,050) | Down to 10 (1,045.6 → 1,040); day kcal stay nearest 10, half away from zero |
