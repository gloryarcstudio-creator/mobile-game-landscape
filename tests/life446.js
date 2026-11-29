// v446: a mantis shrimp at its lagoon burrow smashes a snail's shell with lightning blows and drags it in
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life446', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.rkb446);
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.rkbSim(4)); let F = await R();
  ok(!F.init && F.drawn.burrow === 0, 'no mantis shrimp while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.rkbSim(1)); F = await R();
  const far = v => v === null || v >= 1;
  ok(F.init && F.k > .9 && F.inL && F.dep >= .35 && F.dep <= 1 && far(F.gel) && far(F.gby) && far(F.lnf) && far(F.moray) && F.coral >= .35 && F.drawn.burrow === 1 && F.drawn.eyes === 2, 'a mantis shrimp peeks out of its burrow in the lagoon sand', F);
  await cam([F.x, F.z, 9, 1.0, .4]); await g(() => window.__game.rkbHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life446-peek.png' }); await g(() => window.__game.rkbHold(false));
  let shot = false, sIn = true, crawl = false;
  for (let q = 0; q < 200 && F.meals < 1; q++) { await g(() => window.__game.rkbSim(.2)); F = await R(); if (F.snail && F.sIn === false) sIn = false; if (F.snail && F.st === 'in' && F.drawn.snail === 1) crawl = true;
    if (!shot && F.flash) { shot = true; await g(() => window.__game.rkbHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life446-strike.png' }); await g(() => window.__game.rkbHold(false)); } }
  ok(crawl && sIn && F.meals >= 1 && F.hits >= 3 && shot, 'a snail crawls up, the shrimp smashes it with three blows and drags it in', { crawl, sIn, meals: F.meals, hits: F.hits, shot, chips: F.chips });
  for (let q = 0; q < 40 && F.st !== 'in'; q++) { await g(() => window.__game.rkbSim(.25)); F = await R(); }
  const rf = await g(() => window.__game.rkbFeed()), m0 = F.meals; await g(() => window.__game.rkbSim(4)); F = await R();
  ok(rf === 1 && F.meals === m0 + 1, 'fed a snail right at the burrow, it strikes at once', { rf, meals: F.meals - m0, st: F.st });
  const d0 = F.ducks; await g(() => window.__game.rkbSim(150)); F = await R();
  ok(F.meals >= m0 + 4 && F.ducks > d0, 'more snails come; the passing shark makes it duck', { meals: F.meals, ducks: F.ducks - d0, shark: F.shark });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.rkbSim(3)); F = await R();
  ok(F.drawn.burrow === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('489 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
