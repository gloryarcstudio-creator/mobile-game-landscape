// v469: an okapi steps out of the forest edge, browses a tree's lower leaves with its long tongue, looks round and goes back
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life469', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.okp469);
  const hold = async (name) => { await g(() => window.__game.okpHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life469-' + name + '.png' }); await g(() => window.__game.okpHold(false)); };
  await cam([20, 112, 14, .9, .3]); await g(() => window.__game.okpSim(4)); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no okapi while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.okpSim(1)); F = await R();
  await cam([F.B[0], F.B[1], 12, .9, .3]); await g(() => window.__game.okpSim(2)); F = await R();
  ok(F.init && F.k > .9 && F.far && (F.leoD === null || F.leoD >= 2.5) && (F.glgD === null || F.glgD >= 2.5) && F.st === 'hidden' && F.drawn.body === 0, 'an empty forest edge waits for the okapi', F);
  await cam([F.B[0], F.B[1] - .2, 5, .5, .25]);
  const rc = await g(() => window.__game.okpCome()); let sw = false, sb = false, sl = false;
  for (let q = 0; q < 400 && !(F.st === 'hidden' && F.visits >= 1); q++) { await g(() => window.__game.okpSim(.1)); F = await R();
    if (!sw && F.st === 'out' && F.vis > .9) { sw = true; await hold('walk'); }
    if (!sb && F.st === 'browse' && F.drawn.tongue === 1 && F.neck > .8) { sb = true; await hold('browse'); }
    if (!sl && F.looks === 0 && F.st === 'browse' && F.neck < .4 && F.flicks >= 1) { sl = true; await hold('look'); } }
  const chron = await g(() => window.__game.chronKeys.includes('okp469'));
  ok(rc === 1 && sw && sb && F.visits === 1 && F.flicks >= 3 && F.leaves >= 6 && F.looks === 1 && chron && F.drawn.body === 0, 'it steps out, strips leaves with its tongue, looks round and goes back into the forest', { rc, sw, sb, sl, visits: F.visits, flicks: F.flicks, leaves: F.leaves, looks: F.looks, chron, st: F.st });
  await g(() => window.__game.okpSim(150)); F = await R();
  ok(F.visits >= 4 && F.flicks >= 15 && F.looks >= 4 && F.maxOff <= 1.6, 'it keeps coming back to the same tree', { visits: F.visits, flicks: F.flicks, looks: F.looks, maxOff: F.maxOff });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.okpSim(3)); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('512 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
