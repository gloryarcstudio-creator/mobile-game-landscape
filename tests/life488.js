// v488: a fleet of Portuguese man o' war drifts off the atoll; gusts heel them over and one now and then rolls right over
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life488', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.fzl488);
  const hold = async (name) => { await g(() => window.__game.fzlHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life488-' + name + '.png' }); await g(() => window.__game.fzlHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await g(() => window.__game.fzlSim(4)); let F = await R();
  ok(F.drawn.floats === 0 && F.gusts === 0, 'no man o\' war while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.fzlSim(1)); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.fzlSim(1.5)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .9 && F.dep >= .8 && F.ml >= 2.5 && F.ml <= 7 && far(F.vrtD, 3.5) && far(F.molD, 3.5) && far(F.tunD, 4) && far(F.brvD, 4) && far(F.slfD, 4) && far(F.tngD, 3) && F.drawn.floats === 7 && F.drawn.tentacles === 7, 'a fleet of man o\' war drifts off the atoll', F);
  await cam([F.x, F.z, 9, .85, .3]); await g(() => window.__game.fzlSim(.5)); await hold('drift');
  for (let q = 0; q < 40 && F.st !== 'drift'; q++) { await g(() => window.__game.fzlSim(.2)); F = await R(); }
  const g0 = F.gusts, rc = await g(() => window.__game.fzlGust()); await g(() => window.__game.fzlSim(.45)); await hold('gust'); F = await R();
  const heel = F.maxHeel, chron = await g(() => window.__game.chronKeys.includes('fzl488'));
  ok(rc === 1 && F.gusts === g0 + 1 && heel >= .4 && chron, 'a gust heels them all over and swings them round', { rc, gusts: F.gusts, heel, chron });
  let sr = false; for (let q = 0; q < 400 && !sr; q++) { await g(() => window.__game.fzlSim(.1)); F = await R(); if (F.rolling > 0) { await g(() => window.__game.fzlSim(.35)); sr = true; await hold('roll'); } }
  ok(sr, 'one float rolls right over to wet its sail', { sr, rolls: F.rolls });
  await g(() => window.__game.fzlSim(150)); F = await R();
  ok(F.gusts >= 10 && F.rolls >= 3 && F.maxOff <= 1.8 && F.minDep >= .5, 'the fleet keeps drifting round', { gusts: F.gusts, rolls: F.rolls, laps: F.laps, th: F.th, maxOff: F.maxOff, minDep: F.minDep });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.fzlSim(3)); F = await R();
  ok(F.drawn.floats === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('531 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
