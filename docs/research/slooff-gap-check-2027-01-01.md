# Slooff (2015) against the simulation: what is missing

2027-01-01. Source: J. W. Slooff, *The Aero- and Hydromechanics of Keel Yachts*, Springer 2015 (local copy, not in git). Question: which of its theories does the sim lack?

**Later the same day 1, 2 and 3 were built and tested: `CHANGELOG.md`, `results-log.md`.** The text below is the comparison from before that; no Unity test was run for it. Speed effects come from a copy of `tools/speed_gap_balance.py` with the tank hull and the wind profile on the
hull, mast and sailor. That balance gives 3.83, 5.04, 5.37, 5.56 kn at 6, 9, 12, 15 kn and 45°; the sim gave 3.90, 5.06, 5.34, 5.65 (2026-12-23). Read the changes, not the speeds.

**Read:** sections 5.15 (part), 5.17, 5.18, 6.3 to 6.8, 7.2, 7.4.3 to 7.4.5, 7.6, 7.7, 7.9, 7.10, 8.1, 8.4 to 8.6, appendices E to L. **Not read closely:** chapters 1 to 4, the rest of 5, jibs and spinnakers (7.5, 7.8), trim and other rigs (7.11 to 7.13), 8.2, 8.3.
**Limit of the source:** it is about keel yachts of about 10 m. The ILCA's beam over hull draft is about 12; most of the book's curves stop at 6 to 9.

## Missing, and worth a trial

| # | Theory | In the sim now | Size (estimate) | Open problem |
| --- | --- | --- | --- | --- |
| 1 | The wind gradient shortens the sail's **effective span**, by about 16 % upwind and 20 % on a broad reach, so lift costs more induced drag (7.4.5, pp. 363 to 367) | One wind over the sail; effective aspect ratio 4.5, **chosen** | Span factor 0.84 alone: −3.3, −2.5, −1.1, −0.7 % speed at 6, 9, 12, 15 kn. Aspect ratio 2.8 (the book's curves for this rig, with gradient): −10, −8, −4, −3 % | 5, 5b |
| 2 | **Added resistance in waves**: pitching and heaving make waves that can cost as much as 15 to 30 % of the calm-water drag (6.5.5, pp. 247 to 267) | Only what the motions happen to give. Upwind it gives almost nothing: flat to waves 3.64 → 3.70, 4.86 → 4.80, 4.90 → 5.01, 5.29 → 5.26 kn (`results-log.md`, 2026-12-17) | Chop of 0.25 m: about −3 to −5 % at 9 to 15 kn (coefficient about 0.005 read from Fig. 6.5.48, not made for a 3.8 m hull) | 5, 19 |
| 3 | **Unsteady sail**: lift lags, overshoots and sheds vortices when the rig rolls or is pumped (5.18, 7.10, pp. 169 to 171, 443 to 449) | Steady force law in the changing wind; only the refill after luffing has a delay. The foils do have dynamic stall | The steady law already gives +4 to +17 % mean drive for 10 to 20° of rolling at 0.35 Hz (own calculation, 4 to 6 m/s apparent). What the vortices add is not known | 27, 26, 4 |

**On 1.** The aspect ratio's agreement with ORC does not test it: `fit_sail_wing.py` adds the induced drag to the ORC reference with the model's own 4.5. The independent check is Flay's tunnel model (drag 0.27, sim about 0.26), which supports 4.5 in wind without
a gradient. So the trial is the gradient's share, not a lower aspect ratio everywhere. It acts in the direction of the top problem (too fast upwind) and is largest in light wind. It will not mend the reaches.

**On 2.** The waves in those runs are the long open-sea ones, one run each, so about 0.1 kn is scatter. Even so a loss was predicted and did not appear. Likely cause, not tested: the damping takes energy from the bobbing but hardly any from the forward speed.
First step is a check, not a model: tow the hull into regular waves and compare the mean extra drag with the book's curve. The GPS test sails flat water, so this may be part of its +9 % upwind.

## Bears on faults already listed

- **Problem 8, yaw moment of the heeled hull.** The sim gives 24, 46, 70 N·m at 10, 20, 30° of heel without leeway and is marked wrong because Day has 0. Slooff says a wide hull **should** have one, towards the wind, larger the wider and shallower the hull (6.7.3, p. 281;
  appendix G, p. 565). His Fig. 6.7.8 carried to the ILCA gives about 45, 97, 167 N·m at 2.5 m/s. That is beyond his widest hull (9 against 12) and he calls the method tentative, so the size is weak, but the sign is not.
  Day's zero is probably a simplification, and this may not be a fault. (Eq. G.15 as printed does not reproduce Fig. 6.7.8; the numbers here follow the figure.)
- **Problem 5, which law for the wind on the topsides.** Yacht models in wind tunnels follow front + side · sin²β (eq. 7.6.4, p. 387), not Day's |sin β|. At 27° that is about 26 % less hull wind drag, between Day's law and the cross-flow switch. Speed +1.0 to +1.7 %: more right, but it makes the
  top problem worse, so try it together with 1.
- **Problem 14, drag of the SMS's keel and rudder.** Appendix H (pp. 566 to 584) has the missing form factors for thickness and lift, and up to 10 % more where keel meets hull. For the ILCA they give 0.012 to 0.018 against the sim's fixed 0.012, a newton or two.

## Missing, but small for the ILCA

| Theory | Why it can wait |
| --- | --- |
| Waves made by the side force (6.5.4, appendix J) | −0.2 to −1.5 % speed upwind; the book itself calls it negligible for high-aspect keels |
| The water surface relieves the board's side force (6.3, appendix E) | 6 % of the board's lift. With everything in his formula the slope is 4.3 per radian, the sim's 4.7 |
| Roll damping of a tall sail (8.5) | The sim takes the sail's wind at one point. Over its height the damping is about 20 to 25 % higher |
| Force point moving along the chord at small angles of attack (7.7) | Aft when the sail is eased, forward as it fills. The sim holds 33 % until stall. Affects helm, not speed |
| Lift and upward pull of the wind on the hull (7.6) | The sim has drag only. Lift is 3 % or less of the sail's |
| Extra wave drag from bow-down trim (6.7.6) | 5 to 20 % of wave drag at high speed. Only the Tank hull model has a trim correction; the default does not |

## Already in the sim, checked against the book

Lift and induced drag of the foils, hull carry-over (also the longer span), downwash on the rudder (0.69 of leeway against the book's roughly 0.6), dynamic stall of the foils, added mass, wave damping, orbital motion, surfing force, ITTC friction, sinkage and trim,
heel's effect on the sail's angle and force direction, sail force moving to leeward with heel, log wind profile on hull, mast and sailor, separated sail downwind, Kelvin wake (picture). Zero-lift leeway exists, on for the SMS and off for the ILCA.

**Downwind rolling** (7.10, 8.5): the sim's sail can feed a roll. With the sheet at 80 to 90° and the apparent wind 120 to 140° off the bow the sail's damping is negative; dead downwind it is about neutral (own calculation from the force law, small rolls). The book finds negative sail damping beyond about 125° on a yacht. Not missing, but never compared.

Not relevant here: propeller, bulb, winglets, trim tab, jib, spinnaker, head-foil.

## Order proposed

1. Towed hull in regular waves against Fig. 6.5.48 (a check, changes nothing).
2. Span factor for the wind gradient behind a switch, with the sin² hull law; predictions written first.
3. Reword problem 8: Day's zero is not a measurement.
4. Vortices of a moved sail only if problem 27 is taken up again.

## Predictions, written before the first run (2027-01-01)

- Sail span in the wind gradient (aspect ratio × 0.84): 45° upwind speed −3.3 / −2.5 / −1.1 / −0.7 % at 6 / 9 / 12 / 15 kn (`tools/speed_gap_balance.py`); the sail tunnel
  tests unchanged, because their wind is the same at every height.
- Pitching in waves: nothing in flat water, so every flat-water grade unchanged. In regular head waves the added resistance coefficient should
  peak near a wave encounter that matches the pitch period and lie within a factor of two of Slooff fig. 6.5.48 (0.004 to 0.012).
- Dynamic stall of the sail: steady speeds unchanged; downwind in waves and in a tack either way.
