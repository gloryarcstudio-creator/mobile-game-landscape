// v468: spinner dolphins swim a loop off the atoll, roll up to breathe, and one leaps and spins in the air
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life468', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.vrt468);
  const hold = async (name) => { await g(() => window.__game.vrtHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life468-' + name + '.png' }); await g(() => window.__game.vrtHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await g(() => window.__game.vrtSim(4)); let F = await R();
  ok(F.drawn.dolphins === 0, 'no dolphins while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.vrtSim(1)); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.vrtSim(2)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .9 && F.dep >= .8 && F.ml >= 2.5 && F.ml <= 6 && far(F.brcD, 3) && far(F.sqdD, 3) && far(F.plhD, 2.5) && F.drawn.dolphins === 4, 'a pod of four dolphins swims in open sea off the atoll', F);
  await cam([F.x, F.z, 6, .7, .3]); await g(() => window.__game.vrtSim(1.5)); await hold('swim');
  const rc = await g(() => window.__game.vrtLeap()); let ss = false;
  for (let q = 0; q < 60 && F.leaps < 1; q++) { await g(() => window.__game.vrtSim(.1)); F = await R();
    if (!ss && F.spins >= 1 && F.leaping) { ss = true; await hold('spin'); } }
  const chron = await g(() => window.__game.chronKeys.includes('vrt468'));
  ok(rc === 1 && ss && F.leaps === 1 && F.spins === 1 && F.splashes >= 2 && chron, 'one leaps, spins in the air and lands with a splash', { rc, ss, leaps: F.leaps, spins: F.spins, splashes: F.splashes, drawn: F.drawn, chron });
  await g(() => window.__game.vrtSim(120)); F = await R();
  ok(F.leaps >= 10 && F.breaths >= 30 && F.maxY >= .5 && F.maxY <= .65 && F.minDep >= .3, 'they keep leaping and breathing over time and stay in deep water', { leaps: F.leaps, breaths: F.breaths, maxY: F.maxY, minDep: F.minDep });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.vrtSim(3)); F = await R();
  ok(F.drawn.dolphins === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('511 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
