// v440: a goby guards a burrow in the atoll lagoon while a pistol shrimp bulldozes sand out of it; both dive in when the shark comes
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life440', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.gby440);
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.gbySim(4)); let F = await R();
  ok(!F.init && F.drawn.goby === 0, 'no goby while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.gbySim(8)); F = await R();
  ok(F.init && F.k === 1 && F.inL && F.pileIn && F.dep >= .4 && F.dep <= 1.2 && (F.gel === null || F.gel >= 1.2) && (F.moray === null || F.moray >= 1.2) && (F.anem === null || F.anem >= 1.2) && (F.dug === null || F.dug >= 1.2) && F.coral >= .32 && F.drawn.burrow === 1, 'a goby burrow in the lagoon sand', F);
  await cam([F.x, F.z, 2.6, .75, F.a + Math.PI / 2 + .6]);
  let feel = 0, shot = false; const d0 = F.dumps, p0 = F.pile;
  for (let q = 0; q < 120 && (F.dumps < d0 + 2 || !shot); q++) { await g(() => window.__game.gbySim(.25)); F = await R(); if (F.drawn.feel === 2) feel++;
    if (!shot && F.ss === 'out' && F.so > .7 && F.drawn.load === 1) { shot = true; await g(() => window.__game.gbyHold(true)); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life440-work.png' }); await g(() => window.__game.gbyHold(false)); } }
  ok(F.dumps >= d0 + 2 && feel > 0 && shot && F.drawn.goby === 1, 'the shrimp pushes sand out of the burrow, a feeler on the goby', { dumps: F.dumps - d0, pile: [p0, F.pile], feel, shot, drawn: F.drawn });
  let bub = false; const s0 = F.snaps; for (let q = 0; q < 200 && !bub; q++) { await g(() => window.__game.gbySim(.1)); F = await R(); if (F.bubble) { bub = true; await g(() => window.__game.gbyHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life440-snap.png' }); await g(() => window.__game.gbyHold(false)); } }
  ok(bub && F.snaps > s0, 'it snaps its claw with a flash bubble', { snaps: F.snaps - s0, bub });
  for (let q = 0; q < 40 && (F.st !== 'ok' || F.so < .5); q++) { await g(() => window.__game.gbySim(.25)); F = await R(); }
  const h0 = F.hides, rh = await g(() => window.__game.gbyHide()); await g(() => window.__game.gbySim(.2)); const Ff = await R(); await g(() => window.__game.gbySim(1.2)); F = await R();
  ok(rh === 1 && Ff.st === 'flick' && F.st === 'hide' && F.hides === h0 + 1 && F.drawn.goby === 0 && F.drawn.shrimp === 0, 'the goby flicks its tail and both dive into the burrow', { rh, flick: Ff.st, st: F.st, gy: F.gy, so: F.so, drawn: F.drawn });
  await g(() => window.__game.gbyHold(true)); await pg.waitForTimeout(1000); await pg.screenshot({ path: SP + 'life440-hide.png' }); await g(() => window.__game.gbyHold(false));
  let peek = false; for (let q = 0; q < 30 && !(F.st === 'ok' && F.so > .3); q++) { await g(() => window.__game.gbySim(.5)); F = await R(); if (F.st === 'peek') peek = true; }
  ok(peek && F.st === 'ok' && F.gy === 1 && F.so > .3, 'the goby peeks out first, then the shrimp goes back to work', { peek, st: F.st, gy: F.gy, so: F.so });
  const b0 = F.byShark; await g(() => window.__game.gbySim(150)); F = await R();
  ok(F.byShark > b0, 'the reef shark passing makes them hide', { byShark: F.byShark - b0, hides: F.hides, shark: F.shark });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.gbySim(3)); F = await R();
  ok(F.drawn.goby === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('483 записи')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
