// v460: a giant clam in the atoll lagoon snaps shut and squirts water when a butterflyfish swims over it
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life460', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.trd460);
  const hold = async (name) => { await g(() => window.__game.trdHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life460-' + name + '.png' }); await g(() => window.__game.trdHold(false)); };
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.trdSim(4)); let F = await R();
  ok(!F.init && F.drawn.valves === 0, 'no clam while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.trdSim(3)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .9 && F.far === true && F.dep >= .45 && F.dep <= .85 && F.cor >= .25 && far(F.chsD, .8) && far(F.konD, .8) && far(F.dgnD, 1.2) && F.paths >= 2 && F.drawn.valves === 2 && F.drawn.mantle === 1 && F.open > .9, 'an open giant clam on the lagoon floor', F);
  await cam([F.x, F.z, 2.6, .85, .4]); await hold('open');
  const rf = await g(() => window.__game.trdFish()); let sf = false, sj = false, s0 = F.squirts;
  for (let q = 0; q < 160 && (F.F.on || !sj); q++) { await g(() => window.__game.trdSim(.15)); F = await R();
    if (!sf && F.F.on && F.F.u < .5 && !F.F.back) { sf = true; await hold('fish'); }
    if (!sj && F.squirts > s0 && F.jet >= 6) { sj = true; await g(() => window.__game.trdSim(.3)); await hold('squirt'); } }
  const chron = await g(() => window.__game.chronKeys.includes('trd460'));
  ok(rf === 1 && sf && sj && F.snaps >= 1 && F.squirts > s0 && chron, 'a butterflyfish swims over, the clam snaps shut and squirts', { rf, sf, sj, snaps: F.snaps, squirts: F.squirts, chron, st: F.st, open: F.open });
  for (let q = 0; q < 60 && F.st !== 'open'; q++) { await g(() => window.__game.trdSim(.25)); F = await R(); }
  ok(F.st === 'open' && F.open === 1 && F.opens >= 1 && F.drawn.mantle === 1, 'it opens again slowly', { st: F.st, open: F.open, opens: F.opens });
  await g(() => window.__game.trdSim(150)); F = await R();
  ok(F.fishes >= 5 && F.snaps >= 4 && F.squirts >= 4 && F.opens >= 4 && F.fMin >= .05 && F.fTop <= -.05, 'more fish and snaps over time; the fish stays in the water', { fishes: F.fishes, snaps: F.snaps, squirts: F.squirts, opens: F.opens, fMin: F.fMin, fTop: F.fTop });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.trdSim(3)); F = await R();
  ok(F.drawn.valves === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('503 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
