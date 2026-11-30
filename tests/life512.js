// v512: a family of pilot whales circles in the open sea off the atoll, surfacing in turn with a blow; now and then one breaches
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life512', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.grn512);
  const sim = s => g(s => window.__game.grnSim(s), s);
  const hold = async (name, aim) => { await g(() => window.__game.grnHold(true)); if (aim) await aim(await R()); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life512-' + name + '.png' }); await g(() => window.__game.grnHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await sim(4); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no pilot whales while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await sim(.5); F = await R(); await cam([F.x, F.z, 14, .9, .3]); await sim(1); F = await R();
  ok(F.init && F.k > .9 && F.drawn.body === 3 && F.drawn.fin === 3 && F.dep >= 1.2 && F.ml >= 3 && F.ml <= 9, 'three pilot whales in the open sea off the atoll', F);
  const at = N => cam([N.A[0].x, N.A[0].z, 10, .5, .3]);
  let ss = false; for (let q = 0; q < 200 && !ss; q++) { await sim(.05); F = await R(); if (F.A[0].st === 'swim' && F.A[0].y > -.06) { ss = true; await hold('surface', at); } }
  F = await R(); ok(ss && F.blows >= 1 && F.surf >= 1, 'they surface in turn and blow', { ss, blows: F.blows, surf: F.surf });
  const b0 = F.breaches, rc = await g(() => window.__game.grnBreach()); let sb = false, sl = false, who = -1;
  F = await R(); who = F.A.findIndex(A => A.st === 'breach');
  const atB = N => cam([N.A[who].x, N.A[who].z, 10, .45, .3]);
  for (let q = 0; q < 60 && !(sb && sl); q++) { await sim(.05); F = await R(); const A = F.A[who];
    if (!sb && A.st === 'breach' && A.bu > .6) { sb = true; await hold('breach', atB); }
    if (!sl && sb && (A.st !== 'breach' || A.bu > 1.42)) { sl = true; await sim(.1); await hold('splash', atB); } }
  F = await R(); const chron = await g(() => window.__game.chronKeys.includes('grn512'));
  ok(rc === 1 && who >= 0 && who < 2 && sb && sl && F.breaches === b0 + 1 && F.maxY >= .4 && F.splashes >= 2 && chron, 'one leaps clear of the water and falls back with a splash', { rc, who, sb, sl, breaches: F.breaches, maxY: F.maxY, splashes: F.splashes, chron });
  await sim(150); F = await R();
  ok(F.blows >= 60 && F.breaches >= b0 + 4 && F.minDep >= 1 && F.maxOff <= 2.3 && F.A.every(A => A.y <= .7), 'they keep circling, blowing and breaching', { blows: F.blows, breaches: F.breaches, minDep: F.minDep, maxOff: F.maxOff, A: F.A });
  await cam([20, 16, 24, .8, 0]); await sim(3); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('555 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
