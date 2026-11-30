// v472: an ocean sunfish basks on its side at the surface off the atoll; a gull lands and picks parasites; it dives and comes back
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life472', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.mol472);
  const hold = async (name) => { await g(() => window.__game.molHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life472-' + name + '.png' }); await g(() => window.__game.molHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await g(() => window.__game.molSim(4)); let F = await R();
  ok(F.drawn.fish === 0, 'no sunfish while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.molSim(1)); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.molSim(2)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .9 && F.dep >= .8 && F.ml >= 2 && F.ml <= 6 && far(F.vrtD, 3.5) && far(F.sqdD, 3) && far(F.htcD, 2.5) && F.drawn.fish === 1 && F.st === 'bask', 'a sunfish basks on its side at the surface off the atoll', F);
  await cam([F.x, F.z, 4, .8, .3]); await g(() => window.__game.molSim(.5)); await hold('bask');
  const rc = await g(() => window.__game.molGull()); let sp = false;
  for (let q = 0; q < 120 && (F.gull !== null || F.pecks === 0); q++) { await g(() => window.__game.molSim(.1)); F = await R();
    if (!sp && F.gull === 'peck' && F.pecks >= 1) { sp = true; await hold('gull'); } }
  const chron = await g(() => window.__game.chronKeys.includes('mol472'));
  ok(rc === 1 && sp && F.gulls === 1 && F.pecks >= 3 && F.gull === null && chron, 'a gull lands on it, pecks parasites and flies off', { rc, sp, gulls: F.gulls, pecks: F.pecks, gull: F.gull, chron });
  for (let q = 0; q < 600 && F.rises < 1; q++) { await g(() => window.__game.molSim(.2)); F = await R(); }
  ok(F.dives === 1 && F.rises === 1 && F.st === 'bask' && F.drawn.fish === 1, 'it rights itself, sinks into the deep and comes back up', { dives: F.dives, rises: F.rises, st: F.st });
  await g(() => window.__game.molSim(150)); F = await R();
  ok(F.gulls >= 4 && F.pecks >= 12 && F.dives >= 2 && F.rises >= 2 && F.maxOff <= .45, 'gulls keep coming and it keeps basking and diving on its spot', { gulls: F.gulls, pecks: F.pecks, dives: F.dives, rises: F.rises, maxOff: F.maxOff });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.molSim(3)); F = await R();
  ok(F.drawn.fish === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('515 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
