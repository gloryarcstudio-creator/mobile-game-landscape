// v476: shearwaters skim in a line low over the waves off the atoll, then settle on the sea in a raft and take off again
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life476', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.brv476);
  const hold = async (name) => { await g(() => window.__game.brvHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life476-' + name + '.png' }); await g(() => window.__game.brvHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await g(() => window.__game.brvSim(4)); let F = await R();
  ok(F.drawn.birds === 0 && F.rafts === 0, 'no shearwaters while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.brvSim(1)); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.brvSim(1)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .4 && F.dep >= .8 && F.ml >= 3 && F.ml <= 7 && far(F.vrtD, 3.5) && far(F.molD, 3.5) && far(F.tunD, 4) && F.drawn.birds === 7 && F.drawn.wings === 14 && F.mode === 'skim' && F.minAir >= .1 && F.maxAir <= .45 && F.maxRoll >= .5, 'seven shearwaters skim in a line low over the open sea', F);
  await cam([F.x, F.z, 6, .8, .3]); await g(() => window.__game.brvSim(.3)); await hold('skim');
  const r0 = F.rafts, t0 = F.takeoffs, rc = await g(() => window.__game.brvRaft()); let sr = false;
  for (let q = 0; q < 60 && !sr; q++) { await g(() => window.__game.brvSim(.1)); F = await R(); if (F.st.every(s => s === 'float')) { sr = true; await hold('raft'); } }
  const chron = await g(() => window.__game.chronKeys.includes('brv476'));
  ok(rc === 1 && sr && F.rafts === r0 + 1 && F.drawn.birds === 7 && chron, 'the flock settles on the sea in a raft', { rc, sr, rafts: F.rafts, st: F.st, chron });
  let st = false;
  for (let q = 0; q < 150 && F.takeoffs < t0 + 7; q++) { await g(() => window.__game.brvSim(.1)); F = await R(); if (!st && F.st.includes('take') && F.splashes > 0) { st = true; await hold('take'); } }
  ok(st && F.takeoffs >= t0 + 7 && F.st.every(s => s === 'skim') && F.mode === 'skim', 'they patter off the water one by one and skim on', { st, takeoffs: F.takeoffs, st2: F.st, mode: F.mode });
  await g(() => window.__game.brvSim(150)); F = await R();
  ok(F.rafts >= 4 && F.takeoffs >= 28 && F.laps >= 8 && F.maxOff <= 2.4 && F.minAir >= .1 && F.maxAir <= .45, 'they keep skimming and resting over open water', { rafts: F.rafts, takeoffs: F.takeoffs, laps: F.laps, maxOff: F.maxOff, minAir: F.minAir, maxAir: F.maxAir });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.brvSim(3)); F = await R();
  ok(F.drawn.birds === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('519 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
