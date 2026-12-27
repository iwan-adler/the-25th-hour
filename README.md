# THE 25TH HOUR

> Midnight is not coming. Something else is.

A small, surreal Christmas Eve mystery that runs in the browser. Chronovale is frozen at 11:59 PM. A pocket watch shows 25:00 and opens an extra hour that should not exist. Explore the town, bend time, and decide how the hour ends.

**Play:** deploy URL (see the Vercel project)

## Controls

| Key | Action |
| --- | --- |
| WASD / Arrow keys | Move |
| E | Interact, advance dialogue |
| F | Freeze or release the nearest pendulum |
| R | Rewind the bridge (stand near it) |
| Q | Shift between the present and the remembered world (needs the watch) |
| G | Echo: press once to record your walk, again to replay it, again to fade it |
| 1 / 2 / 3 | Choose an ending at the altar |
| Enter | Start, or return to the title after an ending |

## Mechanics

- **Freeze (F):** stops a moving pendulum. Costs Time Debt.
- **Rewind (R):** restores the broken bridge to a fixed "intact" state. No world recording is used.
- **Shift (Q):** the memory wall is solid in the present world and passable in the remembered world. Only wall tiles change, so nothing is duplicated.
- **Echo (G):** records your walk and replays it as a translucent ghost. The ghost can stand on pressure plates.
- **Time Debt (0-100):** temporal actions raise it. 0-30 Stable, 31-65 Fractured, 66+ Unstable. At 66 or more the Hush appears and drifts toward you.
- **Puzzles:** the bridge (Rewind), the pendulum (Freeze), and the two plates behind the memory wall (Shift + Echo). Holding both plates at the same time unlocks the door permanently.

## Endings

At the altar, Elias asks what you will do with the twenty-fifth hour:

1. **The Morning**: release the hour and let time continue.
2. **Eternal Night**: keep the hour.
3. **The Unwritten**: rewrite the rules.

## Run it locally

No build step. ES modules need a local server (opening the file directly will not work):

```bash
cd the-25th-hour
python3 -m http.server 8080   # then open http://localhost:8080
```

## Project structure

```
the-25th-hour/
├── index.html        Page and canvas
├── css/style.css     Page layout only
├── js/game3d.js      All game logic and 3D drawing (sections are numbered inside)
│   └── vendor/       Three.js module and its licence
├── tests/
│   └── smoke-test.cjs  Headless browser test of the main puzzle chain
├── GAME_DESIGN.md    Story, systems and design notes
├── ASSET_CREDITS.md  Asset and library credits (none used)
├── LICENSE           MIT
└── README.md
```

## Technology

- 3D world: Three.js r160 (vendored in `js/vendor/`, MIT licence, no CDN).
- HUD, dialogue and title: HTML5 Canvas 2D overlay.
- Sound: generated at runtime with the Web Audio API.
- No bundler, no build step.

## Test

```bash
npm i playwright            # or use an existing Playwright install
# start the local server first (see above), then:
node tests/smoke-test.cjs   # set GAME_URL and CHROME_PATH if needed
```

The test loads the page, plays the main route, and checks each mechanic and ending.

## Credits

See [ASSET_CREDITS.md](ASSET_CREDITS.md). Everything in the game was written for this project.

## License

MIT. See [LICENSE](LICENSE).
