// v478: a sailfish cruises off the atoll with its tall sail out of the water, folds it now and then, and leaps clear
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life478', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.slf478);
  const hold = async (name) => { await g(() => window.__game.slfHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life478-' + name + '.png' }); await g(() => window.__game.slfHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await g(() => window.__game.slfSim(4)); let F = await R();
  ok(F.drawn.fish === 0 && F.leaps === 0, 'no sailfish while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.slfSim(1)); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.slfSim(1)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .4 && F.dep >= 1 && F.ml >= 3 && F.ml <= 7.5 && far(F.vrtD, 3.5) && far(F.molD, 3.5) && far(F.tunD, 4) && far(F.brvD, 4) && F.drawn.fish === 1 && F.drawn.sail === 1 && F.st === 'sail' && F.maxSail >= .2, 'a sailfish cruises off the atoll with its sail up', F);
  await cam([F.x, F.z, 6.5, .8, .3]); await g(() => window.__game.slfSim(.2)); await hold('sail');
  let sf = false; for (let q = 0; q < 120 && !sf; q++) { await g(() => window.__game.slfSim(.1)); F = await R(); if (F.st === 'fold' && F.sail < .3) { sf = true; } }
  ok(sf && F.folds >= 1 && F.y < -.07, 'it folds its sail and slips a little deeper', { sf, folds: F.folds, sail: F.sail, y: F.y });
  const l0 = F.leaps, rc = await g(() => window.__game.slfLeap()); let sl = false;
  for (let q = 0; q < 30 && F.leaps < l0 + 1; q++) { await g(() => window.__game.slfSim(.05)); F = await R(); if (!sl && F.st === 'leap' && F.y > .3) { sl = true; await hold('leap'); } }
  const chron = await g(() => window.__game.chronKeys.includes('slf478'));
  ok(rc === 1 && sl && F.leaps === l0 + 1 && F.splashes >= 2 && chron, 'it leaps clear of the sea and splashes back', { rc, sl, leaps: F.leaps, splashes: F.splashes, chron });
  await g(() => window.__game.slfSim(150)); F = await R();
  ok(F.leaps >= 9 && F.folds >= 9 && F.maxOff <= 2 && F.minDep >= .5, 'it keeps cruising, folding and leaping over open water', { leaps: F.leaps, folds: F.folds, maxOff: F.maxOff, minDep: F.minDep });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.slfSim(3)); F = await R();
  ok(F.drawn.fish === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('521 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
