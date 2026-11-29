// v441: a male hornbill brings red figs from a nearby tree to the female walled into a tree hollow on the warm land
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life441', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.klo441);
  await cam([25, 112, 14, .8, .3]); await g(() => window.__game.kloSim(4)); let F = await R();
  ok(!F.init && F.drawn.bird === 0, 'no hornbills while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.kloSim(1)); F = await R();
  await cam([(F.tree[0] + F.fruitTree[0]) / 2, (F.tree[1] + F.fruitTree[1]) / 2, 7, .55, .5]); await g(() => window.__game.kloSim(2)); F = await R();
  ok(F.init && F.k > .9 && F.near >= 3 && F.gapT >= 1.8 && F.gapT <= 5 && F.drawn.bird === 1 && F.drawn.wall === 1 && F.figs === 7, 'a hornbill by a walled-up hollow, a fig tree nearby', F);
  let shotF = false, shotC = false, minFigs = 7;
  for (let q = 0; q < 300 && (F.feeds < 3 || !shotF || !shotC); q++) { await g(() => window.__game.kloSim(.2)); F = await R(); minFigs = Math.min(minFigs, F.figs);
    if (!shotF && F.st === 'feed' && F.poke > .6) { shotF = true; await g(() => window.__game.kloHold(true)); await cam([F.nest[0], F.nest[2], 9, .3, Math.atan2(Math.cos(F.oa), Math.sin(F.oa)) + .5]); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life441-feed.png' }); await g(() => window.__game.kloHold(false)); }
    if (!shotC && F.st === 'fly' && F.carry) { shotC = true; await g(() => window.__game.kloHold(true)); await cam([F.x, F.z, 9, .35, .5]); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life441-carry.png' }); await g(() => window.__game.kloHold(false)); } }
  ok(F.feeds >= 3 && F.picks >= 3 && F.trips >= 6 && F.maxD >= 1.1 && minFigs < 7 && shotF && shotC, 'he flies off, picks a fig and passes it to her bill through the slit', { feeds: F.feeds, picks: F.picks, trips: F.trips, maxD: F.maxD, minFigs, shotF, shotC });
  await g(() => window.__game.kloSim(60)); F = await R();
  ok(F.calls >= 1 && F.feeds >= 6, 'now and then he booms a call', { calls: F.calls, feeds: F.feeds });
  ok(F.figs >= 4, 'picked figs grow back', { figs: F.figs });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.kloSim(3)); F = await R();
  ok(F.drawn.bird === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('484 записи')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
