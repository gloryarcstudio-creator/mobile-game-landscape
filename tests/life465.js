// v465: a galago sleeps in a tree hollow by day; at dusk it comes out with shining eyes and leaps between two trees catching moths
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life465', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.glg465);
  const hold = async (name) => { await g(() => window.__game.glgHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life465-' + name + '.png' }); await g(() => window.__game.glgHold(false)); };
  await cam([22, 110, 14, .9, .3]); await g(() => window.__game.glgSim(4)); let F = await R();
  ok(!F.init && F.drawn.hollow === 0, 'no galago while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.glgSim(1)); F = await R();
  await cam([F.mx, F.mz, 12, .9, .3]); await g(() => window.__game.glgSim(2)); F = await R();
  ok(F.init && F.k > .9 && F.gap >= 1.3 && F.gap <= 2.6 && F.far && (F.leoD === null || F.leoD >= 2) && F.st === 'sleep' && F.drawn.hollow === 1 && F.drawn.body === 0 && F.drawn.moths === 0, 'by day only the hollow shows; the galago sleeps', F);
  await cam([F.mx, F.mz + .3, 6, .45, .2]); await g(() => window.__game.setEve(.8)); await pg.waitForTimeout(1500);
  let sl = false, sc = false, mo = 0;
  for (let q = 0; q < 300 && F.leaps < 2; q++) { await g(() => window.__game.glgSim(.1)); F = await R(); mo = Math.max(mo, F.drawn.moths);
    if (!sc && F.st === 'cling' && F.leaps >= 1) { sc = true; await hold('cling'); }
    if (!sl && F.st === 'leap') { await g(() => window.__game.glgSim(.3)); sl = true; await hold('leap'); } }
  const chron = await g(() => window.__game.chronKeys.includes('glg465'));
  ok(sl && sc && F.outs === 1 && F.leaps >= 2 && F.drawn.body === 1 && F.drawn.eyes === 1 && mo === 3 && F.eye > .6 && chron, 'at dusk it comes out with shining eyes and leaps from tree to tree', { sl, sc, outs: F.outs, leaps: F.leaps, drawn: F.drawn, mo, eye: F.eye, chron, eve: F.eve });
  await g(() => window.__game.glgSim(60)); F = await R();
  ok(F.leaps >= 12 && F.catches >= 2 && F.maxH >= .2, 'over a dusk minute it leaps back and forth and catches moths', { leaps: F.leaps, catches: F.catches, maxH: F.maxH });
  await g(() => window.__game.setEve(0)); await pg.waitForTimeout(1500); await g(() => window.__game.glgSim(15)); F = await R();
  ok(F.st === 'sleep' && F.ins >= 1 && F.drawn.body === 0 && F.drawn.moths === 0 && F.drawn.hollow === 1 && F.eye < .3, 'when the night ends it goes back into the hollow', { st: F.st, ins: F.ins, drawn: F.drawn, eye: F.eye });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.glgSim(3)); F = await R();
  ok(F.drawn.hollow === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('508 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
