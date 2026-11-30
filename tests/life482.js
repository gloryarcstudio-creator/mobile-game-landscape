// v482: at dusk the waves on one atoll beach glow blue, flare as they break and leave sparkling specks; nothing by day
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life482', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.lum482);
  const hold = async (name) => { await g(() => window.__game.lumHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life482-' + name + '.png' }); await g(() => window.__game.lumHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await g(() => window.__game.lumSim(4)); let F = await R();
  ok(!F.init && F.drawn.waves === 0, 'no glowing surf while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.lumSim(1)); F = await R();
  await cam([F.ex, F.ez, 12, .9, .3]); await g(() => window.__game.lumSim(8)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .9 && F.edge >= .4 && F.edge <= 1.4 && far(F.htcD, 3) && far(F.ghcD, 2.5) && F.waves === 0 && F.drawn.waves === 0 && await g(() => window.__game.lumWave()) !== 1, 'by day the beach is quiet', F);
  await g(() => window.__game.setEve(.8)); await pg.waitForTimeout(1500);
  await cam([F.ex, F.ez, 4.5, .85, .3]);
  for (let q = 0; q < 30 && (F = await R()).drawn.waves > 0; q++) await g(() => window.__game.lumSim(.2));
  const b0 = F.breaks, rc = await g(() => window.__game.lumWave()); let sr = false, sb = false;
  for (let q = 0; q < 50 && F.breaks < b0 + 1; q++) { await g(() => window.__game.lumSim(.05)); F = await R(); if (!sr && q === 4) { sr = true; await hold('roll'); } }
  await g(() => window.__game.lumSim(.05)); sb = true; await hold('break'); F = await R();
  const chron = await g(() => window.__game.chronKeys.includes('lum482'));
  ok(rc === 1 && sr && F.breaks === b0 + 1 && F.drawn.glints >= 10 && F.maxGlow >= .7 && chron, 'a wave rolls in glowing and flares as it breaks, leaving glints', { rc, breaks: F.breaks, glints: F.drawn.glints, maxGlow: F.maxGlow, chron });
  await g(() => window.__game.lumSim(60)); F = await R();
  ok(F.waves >= 14 && F.breaks >= 13 && F.glints >= 180, 'the surf keeps glowing all evening', { waves: F.waves, breaks: F.breaks, glints: F.glints });
  await g(() => window.__game.setEve(0)); await pg.waitForTimeout(800); await g(() => window.__game.lumSim(4)); F = await R();
  ok(F.drawn.waves === 0 && F.drawn.glints === 0, 'by day the glow is gone', { drawn: F.drawn });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.lumSim(3)); F = await R();
  ok(F.k === 0 && F.drawn.waves === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('525 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
