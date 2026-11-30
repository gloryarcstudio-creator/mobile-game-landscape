// v518: Nicobar pigeons forage under an atoll tree, clatter up into its crown and glide back down one by one
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life518', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.npg518);
  const sim = s => g(s => window.__game.npgSim(s), s);
  const camAt = (x, y, z, p, yaw, dist) => { const off = (y - 1.2) / Math.tan(p); return cam([x - Math.sin(yaw) * off, z - Math.cos(yaw) * off, dist || 9, p, yaw]); };
  const flock = N => { const x = N.A.reduce((a, A) => a + A.x, 0) / 3, y = N.A.reduce((a, A) => a + A.y, 0) / 3, z = N.A.reduce((a, A) => a + A.z, 0) / 3; return camAt(x, y + .1, z, .4, .3, 6); };
  const hold = async (name, aim) => { await g(() => window.__game.npgHold(true)); if (aim) await aim(await R()); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life518-' + name + '.png' }); await g(() => window.__game.npgHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await sim(4); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no pigeons while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await sim(.5); F = await R(); if (F.init) await cam([F.x, F.z, 12, .8, .3]); await sim(1.5); F = await R();
  ok(F.init && F.k > .9 && F.nP >= 8 && F.drawn.body === 3 && F.drawn.wings === 0 && F.off === 0, 'three pigeons forage under an atoll tree', F);
  await sim(3); await hold('ground', flock);
  const f0 = F.flights, d0 = F.downs, rc = await g(() => window.__game.npgFly()); let sf = false, st = false, sg = false;
  for (let q = 0; q < 500 && !(F.st === 'ground' && F.downs >= d0 + 3); q++) { await sim(.05); F = await R();
    if (!sf && F.A.every(A => A.st === 'fly') && F.drawn.wings === 6) { await sim(.35); sf = true; await hold('flyup', flock); }
    if (!st && F.st === 'tree') { st = true; await hold('crown', flock); }
    if (!sg && F.A.some(A => A.st === 'glide')) { await sim(.4); sg = true; await hold('glide', flock); } }
  const chron = await g(() => window.__game.chronKeys.includes('npg518'));
  const top = F.top;
  ok(rc === 1 && sf && st && sg && F.st === 'ground' && F.flights === f0 + 1 && F.downs === d0 + 3 && F.minUp >= -.02 && chron, 'they clatter up into the crown and glide back down one by one', { rc, sf, st, sg, st2: F.st, flights: F.flights, downs: F.downs, minUp: F.minUp, chron, top });
  await sim(240); F = await R();
  ok(F.flights >= f0 + 4 && F.pecks > 20 && F.maxOff <= 1.35 && F.off === 0, 'they keep foraging and flying up now and then', { flights: F.flights, downs: F.downs, pecks: F.pecks, walks: F.walks, maxOff: F.maxOff, off: F.off });
  await cam([20, 16, 24, .8, 0]); await sim(3); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('561 запись')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
