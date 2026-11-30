// v481: an aardvark climbs out of its burrow at dusk, sniffs about, digs into ant nests with dirt flying, and goes home at night
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life481', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.ory481);
  const hold = async (name) => { await g(() => window.__game.oryHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life481-' + name + '.png' }); await g(() => window.__game.oryHold(false)); };
  await cam([24, 112, 14, .9, .3]); await g(() => window.__game.orySim(4)); let F = await R();
  ok(!F.init && F.drawn.burrow === 0, 'no aardvark while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.orySim(1)); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.orySim(2)); F = await R();
  ok(F.init && F.k > .9 && F.pts >= 6 && (F.mngD === null || F.mngD >= 2.5) && (F.pglD === null || F.pglD >= 2.5) && F.drawn.burrow === 1 && F.drawn.aardvark === 0 && F.st === 'in', 'by day only its burrow shows in a clearing', F);
  await g(() => window.__game.setEve(.8)); await pg.waitForTimeout(1500);
  await cam([F.x, F.z - .3, 4.2, .75, .3]);
  let so = false; for (let q = 0; q < 30 && !so; q++) { await g(() => window.__game.orySim(.1)); F = await R(); if ((F.st === 'out' || F.outs >= 1) && F.drawn.aardvark === 1) { await g(() => window.__game.orySim(.6)); so = true; await hold('out'); F = await R(); } }
  ok(so && F.outs === 1, 'at dusk it climbs out of the burrow', { so, st: F.st, outs: F.outs, eve: F.eve });
  let sd = false; for (let q = 0; q < 200 && F.digs < 1; q++) { await g(() => window.__game.orySim(.1)); F = await R(); if (!sd && F.st === 'dig' && F.drawn.dirt >= 3) { sd = true; await hold('dig'); } }
  const chron = await g(() => window.__game.chronKeys.includes('ory481'));
  ok(sd && F.digs >= 1 && F.walks >= 1 && chron, 'it shuffles to an ant nest and digs with dirt flying', { sd, digs: F.digs, walks: F.walks, chron });
  await g(() => window.__game.orySim(120)); F = await R();
  ok(F.digs >= 10 && F.licks >= 10 && F.walks >= 10 && F.maxOff <= 1.8 && F.maxGap <= .02 && F.st !== 'in', 'all evening it goes from nest to nest', { digs: F.digs, licks: F.licks, walks: F.walks, maxOff: F.maxOff, maxGap: F.maxGap, st: F.st });
  await g(() => window.__game.setEve(0)); await pg.waitForTimeout(1500);
  for (let q = 0; q < 80 && F.st !== 'in'; q++) { await g(() => window.__game.orySim(.25)); F = await R(); }
  ok(F.st === 'in' && F.homes === 1 && F.drawn.aardvark === 0 && F.drawn.burrow === 1, 'at night it walks home and goes in', { st: F.st, homes: F.homes, drawn: F.drawn });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.orySim(3)); F = await R();
  ok(F.drawn.burrow === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('524 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
