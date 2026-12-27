# THE 25TH HOUR — Puzzle and Layout Design (draft 1)

Three connected puzzles for the vertical slice. Each puzzle uses only mechanics that are in the prototype or the planned Stage 4 list. Puzzle C depends on Echo, which is the last system to build. If Echo is cut, Puzzle C becomes a simpler Freeze + Shift puzzle.

## Grey-box room layout (Stage 2 test room)

Build this first, with cubes and planes only. Do not add art until the puzzles work.

```
 N
 ┌──────────────────────────────────────────┐
 │  [Pocket watch]                          │
 │                                          │
 │  Start ●                 ┌────────┐      │
 │                          │ Gap    │      │
 │  [Crate A]               │ (fall) │      │
 │                          └────────┘      │
 │                                          │
 │  ───── Ledge ────────────────────  [Door]│
 └──────────────────────────────────────────┘
```

- **Start:** the Player spawns here. Keep a clear 3 m radius for the first camera test.
- **Pocket watch:** on a small table at the north wall (`PocketWatchInteractable`).
- **Crate A:** a 1 m cube with a Rigidbody and a `Freezable` (`FreezeAbility` on the Player picks it up).
- **Gap:** a 3 m gap in the floor. Falling through it resets the Player to Start (a Trigger box under the floor).
- **Ledge and Door:** the exit, which is only reachable after Puzzle A.

Two world roots for Shift:
- **PresentWorld root:** contains the ledge without its stepping stones.
- **RememberedWorld root:** contains the stepping stones (a row of 1 m cubes on the gap).

## Puzzle A — Freeze a falling platform

**Goal:** get across the Gap.

**Setup:**
- A moving platform (a plank with a Rigidbody set to kinematic) sweeps across the Gap on a simple back-and-forth loop.
- A Freezable crate sits on the platform's far end.

**Solution:** Freeze the platform in the right place (F key, while looking at the crate) so it stops in the middle of the Gap. Walk across.

**Tests:**
- If the platform is frozen above the Gap, the Player can cross.
- If the player unfreezes the platform, it continues its loop.
- Freezing the platform does not freeze the Player.

**Scripts used:** `Freezable`, `FreezeAbility`. Time Debt +0 (Freeze alone is free; only Shift costs debt).

## Puzzle B — Shift to the remembered world

**Goal:** reach the Door.

**Setup:**
- The Present world has no stepping stones across the Gap.
- The Remembered world has the stepping stones, placed where the Gap is.

**Solution:** Press Q to Shift to the Remembered world. Walk across the stones. Walk back, or continue through the Door.

**Tests:**
- Shifting once shows the stones and hides the Present ledge stones.
- Time Debt goes up by the shift cost (5 in the prototype).
- Shifting back restores the Present world.

**Scripts used:** `RealityManager`, `TimeDebtManager`, `HUDController`.

**Caveat:** objects in a world root reset when it is disabled and enabled again (see ARCHITECTURE.md, section 8). Puzzle B does not rely on that state, so it is safe.

## Puzzle C — Echo + Freeze + Shift

**Goal:** open the clock tower door, which needs two switches pressed at the same time.

**Setup:**
- Switch 1 is on the Present side, reachable by the Player.
- Switch 2 is on the far platform, reachable only in the Remembered world, and too far for the Player to reach in time.
- The Echo (a translucent copy of the Player) can replay a short path, including a press on Switch 2.

**Solution sequence:**
1. Shift to the Remembered world.
2. Walk to Switch 2 and start an Echo recording.
3. Shift back to the Present world, walk to Switch 1, and press it.
4. Replay the Echo. It presses Switch 2 while the Player holds Switch 1.
5. Freeze Crate A on the door's sensor plate to keep the door open while the player walks through.

**Tests:**
- The Echo's path loops and matches the recorded path to within 10 cm.
- The door opens only when both switches are down at the same time.
- Freezing the crate keeps the sensor plate pressed.

**Scripts used (future):** `EchoRecorder`, `EchoPlayback`, `PressureSwitch`. Not built yet.

**Cut option:** if Echo is not ready by the time Stage 4 starts, replace Switch 2 with a Freeze-able crate on the sensor, and keep Shift as the reason the crate is in the right place.

## Build order for the puzzles

1. Grey-box room, Player, camera, interaction (Stage 2).
2. Puzzle A, using Freeze only.
3. Puzzle B, using Shift.
4. Puzzle C, once Echo is built, or its cut version.
