# THE 25TH HOUR

> Midnight is not coming. Something else is.

A cinematic, surreal Christmas Eve mystery built in Unity. Walk through **Chronovale**, a snowy town frozen at 11:59 PM. Find the pocket watch, and decide what happens when the extra hour ends.

**Status:** Playable prototype. The walkable town, mouse camera, interaction, pocket watch and gift box work in the browser. Puzzles, the Hush and the endings are still in progress.

**Play it:** https://iwan-adler.itch.io/the-25th-hour

## Controls

| Action | Key |
|---|---|
| Move | W A S D |
| Jump | Space |
| Look around | Mouse (click the game first to lock the cursor) |
| Interact / examine | E |
| Release the cursor | Esc |

Freeze, reality shift and Time Debt scripts exist in the project, but are not yet placed in the scene, so they are not active in the current build.

## Requirements

- Unity **6000.7.1f1** (Unity 6.7 LTS), with the **WebGL Build Support** module.
- A modern desktop browser for the web build (Chrome, Edge or Firefox).

## Run it in Unity

1. Clone this repository.
2. In Unity Hub, choose **Add project** and select the `The25thHour` folder inside this repository.
3. Open `Assets/Scenes/SampleScene.unity`.
4. Press **Play**.

To rebuild the town blockout from scratch, use the menu **Tools → The 25th Hour → Build Chronovale Blockout**.

## Build for the web

1. In Unity, open **File → Build Profiles**.
2. Select the **Web** profile and click **Build**.
3. Choose an output folder inside `The25thHour/Build/` (this folder is ignored by Git).

The output is a static site. Upload the folder contents to any web host, or to itch.io as an HTML game.

## Project structure

- `The25thHour/` — the Unity project (`Assets/`, `ProjectSettings/`, `Packages/`).
- `The25thHour/Assets/Scripts/` — gameplay scripts, grouped by system:
  - `Player/` — movement and mouse look
  - `Interaction/` — interactables and the interaction raycast
  - `Mechanics/` — freeze
  - `Core/` — Time Debt and reality switching
  - `UI/` — the in-game HUD
  - `Narrative/` — the pocket watch
  - `Editor/` — the editor-only blockout generator
- Design documents: [GAME_DESIGN.md](GAME_DESIGN.md), [ARCHITECTURE.md](ARCHITECTURE.md), [IMPLEMENTATION_PLAN.md](IMPLEMENTATION_PLAN.md), [NARRATIVE.md](NARRATIVE.md), [PUZZLES.md](PUZZLES.md).

## Credits and licence

All art is built from Unity primitives. No third-party assets are used yet. See [ASSET_CREDITS.md](ASSET_CREDITS.md). Licensed under the [MIT License](LICENSE).

## Screenshots

_To be added: the town at night, the pocket watch prompt, and the Time Debt HUD._
