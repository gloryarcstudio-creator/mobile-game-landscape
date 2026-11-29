// v454: tropicbirds over the coral atoll: a courting pair circles, one plunge-dives for a fish and feeds the chick in the nest
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life454', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.ftn454);
  const hold = async (name) => { await g(() => window.__game.ftnHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life454-' + name + '.png' }); await g(() => window.__game.ftnHold(false)); };
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.ftnSim(4)); let F = await R();
  ok(!F.init && F.drawn.birds === 0, 'no tropicbirds while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.ftnSim(9)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .9 && F.cell && F.cell.l8 && F.cell.good && F.seaOk && F.seaD >= 2 && F.seaD <= 4.6 && far(F.kkrP, 2) && far(F.kkrB, 2) && far(F.skr, 1.5) && far(F.fbt, 1.5) && F.drawn.birds === 3 && F.drawn.wings === 4 && F.drawn.tails === 3 && F.drawn.nest === 1 && F.drawn.chick === 1, 'a tropicbird on a nest under a bush, two more circling the atoll', F);
  await cam([F.x, F.z, 4, .35, .5]); await hold('nest');
  await cam([F.x, F.z, 11, .2, .5]); let sd = false; for (let q = 0; q < 100 && !sd; q++) { await g(() => window.__game.ftnSim(.2)); F = await R(); if (F.dsp) { await g(() => window.__game.ftnSim(1)); const B = (await R()).B; await cam([B[0], B[2], 5, .15, .5]); sd = true; await hold('court'); } }
  ok(sd && F.displays >= 1, 'the pair courts: one glides above the other with wings held down', { displays: F.displays });
  for (let q = 0; q < 40 && F.st !== 'loop'; q++) { await g(() => window.__game.ftnSim(.25)); F = await R(); }
  const rd = await g(() => window.__game.ftnDive()); let sp = false, sf = false, f0 = F.feeds;
  for (let q = 0; q < 300 && F.feeds <= f0; q++) { await g(() => window.__game.ftnSim(.1)); F = await R();
    if (!sp && F.drawn.splash >= 6) { sp = true; await cam([F.sea[0], F.sea[1], 6, .25, .5]); await hold('splash'); }
    if (!sf && F.st === 'feed' && F.fish > .5) { sf = true; await cam([F.x, F.z, 4, .35, .5]); await hold('feed'); } }
  const chron = await g(() => window.__game.chronKeys.includes('ftn454'));
  ok(rd === 1 && F.feeds > f0 && F.splashes >= 2 && sp && sf && chron, 'it plunge-dives into the sea, comes up with a fish and feeds the chick', { rd, feeds: F.feeds, splashes: F.splashes, sp, sf, chron, st: F.st });
  for (let q = 0; q < 60 && F.st !== 'loop'; q++) { await g(() => window.__game.ftnSim(.25)); F = await R(); }
  ok(F.st === 'loop' && F.fish === 0, 'it flies back up to its mate', { st: F.st, fish: F.fish });
  const d0 = F.dives; await g(() => window.__game.ftnSim(160)); F = await R();
  ok(F.dives >= d0 + 3 && F.feeds >= 4 && F.displays >= 4 && F.minUp >= 1.8 && F.maxR <= 3.7, 'more dives and courtship over time; the loop stays high over the atoll', { dives: F.dives - d0, feeds: F.feeds, displays: F.displays, minUp: F.minUp, maxR: F.maxR });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.ftnSim(3)); F = await R();
  ok(F.drawn.birds === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('497 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
