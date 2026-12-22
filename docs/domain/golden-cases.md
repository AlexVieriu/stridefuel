# Golden cases (DRAFT, SF-17)

A golden case = known inputs → the exact expected output. Each one becomes an engine test; a changed number means a changed rule.
Status: **draft, ready for review**: VDOT and race goals (V1–V13), kcal (K1–K6). Sources: [sources.md](sources.md).

## VDOT rules (running fitness as one number; Daniels / Gilbert)

| # | Rule | Status |
|---|---|---|
| P1 | **VDOT from a race**: speed v (m/min), time t (min): VO2 = −4.6 + 0.182258 v + 0.000104 v² | Daniels / Gilbert |
| | share of max = 0.8 + 0.1894393 e^(−0.012778 t) + 0.2989558 e^(−0.1932605 t) · VDOT = VO2 ÷ share | |
| P2 | **Predicted time** = the time whose VDOT equals the runner's VDOT (solved by bisection) | Daniels / Gilbert |
| P3 | **Paces** = the speed at VDOT × share: Easy 63.2–72.8% · Threshold 88% · Interval 98% (from VDOT 31) | Fitted to Daniels |
| | Interval under VDOT 31 = Threshold − 8 s per 400 m (− 1.2 s more for each VDOT point above 28) | |
| | Repetition = Interval − 8 s per 400 m (− 7 from VDOT 48, − 6 from VDOT 50) | |
| P4 | **Break**: VDOT × (1 − 0.003 × (days without running − 5)), no drop up to 5 days, at most − 20% | Fitted to Daniels |
| P5 | **Training gain** per week, on **L = the VDOT at BMI 22**: +0.35 (weeks 1–16) · +0.22 (17 and later), × (52 − L) ÷ 32, kept in ⅓–1 | ⚠ our estimate |
| P6 | **Weight**: L = VDOT × kg ÷ kg at BMI 22. VDOT of a day = L × kg at BMI 22 ÷ **kg of that day**; no weight counts below BMI 22 | Daniels |
| | Predicted VDOT (with P8) stops at the higher of **55** and own test + 3. Own test over 55: weight loss doesn't count | ⚠ our estimate |
| P7 | **Goal check**: goal VDOT ÷ expected end VDOT: ≤ 1 realistic · ≤ 1.06 ambitious · above: very hard (+ realistic time, weeks) | ⚠ our estimate |
| P8 | **Km factor**, marathon only = 1 − 0.15 × (1 − peak km ÷ 75), km counted up to 120. Multiplies the VDOT on race day | ⚠ our estimate |
| | Already over 75 km a week, or VDOT from a marathon: factor of the peak ÷ factor of the km now (no bonus for km already run) | |
| P9 | **Training really done**: gain × km run ÷ km planned | ⚠ our estimate |
| P10 | **New test or race**: its VDOT replaces the calculated one; the week count goes on | Engine |
| P11 | **No time picked**: the plan trains for the next round time − 1 s. Steps: 5 km 30 s · 10 km 1 min · half 2 min · marathon 5 min | Our rule |
| P12 | **Time picked**: the plan trains for it when P7 ≤ 1.06. Above: it trains for the P11 time, and the form says what to change | Our rule |
| P13 | **Paces of a week**: P3 with VDOT of that week × (1 + (VDOT of the plan's time ÷ expected VDOT − 1) × week ÷ weeks to the race) | Our rule |
| | Never under the VDOT of that week. The race pace grows the same way and ends exactly at the plan's time | |
| P14 | **No race or test yet**: L = 56.363 + 1.921 × a − 0.381 × age − 0.754 × 22 + 10.987 (men) − 5.7 (safety margin) | [sources.md](sources.md) |
| | **a** = 1 From zero, 3 Beginner. L stays in 20–33 From zero, 24–37 Beginner. The first race or test replaces it (P10) | ⚠ our estimate |

Tests compare VDOT to ±0.01 and times to ±1 s. Shown: VDOT to 1 decimal, paces and times to the second.

## V1–V5: race result, paces, break, weight change (Ana = woman, 30 years, 165 cm, 72 kg, as in K1)

| Case | Input | Calculation | Expected |
|---|---|---|---|
| V1 | Ana runs 10 km in 65:00 | P1 | VDOT **29.35** |
| V2 | 5 km in 30:00 | P1, then P2 | VDOT **30.82** → predicted 10 km **1:02:23** |
| V4a | Ana, 30 days without running | 29.35 × (1 − 0.003 × (30 − 5)) = 29.35 × 0.925 | **27.15** |
| V4b | Ana, 200 days without running | drop capped at 20%: 29.35 × 0.80 | **23.48** |
| V5a | Ana 72 → 66 kg | 72 ÷ 66 | × **1.091** |
| V5b | Ana 72 → 58 kg (BMI 22 = 59.9 kg) | 58 counts as 59.9: 72 ÷ 59.9 | × **1.202** |
| V5c | Man 1.80 m, 150 → 120 kg | 150 ÷ 120 | × **1.250** |
| V5d | Man 107 → 72 kg, 50 km a week, 10 km in 45:00, marathon in 132 weeks | 45.3 × 107 ÷ 72 = 67.3, over 55: stops at **55** (P6) | **2:55:55** |
| V11 | Man 75 kg, 178 cm, Advanced, 50 km a week, 6 days, 10 km in 45:00, marathon week 52 | VDOT 45.3 → 49.5 × 1.06 (P8, peak 105 km) = 52.4 | **3:03:13** |

| V3: VDOT → paces (min:s per km) | Easy | Threshold | Interval | Repetition | Predicted 10 km |
|---|---|---|---|---|---|
| 20 | 10:03–11:07 | 8:45 | 8:25 | 8:05 | 1:28:54 |
| 29.35 (Ana) | 7:33–8:24 | 6:31 | 6:07 | 5:47 | 1:05:00 |
| 40 | 5:56–6:38 | 5:06 | 4:40 | 4:20 | 50:01 |
| 60 (very fit) | 4:17–4:48 | 3:40 | 3:22 | 3:07 | 35:22 |

## V6 and V10: Ana's goal, 10 km in 55:00 (goal VDOT 35.77)

Start VDOT 29.35. Weight: 0.5 kg a week less, from 72 to 66 kg (BMI 22 = 59.9 kg). L = 29.35 × 72 ÷ 59.9 = **35.28**.
Week 1: L = 35.28 + 0.35 × (52 − 35.28) ÷ 32 = 35.46; VDOT = 35.46 × 59.9 ÷ 71.5 = **29.71**. The same every week:

| Weeks | End weight | L | End VDOT | Goal ÷ end | V6: verdict | Realistic | V10: no time picked, trains for | V10: 55:00 picked, trains for |
|---|---|---|---|---|---|---|---|---|
| 8 | 68 kg | 36.69 | 32.32 | 1.107 | **Very hard** | 59:57 | **58:59** | **58:59** (1.107 is over 1.06) |
| 12 | 66 kg | 37.35 | 33.89 | 1.056 | **Ambitious, but possible** | 57:35 | **56:59** | **55:00** |
| 32 | 66 kg | 39.44 | 35.79 | 0.999 | **Realistic** | 54:58 | **53:59** | **55:00** |

- **V6, weeks needed for "realistic"** = **32**: 35.79 ≥ 35.77 (31 weeks: 35.72).
- **V10, with 8 weeks:** **12 weeks** or more (1.056; 11: 1.068), or **57:10**: 32.315 × 1.06 = 34.25 → 57:04, up to 10 s (half, marathon: 1 min).
- **V10, paces (P13)** for 55:00 in 12 weeks (35.77 ÷ 33.89 − 1 = 0.0555):

| Week | VDOT of that week | × | VDOT for the paces | Easy | 10 km pace |
|---|---|---|---|---|---|
| 6 | 31.55 | 1 + 0.0555 × 6 ÷ 12 = 1.028 | 32.43 | 6:59–7:48 | **5:59** |
| 12 | 33.89 | 1.0555 | 35.77 | 6:28–7:14 | **5:30** |

## V7: marathon, the km factor (P8)

A runner with VDOT 40 on race day, 20 km a week at sign-up:

| Peak week | Factor | VDOT for the marathon | Time |
|---|---|---|---|
| 35 km | 1 − 0.15 × (1 − 35 ÷ 75) = 0.92 | 36.80 | 4:05:52 |
| 75 km | 1 | 40.00 | 3:49:37 |
| 90 km | 1.03 | 41.20 | 3:44:05 |
| 120 km or more | 1.09 | 43.60 | 3:33:49 |
| 120 km, already 90 km a week at sign-up | 1.09 ÷ 1.03 = 1.058 | 42.33 | 3:39:08 |

## V8 and V9: the training gain (P9, P5)

- **V8**, Ana, 16 weeks, stays at 72 kg, 10 km: all km done 31.59 = **1:01:06** · 80% 31.17 = **1:01:48** · 60% 30.74 = **1:02:31**
- **V9**, L = 45: (52 − 45) ÷ 32 = 0.22 is under the minimum, so ⅓ counts. 18 weeks: (16 × 0.35 + 2 × 0.22) ÷ 3 = **+2.01**
  (Daniels: +2) · 26 weeks: (16 × 0.35 + 10 × 0.22) ÷ 3 = **+2.60** (Daniels: +3)

## V12 and V13: no race or test yet (P14)

| V12: speed now | From zero: L → VDOT → 5 km | Beginner: L → VDOT → 5 km |
|---|---|---|
| Man, 37, 177 cm, 107 kg | 32.89 → 21.18 → **40:45** | 36.73 → 23.66 → **37:17** |
| Ana, 30, 165 cm, 72 kg | 24.57 → 20.44 → **41:55** | 28.41 → 23.63 → **37:19** |
| Woman, 60, 160 cm, 65 kg (lowest L) | 20 → 17.33 → **47:42** | 24 → 20.80 → **41:21** |
| Man, 25, 180 cm, 75 kg (highest L) | 33 → 31.36 → **29:34** | 37 → 35.16 → **26:52** |

**V13**, the first man, 107 → 72 kg, at most 5 run days, half in weeks 42, 68 and 114, marathon in weeks 94 and 132 (✓):

- **From zero**, peak 86 km: 32.89 + 132 weeks of training = 45.51; × 68.9 ÷ 72 = 43.57; × 1.022 (P8) = 44.52 → **3:30:07**
- **Beginner**, peak 89.5 km: 36.73 → 47.90; × 68.9 ÷ 72 = 45.85; × 1.029 = 47.18 → **3:20:12**, the same from 13, 20, 30 or 40 km a week now

## Kcal rules, in the order the engine runs them

| # | Rule | Status |
|---|---|---|
| R1 | **BMR** (kcal the body burns at rest) = 10 × kg + 6.25 × cm − 5 × age − 161 (women) / + 5 (men) | Mifflin-St Jeor |
| R2 | **Daily life** = BMR × **1.3** (NEAT: kcal for daily life without training), same for everyone | ⚠ no source |
| R3 | **Run kcal** = km × kg, on the day of the run (pace barely changes the cost per km) | Prototype |
| R4 | **Maintenance** (kcal that keep the weight) = daily life + this week's km × kg ÷ 7 | Prototype |
| R5 | **Deficit** (kcal eaten below maintenance) = the smallest of A · B · C: | |
| | A pace need = kg × pace % × 7,700 ÷ 7 (7,700 kcal ≈ 1 kg of body fat) | Prototype |
| | B fixed limit = **1,000** (women and men) | [sources.md](sources.md) |
| | C = 32% of maintenance | ⚠ no source |
| R6 | **Day kcal** = daily life + that day's run kcal − deficit | Engine |
| R7 | **Longest run of the week, if 90+ min**: that day = daily life + run kcal, no deficit. Its share moves to the other days: | 90-min mark: sourced |
| | move per day = deficit ÷ 6, but no day's deficit above min(B, C). Other runs of 90+ min keep the deficit | Engine |
| R8 | **Floor** = the higher of 1,200 (women) / 1,500 (men) and BMR. Runs **last**, after every other step (R7, carb loading) | SF-16 |
| | Floor ≥ maintenance → no deficit + message "Eating less isn't safe for you. This plan has no deficit." | |
| | Cost: a slightly slower weight loss in some weeks; safety wins (plan §1.0). Race weeks count like any other week | |
| R9 | **Rounding**: deficit **down** to 10 · day kcal to the nearest 10, half away from zero · BMR to 1 for the floor only | Engine |

Calculations use exact values (BMR 1,440.25, not 1,440); only the results above are rounded.
**Real deficit** = (maintenance × 7 − the week's shown kcal) ÷ 7: what the user really saves after R7 and the floor.

## The people in K1–K6

| Case | Person | Pace (weight lost per week) | Runs (km, minutes) |
|---|---|---|---|
| K1 | Ana · F · 30 · 165 cm · 72 kg | moderate 0.75% = 0.54 kg | Tue 6 · Thu 6 · Sat 7.5 (60 min) · Sun 5.5 = 25 km |
| K2 | Ana, a bigger week | same | Tue 9 · Thu 9 · Sat 12 (96 min) · Sun 10 = 40 km |
| K3 | Maria · F · 40 · 170 cm · 95 kg | fast 1% = 0.95 kg | Tue 8 · Wed 6 · Thu 8 · Sat 12 (105 min) · Sun 6 = 40 km |
| K4 | Ion · M · 40 · 180 cm · 110 kg | fast 1% = 1.10 kg | same as Maria = 40 km |
| K5 | Woman · 65 · 150 cm · 50 kg | moderate 0.75% = 0.38 kg | Tue 5 · Sat 5 = 10 km |
| K6 | Woman · 80 · 150 cm · 50 kg | moderate 0.75% = 0.38 kg | Sat 5 (run-walk) |

Long runs in K1–K4 follow the 30% limit ([plan-rules.md](plan-rules.md)). K5 and K6 test only the kcal floor.
K3 and K4 need over 1,000 kcal a day (A = 1,045 and 1,210), so the program form blocks them. They test the second safety net: the engine
caps the deficit for any input, for example a plan saved before a rule changed.

## K1: Ana, normal week (long run 60 min)

| Step | Calculation | Result |
|---|---|---|
| BMR | 10 × 72 + 6.25 × 165 − 5 × 30 − 161 | 1,440.25 → floor **1,440** |
| Daily life | 1,440.25 × 1.3 | 1,872.3 |
| Maintenance | 1,872.3 + 25 × 72 ÷ 7 (= 257.1) | 2,129.5 |
| Deficit | min(A 594.0 · B 1,000 · C 681.4) = 594.0 → down to 10 | **590** |

| | Mon rest | Tue 6 km | Wed rest | Thu 6 km | Fri rest | Sat 7.5 km | Sun 5.5 km | Week |
|---|---|---|---|---|---|---|---|---|
| 1,872.3 + run − 590 | 1,280 | 1,710 | 1,280 | 1,710 | 1,280 | 1,820 | 1,680 | |
| **Shown (after floor)** | **1,440** | **1,710** | **1,440** | **1,710** | **1,440** | **1,820** | **1,680** | **11,240** |

Real deficit: (2,129.5 × 7 − 11,240) ÷ 7 = **524 a day**. The floor adds 160 on each rest day.

## K2: Ana, a bigger week with a long run over 90 min

- Maintenance: 1,872.3 + 40 × 72 ÷ 7 (= 411.4) = 2,283.8 · min(A 594.0 · B 1,000 · C 730.8) → deficit **590**.
- Sat: no deficit → 1,872.3 + 12 × 72 (= 864) = **2,740**.
- Move: 590 × 1 ÷ 6 = **98.3** a day; 590 + 98.3 = 688.3 stays under min(B, C) = 730.8.

| | Mon rest | Tue 9 km | Wed rest | Thu 9 km | Fri rest | Sat 12 km, 96 min | Sun 10 km | Week |
|---|---|---|---|---|---|---|---|---|
| 1,872.3 + run − 590 − 98.3 | 1,180 | 1,830 | 1,180 | 1,830 | 1,180 | 2,740 (no deficit) | 1,900 | |
| **Shown (after floor)** | **1,440** | **1,830** | **1,440** | **1,830** | **1,440** | **2,740** | **1,900** | **12,620** |

Real deficit: (2,283.8 × 7 − 12,620) ÷ 7 = **481 a day**.

## K3–K6: what limits the deficit

| Case | BMR → floor | Daily life | Maintenance | A · B · C → deficit | Move per day |
|---|---|---|---|---|---|
| K3 Maria: C decides | 1,651.5 → **1,652** | 2,147.0 | 2,689.8 | 1,045.0 · 1,000 · 860.7 → **860** | 860 ÷ 6 = 143, but C leaves 860.7 − 860 → **1** |
| K4 Ion: B decides | 2,030 → **2,030** | 2,639.0 | 3,267.6 | 1,210.0 · 1,000 · 1,045.6 → **1,000** | 0: already equals min(B, C) = 1,000 |
| K5: the 1,200 minimum decides | 951.5 → **1,200** | 1,237.0 | 1,308.4 | 412.5 · 1,000 · 418.7 → **410** | – |
| K6: floor above maintenance | 876.5 → **1,200** | 1,139.5 | 1,175.2 | floor 1,200 ≥ maintenance 1,175 → **no deficit** | – |

| Shown | Mon | Tue | Wed | Thu | Fri | Sat | Sun | Week | Real deficit |
|---|---|---|---|---|---|---|---|---|---|
| K3 | 1,652 | 2,050 (8 km) | 1,860 (6 km) | 2,050 (8 km) | 1,652 | 3,290 (12 km, 105 min) | 1,860 (6 km) | **14,414** | **631 a day** |
| K4 | 2,030 | 2,520 (8 km) | 2,300 (6 km) | 2,520 (8 km) | 2,030 | 3,960 (12 km, 105 min) | 2,300 (6 km) | **17,660** | **745 a day** |
| K5 | 1,200 | 1,200 (5 km) | 1,200 | 1,200 | 1,200 | 1,200 (5 km) | 1,200 | **8,400** | **108 a day** |
| K6 | 1,200 | 1,200 | 1,200 | 1,200 | 1,200 | 1,390 (5 km) | 1,200 | **8,590** | none: 52 a day above |

- **K4, why 745, not 1,000:** Sat has no deficit and nothing can move (1,000 a week); Mon + Fri rise from 1,640 to the floor
  (2 × 390 = 780 a week). 1,780 ÷ 7 ≈ 255 a day less.
- **K5:** the formula gives 830 (rest) and 1,080 (run days), all under 1,200 → 1,200 every day.
- **K6:** the user sees the R8 message. Rest days: 1,139.5 → 1,200. Sat: 1,139.5 + 5 × 50 → 1,390, so 52 a day above maintenance.

## Open points (they don't block the approval)

- ⚠ **Sources** for NEAT 1.3 (R2) and the 32% limit (R5 C): parked in plan §17; the numbers stay parameters.
- ⚠ **Our estimates:** P5, the 55 and + 3 of P6, P7, P8, P9, the 1.06 of P12, **a** and the limits of P14. The app marks them "estimate".
- ⚠ **Eating less** may slow the training gain; no number found. Compare with real test results of users.
