// v429: a cuttlefish in the atoll lagoon shows passing clouds, strikes at fish and inks when the shark comes
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life429', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const C = () => g(() => window.__game.krt429);
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.krtSim(4)); let F = await C();
  ok(!F.init && F.body === 0, 'no cuttlefish while the atoll is under clouds', { init: F.init, body: F.body });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.krtSim(3)); F = await C();
  ok(F.init && F.k > .9 && F.body === 1 && F.fins === 16 && F.inL && F.below && F.above, 'a cuttlefish hovers in the lagoon', F);
  let outs = 0, moved = 0, p = [F.x, F.z];
  for (let q = 0; q < 20; q++) { await g(() => window.__game.krtSim(1)); const s = await C(); if (!s.inL || !s.below || !s.above) outs++; moved += Math.hypot(s.x - p[0], s.z - p[1]); p = [s.x, s.z]; }
  ok(outs === 0 && moved > 1, 'it glides about over the corals', { outs, moved });
  await g(() => window.__game.krtHold(true)); let r = await g(() => { const G = window.__game; G.krtHold(false); const r = G.krtCloud(); G.krtSim(.5); G.krtHold(true); return r; }); F = await C();
  ok(r === 1 && F.cl > 0 && Math.min(...F.stripe) < .3, 'dark clouds run over its back', { r, cl: F.cl, stripe: F.stripe });
  await cam([F.cx, F.cz, 9, 1.0, Math.PI + .3]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life429-cloud.png' });
  await g(() => window.__game.krtHold(false)); for (let q = 0; q < 10 && F.st !== 'hover'; q++) { await g(() => window.__game.krtSim(.5)); F = await C(); }
  const s0 = F.strikes; r = await g(() => { const G = window.__game; G.krtHold(false); const r = G.krtStrike(); G.krtSim(.25); G.krtHold(true); return r; }); F = await C();
  ok(r === 1 && F.st === 'strike' && F.strikes === s0 + 1 && F.ext > 1.5 && F.tent === 2 && F.col[0] > .7, 'it shoots out its tentacles and flashes pale', { r, st: F.st, ext: F.ext, col: F.col });
  await cam([F.cx, F.cz, 9, 1.0, Math.PI + .3]); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life429-strike.png' });
  await g(() => window.__game.krtHold(false)); await g(() => window.__game.krtSim(1)); F = await C();
  for (let q = 0; q < 30 && !(F.jcd === 0 && F.st === 'hover'); q++) { await g(() => window.__game.krtSim(.5)); F = await C(); }
  const b0 = F.byShark, x0 = [F.x, F.z], rs = await g(() => window.__game.krtShark()); await g(() => window.__game.krtSim(.3)); F = await C();
  ok(rs === 1 && F.byShark === b0 + 1 && F.ink >= 10 && F.st === 'jet', 'the shark comes: it squirts ink and jets away', { rs, byShark: F.byShark, ink: F.ink, st: F.st });
  await g(() => window.__game.krtHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life429-ink.png' }); await g(() => window.__game.krtHold(false));
  await g(() => window.__game.krtSim(1.2)); F = await C();
  ok(Math.hypot(F.x - x0[0], F.z - x0[1]) > .2 && F.inL, 'it ends up away from where it was', { moved: Math.hypot(F.x - x0[0], F.z - x0[1]), inL: F.inL });
  await g(() => window.__game.krtSim(5)); F = await C();
  ok(F.ink === 0 && F.st === 'hover', 'the ink cloud fades', { ink: F.ink, st: F.st });
  const c0 = F.clouds; await g(() => window.__game.krtSim(50)); F = await C();
  ok(F.clouds > c0, 'it shows its clouds by itself now and then', { clouds: F.clouds - c0, strikes: F.strikes, byFish: F.byFish, inks: F.inks });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.krtSim(3)); F = await C();
  ok(F.body === 0 && F.k === 0, 'gone when the view is in the north', { body: F.body, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('472 записи')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
