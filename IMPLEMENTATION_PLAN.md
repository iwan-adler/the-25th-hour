# THE 25TH HOUR — Implementation Plan

**Deadline:** 27 December 2026, 8:00 PM IST.
**Priorities:** P0 playable game → P1 core mechanics → P2 one full puzzle → P3 story and endings → P4 polish → P5 WebGL deployment → P6 GitHub documentation.

Do each milestone in order. Do not start the next one until the current one has been tested in the Unity Editor.

## Stage 0 — Prepare (no Unity needed)

- [x] Design, architecture and README drafted.
- [x] Prototype scripts written (version-agnostic).
- [ ] Unity Hub installed, Unity Editor installed with **WebGL Build Support** module.

## Stage 1 — Verify Unity (when the download finishes)

1. Open Unity Hub → Installs. Note the exact version (for example `6000.x` or `2022.3.x`). Write it in README.md.
2. Check the WebGL module: Install Editor → gear icon → Add Modules → *WebGL Build Support*.
3. Create a **3D (URP or Built-in)** project in folder `CodingInChristmas`. If Unity asks to create a folder inside, create the project in a sibling folder and move `Assets/`, `Packages/`, `ProjectSettings/` here. Do not nest a second project folder.
4. Check input mode: Edit → Project Settings → Player → Other Settings → *Active Input Handling*.
   - If it says **Input Manager (Old)** or **Both**, the prototype works.
   - If it says **Input System Package (New)**, change it to **Both** and restart the editor.

## Stage 2 — Prototype (P0/P1)

Goal: walk around a grey box room, look around with the mouse, jump, interact with a pocket watch, freeze a box, shift to a second room.

| Step | Task | Check |
|---|---|---|
| 2.1 | Create scene `Assets/Scenes/Prototype.unity` with a floor, walls and a Player capsule | Scene saves |
| 2.2 | Add `PlayerController` to the Player | Arrow/WASD moves the player; Space jumps |
| 2.3 | Add `OrbitCamera` to Main Camera, assign Player as Target | Mouse orbits the player; camera stops at walls |
| 2.4 | Add `Interactor` to Main Camera | Prompt appears when looking at an interactable |
| 2.5 | Add `PocketWatchInteractable` to a small object | E shows a message line |
| 2.6 | Add `Freezable` + Rigidbody to a cube; add `FreezeAbility` to Player | F freezes the cube and shows its ice indicator |
| 2.7 | Add `TimeDebtManager` and `RealityManager` to an empty GameManager object | Q switches worlds; debt rises by the shift cost |
| 2.8 | Add `HUDController` to a Canvas with Text elements | HUD shows prompt, subtitle, debt and reality state |

## Stage 3 — Build and deploy early (P5)

Do this **before** more features, after Stage 2 works in the Editor.

1. File → Build Profiles (or Build Settings) → select **WebGL** → Switch Platform.
2. Add `Prototype.unity` to Scenes In Build.
3. Build to a folder named `Build/WebGL` (keep it out of Git; see `.gitignore`).
4. Serve the build locally (for example with a simple local web server) and test in Chrome.
5. Upload to itch.io as an HTML game (zip the build folder with `index.html` at its top level).

## Stage 4 — Core puzzles (P2)

- Puzzle A: Freeze a falling object to hold a platform (uses Freezable).
- Puzzle B: Shift to RememberedWorld to find a path that is closed in the Present (uses RealityManager).
- Puzzle C: Echo + Freeze + Shift together (Echo is built last).

## Stage 5 — Story and endings (P3)

- Pocket watch message sequence (PocketWatchInteractable).
- Clockmaker revelation note.
- Final choice with three ending cards.

## Stage 6 — Polish (P4)

- Lighting and fog for mood; Hush events driven by TimeDebtManager thresholds.
- Simple ambient audio and a few sound effects (only free-licensed sources, listed in ASSET_CREDITS.md).

## Stage 7 — Submission (P6)

- Final WebGL deploy, screenshots, README sections, LICENSE, ASSET_CREDITS.md complete.
- Public GitHub repository and itch.io link tested in a private browser window.

## Cut list (if time runs out)

Cut in this order: Rewind, the Echo mechanic (use a simpler puzzle), extra Hush events, extra endings beyond three cards.
