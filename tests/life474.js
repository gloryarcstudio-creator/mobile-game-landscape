// v474: a tuna boil off the atoll: baitfish spray out of the water, tuna backs break the surface and leap, then calm again
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life474', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.tun474);
  const hold = async (name) => { await g(() => window.__game.tunHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life474-' + name + '.png' }); await g(() => window.__game.tunHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await g(() => window.__game.tunSim(4)); let F = await R();
  ok(F.drawn.tuna === 0 && F.boils === 0, 'no tuna while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.tunSim(1)); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.tunSim(2)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .9 && F.dep >= 1 && F.ml >= 3 && F.ml <= 7 && far(F.vrtD, 3.5) && far(F.molD, 3.5) && far(F.sqdD, 3) && F.st === 'calm' && F.drawn.tuna === 0, 'calm open sea off the atoll where tuna hunt', F);
  await cam([F.x, F.z, 5, .75, .3]);
  const rc = await g(() => window.__game.tunBoil()); let sb = false, sl = false, mb = 0;
  for (let q = 0; q < 80 && F.st !== 'calm' || q === 0; q++) { await g(() => window.__game.tunSim(.1)); F = await R(); mb = Math.max(mb, F.drawn.bait);
    if (!sb && F.u > 2 && F.drawn.bait >= 3) { sb = true; await hold('boil'); }
    if (!sl && F.leaps >= 2 && F.st === 'boil' && F.u > 3.5) { sl = true; await hold('leap'); } }
  const chron = await g(() => window.__game.chronKeys.includes('tun474'));
  ok(rc === 1 && sb && F.boils === 1 && F.leaps === 6 && F.jumps === 30 && mb >= 3 && F.st === 'calm' && F.drawn.tuna === 0 && chron, 'the sea boils: baitfish spray out, six tuna leap, then calm', { rc, sb, sl, boils: F.boils, leaps: F.leaps, jumps: F.jumps, mb, st: F.st, chron });
  await g(() => window.__game.tunSim(150)); F = await R();
  ok(F.boils >= 5 && F.leaps >= 30 && F.maxOff <= 1.75 && F.minDep >= .5, 'boils keep coming over open water', { boils: F.boils, leaps: F.leaps, maxOff: F.maxOff, minDep: F.minDep });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.tunSim(3)); F = await R();
  ok(F.drawn.tuna === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('517 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
