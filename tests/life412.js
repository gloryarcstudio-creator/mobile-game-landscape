// v412: the smoking hill of the warm land: smoke from the crater drifts with the wind, the hill «breathes» a darker cloud, a glow at dusk
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life412', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  await cam([44.6, 115.4, 30, .7, .4]); await g(() => window.__game.vlkSim(5)); let V = await g(() => window.__game.vlk412);
  ok(V.n === 0 && V.k === 0 && !V.ok, 'no smoke while the warm land is under clouds', V);
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); G.windSet(0.4, .5); });
  await g(() => window.__game.vlkSim(30)); V = await g(() => window.__game.vlk412);
  ok(V.k === 1 && V.n >= 15 && V.maxH > 2.4 && V.dark === 0 && V.glow === 0, 'a plume rises from the crater by day', V);
  await g(() => window.__game.vlkHold(true)); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life412-plume.png' });
  await g(() => { const G = window.__game; G.vlkHold(false); G.vlkBreath(); G.vlkSim(2.4); }); V = await g(() => window.__game.vlk412);
  ok(V.dark >= 5 && V.breaths >= 1, 'the hill breathes a darker cloud', V);
  await g(() => window.__game.vlkHold(true)); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life412-breath.png' });
  await g(() => { const G = window.__game; G.vlkHold(false); G.setEve(1); G.vlkSim(8); G.vlkHold(true); }); await pg.waitForTimeout(2500); V = await g(() => window.__game.vlk412);
  ok(V.glow > .3, 'an orange glow in the crater at dusk', V); await pg.screenshot({ path: SP + 'life412-dusk.png' });
  await g(() => { const G = window.__game; G.setEve(-1); G.vlkHold(false); }); await cam([20, 16, 24, .8, 0]); await g(() => window.__game.vlkSim(6)); V = await g(() => window.__game.vlk412);
  ok(V.n === 0 && V.k === 0, 'gone when the view is in the north', V);
  await cam([44.6, 112, 60, 1.0, 0]); await g(() => window.__game.vlkSim(14)); V = await g(() => window.__game.vlk412);
  ok(V.n > 10, 'seen from far over the warm land', V); await g(() => window.__game.vlkHold(true)); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life412-far.png' });
  console.log('help count', await g(() => document.body.innerHTML.includes('455 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
