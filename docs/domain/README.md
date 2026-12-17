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
| Calorie floor | Never below minimum kcal / BMR × factor |
| Weight goals | No goal below a healthy BMI; no deficit if underweight |
| RED-S | Low energy availability → block deficit + warn |
| Load spikes | Cap weekly increase (V1: max +12% vs the last 3 weeks); ACWR warning from V1.1 |
| Injury | Pain check-in → triage → reduce / pause plan |
| Disclaimer | Wellness app, not medical advice |
