// v533: a trumpetfish shadows a parrotfish in the atoll lagoon, hiding over its back, and darts out at small fish by the corals
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life533', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const A = () => g(() => window.__game.trb533);
  const sim = s => g(s => window.__game.trbSim(s), s);
  const shot = async (name, F, p, d) => { await g(() => window.__game.trbHold(true)); await cam([F[0], F[1], d || 9, p || .95, .4]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life533-' + name + '.png' }); await g(() => window.__game.trbHold(false)); };
  await cam([61.7, 116.1, 14, .9, .3]); await sim(4); let F = await A();
  ok(!F.on && F.drawn.body === 0, 'no trumpetfish while the atoll is under clouds', { on: F.on, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await sim(1); F = await A(); await cam([F.host[0], F.host[2], 12, .95, .3]); await sim(3); F = await A();
  ok(F.on && F.k === 1 && F.drawn.body === 1 && F.drawn.tail === 1, 'a trumpetfish with the parrotfish', F);
  let far = 0, wet = 9; for (let q = 0; q < 20; q++) { await sim(.5); const s = await A(); if (s.st === 'ride') { far = Math.max(far, s.dHost); } wet = Math.min(wet, s.minWet); await cam([s.host[0], s.host[2], 12, .95, .3]); F = s; }
  ok(far <= .2 && wet >= .04 && F.maxRide <= .3, 'it rides over the parrotfish', { far, wet, maxRide: F.maxRide, hostSt: F.hostSt });
  await shot('ride', [F.host[0], F.host[2]]); await shot('ride2', [F.host[0], F.host[2]], .45, 7);
  let rc = 'x'; for (let q = 0; q < 40 && rc !== 1; q++) { rc = await g(() => window.__game.trbStrike()); if (rc !== 1) await sim(.5); }
  F = await A(); const e0 = F.eats + F.misses - (F.st === 'ride' ? 0 : 0); let seen = {}, shotS = false, prey = false;
  for (let q = 0; q < 80; q++) { await sim(.1); const s = await A(); seen[s.st] = (seen[s.st] || 0) + 1; if (s.drawn.prey) prey = true; if (!shotS && (s.st === 'strike' || s.st === 'snap') && s.drawn.prey) { shotS = true; await shot('strike', [s.x, s.z]); } F = s; if (s.st === 'ride' && (seen.back || 0) > 0) break; }
  const chron = await g(() => window.__game.chronKeys.includes('trb533'));
  ok(rc === 1 && prey && seen.snap && seen.back && F.st === 'ride' && F.eats + F.misses >= 1 && shotS && chron, 'it darts at a little fish and comes back', { rc, seen, prey, eats: F.eats, misses: F.misses, chron });
  const s1 = F.strikes; await sim(150); F = await A();
  ok(F.strikes >= s1 + 1 && F.minWet >= .04, 'it strikes now and then by itself', { strikes: F.strikes - s1, eats: F.eats, misses: F.misses });
  await cam([20, 16, 24, .8, 0]); await sim(3); F = await A();
  ok(F.drawn.body === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('575 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
