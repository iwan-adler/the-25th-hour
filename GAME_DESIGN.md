# THE 25TH HOUR: Design Notes

## Premise
Chronovale, a Christmas town, is frozen at 11:59 PM. A clockmaker, Elias, cut an extra hour out of the calendar so one perfect Christmas Eve could last forever. The hour does not move, so everything inside it stays still. The **Hush** is what remains of time that should have gone on.

## Player goal
Find the pocket watch, reach the clock tower, speak with Elias, and choose how the twenty-fifth hour ends.

## Systems
| System | Purpose | Implementation |
| --- | --- | --- |
| Movement | Explore | Grid collision with tile-based solids |
| Reality Manager | Present vs remembered world | Only Shift wall tiles change |
| Freeze | Stop a pendulum | Flag on a hazard entity |
| Rewind | Restore the bridge | Swap bridge tiles to a fixed intact state |
| Shift | Cross the memory wall | Toggle world state |
| Echo | Repeat a recorded walk | Position samples every 0.1 s, replayed as a ghost |
| Time Debt | Pressure and consequences | Integer 0-100, thresholds 30 / 65 |
| Hush | Scripted antagonist | Spawns at Time Debt 66+, drifts toward the player |
| Plates and door | Puzzle 3 | Both plates held at once latch the door open |

## Pacing (about 10 minutes)
1. Plaza: intro, pocket watch.
2. Bridge: Rewind.
3. Corridor: Freeze the pendulum.
4. Memory garden: Shift + Echo to hold two plates.
5. Tower: Elias's story, then the altar choice.

## Endings
- **The Morning**: time resumes.
- **Eternal Night**: the hour is kept.
- **The Unwritten**: the rules are rewritten.

## Known scope limits
- 2D top-down canvas, not 3D. This keeps the build small and fast on an old laptop.
- One short route, not an open world.
- Ending text does not yet reflect the exact path taken, except the final Time Debt.
