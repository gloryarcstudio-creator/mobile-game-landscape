// v416: a fiery brook of lava on the flank of the smoking hill
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life416', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  await cam([44.6, 115.4, 20, .8, .4]); await g(() => window.__game.lvrSim(5)); let L = await g(() => window.__game.lvr416);
  ok(L.pts === 0 && L.k === 0 && !L.vis, 'nothing while the warm land is under clouds', L);
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); });
  await g(() => window.__game.lvrSim(5)); L = await g(() => window.__game.lvr416);
  ok(L.pts >= 10 && L.land && L.drop > 1 && L.k > .9 && L.op < .35 && L.sparks === 0, 'a dim brook runs down the flank by day', L);
  const e = L.end; await cam([(44.6 + e[0]) / 2, (115.4 + e[1]) / 2, 13, .75, Math.atan2(e[0] - 44.6, e[1] - 115.4)]);
  await g(() => window.__game.lvrHold(true)); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life416-day.png' });
  await g(() => { const G = window.__game; G.lvrHold(false); G.setEve(1); }); await pg.waitForTimeout(800); await g(() => window.__game.lvrSim(6)); L = await g(() => window.__game.lvr416);
  let sp = L.sparks; for (let q = 0; q < 8 && !sp; q++) { await g(() => window.__game.lvrSim(.3)); sp = (await g(() => window.__game.lvr416)).sparks; }
  ok(L.op > .9 && L.spawned > 3 && sp > 0, 'it glows bright with sparks at dusk', { ...L, sp });
  await g(() => window.__game.lvrHold(true)); await pg.waitForTimeout(2500); await pg.screenshot({ path: SP + 'life416-dusk.png' });
  const p0 = L.paths; await g(() => { const G = window.__game; G.lvrHold(false); G.lvrSim(9); }); L = await g(() => window.__game.lvr416);
  ok(L.paths === p0, 'the path stays put while the ground is the same', { p0, p1: L.paths });
  await g(() => window.__game.setEve(-1)); await cam([20, 16, 24, .8, 0]); await g(() => window.__game.lvrSim(4)); L = await g(() => window.__game.lvr416);
  ok(L.k === 0 && !L.vis && L.sparks === 0, 'gone when the view is in the north', { k: L.k, vis: L.vis });
  console.log('help count', await g(() => document.body.innerHTML.includes('459 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
