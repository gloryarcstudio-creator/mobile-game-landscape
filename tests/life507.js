// v507: a pied kingfisher on a reed stick at the warm land lake hovers over the water, plunges and beats its fish on the perch
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life507', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.pgz507);
  const aim = (x, y, z, p, yaw) => { const off = (y - 1.2) / Math.tan(p); return cam([x - Math.sin(yaw) * off, z - Math.cos(yaw) * off, 9, p, yaw]); };
  const atB = F => aim(F.b[0], F.b[1] + .05, F.b[2], .3, -F.wd + 1.2);
  const hold = async (name) => { await g(() => window.__game.pgzHold(true)); await atB(await R()); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life507-' + name + '.png' }); await g(() => window.__game.pgzHold(false)); };
  await cam([24, 112, 14, .9, .3]); await g(() => window.__game.pgzSim(4)); let F = await R();
  ok(!F.init && F.drawn.bird === 0, 'no kingfisher while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  for (let q = 0; q < 6 && !F.init; q++) { await g(() => window.__game.pgzSim(2)); F = await R(); }
  if (F.init) await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.pgzSim(1)); F = await R();
  ok(F.init && F.k > .9 && F.n >= 6 && F.dry && F.drawn.bird === 1 && F.drawn.stick === 1 && (F.eleD === null || F.eleD >= 2) && (F.orlD === null || F.orlD >= 2) && (F.jcnD === null || F.jcnD >= 2), 'a pied kingfisher perches on a reed stick at the lake shore', F);
  for (let q = 0; q < 80 && F.st !== 'perch'; q++) { await g(() => window.__game.pgzSim(.2)); F = await R(); }
  await hold('perch');
  let sh = false, sd = false, sb = false, sw = false; const c0 = F.catches;
  for (let n = 0; n < 8 && !(F.catches > c0 && sw); n++) { for (let q = 0; q < 120 && F.st !== 'perch'; q++) { await g(() => window.__game.pgzSim(.1)); F = await R(); }
    await g(() => window.__game.pgzHunt()); F = await R();
    for (let q = 0; q < 200 && !(F.st === 'perch' && q > 5); q++) { await g(() => window.__game.pgzSim(.05)); F = await R();
      if (!sh && F.st === 'hover' && F.drawn.wings === 2) { sh = true; await hold('hover'); }
      if (!sd && F.st === 'dive') { sd = true; await hold('dive'); }
      if (!sb && F.st === 'rise' && F.fish) { sb = true; await hold('fish'); }
      if (!sw && F.st === 'whack') { await g(() => window.__game.pgzSim(.15)); sw = true; await hold('whack'); } } }
  const chron = await g(() => window.__game.chronKeys.includes('pgz507'));
  ok(sh && sd && sb && sw && F.catches > c0 && F.whacks >= 3 && chron, 'it hovers over the water, plunges, comes up with a fish and beats it on the stick', { sh, sd, sb, sw, hovers: F.hovers, dives: F.dives, catches: F.catches, whacks: F.whacks, chron });
  await g(() => window.__game.pgzSim(150)); F = await R();
  ok(F.hovers >= 12 && F.dives >= 12 && F.catches >= 5 && F.misses >= 1 && F.whacks >= 3 * F.catches - 3 && F.minFly >= .2 && F.maxOff <= 2.5 && F.dry, 'it keeps fishing from its perch', { hovers: F.hovers, dives: F.dives, catches: F.catches, misses: F.misses, whacks: F.whacks, minFly: F.minFly, maxOff: F.maxOff });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.pgzSim(3)); F = await R();
  ok(F.drawn.bird === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('550 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
