// v494: mudskippers on the wet sand at the atoll's edge skip about, the males raise blue sail fins and leap, and when startled all skip into the water and come back out
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life494', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.mdk494);
  const hold = async (name) => { await g(() => window.__game.mdkHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life494-' + name + '.png' }); await g(() => window.__game.mdkHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await g(() => window.__game.mdkSim(4)); let F = await R();
  ok(!F.init && F.drawn.fish === 0, 'no mudskippers while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.mdkSim(1)); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.mdkSim(2)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .9 && F.n >= 8 && F.nw >= 5 && far(F.skrD, 2.5) && far(F.ghcD, 2.5) && far(F.htcD, 2.5) && far(F.lumD, 2) && F.drawn.fish === 5 && F.st === 'out', 'five mudskippers on the wet sand by the water', F);
  for (let q = 0; q < 40 && F.st !== 'out'; q++) { await g(() => window.__game.mdkSim(.2)); F = await R(); }
  await cam([F.x, F.z - .3, 2.6, .75, .3]); await g(() => window.__game.mdkSim(.3)); await hold('sit');
  let sd = false; for (let q = 0; q < 300 && !sd; q++) { await g(() => window.__game.mdkSim(.05)); F = await R(); if (F.fish.includes('show') && F.drawn.fins >= 1) { await g(() => window.__game.mdkSim(.55)); sd = true; await hold('show'); } }
  F = await R(); const chron = await g(() => window.__game.chronKeys.includes('mdk494'));
  ok(sd && F.displays >= 1 && F.hops >= 1, 'a male raises his blue sail fin and leaps, the others skip about', { sd, displays: F.displays, hops: F.hops, chron });
  for (let q = 0; q < 80 && F.st !== 'out'; q++) { await g(() => window.__game.mdkSim(.2)); F = await R(); }
  const d0 = F.dives, rc = await g(() => window.__game.mdkScare());
  for (let q = 0; q < 40 && F.under < 5; q++) { await g(() => window.__game.mdkSim(.05)); F = await R(); }
  ok(rc === 1 && F.dives === d0 + 1 && F.under === 5 && F.minY <= -.04, 'startled, they all skip into the water', { rc, dives: F.dives, under: F.under, minY: F.minY });
  await hold('under');
  for (let q = 0; q < 80 && F.st !== 'out'; q++) { await g(() => window.__game.mdkSim(.1)); F = await R(); }
  ok(F.st === 'out' && F.emerges >= 1 && F.under === 0, 'they skip back out onto the sand', { st: F.st, emerges: F.emerges, fish: F.fish });
  await g(() => window.__game.mdkSim(150)); F = await R(); const chron2 = await g(() => window.__game.chronKeys.includes('mdk494'));
  ok(F.dives >= 6 && F.emerges >= 6 && F.displays >= 15 && F.hops >= 60 && F.maxOff <= .85 && F.maxGap <= .03 && chron2, 'they keep skipping, showing off and diving', { dives: F.dives, emerges: F.emerges, displays: F.displays, hops: F.hops, maxOff: F.maxOff, maxGap: F.maxGap, chron: chron2 });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.mdkSim(3)); F = await R();
  ok(F.drawn.fish === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('537 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
