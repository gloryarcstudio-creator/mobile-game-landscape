// v420: glowing mushrooms in the forest of the warm land
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life420', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  await cam([12, 114, 12, .9, .3]); await g(() => window.__game.glmSim(3)); let M = await g(() => window.__game.glm420);
  ok(M.mush === 0 && M.k === 0, 'nothing while the warm land is under clouds', M);
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.glmSim(3)); M = await g(() => window.__game.glm420);
  ok(M.k === 1 && M.cells >= 3 && M.mush >= 9 && M.land && M.glow === 0 && M.spores === 0, 'pale mushrooms at the forest edge by day', M);
  await g(() => window.__game.glmHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life420-day.png' }); await g(() => window.__game.glmHold(false));
  await g(() => window.__game.setEve(1)); await pg.waitForTimeout(800); await g(() => window.__game.glmSim(4)); M = await g(() => window.__game.glm420);
  ok(M.glow > .3 && M.spores > 3, 'they glow and breathe out spores at dusk', M);
  await g(() => window.__game.glmHold(true)); await cam([M.first[0], M.first[1], 10, 1.2, .3]); await pg.waitForTimeout(2000); await pg.screenshot({ path: SP + 'life420-dusk.png' }); await g(() => window.__game.glmHold(false));
  await g(() => window.__game.setEve(-1)); await cam([20, 16, 24, .8, 0]); await g(() => window.__game.glmSim(3)); M = await g(() => window.__game.glm420);
  ok(M.mush === 0 && M.k === 0 && M.spores === 0, 'gone when the view is in the north', M);
  console.log('help count', await g(() => document.body.innerHTML.includes('463 записи')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
