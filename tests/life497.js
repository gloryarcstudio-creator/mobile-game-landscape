// v497: a caracal lies in the grass by the guineafowl, creeps closer, leaps high after a fluttering bird, misses and washes its paw
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life497', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const camAt = (F, p) => { const yaw = Math.atan2(F.x - 44.6, F.z - 115.4), off = (F.y + .3 - 1.2) / Math.tan(p); return cam([F.x - Math.sin(yaw) * off, F.z - Math.cos(yaw) * off, 9, p, yaw]); };
  const R = () => g(() => window.__game.krk497);
  const hold = async (name) => { await g(() => window.__game.krkHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life497-' + name + '.png' }); await g(() => window.__game.krkHold(false)); };
  await cam([42, 112, 14, .9, .3]); await g(() => window.__game.krkSim(4)); let F = await R();
  ok(!F.init && F.drawn === 0, 'no caracal while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.krkSim(1)); F = await R();
  await cam([F.csr[0], F.csr[1], 12, .9, .3]); await g(() => window.__game.krkSim(1.5)); F = await R();
  ok(F.init && F.k > .9 && F.drawn === 1 && F.st === 'hide' && F.csrD >= .95 && F.csrD <= 1.45 && F.onGood, 'a caracal lies in the grass by the guineafowl flock', F);
  await camAt(F, .95); await g(() => window.__game.krkSim(.3)); await hold('hide');
  for (let q = 0; q < 80 && F.csrSt !== 'peck'; q++) { await g(() => window.__game.krkSim(.2)); F = await R(); }
  const h0 = F.hunts, rc = await g(() => window.__game.krkHunt()); let ss = false, sl = false, sg = false;
  for (let q = 0; q < 300 && !(F.st === 'back' || F.st === 'hide' && F.leaps > 0); q++) { await g(() => window.__game.krkSim(.05)); F = await R();
    if (!ss && F.st === 'stalk') { await g(() => window.__game.krkSim(.8)); ss = true; await hold('stalk'); }
    if (!sl && F.st === 'leap') { await g(() => window.__game.krkSim(.3)); sl = true; F = await R(); await hold('leap'); }
    if (!sg && F.st === 'groom') { await g(() => window.__game.krkSim(.5)); sg = true; F = await R(); await hold('groom'); } }
  const chron = await g(() => window.__game.chronKeys.includes('krk497'));
  ok(rc === 1 && F.hunts === h0 + 1 && ss && sl && sg && F.leaps >= 1 && F.maxUp >= .4 && F.grooms >= 1 && chron, 'it creeps up, leaps high as the flock bursts away, misses and washes a paw', { rc, ss, sl, sg, leaps: F.leaps, maxUp: F.maxUp, minBird: F.minBird, grooms: F.grooms, birds: F.birds, chron });
  for (let q = 0; q < 80 && F.st !== 'hide'; q++) { await g(() => window.__game.krkSim(.2)); F = await R(); }
  ok(F.st === 'hide' && Math.hypot(F.x - F.hide[0], F.z - F.hide[1]) < .01, 'and walks back to its hiding place', { st: F.st, x: F.x, z: F.z, hide: F.hide });
  await g(() => window.__game.krkSim(150)); F = await R();
  ok(F.hunts >= 4 && F.leaps >= 4 && F.grooms >= 4 && F.off === 0 && F.onGood, 'it keeps hunting the flock all day', { hunts: F.hunts, leaps: F.leaps, grooms: F.grooms, off: F.off, onGood: F.onGood });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.krkSim(3)); F = await R();
  ok(F.drawn === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('540 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
