// v531: a spotted eagle ray glides in slow loops over the atoll lagoon and now and then noses into the sand for shellfish
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life531', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const A = () => g(() => window.__game.aet531);
  const shot = async (name, F, p) => { await g(() => window.__game.aetHold(true)); await cam([F[0], F[1], 9, p || .95, .4]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life531-' + name + '.png' }); await g(() => window.__game.aetHold(false)); };
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.aetSim(4)); let F = await A();
  ok(!F.init && F.drawn.body === 0, 'no ray while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.aetSim(2)); F = await A();
  if (F.init) await cam([F.cx, F.cz, 12, .95, .3]); await g(() => window.__game.aetSim(2)); F = await A();
  ok(F.init && F.k === 1 && F.drawn.body === 1 && F.drawn.wings === 2 && F.r >= 1.1 && F.nsd >= 2 && (F.lng === null || F.lng >= .4), 'an eagle ray over the lagoon', F);
  let loop = false; for (let q = 0; q < 40 && !loop; q++) { await g(() => window.__game.aetSim(.5)); F = await A(); loop = F.st === 'loop'; }
  let moved = 0, p = [F.x, F.z];
  for (let q = 0; q < 12; q++) { await g(() => window.__game.aetSim(.5)); const s = await A(); if (s.st === 'loop') moved += Math.hypot(s.x - p[0], s.z - p[1]); p = [s.x, s.z]; F = s; }
  ok(loop && moved > .8 && F.maxOff <= .2 && F.minWet >= .1 && F.minClr >= .03, 'it glides round the loop under water', { moved, maxOff: F.maxOff, minWet: F.minWet, minClr: F.minClr });
  await shot('glide', [F.x, F.z]); await shot('glide2', [F.x, F.z], .5);
  const d0 = F.digs, p0 = F.puffs; let rc = 'x'; for (let q = 0; q < 30 && rc !== 1; q++) { rc = await g(() => window.__game.aetDig()); if (rc !== 1) await g(() => window.__game.aetSim(.5)); }
  let seen = {}, minPitch = 0, maxSand = 0, shotD = false;
  for (let q = 0; q < 120; q++) { await g(() => window.__game.aetSim(.2)); const s = await A(); seen[s.st] = (seen[s.st] || 0) + 1; minPitch = Math.min(minPitch, s.pitch); maxSand = Math.max(maxSand, s.drawn.sand);
    if (!shotD && s.st === 'dig' && s.drawn.sand >= 8) { shotD = true; await shot('dig', [s.x, s.z]); } F = s; if (s.st === 'loop' && seen.up) break; }
  const chron = await g(() => window.__game.chronKeys.includes('aet531'));
  ok(rc === 1 && seen.down && seen.dig && seen.up && F.st === 'loop' && minPitch <= -.4 && maxSand >= 8 && F.puffs >= p0 + 3 && F.minWet >= .1 && F.minClr >= .03 && shotD && chron,
    'it swims down, roots in the sand and rises back to the loop', { rc, seen, minPitch, maxSand, puffs: F.puffs - p0, minWet: F.minWet, minClr: F.minClr, chron });
  const d1 = F.digs; await g(() => window.__game.aetSim(60)); F = await A();
  ok(F.digs >= d1 + 2 && F.minWet >= .1 && F.minClr >= .03, 'it digs now and then by itself', { digs: F.digs - d1 });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.aetSim(3)); F = await A();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('573 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
