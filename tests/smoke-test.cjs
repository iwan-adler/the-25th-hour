// Smoke test: loads the game in headless Chromium and plays the main puzzle chain.
// Run from the project folder:  node tests/smoke-test.cjs
const path = require('path');
const { chromium } = require('playwright');

(async () => {
  const url = process.env.GAME_URL || 'http://localhost:8765/index.html';
  const browser = await chromium.launch({
    executablePath: process.env.CHROME_PATH || undefined,
    args: ['--no-sandbox', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'],
  });
  const page = await browser.newPage({ viewport: { width: 1152, height: 576 } });
  const errors = [];
  page.on('pageerror', (e) => errors.push(e.message));
  page.on('console', (m) => { if (m.type() === 'error') errors.push(m.text()); });
  await page.goto(url);
  await page.waitForTimeout(400);

  const results = [];
  const check = (name, ok) => results.push([name, !!ok]);
  const s = () => page.evaluate(() => {
    const h = window.THE25TH_HOUR;
    return {
      scene: h.state.scene, world: h.state.world, debt: h.state.debt,
      hasWatch: h.state.hasWatch, doorUnlocked: h.state.doorUnlocked,
      eliasDone: h.state.eliasDone, choiceOpen: h.state.choiceOpen,
      dialogue: !!h.state.dialogue, ending: h.state.ending,
      bridge: h.grid[5].slice(6, 9).join(''), door: h.grid[5][19],
      plates: h.plates.map((p) => p.lit), hushActive: h.hush.active,
      player: h.player,
    };
  });
  const teleport = (x, y) => page.evaluate(([x, y]) => { window.THE25TH_HOUR.player.x = x; window.THE25TH_HOUR.player.y = y; }, [x, y]);
  const press = async (key, wait = 120) => { await page.keyboard.press(key); await page.waitForTimeout(wait); };
  const hold = async (key, ms) => { await page.keyboard.down(key); await page.waitForTimeout(ms); await page.keyboard.up(key); };

  // Title -> play, close intro
  await press('Enter');
  check('starts in play scene', (await s()).scene === 'play');
  for (let i = 0; i < 4; i++) await press('KeyE');
  check('intro closed', !(await s()).dialogue);

  // Real key movement: walk right for a moment
  const before = (await s()).player.x;
  await hold('KeyD', 400);
  check('WASD movement works', (await s()).player.x > before + 0.5);

  // Watch pickup
  await teleport(3.5, 3.5);
  await press('KeyE');
  check('pocket watch picked up', (await s()).hasWatch);
  for (let i = 0; i < 4; i++) await press('KeyE');

  // Rewind the bridge from its near side
  await teleport(3.5, 5.5);
  await press('KeyR');
  check('rewind repairs bridge', (await s()).bridge === '===');
  check('rewind adds debt (15)', (await s()).debt === 15);

  // Shift into remembered world, then echo puzzle
  await press('KeyQ');
  check('shift to remembered world', (await s()).world === 'remembered');
  await teleport(12.5, 8.5);
  await press('KeyG'); // start recording
  // walk the path (teleport in steps, sampled by the echo recorder)
  const walk = [[12.5, 8.5], [14.5, 7.0], [16.5, 5.5]];
  for (const [x, y] of walk) { await teleport(x, y); await page.waitForTimeout(180); }
  await press('KeyG'); // replay
  await teleport(12.5, 5.5); // stand on the near plate
  await page.waitForTimeout(1600);
  const afterEcho = await s();
  check('echo ghost holds far plate', afterEcho.plates[1] === true);
  check('near plate held by player', afterEcho.plates[0] === true);
  check('door unlocked by both plates', afterEcho.doorUnlocked && afterEcho.door === 'd');

  // Freeze a pendulum
  await teleport(9.5, 5.5);
  await press('KeyF');
  check('freeze toggles pendulum', (await page.evaluate(() => window.THE25TH_HOUR.hazards[0].frozen)) === true);

  // Hush appears at high Time Debt
  await page.evaluate(() => { window.THE25TH_HOUR.state.debt = 70; });
  await page.waitForTimeout(300);
  check('Hush appears when unstable', (await s()).hushActive === true);
  await page.evaluate(() => { window.THE25TH_HOUR.state.debt = 10; });

  // Tower: Elias then altar then ending
  await teleport(21.5, 3.5);
  await press('KeyE');
  for (let i = 0; i < 4; i++) await press("KeyE");
  check('Elias conversation completes', (await s()).eliasDone);
  await teleport(21.5, 6.5);
  await press('KeyE');
  check('altar opens choice', (await s()).choiceOpen);
  await press('Digit2');
  check('eternal night ending reached', (await s()).ending === 'eternal' && (await s()).scene === 'ending');
  await page.screenshot({ path: '/tmp/claude-0/s/823152369091/scratchpad/ending.png' });
  await press('Enter');
  check('Enter returns to title', (await s()).scene === 'title');

  // Visual check screenshot of gameplay
  await press('Enter');
  for (let i = 0; i < 4; i++) await press('KeyE');
  await page.waitForTimeout(500);
  await page.screenshot({ path: '/tmp/claude-0/s/823152369091/scratchpad/play.png' });

  await browser.close();
  let failed = 0;
  for (const [name, ok] of results) { console.log(ok ? 'PASS' : 'FAIL', name); if (!ok) failed++; }
  if (errors.length) { console.log('PAGE ERRORS:'); errors.forEach((e) => console.log('  ' + e)); failed++; }
  console.log(failed ? `\n${failed} problem(s)` : '\nAll checks passed');
  process.exit(failed ? 1 : 0);
})().catch((e) => { console.error(e); process.exit(1); });
