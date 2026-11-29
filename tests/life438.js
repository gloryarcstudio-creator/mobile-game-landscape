// v438: garden eels stand out of the lagoon sand, sway and snap at plankton, and drop into their burrows when the shark comes
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life438', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.gel438);
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.gelSim(4)); let F = await R();
  ok(!F.init && F.drawn.heads === 0, 'no eels while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.gelSim(8)); F = await R();
  ok(F.init && F.k === 1 && F.n >= 8 && F.inL && F.dep >= .4 && F.moray >= 1.2 && F.anem >= 1.2 && (F.grass === null || F.grass >= 1.2), 'a colony of garden eels on the lagoon sand', F);
  for (let q = 0; q < 30 && (F.st !== 'out' || F.minOut < .95); q++) { await g(() => window.__game.gelSim(1)); F = await R(); }
  ok(F.st === 'out' && F.minOut > .95 && F.drawn.heads === F.n && F.drawn.seg === F.n * 6, 'they stand up out of their burrows', { st: F.st, out: F.out, drawn: F.drawn, shark: F.shark });
  await g(() => window.__game.gelHold(true)); await cam([F.cx, F.cz, 4, 1.0, Math.PI + .3]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life438-out.png' }); await g(() => window.__game.gelHold(false));
  const s0 = F.snaps; await g(() => window.__game.gelSim(30)); F = await R();
  ok(F.snaps > s0 || F.hides > 0, 'they snap at plankton drifting past', { snaps: F.snaps - s0, pk: F.pk, hides: F.hides });
  for (let q = 0; q < 30 && (F.st !== 'out' || F.minOut < .95); q++) { await g(() => window.__game.gelSim(1)); F = await R(); }
  const h0 = F.hides, rh = await g(() => window.__game.gelHide()); await g(() => window.__game.gelSim(.8)); F = await R();
  ok(rh === 1 && F.st === 'hide' && F.hides === h0 + 1 && F.maxOut < .05 && F.drawn.heads === 0, 'all of them drop into the sand at once', { rh, st: F.st, maxOut: F.maxOut, drawn: F.drawn });
  await g(() => window.__game.gelHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life438-hide.png' }); await g(() => window.__game.gelHold(false));
  let peek = false; for (let q = 0; q < 30 && F.minOut < .95; q++) { await g(() => window.__game.gelSim(.5)); F = await R(); if (F.st === 'out' && F.maxOut > .2 && F.minOut < .2) peek = true; }
  ok(peek && F.minOut > .95, 'then they peek out again one by one', { peek, out: F.out });
  const b0 = F.byShark; await g(() => window.__game.gelSim(150)); F = await R();
  ok(F.byShark > b0, 'the reef shark passing makes them hide', { byShark: F.byShark - b0, hides: F.hides, shark: F.shark });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.gelSim(3)); F = await R();
  ok(F.drawn.heads === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('481 запись')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
