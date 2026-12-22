# Golden cases (DRAFT, SF-17)

A golden case = known inputs → the exact expected output. Each one becomes an engine test; a changed number means a changed rule.
Status: **draft**: kcal (K1–K6), VDOT and the 10 km goal (V1–V6). Sources: [sources.md](sources.md). Rules that differ from the
prototype: [README.md](README.md), "Where the engine differs".

## Kcal rules, in the order the engine runs them

| # | Rule | Status |
|---|---|---|
| R1 | **BMR** (kcal the body burns at rest) = 10 × kg + 6.25 × cm − 5 × age − 161 (women) / + 5 (men) | Mifflin-St Jeor |
| R2 | **Daily life** = BMR × **1.3** (NEAT: kcal for daily life without training), same for everyone | ⚠ no source |
| R3 | **Run kcal** = km × kg, on the day of the run (pace barely changes the cost per km) | Prototype |
| R4 | **Maintenance** (kcal that keep the weight) = daily life + this week's km × kg ÷ 7 | Prototype |
| R5 | **Deficit** (kcal eaten below maintenance) = the smallest of A · B · C: | |
| | A pace need = kg × pace % × 7,700 ÷ 7 (7,700 kcal ≈ 1 kg of body fat) | Prototype |
| | B fixed limit = **1,000** (women and men) | Source: search summary |
| | C = 32% of maintenance | ⚠ no source |
| R6 | **Day kcal** = daily life + that day's run kcal − deficit | Engine |
| R7 | **Run of 90+ min**: that day = daily life + run kcal, no deficit. Its share moves to the other days: | 90-min mark: sourced |
| | move per day = deficit × m ÷ (7 − m) (m = days with a 90+ min run), but no day's deficit above min(B, C) | Engine |
| R8 | **Floor**, last: never below the higher of 1,200 (women) / 1,500 (men) and BMR; floor ≥ maintenance → no deficit + message | SF-16 |
| R9 | **Rounding**: deficit **down** to 10 · day kcal to the nearest 10, half away from zero · BMR to 1 for the floor only | Engine |

Calculations use exact values (BMR 1,440.25, not 1,440); only the results above are rounded.
**Real deficit** = (maintenance × 7 − the week's shown kcal) ÷ 7: what the user really saves after the 90-min days and the floor.

## The people

| Case | Person | Pace (weight lost per week) | Runs (km, minutes) |
|---|---|---|---|
| K1, K2 | Ana · F · 30 · 165 cm · 72 kg | moderate 0.75% = 0.54 kg | Tue 6 · Thu 6 · Sat 10 (70 min; 90 in K2) · Sun 3 = 25 km |
| K3 | Maria · F · 40 · 170 cm · 95 kg | fast 1% = 0.95 kg | Tue 8 · Wed 6 · Thu 8 · Sat 14 (105 min) · Sun 4 = 40 km |
| K4 | Ion · M · 40 · 180 cm · 110 kg | fast 1% = 1.10 kg | same as Maria = 40 km |
| K5 | Woman · 65 · 150 cm · 50 kg | moderate 0.75% = 0.38 kg | Tue 5 · Sat 5 = 10 km |
| K6 | Woman · 80 · 150 cm · 50 kg | moderate 0.75% = 0.38 kg | Sat 5 (run-walk) |

## K1: Ana, normal week (long run 70 min)

| Step | Calculation | Result |
|---|---|---|
| BMR | 10 × 72 + 6.25 × 165 − 5 × 30 − 161 | 1,440.25 → floor **1,440** |
| Daily life | 1,440.25 × 1.3 | 1,872.3 |
| Maintenance | 1,872.3 + 25 × 72 ÷ 7 (= 257.1) | 2,129.5 |
| Deficit | min(A 594.0 · B 1,000 · C 681.4) = 594.0 → down to 10 | **590** |

| | Mon rest | Tue 6 km | Wed rest | Thu 6 km | Fri rest | Sat 10 km | Sun 3 km | Week |
|---|---|---|---|---|---|---|---|---|
| 1,872.3 + run − 590 | 1,280 | 1,710 | 1,280 | 1,710 | 1,280 | 2,000 | 1,500 | |
| **Shown (after floor)** | **1,440** | **1,710** | **1,440** | **1,710** | **1,440** | **2,000** | **1,500** | **11,240** |

Real deficit: (2,129.5 × 7 − 11,240) ÷ 7 = **524 a day**. The floor adds 160 on each rest day.

## K2: Ana, the same week with a 90-min long run

- Sat: no deficit → 1,872.3 + 720 = **2,590**.
- Move: 590 × 1 ÷ 6 = 98, but no day above min(B, C) = 681.4 → 681.4 − 590 = **91** a day.

| | Mon rest | Tue 6 km | Wed rest | Thu 6 km | Fri rest | Sat 10 km, 90 min | Sun 3 km | Week |
|---|---|---|---|---|---|---|---|---|
| 1,872.3 + run − 590 − 91 | 1,190 | 1,620 | 1,190 | 1,620 | 1,190 | 2,590 (no deficit) | 1,410 | |
| **Shown (after floor)** | **1,440** | **1,620** | **1,440** | **1,620** | **1,440** | **2,590** | **1,440** | **11,590** |

Real deficit: **474 a day**.

## K3: Maria, deficit capped by C

BMR 1,651.5 → floor **1,652** · daily life 2,147.0 · maintenance 2,689.8 · min(A 1,045.0 · B 1,000 · C 860.7) → deficit **860**.
Move: 860 ÷ 6 = 143, but C leaves 860.7 − 860 → **1** a day.

| Mon rest | Tue 8 | Wed 6 | Thu 8 | Fri rest | Sat 14, 105 min | Sun 4 | Week | Real deficit |
|---|---|---|---|---|---|---|---|---|
| 1,652 | 2,050 | 1,860 | 2,050 | 1,652 | 3,480 | 1,670 | 14,414 | 631 a day |

## K4: Ion, man, deficit capped by B

BMR **2,030** = floor · daily life 2,639.0 · maintenance 3,267.6 · min(A 1,210.0 · B 1,000 · C 1,045.6) → deficit **1,000**.
Move: 0 (the deficit already equals min(B, C) = 1,000).

| Mon rest | Tue 8 | Wed 6 | Thu 8 | Fri rest | Sat 14, 105 min | Sun 4 | Week | Real deficit |
|---|---|---|---|---|---|---|---|---|
| 2,030 | 2,520 | 2,300 | 2,520 | 2,030 | 4,180 | 2,080 | 17,660 | 745 a day |

Why 745, not 1,000: Sat has no deficit and nothing can move (1,000 a week); Mon + Fri rise from 1,640 to the floor
(2 × 390 = 780 a week). 1,780 ÷ 7 ≈ 255 a day less.

## K5: older woman, the minimum decides

BMR 951.5 → floor **1,200** (minimum) · daily life 1,237.0 · maintenance 1,308.4 · min(A 412.5 · B 1,000 · C 418.7) → deficit 410.
The formula gives 830 (rest) and 1,080 (run days), all under 1,200 → **1,200 every day** · week 8,400 · real deficit **108 a day**.

## K6: floor above maintenance → no deficit

BMR 876.5 → floor **1,200** · daily life 1,139.5 · maintenance 1,175.2. Floor 1,200 ≥ maintenance 1,175 → **no deficit**, and the message
"Eating less isn't safe for you. Kcal stay steady." · **1,200 every day**: 25 above maintenance, because the minimum protects nutrients.

## VDOT rules (running fitness as one number; Daniels / Gilbert)

| # | Rule | Status |
|---|---|---|
| P1 | **VDOT from a race**: speed v (m/min), time t (min): VO2 = −4.6 + 0.182258 v + 0.000104 v² | Daniels / Gilbert |
| | share of max = 0.8 + 0.1894393 e^(−0.012778 t) + 0.2989558 e^(−0.1932605 t) · VDOT = VO2 ÷ share | |
| P2 | **Predicted time** = the time whose VDOT equals the runner's VDOT (solved by bisection) | Daniels / Gilbert |
| P3 | **Paces** = the speed at VDOT × share: Easy 62–70% · Threshold 88% · Interval 97.5% · Repetition 106% | Daniels |
| P4 | **Old race**: after 28 days the VDOT drops 0.4% a week, at most 8% | ⚠ prototype only |
| P5 | **Training gain** per week: +0.35 (weeks 1–16) · +0.22 (17–32) · +0.12 (33+), × (52 − VDOT) ÷ 32, kept in 0.25–1 | ⚠ prototype only |
| P6 | **Weight factor** = 1 + 0.65 × (kg before ÷ kg after − 1); neither weight counts below BMI 22 | ⚠ prototype only |
| P7 | **Goal check**: goal VDOT ÷ expected VDOT at the end: ≤ 1 realistic · ≤ 1.06 ambitious · above: very hard + realistic time | ⚠ prototype only |

Tests compare VDOT to ±0.01 and times to ±1 s. Shown: VDOT to 1 decimal, paces and times to the second.

## V1–V3: from a race result to paces

| Case | Input | Expected |
|---|---|---|
| V1 | Ana runs 10 km in 65:00 | VDOT **29.35** |
| V2 | 5 km in 30:00 | VDOT **30.82** → predicted 10 km **1:02:23** |

**V3: paces (min:s per km) and the predicted 10 km**

| VDOT | Easy (Today: "Easy run 6 km") | Threshold | Interval | Repetition | 10 km |
|---|---|---|---|---|---|
| 20 (beginner) | 10:20–11:16 | 8:45 | 8:06 | 7:36 | 1:28:54 |
| 29.35 (Ana) | 7:47–8:32 | 6:31 | 6:01 | 5:37 | 1:05:00 |
| 40 | 6:07–6:44 | 5:06 | 4:41 | 4:23 | 50:01 |
| 60 (very fit) | 4:25–4:52 | 3:40 | 3:23 | 3:09 | 35:22 |

## V4–V5: old race, weight change

| Case | Input | Calculation | Expected |
|---|---|---|---|
| V4a | Ana's 65:00 race, 70 days old | 29.35 × (1 − (70 − 28) ÷ 7 × 0.4%) = 29.35 × 0.976 | **28.64** |
| V4b | the same race, 200 days old | drop capped at 8%: 29.35 × 0.92 | **27.00** |
| V5a | Ana 72 → 66 kg | 1 + 0.65 × (72 ÷ 66 − 1) | × **1.059** |
| V5b | Ana 72 → 58 kg (BMI 22 = 59.9 kg) | 58 counts as 59.9: 1 + 0.65 × (72 ÷ 59.9 − 1) | × **1.131** |
| V5c | Man 1.80 m, 150 → 120 kg | 1 + 0.65 × (150 ÷ 120 − 1) | × **1.163** |

## V6: Ana's goal, 10 km in 55:00 (goal VDOT 35.77)

Start VDOT 29.35. End VDOT = (29.35 + training gain) × weight factor. End weight = what her weight plan reaches.

| Weeks | Training gain (P5) | End weight | End VDOT | Goal ÷ end | Verdict |
|---|---|---|---|---|---|
| 8 | +1.98 | 68 kg | 32.53 | 1.100 | **Very hard**, realistic ~59:37 |
| 12 | +2.97 | 66 kg | 34.23 | 1.045 | **Ambitious, but possible** |
| 20 | +4.59 | 66 kg | 35.94 | 0.995 | **Realistic** |

## Open (before this file leaves draft)

| ⚠ | Question | Next step |
|---|---|---|
| 1 | Sources for NEAT 1.3 (R2) and the 32% limit (R5 C) | Park in plan §17; the numbers stay parameters |
| 2 | P4–P7 are prototype rules with no source (old race, training gain, weight factor, goal bands) | Keep as parameters; mark "estimate" in the app |
| 3 | P1–P3: check the numbers against Daniels' published VDOT table | Spot-check 3 rows (VDOT 30, 40, 50) |
