// v483: a serval creeps through a patch of tall grass, listens, springs high and pounces; a mouse or a flushed bird
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life483', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.srv483);
  const hold = async (name) => { await g(() => window.__game.srvHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life483-' + name + '.png' }); await g(() => window.__game.srvHold(false)); };
  await cam([24, 112, 14, .9, .3]); await g(() => window.__game.srvSim(4)); let F = await R();
  ok(!F.init && F.drawn.serval === 0, 'no serval while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.srvSim(1)); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.srvSim(2)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .9 && F.pts >= 10 && far(F.mngD, 3) && far(F.oryD, 3) && far(F.pglD, 2.5) && F.drawn.serval === 1 && F.drawn.grass === 16, 'a serval in a patch of tall grass', F);
  await cam([F.x, F.z - .3, 4, .7, .3]); await g(() => window.__game.srvSim(.5)); await hold('listen');
  for (let q = 0; q < 40 && !['listen', 'walk'].includes(F.st); q++) { await g(() => window.__game.srvSim(.2)); F = await R(); }
  const p0 = F.pounces, rc = await g(() => window.__game.srvPounce()); let sl = false;
  for (let q = 0; q < 40 && !['eat', 'listen'].includes(F.st) || q < 2; q++) { await g(() => window.__game.srvSim(.05)); F = await R(); if (!sl && F.st === 'leap' && F.maxUp >= .45) { sl = true; await hold('leap'); } }
  const chron = await g(() => window.__game.chronKeys.includes('srv483'));
  if (F.st === 'eat') await hold('mouse'); else if (F.bird) await hold('bird');
  ok(rc === 1 && sl && F.pounces === p0 + 1 && F.catches + F.misses === 1 && (F.st === 'eat' ? F.drawn.mouse === 1 : F.drawn.bird === 1) && chron, 'it springs high, pounces and comes up with a mouse or flushes a bird', { rc, sl, st: F.st, catches: F.catches, misses: F.misses, drawn: F.drawn, chron });
  await g(() => window.__game.srvSim(150)); F = await R();
  ok(F.pounces >= 10 && F.catches >= 2 && F.misses >= 2 && F.walks >= 10 && F.maxUp >= .5 && F.maxOff <= 1.1 && F.maxGap <= .02, 'it keeps creeping, listening and pouncing in the grass', { pounces: F.pounces, catches: F.catches, misses: F.misses, walks: F.walks, maxUp: F.maxUp, maxOff: F.maxOff, maxGap: F.maxGap });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.srvSim(3)); F = await R();
  ok(F.drawn.serval === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('526 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
