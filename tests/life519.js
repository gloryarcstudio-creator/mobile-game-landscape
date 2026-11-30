// v519: a fiscal shrike on a warm-land bush drops into the grass for grasshoppers and impales them on thorns
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life519', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.srp519);
  const sim = s => g(s => window.__game.srpSim(s), s);
  const camAt = (x, y, z, p, yaw, dist) => { const off = (y - 1.2) / Math.tan(p); return cam([x - Math.sin(yaw) * off, z - Math.cos(yaw) * off, dist || 9, p, yaw]); };
  const bush = N => camAt(N.top[0], N.top[1] - .1, N.top[2], .35, .3, 5);
  const bird = N => camAt(N.b[0], N.b[1], N.b[2], .4, .3, 5);
  const hold = async (name, aim) => { await g(() => window.__game.srpHold(true)); if (aim) await aim(await R()); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life519-' + name + '.png' }); await g(() => window.__game.srpHold(false)); };
  await cam([30, 112, 14, .8, .3]); await sim(4); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no shrike while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await sim(.5); F = await R(); if (F.init) await cam([F.x, F.z, 12, .8, .3]); await sim(1.5); F = await R();
  ok(F.init && F.k > .9 && F.nP >= 8 && F.st === 'perch' && F.drawn.body === 1 && F.drawn.thorns === 3 && F.drawn.prey === 0, 'a shrike sits on top of a warm-land bush', F);
  await hold('perch', bush);
  let sd = false, sp = false, ss = false, guard = 0;
  while (F.stabs < 1 && guard++ < 12) { const rc = await g(() => window.__game.srpHunt());
    for (let q = 0; q < 120 && F.st !== 'perch' || q === 0; q++) { await sim(.05); F = await R();
      if (!sd && F.st === 'down') { await sim(.35); sd = true; await hold('drop', bird); }
      if (!sp && F.st === 'up' && F.prey) { await sim(.4); sp = true; await hold('carry', bird); }
      if (!ss && F.st === 'stab') { await sim(.3); ss = true; await hold('stab', bush); } } }
  const chron = await g(() => window.__game.chronKeys.includes('srp519'));
  ok(sd && sp && ss && F.stabs >= 1 && F.L.filter(v => v).length >= 1 && F.drawn.prey === F.L.filter(v => v).length + (F.prey ? 1 : 0) && chron, 'it drops into the grass, catches a grasshopper and impales it on a thorn', { sd, sp, ss, stabs: F.stabs, L: F.L, prey: F.drawn.prey, hunts: F.hunts, misses: F.misses, st: F.st, chron });
  await sim(240); F = await R();
  ok(F.hunts >= 20 && F.stabs >= 4 && F.eats >= 1 && F.minUp >= -.03 && F.drawn.prey === F.L.filter(v => v).length, 'it keeps hunting, fills its thorns and eats from the larder', { hunts: F.hunts, catches: F.catches, misses: F.misses, stabs: F.stabs, eats: F.eats, L: F.L, minUp: F.minUp, drawn: F.drawn });
  await hold('larder', bush);
  await cam([20, 16, 24, .8, 0]); await sim(3); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('562 записи')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
