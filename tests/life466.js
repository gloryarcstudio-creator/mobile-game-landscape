// v466: reef squid hover off the atoll, flash white, puff ink and jet away when a jack charges; then they regroup
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life466', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.sqd466);
  const hold = async (name) => { await g(() => window.__game.sqdHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life466-' + name + '.png' }); await g(() => window.__game.sqdHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await g(() => window.__game.sqdSim(4)); let F = await R();
  ok(F.drawn.squid === 0, 'no squid while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.sqdSim(1)); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.sqdSim(2)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .9 && F.dep >= .6 && F.ml >= 1 && F.ml <= 3 && F.lanes >= 2 && far(F.brcD, 2.5) && far(F.konD, 2) && far(F.trdD, 2) && far(F.plhD, 2.5) && F.drawn.squid === 5 && F.drawn.jack === 0 && F.st === 'hover', 'a row of squid hovers in open water off the atoll', F);
  await cam([F.x, F.z, 4.5, .85, .3]); await g(() => window.__game.sqdSim(1)); await hold('hover');
  const rc = await g(() => window.__game.sqdCharge()); let si = false;
  for (let q = 0; q < 200 && !(F.st === 'hover' && F.regroups >= 1); q++) { await g(() => window.__game.sqdSim(.1)); F = await R();
    if (!si && F.st === 'jet' && F.drawn.ink >= 3) { await g(() => window.__game.sqdSim(.4)); si = true; await hold('ink'); } }
  const chron = await g(() => window.__game.chronKeys.includes('sqd466'));
  ok(rc === 1 && si && F.flashes === 1 && F.inks === 5 && F.jets === 5 && F.regroups === 1 && chron, 'a jack charges; they flash, puff ink, jet away and come back together', { rc, si, flashes: F.flashes, inks: F.inks, jets: F.jets, regroups: F.regroups, chron, st: F.st });
  await g(() => window.__game.sqdSim(150)); F = await R();
  ok(F.charges >= 6 && F.flashes >= 6 && F.regroups >= 5 && F.maxR <= 2.4 && F.minDep >= .04 && F.minFloor >= .04, 'jacks keep coming; the squid stay in open water near their spot', { charges: F.charges, flashes: F.flashes, regroups: F.regroups, maxR: F.maxR, minDep: F.minDep, minFloor: F.minFloor });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.sqdSim(3)); F = await R();
  ok(F.drawn.squid === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('509 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
