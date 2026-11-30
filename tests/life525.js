// v525: two yellow boxfish circle a coral head in the atoll lagoon; now and then one blows a jet of water into the sand
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life525', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const A = () => g(() => window.__game.kzv525);
  const shot = async (name, F) => { await g(() => window.__game.kzvHold(true)); await cam([F[0], F[1], 9, .95, .4]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life525-' + name + '.png' }); await g(() => window.__game.kzvHold(false)); };
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.kzvSim(4)); let F = await A();
  ok(!F.init && F.drawn.body === 0, 'no boxfish while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.kzvSim(2)); F = await A();
  if (F.init) await cam([F.x, F.z, 12, .95, .3]); await g(() => window.__game.kzvSim(2)); F = await A();
  ok(F.init && F.k === 1 && F.drawn.body === 2 && F.drawn.tail === 2 && F.drawn.fins === 4 && F.nsd >= 2 && F.dep >= .4 && F.dep <= 1.4 && (F.jelly === null || F.jelly >= .5), 'two boxfish at a coral head in the lagoon', F);
  let idle = false; for (let q = 0; q < 30 && !idle; q++) { await g(() => window.__game.kzvSim(.5)); F = await A(); idle = F.F.every(f => f.st === 'hover'); }
  let ring = 0, wet = 0, moved = 0, p = F.F.map(f => [f.x, f.z]);
  for (let q = 0; q < 12; q++) { await g(() => window.__game.kzvSim(.25)); const s = await A(); s.F.forEach((f, i) => { moved += Math.hypot(f.x - p[i][0], f.z - p[i][1]); if (f.st === 'hover' && (f.rc < .12 || f.rc > .4 || f.above < -.02)) ring++; }); p = s.F.map(f => [f.x, f.z]); F = s; }
  ok(idle && moved > .2 && ring === 0 && F.minWet >= .06, 'they circle slowly over the coral, under water', { moved, ring, minWet: F.minWet });
  await shot('hover', [F.x, F.z]);
  const b0 = F.blows, p0 = F.puffs, rc = await g(() => window.__game.kzvBlow());
  let seen = { go: 0, tilt: 0, blow: 0, peck: 0, back: 0 }, maxSand = 0, minPitch = 0, shotB = false;
  for (let q = 0; q < 80; q++) { await g(() => window.__game.kzvSim(.2)); const s = await A(); const f = s.F.find(f => f.st !== 'hover'); if (f) { seen[f.st] = (seen[f.st] || 0) + 1; minPitch = Math.min(minPitch, f.pitch); }
    maxSand = Math.max(maxSand, s.drawn.sand); if (!shotB && f && f.st === 'blow' && s.drawn.sand >= 6) { shotB = true; await shot('blow', [f.x, f.z]); }
    F = s; if (!f && q > 3) break; }
  const chron = await g(() => window.__game.chronKeys.includes('kzv525'));
  ok((rc === 1 || rc === 'Кузовок уже копает') && seen.go && seen.tilt && seen.blow && seen.peck && seen.back && minPitch <= -.6 && maxSand >= 12 && F.puffs >= p0 + 3 && F.blows >= b0 + 1 && F.maxDip >= .04 && F.minWet >= .06 && shotB && chron,
    'one swims to the sand, tips head down, blows three jets, pecks and swims back', { rc, seen, minPitch, maxSand, puffs: F.puffs - p0, maxDip: F.maxDip, minWet: F.minWet, chron });
  let settled = false, back = false; const bPrev = F.blows;
  for (let q = 0; q < 16; q++) { await g(() => window.__game.kzvSim(.25)); F = await A(); if (F.drawn.sand === 0) settled = true; if (F.F.every(f => f.st === 'hover') || F.blows > bPrev) back = true; }
  ok(settled && back, 'the sand settles and both circle the coral again', { settled, back, st: F.F.map(f => f.st) });
  const b1 = F.blows; await g(() => window.__game.kzvSim(50)); F = await A();
  ok(F.blows >= b1 + 3 && F.minWet >= .06, 'they dig now and then by themselves', { blows: F.blows - b1 });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.kzvSim(3)); F = await A();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('567 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
