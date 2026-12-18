# Domain rules

Target design, not built yet. The golden cases (known inputs with the expected results) will be added here.

## Engine

Pure C# library: no DB, no HTTP. All numbers are configurable parameters.

```
StrideFuel.Engine/
│
├─ Assessment/
│     FitnessAssessment (walk/run test | race result | time trial) → Vdot
│     PacePredictor (Riegel)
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

Example: Ana's rest day. A normal rest day is 1,410 kcal, already under her BMR (1,440). In a long-run week it drops further: her
590 kcal/day deficit is off on the long-run day (90+ min), so 590 ÷ 6 ≈ 98 more goes on each other day. Both cases end at 1,440.

```
╭────────────────────────────╮                    ╭────────────────────────────╮                    ╭────────────────────────────╮
│                            │                    │                            │                    │                            │
│   ANA'S REST DAY TARGET    │   long run gets    │   REST DAY AFTER THE MOVE  │   floor checked    │   SHOWN ON TODAY SCREEN    │
│                            │   no deficit:      │                            │   last             │                            │
│   1,410 kcal               │ ─────────────────► │   1,410 − 98 = 1,312 kcal  │ ─────────────────► │   max(1,200, 1,440)        │
│                            │   its 590 kcal     │                            │                    │                            │
│   (with the 590 deficit)   │   → 6 days × 98    │   under her BMR 1,440  ✘   │                    │   = 1,440 kcal  ✔          │
│                            │                    │                            │                    │                            │
╰────────────────────────────╯                    ╰────────────────────────────╯                    ╰────────────────────────────╯
```

| Person | BMR | Maintenance | Floor | Shown |
|---|---|---|---|---|
| Ana · F 30 · 165 cm · 72 kg · 25 km/week | 1,440 | 2,201 | 1,440 (BMR) | training day 1,760 · rest day 1,440 (not 1,410, or 1,312 in a long-run week) |
| Woman · 65 · 150 cm · 50 kg · 10 km/week | 952 | 1,308 | 1,200 (minimum) | 1,200 (small deficit: 108) |
| Woman · 80 · 150 cm · 50 kg · walks 5 km/week | 877 | 1,175 | 1,200 (minimum) | 1,200, no deficit + message |

- **Floor at or above maintenance** (kcal that keep the weight): no deficit; show "Eating less isn't safe for you. Kcal stay steady."
- **Cost:** a slightly slower weight loss in some weeks; safety wins (plan §1.0).

## Where the engine differs from the prototype (`ComeBack-430-RO.html`)

The golden cases are copied from the prototype's numbers. Without this list, a test whose number differs from the prototype looks like a
bug, when it's a fix.

| Rule | Prototype | Engine |
|---|---|---|
| Calorie floor | Fixed 1,400 / 1,700 (rest day 1,350 / 1,650), checked **before** the long-run move: Ana's rest day → 1,410 (normal week), 1,312 (long-run week) | Higher of 1,200 / 1,500 and BMR, checked **last**: Ana's rest day → 1,440 in both weeks |
