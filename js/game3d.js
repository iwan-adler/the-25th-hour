/*
 * THE 25TH HOUR
 * "Midnight is not coming. Something else is."
 *
 * A small, dependency-free browser game (HTML5 Canvas + plain JavaScript).
 * Everything is drawn with code, so there are no image or sound files to load.
 *
 * File layout of this script (search for the section names):
 *   1. Settings and map
 *   2. Game state
 *   3. Reality (present / remembered worlds)
 *   4. Time Debt
 *   5. Player movement and collision
 *   6. Abilities: Freeze, Rewind, Shift, Echo
 *   7. Hazards (pendulums) and the Hush
 *   8. Puzzles (plates and the door)
 *   9. Interaction and dialogue
 *  10. Audio (generated with the Web Audio API)
 *  11. Rendering
 *  12. Input, main loop and start-up
 */
import * as THREE from './vendor/three.module.js';

(() => {
  'use strict';

  // ==========================================================
  // 1. SETTINGS AND MAP
  // ==========================================================

  const TILE = 48;            // size of one map tile in pixels
  const COLS = 24;            // map width in tiles
  const ROWS = 12;            // map height in tiles
  const WALK_SPEED = 3.2;     // tiles per second
  const PLAYER_RADIUS = 0.3;  // collision radius in tiles
  const HUSH_THRESHOLD = 66;  // Time Debt at which the Hush appears
  const ECHO_SAMPLE_SECONDS = 0.1;   // how often Echo records a position
  const ECHO_MAX_RECORD_SECONDS = 30;

  // Map legend:
  //   #  building wall        .  snow floor         ~  chasm (cannot cross)
  //   b  broken bridge        =  repaired bridge     X  Shift wall (solid in present)
  //   p  plate (first)        q  plate (second)      D  locked door   d  open door
  //   W  pocket watch         S  sign                K  Elias the clockmaker
  //   T  altar under the clock
  const MAP_TEXT = [
    '########################',
    '#.....~~~.....X....#...#',
    '#.....~~~.....X....#...#',
    '#..W..~~~.....X....#.K.#',
    '#.....~~~.....X....#...#',
    '#.....bbb...p.X.q..D...#',
    '#.....~~~.....X....#...#',
    '#.....~~~.....X....#.T.#',
    '#..S..~~~.....X.S..#...#',
    '#.....~~~.....X....#...#',
    '#.....~~~.....X....#...#',
    '########################',
  ];

  // Signs are keyed by "column,row" in the map.
  const SIGNS = {
    '3,8': "Chronovale Christmas Market. Closed since 11:59 PM. The lanterns are still lit, but nobody came back to switch them off.",
    '16,8': "Elias's handwriting: 'I kept one hour for us. Only one.'",
  };

  // Checkpoints are the places the player returns to after a mistake.
  const CHECKPOINTS = [
    { x: 2.5, y: 5.5 },   // start
    { x: 9.5, y: 5.5 },   // after the bridge
    { x: 13.5, y: 8.5 },  // beside the memory wall
    { x: 20.5, y: 5.5 },  // inside the tower
  ];

  // The bridge centre, used to decide whether Rewind is close enough.
  const BRIDGE_CENTRE = { x: 7.5, y: 5.5 };

  // ==========================================================
  // 2. GAME STATE
  // ==========================================================

  const canvas = document.getElementById('hud');
  const ctx = canvas.getContext('2d');
  const W = COLS * TILE;
  const H = ROWS * TILE;

  // Story text ---------------------------------------------------
  const INTRO_LINES = [
    'December 24th. 11:59 PM. Chronovale holds its breath.',
    'Snow hangs in the air and nothing falls. The train above the rooftops has stopped halfway across the sky.',
    'Something glints beside the market sign. Walk to it and press E.',
  ];
  const WATCH_LINES = [
    'A pocket watch, warm as a hand. Its hands are still and its face reads 25:00.',
    'From inside the metal, a voice that is almost familiar: "Remember it whole."',
    'Press Q to step between the present and the remembered world. The watch is silent until you do.',
  ];
  const ELIAS_LINES = [
    'Elias: You found me. I am sorry. Chronovale is not broken. It is waiting.',
    'Elias: I wanted one perfect Christmas Eve, so I cut one hour out of the calendar and kept it for us. The twenty-fifth hour.',
    'Elias: But an hour that does not move keeps everything inside it still. The Hush is what remains of time that should have gone on.',
    'Elias: The altar below the clock asks one question. Whatever you answer, there is no way back to the first midnight.',
  ];
  const ENDINGS = {
    morning: {
      title: 'THE MORNING',
      text: 'You open the clock face. The hour slides away like a dropped ribbon. Snow lands on the market, a lantern flickers and then burns steadily. Elias walks home through the gate with his hands in his coat. Christmas Day arrives late, but it arrives.',
    },
    eternal: {
      title: 'ETERNAL NIGHT',
      text: 'You let the hour stay. Chronovale glows forever, warm and perfect, and never quite still enough to end. The Hush settles on the rooftops like a lullaby. You stay with it, because it is beautiful, and because nothing in it will ever be lost again.',
    },
    unwritten: {
      title: 'THE UNWRITTEN',
      text: 'You rewrite the rules. The clock cracks, the train unfreezes and races backwards through the snow. Chronovale becomes a town you wrote, and you can no longer tell which parts of you were always there. The watch goes quiet. Then, very softly, it writes one more line about you.',
    },
  };

  // Mutable game state. Reset by newGame().
  const state = {};

  // World objects. Rebuilt by buildWorld().
  let grid = [];       // 2D array of map characters (changes when puzzles change the world)
  let player = { x: 2.5, y: 5.5 };
  let hazards = [];    // pendulums
  let hush = { x: 0, y: 0, active: false, alpha: 0, wobble: 0 };
  let plates = [];     // pressure plates
  let snow = [];       // falling snow particles
  let audio = null;    // Web Audio objects, created after the first key press

  function newState() {
    return {
      scene: 'title',          // 'title' | 'play' | 'ending'
      world: 'present',        // 'present' | 'remembered' (Reality Manager)
      debt: 0,                 // Time Debt, 0 to 100
      hasWatch: false,
      eliasMet: false,
      eliasDone: false,
      doorUnlocked: false,
      hushSeen: false,
      checkpoint: CHECKPOINTS[0],
      message: '',
      messageTime: 0,
      dialogue: null,          // { lines, index, onDone }
      choiceOpen: false,
      ending: null,
      hushCooldown: 0,
      hazardCooldown: 0,
      time: 0,
      echo: { mode: 'idle', path: [], recordTime: 0, sampleTimer: 0, playTime: 0 },
    };
  }

  function buildWorld() {
    grid = MAP_TEXT.map((row) => row.split(''));
    player = { x: CHECKPOINTS[0].x, y: CHECKPOINTS[0].y };
    hazards = [
      // A pendulum swings up and down the corridor. Freeze it to pass.
      { x: 10.5, y: 1.5, dir: 1, speed: 1.0, minY: 1.5, maxY: 9.5, frozen: false },
    ];
    hush = { x: 0, y: 0, active: false, alpha: 0, wobble: 0 };
    plates = [];
    for (let r = 0; r < ROWS; r++) {
      for (let c = 0; c < COLS; c++) {
        const ch = grid[r][c];
        if (ch === 'p' || ch === 'q') {
          plates.push({ key: ch, c, r, lit: false });
        }
      }
    }
    snow = [];
    for (let i = 0; i < 120; i++) {
      snow.push({
        x: Math.random() * W,
        y: Math.random() * H,
        r: 1 + Math.random() * 2.2,
        v: 6 + Math.random() * 14,
        s: Math.random() * Math.PI * 2,
      });
    }
  }

  // ==========================================================
  // 3. REALITY MANAGER (present / remembered worlds)
  // ==========================================================
  // The world has two states. Only the wall tiles 'X' change:
  //   present    -> Shift walls are solid
  //   remembered -> Shift walls are passable and glow gold
  // Nothing else is duplicated, so this stays cheap to run.

  function toggleWorld() {
    if (!state.hasWatch) {
      showMessage('The pocket watch is silent. Find it first.', 3);
      return;
    }
    const next = state.world === 'present' ? 'remembered' : 'present';
    if (next === 'present' && tileChar(player.x, player.y) === 'X') {
      showMessage('You cannot leave memory while standing inside its wall.', 3);
      return;
    }
    state.world = next;
    addDebt(6);
    blip(330, 0.18, 'triangle', 0.07);
    showMessage(
      next === 'remembered'
        ? 'The world remembers. Walls turn to memory. (Time Debt +6)'
        : 'The present returns. Walls are solid again. (Time Debt +6)',
      3.5
    );
  }

  // ==========================================================
  // 4. TIME DEBT
  // ==========================================================
  // Time Debt is an integer from 0 to 100. Temporal actions raise it.
  // 0-30 Stable, 31-65 Fractured, 66-100 Unstable (Hush appears).

  function addDebt(amount) {
    state.debt = Math.max(0, Math.min(100, state.debt + amount));
  }

  function debtStage() {
    if (state.debt <= 30) return 'STABLE';
    if (state.debt <= 65) return 'FRACTURED';
    return 'UNSTABLE';
  }

  function debtColour() {
    if (state.debt <= 30) return '#9fd8ff';
    if (state.debt <= 65) return '#ffd27a';
    return '#ff6b8a';
  }

  // ==========================================================
  // 5. PLAYER MOVEMENT AND COLLISION
  // ==========================================================

  function held(...codes) {
    return codes.some((code) => keysDown[code]);
  }

  function movePlayer(dt) {
    let dx = 0;
    let dy = 0;
    if (held('KeyA', 'ArrowLeft')) dx -= 1;
    if (held('KeyD', 'ArrowRight')) dx += 1;
    if (held('KeyW', 'ArrowUp')) dy -= 1;
    if (held('KeyS', 'ArrowDown')) dy += 1;
    if (dx !== 0 && dy !== 0) {
      dx *= Math.SQRT1_2;
      dy *= Math.SQRT1_2;
    }
    const step = WALK_SPEED * dt;
    // Move one axis at a time so the player can slide along walls.
    moveAxis('x', dx * step);
    moveAxis('y', dy * step);
  }

  function moveAxis(axis, amount) {
    if (amount === 0) return;
    const nextX = axis === 'x' ? player.x + amount : player.x;
    const nextY = axis === 'y' ? player.y + amount : player.y;
    if (!collidesAt(nextX, nextY)) {
      player.x = nextX;
      player.y = nextY;
    }
  }

  function collidesAt(x, y) {
    const r = PLAYER_RADIUS;
    const corners = [
      [x - r, y - r], [x + r, y - r],
      [x - r, y + r], [x + r, y + r],
    ];
    return corners.some(([px, py]) => isSolid(Math.floor(px), Math.floor(py)));
  }

  // Returns true when a tile blocks movement. This is the only place
  // that decides what is solid, so the rules are easy to find.
  function isSolid(c, r) {
    if (c < 0 || r < 0 || c >= COLS || r >= ROWS) return true;
    const ch = grid[r][c];
    switch (ch) {
      case '#': return true;
      case '~': return true;
      case 'b': return true;                       // broken bridge: repaired only by Rewind
      case 'X': return state.world === 'present';  // Shift wall
      case 'D': return !state.doorUnlocked;        // locked door
      default: return false;
    }
  }

  function tileChar(x, y) {
    const c = Math.floor(x);
    const r = Math.floor(y);
    if (c < 0 || r < 0 || c >= COLS || r >= ROWS) return '#';
    return grid[r][c];
  }

  function checkCheckpoints() {
    for (const cp of CHECKPOINTS) {
      const reached =
        Math.floor(cp.x) === Math.floor(player.x) &&
        Math.floor(cp.y) === Math.floor(player.y);
      if (reached && state.checkpoint !== cp) {
        state.checkpoint = cp;
        showMessage('Checkpoint.', 1.5);
      }
    }
  }

  function respawnPlayer(text) {
    player.x = state.checkpoint.x;
    player.y = state.checkpoint.y;
    showMessage(text, 3.5);
  }

  // ==========================================================
  // 6. ABILITIES: FREEZE, REWIND, SHIFT, ECHO
  // ==========================================================

  // FREEZE (F): stop the nearest pendulum. Press again to release it.
  // Freezing costs Time Debt; releasing does not.
  function toggleFreeze() {
    let nearest = null;
    let nearestDist = Infinity;
    for (const h of hazards) {
      const d = Math.hypot(h.x - player.x, h.y - player.y);
      if (d < nearestDist) {
        nearestDist = d;
        nearest = h;
      }
    }
    if (!nearest || nearestDist > 3.5) {
      showMessage('Nothing close enough to freeze.', 2);
      return;
    }
    nearest.frozen = !nearest.frozen;
    if (nearest.frozen) {
      addDebt(8);
      blip(880, 0.12, 'sine', 0.06);
      showMessage('Time stops around the pendulum. (Time Debt +8)', 3);
    } else {
      showMessage('The pendulum swings again.', 2.5);
    }
  }

  // REWIND (R): restore the broken bridge to its predefined intact state.
  // This uses a fixed state, not a recording of the whole world.
  function rewindBridge() {
    const distance = Math.hypot(player.x - BRIDGE_CENTRE.x, player.y - BRIDGE_CENTRE.y);
    if (distance > 4.5) {
      showMessage('Too far from the bridge to remember it.', 2.5);
      return;
    }
    let changed = false;
    for (let c = 0; c < COLS; c++) {
      if (grid[5][c] === 'b') {
        grid[5][c] = '=';
        changed = true;
      }
    }
    if (changed) {
      addDebt(15);
      blip(440, 0.2, 'sine', 0.07);
      setTimeout(() => blip(660, 0.25, 'sine', 0.06), 120);
      showMessage('The bridge remembers being whole. (Time Debt +15)', 4);
    } else {
      showMessage('The bridge is already whole.', 2.5);
    }
  }

  // ECHO (G): a three-press cycle.
  //   idle -> press G -> recording (walk your path)
  //   recording -> press G -> playing (a ghost repeats the path)
  //   playing -> press G -> idle (the echo fades)
  function toggleEcho() {
    const e = state.echo;
    if (e.mode === 'idle') {
      e.mode = 'recording';
      e.path = [{ x: player.x, y: player.y }];
      e.recordTime = 0;
      e.sampleTimer = 0;
      addDebt(5);
      blip(520, 0.1, 'sine', 0.05);
      showMessage('Echo is recording. Walk your path, then press G.', 3);
    } else if (e.mode === 'recording') {
      if (e.path.length < 2) {
        e.mode = 'idle';
        e.path = [];
        showMessage('The echo caught nothing. Walk a little further.', 3);
        return;
      }
      e.mode = 'playing';
      e.playTime = 0;
      addDebt(5);
      blip(620, 0.1, 'sine', 0.05);
      showMessage('The echo replays your path. Walk to the other plate.', 4);
    } else {
      e.mode = 'idle';
      e.path = [];
      showMessage('The echo fades.', 2.5);
    }
  }

  function updateEcho(dt) {
    const e = state.echo;
    if (e.mode === 'recording') {
      e.recordTime += dt;
      e.sampleTimer += dt;
      if (e.sampleTimer >= ECHO_SAMPLE_SECONDS) {
        e.sampleTimer = 0;
        e.path.push({ x: player.x, y: player.y });
      }
      if (e.recordTime >= ECHO_MAX_RECORD_SECONDS) {
        toggleEcho(); // stops recording and starts playback
      }
    } else if (e.mode === 'playing') {
      e.playTime += dt;
    }
  }

  // Where the ghost is right now, or null if no echo is playing.
  function echoPosition() {
    const e = state.echo;
    if (e.mode !== 'playing' || e.path.length === 0) return null;
    const index = Math.min(e.path.length - 1, Math.floor(e.playTime / ECHO_SAMPLE_SECONDS));
    return e.path[index];
  }

  // ==========================================================
  // 7. HAZARDS AND THE HUSH
  // ==========================================================

  function updateHazards(dt) {
    for (const h of hazards) {
      if (!h.frozen) {
        h.y += h.dir * h.speed * dt;
        if (h.y < h.minY) { h.y = h.minY; h.dir = 1; }
        if (h.y > h.maxY) { h.y = h.maxY; h.dir = -1; }
      }
      const touching = Math.hypot(h.x - player.x, h.y - player.y) < 0.6;
      if (touching && state.hazardCooldown <= 0) {
        state.hazardCooldown = 1.5;
        addDebt(2);
        respawnPlayer('The pendulum swept you back to the last checkpoint. (Time Debt +2)');
      }
    }
  }

  // The Hush is a shadow that appears only when Time Debt is 66 or more.
  // It drifts toward the player and ignores walls. Touching it sends the
  // player back to the last checkpoint.
  function updateHush(dt) {
    const shouldBeActive = state.debt >= HUSH_THRESHOLD;

    if (shouldBeActive && !hush.active) {
      hush.active = true;
      const angle = Math.random() * Math.PI * 2;
      hush.x = clamp(player.x + Math.cos(angle) * 6, 1.5, COLS - 1.5);
      hush.y = clamp(player.y + Math.sin(angle) * 6, 1.5, ROWS - 1.5);
      if (!state.hushSeen) {
        state.hushSeen = true;
        showMessage('The Hush has noticed you. Keep Time Debt under 66 to stay quiet.', 5);
      }
    } else if (!shouldBeActive) {
      hush.active = false;
    }

    // Fade in and out smoothly.
    const targetAlpha = hush.active ? 0.85 : 0;
    hush.alpha += (targetAlpha - hush.alpha) * Math.min(1, dt * 2);
    hush.wobble += dt * 3;

    if (hush.active) {
      const dx = player.x - hush.x;
      const dy = player.y - hush.y;
      const distance = Math.hypot(dx, dy) || 1;
      const speed = 1.1 * dt;
      hush.x += (dx / distance) * speed;
      hush.y += (dy / distance) * speed;
      if (distance < 0.6 && state.hushCooldown <= 0) {
        state.hushCooldown = 2;
        addDebt(5);
        blip(110, 0.4, 'sawtooth', 0.08);
        respawnPlayer('The Hush takes a breath of you. You wake at the last checkpoint. (Time Debt +5)');
      }
    }
  }

  // ==========================================================
  // 8. PUZZLES (plates and the door)
  // ==========================================================
  // Puzzle 3 (Shift + Echo): the player cannot reach the second plate
  // until they Shift through the memory wall. Echo records the walk to that
  // plate and replays it, so the ghost holds the second plate while the
  // player holds the first. When both are held at once, the door unlocks
  // and stays unlocked. The world remembers.

  function updatePlates() {
    const ghost = echoPosition();
    for (const plate of plates) {
      const playerHere =
        Math.floor(player.x) === plate.c && Math.floor(player.y) === plate.r;
      const ghostHere =
        ghost !== null &&
        Math.floor(ghost.x) === plate.c &&
        Math.floor(ghost.y) === plate.r;
      plate.lit = playerHere || ghostHere;
    }

    if (!state.doorUnlocked && plates.length === 2 && plates.every((p) => p.lit)) {
      state.doorUnlocked = true;
      for (let r = 0; r < ROWS; r++) {
        for (let c = 0; c < COLS; c++) {
          if (grid[r][c] === 'D') grid[r][c] = 'd';
        }
      }
      blip(660, 0.3, 'sine', 0.07);
      showMessage('Two plates, held at once: one by you, one by memory. The door remembers and opens.', 5);
    }
  }

  // ==========================================================
  // 9. INTERACTION AND DIALOGUE
  // ==========================================================

  function openDialogue(lines, onDone) {
    state.dialogue = { lines, index: 0, onDone: onDone || null };
  }

  function advanceDialogue() {
    const d = state.dialogue;
    if (!d) return;
    d.index += 1;
    if (d.index >= d.lines.length) {
      state.dialogue = null;
      if (d.onDone) d.onDone();
    }
  }

  function showMessage(text, seconds) {
    state.message = text;
    state.messageTime = seconds || 3;
  }

  // Finds the nearest interactable tile (watch, sign, Elias, altar).
  function nearestSpecial() {
    let best = null;
    let bestDistance = 1.6;
    for (let r = 0; r < ROWS; r++) {
      for (let c = 0; c < COLS; c++) {
        const ch = grid[r][c];
        if (ch !== 'W' && ch !== 'S' && ch !== 'K' && ch !== 'T') continue;
        const d = Math.hypot(c + 0.5 - player.x, r + 0.5 - player.y);
        if (d < bestDistance) {
          bestDistance = d;
          best = { ch, c, r };
        }
      }
    }
    return best;
  }

  function interact() {
    if (state.dialogue) {
      advanceDialogue();
      return;
    }
    const target = nearestSpecial();
    if (!target) {
      showMessage('Nothing answers. Try moving closer.', 2);
      return;
    }
    switch (target.ch) {
      case 'W':
        grid[target.r][target.c] = '.';
        state.hasWatch = true;
        blip(990, 0.15, 'sine', 0.06);
        openDialogue(WATCH_LINES);
        break;
      case 'S':
        openDialogue([SIGNS[`${target.c},${target.r}`]]);
        break;
      case 'K':
        state.eliasMet = true;
        openDialogue(ELIAS_LINES, () => { state.eliasDone = true; });
        break;
      case 'T':
        if (state.eliasDone) {
          state.choiceOpen = true;
        } else {
          showMessage('The altar is waiting. Speak with Elias first.', 3);
        }
        break;
      default:
        break;
    }
  }

  function chooseEnding(key) {
    state.choiceOpen = false;
    state.ending = key;
    state.scene = 'ending';
    blip(220, 0.6, 'triangle', 0.08);
  }

  // A short hint for the player, based on where they are.
  function currentHint() {
    if (!state.hasWatch) return 'Find the glinting watch in the plaza. Press E when close.';
    if (grid[5][7] === 'b') {
      const d = Math.hypot(player.x - BRIDGE_CENTRE.x, player.y - BRIDGE_CENTRE.y);
      if (d < 6) return 'The bridge is broken. Stand close and press R to remember it whole.';
      return 'Cross the chasm. The bridge needs to be remembered.';
    }
    if (hazards.some((h) => !h.frozen && Math.hypot(h.x - player.x, h.y - player.y) < 3.5)) {
      return 'The pendulum swings. Press F near it to freeze it, then pass.';
    }
    if (!state.doorUnlocked && player.x > 11 && player.x < 19) {
      if (state.world === 'present') return 'A wall of memory blocks the way. Press Q to step through.';
      if (state.echo.mode === 'idle') return 'Press G to record a walk to the far plate. Press G again to replay it.';
      if (state.echo.mode === 'recording') return 'Recording. Walk to the far plate, then press G.';
      return 'Stand on the near plate while the echo holds the far one.';
    }
    const nearElias = Math.hypot(21.5 - player.x, 3.5 - player.y) < 3;
    if (nearElias && !state.eliasMet) return 'A figure waits in the tower. Press E to speak.';
    if (state.eliasDone) return 'Stand at the altar and press E to answer.';
    return '';
  }

  // ==========================================================
  // 10. AUDIO (generated with the Web Audio API, no files)
  // ==========================================================

  function ensureAudio() {
    if (audio) return;
    try {
      const AudioCtx = window.AudioContext || window.webkitAudioContext;
      if (!AudioCtx) return;
      const ac = new AudioCtx();
      const droneA = ac.createOscillator();
      droneA.type = 'sine';
      droneA.frequency.value = 55;
      const droneB = ac.createOscillator();
      droneB.type = 'triangle';
      droneB.frequency.value = 82.4;
      const gain = ac.createGain();
      gain.gain.value = 0.03;
      droneA.connect(gain);
      droneB.connect(gain);
      gain.connect(ac.destination);
      droneA.start();
      droneB.start();
      audio = { ctx: ac, droneA, droneB, gain };
    } catch (err) {
      audio = null; // no sound is fine; the game still works
    }
  }

  function updateAudio() {
    if (!audio) return;
    // The drone gets louder and lower as Time Debt rises.
    audio.gain.gain.value = 0.03 + state.debt / 900;
    audio.droneA.frequency.value = state.debt >= HUSH_THRESHOLD ? 41 : 55;
  }

  function blip(frequency, duration, type, volume) {
    if (!audio) return;
    const t = audio.ctx.currentTime;
    const osc = audio.ctx.createOscillator();
    const g = audio.ctx.createGain();
    osc.type = type;
    osc.frequency.value = frequency;
    g.gain.setValueAtTime(volume, t);
    g.gain.exponentialRampToValueAtTime(0.0001, t + duration);
    osc.connect(g);
    g.connect(audio.ctx.destination);
    osc.start(t);
    osc.stop(t + duration + 0.05);
  }

  // ==========================================================
  // 11. RENDERING (3D)
  // ==========================================================
  // The world is a real 3D scene (Three.js, vendored in js/vendor/).
  // Each map tile becomes a few small meshes. A third-person camera follows
  // the player. The HUD, dialogue and title are drawn as 2D text on the
  // transparent overlay canvas (id "hud"), so they stay sharp.

  const PALETTE = {
    gold: '#f2c46d',
    goldDeep: '#b7842f',
    cream: '#f7ecd0',
    indigo: '#0b0a22',
    violet: '#3b1f63',
    cyan: '#7fe7ff',
    rose: '#ff7fb6',
    snow: '#dfe9ff',
  };

  // Lamp posts (map coordinates = world coordinates, one unit per tile).
  const LAMPS = [
    [1.5, 1.5], [4.5, 9.5], [1.5, 8.5], [4.5, 1.5],
    [9.5, 1.5], [12.5, 9.5], [15.5, 1.5], [17.5, 10.5],
    [20.5, 1.5], [20.5, 9.5], [16.5, 6.5], [11.5, 3.5],
  ];
  // Only some lamps cast real light, to keep the laptop GPU happy.
  const LIGHT_LAMPS = [[1.5, 1.5], [12.5, 9.5], [20.5, 1.5], [16.5, 6.5], [4.5, 9.5], [9.5, 1.5]];

  function clamp(value, min, max) {
    return Math.max(min, Math.min(max, value));
  }

  // Helpers for the 2D overlay (HUD text and glow).
  function glow(colour, blur) {
    ctx.shadowColor = colour;
    ctx.shadowBlur = blur;
  }

  function noGlow() {
    ctx.shadowColor = 'transparent';
    ctx.shadowBlur = 0;
  }

  // ---- Renderer, scene, camera --------------------------------------
  const glCanvas = document.getElementById('game');
  const renderer = new THREE.WebGLRenderer({ canvas: glCanvas, antialias: true });
  renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, 1.5));
  renderer.setSize(W, H, false);

  const scene = new THREE.Scene();
  scene.background = new THREE.Color(0x0b0a24);
  scene.fog = new THREE.Fog(0x1a1450, 20, 52);

  const camera = new THREE.PerspectiveCamera(56, W / H, 0.1, 150);
  camera.position.set(12, 11.5, 21);

  scene.add(new THREE.HemisphereLight(0x9fb4ff, 0x2a1838, 1.1));
  const moonLight = new THREE.DirectionalLight(0xbfd4ff, 0.6);
  moonLight.position.set(-8, 16, 6);
  scene.add(moonLight);

  for (const [lx, ly] of LIGHT_LAMPS) {
    const lampLight = new THREE.PointLight(0xffb36b, 1.6, 8, 1.4);
    lampLight.position.set(lx, 2.0, ly);
    scene.add(lampLight);
  }

  // ---- Shared materials and geometry (created once) -----------------
  const MAT = {
    floor: new THREE.MeshLambertMaterial({ color: 0x2d2c66 }),
    floorAlt: new THREE.MeshLambertMaterial({ color: 0x292860 }),
    snowTop: new THREE.MeshLambertMaterial({ color: 0xc9d6f5, emissive: 0x1a2040 }),
    building: new THREE.MeshLambertMaterial({ color: 0x2c1f44 }),
    roof: new THREE.MeshLambertMaterial({ color: 0x4b3568 }),
    windowLit: new THREE.MeshBasicMaterial({ color: 0xffd27a }),
    windowDark: new THREE.MeshBasicMaterial({ color: 0x1a1230 }),
    chasm: new THREE.MeshBasicMaterial({ color: 0x050820 }),
    wood: new THREE.MeshLambertMaterial({ color: 0x8a5a33 }),
    woodDark: new THREE.MeshLambertMaterial({ color: 0x4e2e18 }),
    gold: new THREE.MeshBasicMaterial({ color: 0xf2c46d }),
    goldDeep: new THREE.MeshLambertMaterial({ color: 0xb7842f, emissive: 0x3a2508 }),
    goldLit: new THREE.MeshBasicMaterial({ color: 0xfff1b8 }),
    goldGlow: new THREE.MeshBasicMaterial({ color: 0xffd27a, transparent: true, opacity: 0.3, depthWrite: false }),
    plateDim: new THREE.MeshLambertMaterial({ color: 0x3d4a8c, emissive: 0x111a44 }),
    crystal: new THREE.MeshBasicMaterial({ color: 0x7fe7ff, transparent: true, opacity: 0.35, depthWrite: false }),
    memory: new THREE.MeshBasicMaterial({ color: 0xffc070, transparent: true, opacity: 0.22, depthWrite: false }),
    door: new THREE.MeshLambertMaterial({ color: 0x4a2c24 }),
    sign: new THREE.MeshLambertMaterial({ color: 0x5e3f26 }),
    paper: new THREE.MeshBasicMaterial({ color: 0xf7ecd0 }),
    cloak: new THREE.MeshLambertMaterial({ color: 0x4a2d74, emissive: 0x140a24 }),
    skin: new THREE.MeshLambertMaterial({ color: 0xf0cba4 }),
    hair: new THREE.MeshLambertMaterial({ color: 0x16101f }),
    coat: new THREE.MeshLambertMaterial({ color: 0xb1302a }),
    scarf: new THREE.MeshLambertMaterial({ color: 0x2f8f4e }),
    bow: new THREE.MeshBasicMaterial({ color: 0xe02b2b }),
    lampPost: new THREE.MeshLambertMaterial({ color: 0x1b1530 }),
    lampBulb: new THREE.MeshBasicMaterial({ color: 0xffe2a6 }),
    brass: new THREE.MeshLambertMaterial({ color: 0xd8a64a, emissive: 0x3a2a08 }),
    iceBob: new THREE.MeshBasicMaterial({ color: 0xc8f2ff }),
    ghost: new THREE.MeshBasicMaterial({ color: 0x7fe7ff, transparent: true, opacity: 0.45, depthWrite: false }),
    hush: new THREE.MeshBasicMaterial({ color: 0x0a0414, transparent: true, opacity: 0.8, depthWrite: false }),
    hushEye: new THREE.MeshBasicMaterial({ color: 0xff7fb6 }),
    moon: new THREE.MeshBasicMaterial({ color: 0xeef3ff }),
  };

  const GEO = {
    box: new THREE.BoxGeometry(1, 1, 1),
    cyl: new THREE.CylinderGeometry(1, 1, 1, 14),
    plate: new THREE.CylinderGeometry(0.34, 0.34, 0.06, 20),
    sphere: new THREE.SphereGeometry(1, 14, 10),
    cone: new THREE.ConeGeometry(1, 1, 14),
    torus: new THREE.TorusGeometry(1, 0.35, 8, 18),
  };

  const PLAYER_MATS = { coat: MAT.coat, scarf: MAT.scarf, skin: MAT.skin, hair: MAT.hair, bow: MAT.bow };
  const GHOST_MATS = { coat: MAT.ghost, scarf: MAT.ghost, skin: MAT.ghost, hair: MAT.ghost, bow: MAT.ghost };

  // Starry sky and moon, far away.
  (function buildSky() {
    const positions = [];
    let seed = 4242;
    const rand = () => {
      seed = (seed * 16807) % 2147483647;
      return seed / 2147483647;
    };
    for (let i = 0; i < 420; i++) {
      const theta = rand() * Math.PI * 2;
      const phi = 0.15 + rand() * 1.1;
      const radius = 90;
      positions.push(
        Math.cos(theta) * Math.sin(phi) * radius,
        Math.cos(phi) * radius,
        Math.sin(theta) * Math.sin(phi) * radius
      );
    }
    const geo = new THREE.BufferGeometry();
    geo.setAttribute('position', new THREE.Float32BufferAttribute(positions, 3));
    scene.add(new THREE.Points(geo, new THREE.PointsMaterial({ color: 0xfff7e0, size: 0.7 })));
    const moon = new THREE.Mesh(GEO.sphere, MAT.moon);
    moon.scale.set(7, 7, 7);
    moon.position.set(-30, 46, -60);
    scene.add(moon);
  })();

  // ---- Mesh helpers ---------------------------------------------------
  function addMesh(parent, geo, mat, x, y, z, sx, sy, sz) {
    const m = new THREE.Mesh(geo, mat);
    m.position.set(x, y, z);
    m.scale.set(sx === undefined ? 1 : sx, sy === undefined ? 1 : sy, sz === undefined ? 1 : sz);
    parent.add(m);
    return m;
  }

  function cellNoise(c, r) {
    const v = Math.sin(c * 12.9898 + r * 78.233) * 43758.5453;
    return v - Math.floor(v);
  }

  function buildFigure(m) {
    const g = new THREE.Group();
    g.scale.set(1.35, 1.35, 1.35);
    addMesh(g, GEO.cone, m.coat, 0, 0.5, 0, 0.5, 1.0, 0.5);             // cape
    addMesh(g, GEO.torus, m.scarf, 0, 0.95, 0, 0.24, 0.24, 0.24).rotation.x = Math.PI / 2;
    addMesh(g, GEO.sphere, m.skin, 0, 1.2, 0, 0.2, 0.22, 0.2);          // head
    addMesh(g, GEO.sphere, m.hair, 0, 1.3, -0.03, 0.23, 0.18, 0.2);     // hair
    addMesh(g, GEO.sphere, m.bow, -0.13, 1.45, 0.05, 0.08, 0.08, 0.08); // bow
    addMesh(g, GEO.sphere, m.bow, 0.13, 1.45, 0.05, 0.08, 0.08, 0.08);
    return g;
  }

  function buildPendulum() {
    const g = new THREE.Group();
    addMesh(g, GEO.cyl, MAT.lampPost, 0, 0.7, 0, 0.05, 1.4, 0.05);
    g.userData.bob = addMesh(g, GEO.sphere, MAT.brass, 0, 1.2, 0, 0.28, 0.28, 0.28);
    return g;
  }

  function buildHush() {
    const g = new THREE.Group();
    addMesh(g, GEO.sphere, MAT.hush, 0, 0.7, 0, 0.7, 0.9, 0.7);
    addMesh(g, GEO.sphere, MAT.hush, 0.25, 0.9, 0.1, 0.5, 0.6, 0.5);
    addMesh(g, GEO.sphere, MAT.hush, -0.25, 0.5, -0.1, 0.45, 0.55, 0.45);
    addMesh(g, GEO.sphere, MAT.hushEye, -0.18, 0.95, 0.5, 0.07, 0.07, 0.07);
    addMesh(g, GEO.sphere, MAT.hushEye, 0.18, 0.95, 0.5, 0.07, 0.07, 0.07);
    return g;
  }

  function buildLamp(x, y) {
    const g = new THREE.Group();
    g.position.set(x, 0, y);
    addMesh(g, GEO.box, MAT.lampPost, 0, 0.7, 0, 0.08, 1.4, 0.08);
    addMesh(g, GEO.sphere, MAT.lampBulb, 0, 1.45, 0, 0.13, 0.13, 0.13);
    return g;
  }

  // Builds the meshes for one map tile. The tile's group sits at the
  // tile centre, so children are positioned around (0, y, 0).
  function buildCell(group, ch, c, r, lit) {
    const n = cellNoise(c, r);
    const floorMat = (c + r) % 2 === 0 ? MAT.floor : MAT.floorAlt;
    const floor = () => {
      addMesh(group, GEO.box, floorMat, 0, -0.1, 0, 1, 0.2, 1);
      addMesh(group, GEO.box, MAT.snowTop, 0, 0.012, 0, 0.98, 0.03, 0.98);
    };
    const chasmBed = () => addMesh(group, GEO.box, MAT.chasm, 0, -0.8, 0, 1, 0.1, 1);

    switch (ch) {
      case '#': {
        addMesh(group, GEO.box, MAT.building, 0, 0.85, 0, 0.96, 1.7, 0.96);
        addMesh(group, GEO.box, MAT.roof, 0, 1.72, 0, 1.0, 0.12, 1.0);
        addMesh(group, GEO.box, MAT.snowTop, 0, 1.8, 0, 1.0, 0.04, 1.0);
        for (const x of [-0.22, 0.22]) {
          const windowLit = (n > 0.3) === (x < 0);
          const mat = windowLit ? MAT.windowLit : MAT.windowDark;
          addMesh(group, GEO.box, mat, x, 1.0, 0.49, 0.2, 0.3, 0.02);
          addMesh(group, GEO.box, mat, x, 0.5, -0.49, 0.2, 0.3, 0.02);
        }
        return;
      }
      case '~':
        chasmBed();
        return;
      case 'b': {
        chasmBed();
        addMesh(group, GEO.box, MAT.wood, -0.18, -0.02, 0.1, 0.55, 0.08, 0.7).rotation.z = 0.15;
        addMesh(group, GEO.box, MAT.wood, 0.22, -0.2, -0.05, 0.4, 0.08, 0.5).rotation.z = -0.4;
        return;
      }
      case '=': {
        chasmBed();
        addMesh(group, GEO.box, MAT.wood, 0, -0.04, 0, 1, 0.1, 1);
        for (let i = 0; i < 3; i++) {
          addMesh(group, GEO.box, MAT.woodDark, -0.33 + i * 0.33, -0.985, 0, 0.03, 0.02, 0.9);
        }
        addMesh(group, GEO.box, MAT.woodDark, 0, 0.22, -0.46, 1, 0.3, 0.06);
        addMesh(group, GEO.box, MAT.woodDark, 0, 0.22, 0.46, 1, 0.3, 0.06);
        addMesh(group, GEO.sphere, MAT.lampBulb, -0.46, 0.45, -0.46, 0.09, 0.09, 0.09);
        addMesh(group, GEO.sphere, MAT.lampBulb, 0.46, 0.45, 0.46, 0.09, 0.09, 0.09);
        return;
      }
      case 'X': {
        floor();
        const mat = state.world === 'present' ? MAT.crystal : MAT.memory;
        addMesh(group, GEO.box, mat, 0, 0.9, 0, 0.96, 1.8, 0.96);
        return;
      }
      case 'p':
      case 'q':
        floor();
        addMesh(group, GEO.plate, lit ? MAT.goldLit : MAT.plateDim, 0, 0.04, 0);
        return;
      case 'D':
        floor();
        addMesh(group, GEO.box, MAT.door, 0, 0.9, 0, 0.8, 1.8, 0.16);
        addMesh(group, GEO.box, MAT.gold, 0, 1.82, 0, 0.84, 0.06, 0.2);
        return;
      case 'd':
        floor();
        addMesh(group, GEO.box, MAT.goldGlow, 0, 0.9, 0, 0.8, 1.8, 0.04);
        return;
      case 'W':
        floor();
        addMesh(group, GEO.sphere, MAT.gold, 0, 0.5, 0, 0.18, 0.18, 0.18);
        addMesh(group, GEO.torus, MAT.gold, 0, 0.5, 0, 0.3, 0.3, 0.3).rotation.x = Math.PI / 2;
        return;
      case 'S':
        floor();
        addMesh(group, GEO.box, MAT.sign, 0, 0.45, 0, 0.06, 0.9, 0.06);
        addMesh(group, GEO.box, MAT.sign, 0, 0.85, 0, 0.6, 0.4, 0.06);
        addMesh(group, GEO.box, MAT.paper, 0, 0.85, 0.035, 0.44, 0.06, 0.01);
        return;
      case 'K':
        floor();
        addMesh(group, GEO.cone, MAT.cloak, 0, 0.75, 0, 0.45, 1.5, 0.45);
        addMesh(group, GEO.sphere, MAT.skin, 0, 1.6, 0, 0.18, 0.2, 0.18);
        addMesh(group, GEO.box, MAT.hair, 0, 1.78, 0, 0.42, 0.08, 0.42);
        addMesh(group, GEO.sphere, MAT.gold, 0.35, 0.3, 0.3, 0.12, 0.12, 0.12);
        return;
      case 'T':
        floor();
        addMesh(group, GEO.cyl, MAT.goldDeep, 0, 0.25, 0, 0.36, 0.5, 0.36);
        addMesh(group, GEO.sphere, MAT.gold, 0, 0.6, 0, 0.2, 0.2, 0.2);
        return;
      default:
        floor();
        return;
    }
  }

  // ---- Scene building ------------------------------------------------
  // buildWorld() (section 2) creates a new grid array each time the game
  // starts or restarts. We rebuild the 3D scene when that happens.
  let sceneBuiltFor = null;
  let worldGroup = null;
  let actorGroup = null;
  let tileGroups = [];
  let playerMesh = null;
  let ghostMesh = null;
  let hazardMeshes = [];
  let hushMesh = null;
  let hushLight = null;

  function rebuildCell(cell, ch, c, r, lit) {
    const g = cell.group;
    while (g.children.length) g.remove(g.children[0]);
    g.rotation.y = 0;
    buildCell(g, ch, c, r, lit);
  }

  function ensureSceneBuilt() {
    if (sceneBuiltFor === grid) return;
    sceneBuiltFor = grid;

    if (worldGroup) scene.remove(worldGroup);
    worldGroup = new THREE.Group();
    scene.add(worldGroup);
    tileGroups = [];
    for (let r = 0; r < ROWS; r++) {
      tileGroups.push([]);
      for (let c = 0; c < COLS; c++) {
        const g = new THREE.Group();
        g.position.set(c + 0.5, 0, r + 0.5);
        worldGroup.add(g);
        tileGroups[r].push({ group: g, sig: '' });
      }
    }
    for (const [lx, ly] of LAMPS) worldGroup.add(buildLamp(lx, ly));

    if (actorGroup) scene.remove(actorGroup);
    actorGroup = new THREE.Group();
    scene.add(actorGroup);
    playerMesh = buildFigure(PLAYER_MATS);
    actorGroup.add(playerMesh);
    ghostMesh = buildFigure(GHOST_MATS);
    ghostMesh.visible = false;
    actorGroup.add(ghostMesh);
    hazardMeshes = hazards.map(() => buildPendulum());
    hazardMeshes.forEach((m) => actorGroup.add(m));
    hushMesh = buildHush();
    hushMesh.visible = false;
    actorGroup.add(hushMesh);
    hushLight = new THREE.PointLight(0xb06bff, 0, 7, 1.4);
    actorGroup.add(hushLight);
  }

  // Only tiles whose look changed are rebuilt (cheap enough to run each frame).
  function refreshTiles(t) {
    for (let r = 0; r < ROWS; r++) {
      for (let c = 0; c < COLS; c++) {
        const ch = grid[r][c];
        const cell = tileGroups[r][c];
        let lit = false;
        if (ch === 'p' || ch === 'q') {
          const plate = plates.find((pl) => pl.c === c && pl.r === r);
          lit = !!(plate && plate.lit);
        }
        const sig = ch + (ch === 'X' ? state.world : '') + (lit ? '1' : '0');
        if (cell.sig !== sig) {
          cell.sig = sig;
          rebuildCell(cell, ch, c, r, lit);
        }
        if (ch === 'W') cell.group.rotation.y = t * 1.6;
      }
    }
  }

  function syncActors(t) {
    playerMesh.position.set(player.x, 0, player.y);
    const ghost = echoPosition();
    ghostMesh.visible = !!ghost;
    if (ghost) ghostMesh.position.set(ghost.x, 0, ghost.y);

    hazards.forEach((h, i) => {
      const m = hazardMeshes[i];
      if (!m) return;
      m.position.set(h.x, 0, h.y);
      m.userData.bob.material = h.frozen ? MAT.iceBob : MAT.brass;
    });

    hushMesh.visible = hush.alpha > 0.02;
    hushMesh.position.set(hush.x, Math.sin(t * 2) * 0.1, hush.y);
    MAT.hush.opacity = 0.8 * hush.alpha;
    hushLight.position.set(hush.x, 1.2, hush.y);
    hushLight.intensity = 3 * hush.alpha;
  }

  const camGoal = new THREE.Vector3();
  const camLook = new THREE.Vector3();
  function updateCamera(dt) {
    // Third-person camera: behind and above the player, kept inside the map.
    camGoal.set(clamp(player.x, 7, 17), 6.6, player.y + 6.4);
    camera.position.lerp(camGoal, 1 - Math.exp(-dt * 4));
    camLook.set(player.x, 0.9, player.y - 0.4);
    camera.lookAt(camLook);
  }

  let lastRenderT = 0;

  function render(t) {
    const dt = Math.min(0.05, Math.max(0, t - lastRenderT));
    lastRenderT = t;

    ensureSceneBuilt();
    refreshTiles(t);
    syncActors(t);
    updateCamera(dt);
    renderer.render(scene, camera);

    // 2D overlay: HUD, dialogue, snow, vignette, title and endings.
    ctx.clearRect(0, 0, W, H);
    if (state.scene === 'title') {
      drawTitle(t);
      return;
    }
    drawSnow();
    drawVignette();
    drawHUD(t);
    drawDialogue();
    drawChoice();
    if (state.scene === 'ending') drawEnding(t);
  }

  function drawSnow() {
    for (const p of snow) {
      ctx.fillStyle = 'rgba(223,233,255,0.85)';
      ctx.beginPath();
      ctx.arc(p.x, p.y, p.r, 0, Math.PI * 2);
      ctx.fill();
    }
  }

  function updateSnow(dt) {
    const factor = state.debt >= HUSH_THRESHOLD ? 4 : state.world === 'remembered' ? 0.5 : 0.15;
    for (const p of snow) {
      p.y += p.v * factor * dt;
      p.x += Math.sin(state.time + p.s) * 6 * dt;
      if (p.y > H) { p.y = -4; p.x = Math.random() * W; }
      if (p.x < 0) p.x += W;
      if (p.x > W) p.x -= W;
    }
  }

  function wrapText(text, maxWidth) {
    const words = text.split(' ');
    const lines = [];
    let line = '';
    for (const word of words) {
      const test = line ? `${line} ${word}` : word;
      if (ctx.measureText(test).width > maxWidth && line) {
        lines.push(line);
        line = word;
      } else {
        line = test;
      }
    }
    if (line) lines.push(line);
    return lines;
  }

  function drawWrapped(text, x, y, maxWidth, lineHeight) {
    const lines = wrapText(text, maxWidth);
    lines.forEach((line, i) => ctx.fillText(line, x, y + i * lineHeight));
    return lines.length;
  }

  function drawVignette() {
    const strength = state.debt / 100;
    const g = ctx.createRadialGradient(W / 2, H / 2, H * 0.35, W / 2, H / 2, W * 0.62);
    g.addColorStop(0, 'rgba(0,0,0,0)');
    g.addColorStop(1, `rgba(5,0,15,${0.55 + strength * 0.3})`);
    ctx.fillStyle = g;
    ctx.fillRect(0, 0, W, H);
    if (strength > 0.66) {
      // Unstable: a faint violet pulse at the edges.
      const pulse = 0.08 + 0.05 * Math.sin(state.time * 4);
      ctx.fillStyle = `rgba(160,60,255,${pulse})`;
      ctx.fillRect(0, 0, W, H);
    }
  }

  function drawPill(x, y, w, h) {
    ctx.fillStyle = 'rgba(10,6,28,0.78)';
    ctx.fillRect(x, y, w, h);
    ctx.strokeStyle = 'rgba(242,196,109,0.7)';
    ctx.lineWidth = 1.5;
    ctx.strokeRect(x + 0.5, y + 0.5, w - 1, h - 1);
    ctx.lineWidth = 1;
  }

  function drawPocketWatchIcon(x, y, radius, t) {
    glow(PALETTE.gold, 10);
    ctx.fillStyle = '#3a2a12';
    ctx.beginPath();
    ctx.arc(x, y, radius, 0, Math.PI * 2);
    ctx.fill();
    noGlow();
    ctx.strokeStyle = PALETTE.gold;
    ctx.lineWidth = 3;
    ctx.beginPath();
    ctx.arc(x, y, radius - 2, 0, Math.PI * 2);
    ctx.stroke();
    ctx.lineWidth = 1;
    ctx.fillStyle = PALETTE.cream;
    ctx.beginPath();
    ctx.arc(x, y, radius - 6, 0, Math.PI * 2);
    ctx.fill();
    // Hands rotate slowly, faster as Time Debt rises.
    const speed = 0.4 + state.debt / 60;
    const angle = state.hasWatch ? t * speed : 0;
    ctx.strokeStyle = '#2b1f10';
    ctx.lineWidth = 2;
    ctx.beginPath();
    ctx.moveTo(x, y);
    ctx.lineTo(x + Math.cos(angle) * (radius - 10), y + Math.sin(angle) * (radius - 10));
    ctx.moveTo(x, y);
    ctx.lineTo(x + Math.cos(angle * 0.08) * (radius - 14), y + Math.sin(angle * 0.08) * (radius - 14));
    ctx.stroke();
    ctx.lineWidth = 1;
  }

  function drawHUD(t) {
    ctx.textAlign = 'left';

    // Title (top-left), in the same style as the reference.
    drawPill(16, 14, 290, 38);
    glow(PALETTE.gold, 10);
    ctx.fillStyle = PALETTE.gold;
    ctx.font = 'bold 20px Georgia, serif';
    ctx.fillText('\u2726 THE 25TH HOUR', 28, 40);
    noGlow();

    // Clock (top-right): 25:00 in gold.
    const clockW = 170;
    drawPill(W - clockW - 16, 14, clockW, 54);
    glow(PALETTE.gold, 14);
    ctx.fillStyle = PALETTE.gold;
    ctx.font = 'bold 30px Georgia, serif';
    ctx.textAlign = 'center';
    ctx.fillText('25:00', W - clockW / 2 - 16, 52);
    noGlow();
    ctx.textAlign = 'left';
    ctx.font = '11px monospace';
    ctx.fillStyle = 'rgba(247,236,208,0.7)';
    ctx.textAlign = 'center';
    ctx.fillText(
      `${state.world === 'present' ? 'PRESENT' : 'REMEMBERED'}  \u00b7  ECHO ${state.echo.mode.toUpperCase()}`,
      W - clockW / 2 - 16,
      82
    );
    ctx.textAlign = 'left';

    // Time Debt (bottom-left) with a pocket-watch icon.
    const panelY = H - 96;
    drawPill(16, panelY, 290, 80);
    drawPocketWatchIcon(56, panelY + 40, 26, t);
    ctx.fillStyle = PALETTE.gold;
    ctx.font = 'bold 12px monospace';
    ctx.fillText('TIME DEBT', 100, panelY + 26);
    ctx.fillStyle = PALETTE.cream;
    ctx.font = 'bold 26px Georgia, serif';
    ctx.fillText(`${state.debt}`, 100, panelY + 56);
    ctx.font = '12px monospace';
    ctx.fillStyle = debtColour();
    ctx.fillText(debtStage(), 150, panelY + 56);
    // Bar
    ctx.fillStyle = '#1a1234';
    ctx.fillRect(100, panelY + 64, 196, 8);
    const barGradient = ctx.createLinearGradient(100, 0, 296, 0);
    barGradient.addColorStop(0, '#9fd8ff');
    barGradient.addColorStop(0.5, '#f2c46d');
    barGradient.addColorStop(1, '#ff6b8a');
    ctx.fillStyle = barGradient;
    ctx.fillRect(100, panelY + 64, (196 * state.debt) / 100, 8);

    // Hint (top-centre)
    const hint = currentHint();
    if (hint) {
      ctx.font = 'italic 16px Georgia, serif';
      const width = ctx.measureText(hint).width + 36;
      drawPill(W / 2 - width / 2, 14, width, 34);
      ctx.fillStyle = PALETTE.cream;
      ctx.textAlign = 'center';
      ctx.fillText(hint, W / 2, 36);
      ctx.textAlign = 'left';
    }

    // Short message (below the hint)
    if (state.message && state.messageTime > 0) {
      ctx.font = 'italic 17px Georgia, serif';
      const width = Math.min(W - 80, ctx.measureText(state.message).width + 36);
      drawPill(W / 2 - width / 2, 56, width, 32);
      glow(PALETTE.gold, 6);
      ctx.fillStyle = '#ffe9a8';
      ctx.textAlign = 'center';
      ctx.fillText(state.message, W / 2, 78);
      noGlow();
      ctx.textAlign = 'left';
    }
  }

  function drawDialogue() {
    const d = state.dialogue;
    if (!d) return;
    const boxX = 24;
    const boxY = H - 150;
    const boxW = W - 48;
    const boxH = 126;
    const panel = ctx.createLinearGradient(0, boxY, 0, boxY + boxH);
    panel.addColorStop(0, 'rgba(22,12,44,0.94)');
    panel.addColorStop(1, 'rgba(10,6,24,0.96)');
    ctx.fillStyle = panel;
    ctx.fillRect(boxX, boxY, boxW, boxH);
    glow(PALETTE.gold, 10);
    ctx.strokeStyle = PALETTE.gold;
    ctx.lineWidth = 2;
    ctx.strokeRect(boxX + 4, boxY + 4, boxW - 8, boxH - 8);
    ctx.lineWidth = 1;
    noGlow();
    ctx.fillStyle = PALETTE.cream;
    ctx.font = '20px Georgia, serif';
    drawWrapped(d.lines[d.index], boxX + 26, boxY + 44, boxW - 52, 26);
    ctx.font = '13px monospace';
    ctx.fillStyle = PALETTE.gold;
    ctx.textAlign = 'right';
    ctx.fillText('E to continue', boxX + boxW - 18, boxY + boxH - 14);
    ctx.textAlign = 'left';
  }

  function drawChoice() {
    if (!state.choiceOpen) return;
    const boxX = W / 2 - 330;
    const boxY = H / 2 - 120;
    const panel = ctx.createLinearGradient(0, boxY, 0, boxY + 240);
    panel.addColorStop(0, 'rgba(24,12,48,0.96)');
    panel.addColorStop(1, 'rgba(8,4,20,0.98)');
    ctx.fillStyle = panel;
    ctx.fillRect(boxX, boxY, 660, 240);
    glow(PALETTE.gold, 14);
    ctx.strokeStyle = PALETTE.gold;
    ctx.strokeRect(boxX + 4, boxY + 4, 652, 232);
    noGlow();
    ctx.fillStyle = PALETTE.cream;
    ctx.font = 'bold 22px Georgia, serif';
    ctx.textAlign = 'center';
    ctx.fillText('What will you do with the twenty-fifth hour?', W / 2, boxY + 44);
    ctx.font = '19px Georgia, serif';
    ctx.textAlign = 'left';
    const options = [
      '[1]  THE MORNING - release the hour and let time continue.',
      '[2]  ETERNAL NIGHT - keep the twenty-fifth hour.',
      '[3]  THE UNWRITTEN - rewrite the rules of the world.',
    ];
    options.forEach((text, i) => ctx.fillText(text, boxX + 40, boxY + 100 + i * 46));
  }

  function drawTitle(t) {
    // The 3D town stays visible behind a soft overlay.
    const g = ctx.createLinearGradient(0, 0, 0, H);
    g.addColorStop(0, 'rgba(5,4,18,0.55)');
    g.addColorStop(0.6, 'rgba(20,12,60,0.7)');
    g.addColorStop(1, 'rgba(5,4,18,0.9)');
    ctx.fillStyle = g;
    ctx.fillRect(0, 0, W, H);
    drawSnow();
    ctx.textAlign = 'center';
    glow(PALETTE.gold, 26);
    ctx.fillStyle = PALETTE.gold;
    ctx.font = 'bold 72px Georgia, serif';
    ctx.fillText('THE 25TH HOUR', W / 2, H / 2 - 60);
    noGlow();
    ctx.font = 'italic 24px Georgia, serif';
    ctx.fillStyle = PALETTE.cream;
    ctx.fillText('Midnight is not coming. Something else is.', W / 2, H / 2 - 10);
    ctx.font = '18px monospace';
    ctx.fillStyle = 'rgba(247,236,208,0.85)';
    ctx.fillText('WASD / Arrows: move     E: interact     F: freeze     R: rewind bridge', W / 2, H / 2 + 60);
    ctx.fillText('Q: shift worlds     G: echo (record / replay / fade)     Enter: begin', W / 2, H / 2 + 90);
    ctx.font = '14px monospace';
    ctx.fillStyle = '#9d8fb8';
    ctx.fillText('Chronovale, Christmas Eve. 11:59 PM, forever.', W / 2, H / 2 + 150);
    ctx.textAlign = 'left';
  }

  function drawEnding(t) {
    const ending = ENDINGS[state.ending];
    ctx.fillStyle = 'rgba(5,4,18,0.92)';
    ctx.fillRect(0, 0, W, H);
    drawSnow();
    ctx.textAlign = 'center';
    glow(PALETTE.gold, 22);
    ctx.fillStyle = PALETTE.gold;
    ctx.font = 'bold 50px Georgia, serif';
    ctx.fillText(ending.title, W / 2, 140);
    noGlow();
    ctx.textAlign = 'left';
    ctx.fillStyle = PALETTE.cream;
    ctx.font = '22px Georgia, serif';
    drawWrapped(ending.text, W / 2 - 400, 220, 800, 34);
    ctx.textAlign = 'center';
    ctx.font = '16px monospace';
    ctx.fillStyle = '#9d8fb8';
    ctx.fillText(`Final Time Debt: ${state.debt} (${debtStage()})`, W / 2, H - 110);
    ctx.fillText('Press Enter to return to the beginning.', W / 2, H - 80);
    ctx.textAlign = 'left';
  }
  // ==========================================================
  // 12. INPUT, MAIN LOOP AND START-UP
  // ==========================================================

  const keysDown = {};

  function startGame() {
    Object.assign(state, newState());
    buildWorld();
    state.scene = 'play';
    openDialogue(INTRO_LINES);
  }

  function resetToTitle() {
    Object.assign(state, newState());
    buildWorld();
    state.scene = 'title';
  }

  function onPress(code) {
    if (state.scene === 'title') {
      if (code === 'Enter' || code === 'Space') startGame();
      return;
    }
    if (state.scene === 'ending') {
      if (code === 'Enter') resetToTitle();
      return;
    }
    // In play:
    if (state.dialogue) {
      if (code === 'KeyE' || code === 'Space' || code === 'Enter') advanceDialogue();
      return;
    }
    if (state.choiceOpen) {
      const digit = /^(Digit|Numpad)([1-3])$/.exec(code);
      if (digit) {
        const keys = ['morning', 'eternal', 'unwritten'];
        chooseEnding(keys[Number(digit[2]) - 1]);
      }
      return;
    }
    switch (code) {
      case 'KeyE': interact(); break;
      case 'KeyF': toggleFreeze(); break;
      case 'KeyR': rewindBridge(); break;
      case 'KeyQ': toggleWorld(); break;
      case 'KeyG': toggleEcho(); break;
      default: break;
    }
  }

  function update(dt) {
    if (state.scene !== 'play') return;
    state.time += dt;
    if (state.messageTime > 0) state.messageTime -= dt;
    state.hushCooldown = Math.max(0, state.hushCooldown - dt);
    state.hazardCooldown = Math.max(0, state.hazardCooldown - dt);

    if (!state.dialogue && !state.choiceOpen) movePlayer(dt);
    checkCheckpoints();
    updateHazards(dt);
    updateHush(dt);
    updateEcho(dt);
    updatePlates();
    updateSnow(dt);
    updateAudio();
  }

  window.addEventListener('keydown', (event) => {
    if (['ArrowUp', 'ArrowDown', 'ArrowLeft', 'ArrowRight', 'Space'].includes(event.code)) {
      event.preventDefault();
    }
    ensureAudio();
    keysDown[event.code] = true;
    if (event.repeat) return;
    onPress(event.code);
  });

  window.addEventListener('keyup', (event) => {
    keysDown[event.code] = false;
  });

  // Lost focus: stop holding keys.
  window.addEventListener('blur', () => {
    for (const key of Object.keys(keysDown)) keysDown[key] = false;
  });

  // Start in the title scene.
  resetToTitle();

  let lastFrame = performance.now();
  function frame(now) {
    const dt = Math.min(0.05, (now - lastFrame) / 1000);
    lastFrame = now;
    update(dt);
    render(now / 1000);
    requestAnimationFrame(frame);
  }
  requestAnimationFrame(frame);

  // Read-only hook used by automated checks (see tests/smoke-test.mjs).
  window.THE25TH_HOUR = {
    get state() { return state; },
    get player() { return player; },
    get grid() { return grid; },
    get hazards() { return hazards; },
    get plates() { return plates; },
    get hush() { return hush; },
    get ghost() { return echoPosition(); },
    startGame,
    update,
  };
})();
