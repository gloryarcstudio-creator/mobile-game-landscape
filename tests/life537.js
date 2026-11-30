// v537: needlefish cruise just under the surface of the atoll lagoon; now and then one skips across the water in long leaps
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life537', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const A = () => g(() => window.__game.srg537);
  const shot = async (name, F, p, d) => { await g(() => window.__game.srgHold(true)); await cam([F[0], F[1], d || 6, p || .7, .4]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life537-' + name + '.png' }); await g(() => window.__game.srgHold(false)); };
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.srgSim(4)); let F = await A();
  ok(!F.init && F.drawn.body === 0, 'no needlefish while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.srgSim(2)); F = await A();
  if (F.init) await cam([F.cx, F.cz, 10, .8, .3]); await g(() => window.__game.srgSim(2)); F = await A();
  ok(F.init && F.k === 1 && F.drawn.body === 3 && (F.aet === null || F.aet >= 1.5), 'three needlefish in the lagoon', F);
  let p = F.F.map(f => [f.x, f.z]), moved = 0;
  for (let q = 0; q < 8; q++) { await g(() => window.__game.srgSim(.5)); const s = await A(); s.F.forEach((f, i) => { if (f.st === 'cruise') moved += Math.hypot(f.x - p[i][0], f.z - p[i][1]); }); p = s.F.map(f => [f.x, f.z]); F = s; }
  ok(moved > .8 && F.minWet >= .03 && F.minWet <= .05, 'they cruise just under the surface', { moved, minWet: F.minWet });
  await shot('cruise', [F.F[1].x, F.F[1].z]);
  let rc = 'x'; for (let q = 0; q < 30 && rc !== 1; q++) { rc = await g(() => window.__game.srgSkip()); if (rc !== 1) await g(() => window.__game.srgSim(.5)); }
  const s0 = F.splashes; let seen = {}, maxR = 0, maxD = 0, shotS = false, shotR = false;
  for (let q = 0; q < 140; q++) { await g(() => window.__game.srgSim(.05)); const s = await A(); s.F.forEach(f => seen[f.st] = (seen[f.st] || 0) + 1); maxR = Math.max(maxR, s.drawn.rings); maxD = Math.max(maxD, s.drawn.drops);
    const j = s.F.find(f => f.st === 'skip'); if (j && !shotS && j.y - .93 > .09) { shotS = true; await shot('leap', [j.x, j.z], .25, 4); }
    if (!shotR && s.drawn.rings >= 2 && s.drawn.drops >= 4) { shotR = true; const k = s.F.find(f => f.st !== 'cruise') || s.F[0]; await shot('splash', [k.x, k.z], .6, 4); } F = s; if (seen.back && s.F.every(f => f.st === 'cruise')) break; }
  const chron = await g(() => window.__game.chronKeys.includes('srg537'));
  ok(rc === 1 && seen.chase && seen.skip && seen.back && F.F.every(f => f.st === 'cruise') && F.splashes >= s0 + 2 && F.maxUp >= .1 && F.maxUp <= .15 && maxR >= 2 && maxD >= 4 && chron,
    'one chases, skips over the water with splashes and rejoins', { rc, seen, splashes: F.splashes - s0, maxUp: F.maxUp, maxR, maxD, chron, shotS, shotR });
  const k1 = F.skips; await g(() => window.__game.srgSim(60)); F = await A();
  ok(F.skips >= k1 + 2 && F.minWet >= .03 && F.F.every(f => f.st !== 'skip' || f.y > 0), 'they skip now and then by themselves', { skips: F.skips - k1, minWet: F.minWet });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.srgSim(3)); F = await A();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('579 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
