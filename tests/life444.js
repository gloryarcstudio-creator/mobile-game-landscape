// v444: a lionfish hovers by a lagoon coral with fins fanned, stalks a small fish and gulps it; it turns its spines to the shark
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life444', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.lnf444);
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.lnfSim(4)); let F = await R();
  ok(!F.init && F.drawn.fish === 0, 'no lionfish while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.lnfSim(6)); F = await R();
  const far = v => v === null || v >= 1.2;
  ok(F.init && F.k === 1 && F.inL && F.dep >= .5 && F.dep <= 1.4 && far(F.moray) && far(F.anem) && far(F.gel) && far(F.gby) && far(F.dug) && F.under >= .1 && F.above >= .02 && F.drawn.fish === 1 && F.drawn.fins === 2 && F.prey, 'a lionfish hovers by a lagoon coral', F);
  let minU = 9, minA = 9, shot = false; const t0 = await g(() => window.__game.lnfHunt());
  for (let q = 0; q < 80 && F.gulps < 1; q++) { await g(() => window.__game.lnfSim(.2)); F = await R(); minU = Math.min(minU, F.under); minA = Math.min(minA, F.above);
    if (!shot && F.st === 'stalk' && F.fan > .8) { shot = true; await g(() => window.__game.lnfHold(true)); await cam([F.x, F.z, 9, 1.0, .4]); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life444-stalk.png' }); await g(() => window.__game.lnfHold(false)); } }
  ok((t0 === 1 || t0 === 'Занята') && F.gulps === 1 && !F.prey && F.drawn.prey === 0 && shot, 'it stalks the small fish with fins spread and gulps it', { t0, gulps: F.gulps, prey: F.prey, shot, st: F.st });
  await g(() => window.__game.lnfSim(7)); F = await R();
  ok(F.prey && F.drawn.prey === 1, 'another small fish comes by', { prey: F.prey });
  await g(() => window.__game.lnfSim(60)); F = await R(); minU = Math.min(minU, F.under); minA = Math.min(minA, F.above);
  ok(F.gulps >= 3 && F.hunts >= 3, 'it hunts again and again', { gulps: F.gulps, hunts: F.hunts });
  let warnShot = false; const w0 = F.warns; for (let q = 0; q < 300 && F.warns === w0; q++) { await g(() => window.__game.lnfSim(.5)); F = await R(); minU = Math.min(minU, F.under); minA = Math.min(minA, F.above); }
  if (F.warns > w0) { warnShot = true; await g(() => window.__game.lnfHold(true)); await cam([F.x, F.z, 9, 1.0, .4]); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life444-warn.png' }); await g(() => window.__game.lnfHold(false)); }
  ok(F.warns > w0, 'it turns its spines to the passing shark', { warns: F.warns - w0, shark: F.shark, st: F.st });
  ok(minU >= .08 && minA >= .02, 'it stays under the water and above the sand', { minU, minA });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.lnfSim(3)); F = await R();
  ok(F.drawn.fish === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('487 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
