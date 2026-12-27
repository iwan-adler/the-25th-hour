# THE 25TH HOUR — Game Design

**Tagline:** Midnight is not coming. Something else is.
**Genre:** Cinematic surreal adventure / reality-bending mystery
**Theme:** Christmas Eve
**Target:** 10–15 minute vertical slice, playable in a browser (Unity WebGL)

## 1. Experience goal

The player should feel that the town is watching them and remembering what they do.
The game is not a Christmas simulator. Christmas is the emotional core: a moment someone
tried to keep forever, and what that costs the people who live in it.

## 2. Story

Chronovale is a small snowy town frozen at 11:59 PM on Christmas Eve. At midnight, time stops.
Snow hangs in the air. Buildings behave impossibly. A train crosses the sky. A giant clock reads 25:00.

The player finds a **pocket watch** and steps into an extra hour that should not exist.
The clockmaker built that hour so one perfect Christmas could last forever. The town became trapped
inside it.

**The Hush** is what the trapped hour leaves behind: the absence of time moving on. It is not a
monster in the usual sense. It appears as lighting and sound changes, missing objects and a
shadow silhouette.

### Final choice

| Ending | Meaning |
|---|---|
| **THE MORNING** | Release the 25th hour. Time continues, the memory fades, the town wakes. |
| **ETERNAL NIGHT** | Keep the 25th hour. The moment lasts forever, and so does the Hush. |
| **THE UNWRITTEN** | Rewrite the rules. The player takes the clockmaker's power and pays for it. |

## 3. Core mechanics

| System | What the player does | Prototype status |
|---|---|---|
| Player | Walk, jump, look around, interact | Prototype |
| Freeze | Freeze a selected object in place | Prototype |
| Rewind | Restore a broken object to a predefined intact state | Later |
| Shift | Switch between PresentWorld and RememberedWorld | Prototype |
| Echo | Record a short path, replay it as a ghost that can press switches | Later |
| Time Debt | Temporal actions raise instability (0–100) | Prototype |
| The Hush | Scripted environmental antagonist | Later |
| Puzzles | Three connected puzzles; one uses Freeze + Shift + Echo | Later |

### Time Debt thresholds

- **0–30 Stable:** the world behaves normally.
- **31–65 Fractured:** small anomalies appear (flickering lights, objects out of place).
- **66–100 Unstable:** the Hush is active; scripted events trigger.

## 4. Design rules

1. Environmental storytelling over exposition.
2. Every mechanic must change something the player can see or hear.
3. Nothing is explained immediately. Clues are placed where a curious player will find them.
4. The world remembers. Actions taken in one state should matter later.
5. The Christmas theme is part of the story: gifts, lights, a train, a clock, a promise.

## 5. Scope for the deadline

- One town area, one train station, one clock tower interior.
- Three puzzles, one ending choice, three short ending cards.
- No open world, no combat, no pathfinding enemies.
