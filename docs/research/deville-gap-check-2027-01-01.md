# Gap check against Deville (2022)

2027-01-01. Source: M. O. Deville, *An Introduction to the Mechanics of Incompressible Fluids*, Springer 2022
(open access, CC BY 4.0), in `ResearchMaterial/` (not in the repository). Question: does the simulation miss theory
from it, and is there a cheap way to get flow forces for some part of the boat?

Nothing in the simulation was changed and no test was run.

Read: the contents, keyword searches over the whole text, and parts of §1.11 (control volume), §6 (plane potential
flow), §7 (boundary layer), §8.2 (instability), §9.8 (log profile) and §9.13 (large eddy simulation). The rest was
not read. Limit of the source: a general textbook. No added mass, no lifting-line or induced drag found, no ship
waves; potential flow is two-dimensional only. It gives no shortcut for the hull as a whole.

## Missing, and what it would do

| Theory | In the sim now | Size | Note |
|---|---|---|---|
| Laminar boundary layer (§7.2, Blasius: drag falls as Re^-1/2) and transition | Foils: C_D0 = 0.012, fixed (`FoilForces.cs`), whatever the speed. Hull: ITTC-57 turbulent line | See below | At Re 3·10^5 a flat plate side has C_F 0.0024 laminar, 0.0062 on ITTC-57: 0.012 is a fully turbulent blade |

Sensitivity, from the Python force balance (`tools/speed_gap_balance.py`, course 45°; not the simulation): C_D0 0.012
to 0.008 raises speed at 6 / 9 / 12 / 15 kn by 0.12 / 0.08 / 0.09 / 0.09 m/s (General hull row) and by
0.14 / 0.12 / 0.11 / 0.11 m/s (tank hull row). 0.008 is a trial value, not from the book. The simulation is already
too fast upwind, so a better blade-drag model would probably widen that gap. It would still be worth stating as an
assumption: the blades' drag is known no better than this.

The book gives the laminar results but no rule for where transition comes on a foil (§8 is plane Poiseuille and
Couette flow). That needs section data or XFOIL.

## Possible shortcuts (none tried)

| Method | For what | What it saves | Catch |
|---|---|---|---|
| Control volume momentum balance (§1.11) | GPU solver forces (`docs/gpu-flow.md`) | Force from the flux through a box round the hull, without reading pressure at the wall; a second, independent reading | The free surface and the water's weight must be counted on the box faces; says nothing about where on the hull the force acts |
| von Kármán integral equation, Pohlhausen method (§7.3, 7.4) | Foil or sail sections | Friction and separation point from the outer velocity alone, no flow solver | As given: laminar, two-dimensional, needs the outer velocity (potential flow) |
| Potential flow with the Kutta condition, conformal mapping (§6) | Foil or sail sections | Lift and pressure in closed form | Thin-wing slope is already in the sim; adds little |

## Already in the sim or not needed

- Logarithmic wind profile (§9.8): in, over sea roughness.
- Reynolds and Froude similarity (§2.4): the friction and residuary split of the Delft and Laser data rests on it.
- Smagorinsky model (§9.13): in the GPU solver with 0.25, chosen for stability; the book gives about 0.18, says the
  model damps too much and presents the dynamic model, which finds the coefficient itself. Relevant only if the GPU
  solver is developed further.
- Stokes flow, Couette flow, Taylor vortices: no use here.

## Suggestion

Nothing to build into the sail or hull model from this book. For chapter 3: state that the foils' zero-lift drag is a
fixed, assumed, turbulent-level value with no transition. The one shortcut worth a trial is the control volume reading
in the GPU solver.
