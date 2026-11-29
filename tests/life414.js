// v414: a warm spring at the foot of the smoking hill on the warm land
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life414', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  await cam([40, 112, 16, .8, .3]); await g(() => window.__game.tklSim(5)); let T = await g(() => window.__game.tkl414);
  ok(!T.C && T.puffs === 0 && T.k === 0, 'nothing while the warm land is under clouds', T);
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); G.windSet(0.6, .4); });
  await g(() => window.__game.tklSim(4)); T = await g(() => window.__game.tkl414);
  ok(T.C && T.flat && T.dc >= 5 && T.vis, 'a flat spot at the foot of the hill', T);
  await cam([T.C[0], T.C[1], 12, .75, .4]); await g(() => window.__game.tklSim(8)); T = await g(() => window.__game.tkl414);
  ok(T.k === 1 && T.puffs >= 10 && T.maxH > .8 && T.bubbles === 7, 'steam rises and bubbles pop', T);
  await g(() => window.__game.tklHold(true)); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life414-steam.png' });
  await g(() => { const G = window.__game; G.tklHold(false); G.tklGurgle(); G.tklSim(1.5); }); T = await g(() => window.__game.tkl414);
  ok(T.gurgles >= 1 && T.puffs >= 20, 'a gurgle sends up a cloud of steam', T);
  await g(() => window.__game.tklHold(true)); await cam([T.C[0], T.C[1], 6, .9, .4]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life414-near.png' });
  const c0 = T.C; await g(() => { const G = window.__game; G.tklHold(false); G.tklSim(9); }); T = await g(() => window.__game.tkl414);
  ok(T.C[0] === c0[0] && T.C[1] === c0[1], 'the spring stays put', { c0, c1: T.C, sites: T.sites });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.tklSim(4)); T = await g(() => window.__game.tkl414);
  ok(T.puffs === 0 && T.k === 0 && !T.vis, 'gone when the view is in the north', { puffs: T.puffs, k: T.k, vis: T.vis });
  console.log('help count', await g(() => document.body.innerHTML.includes('457 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
