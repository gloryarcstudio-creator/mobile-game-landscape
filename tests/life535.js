// v535: a sea cucumber crawls over the atoll lagoon sand leaving sand casts, and a pearlfish lodger slips out of it and back in
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life535', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const A = () => g(() => window.__game.glt535);
  const sim = s => g(s => window.__game.gltSim(s), s);
  const shot = async (name, F, p, d) => { await g(() => window.__game.gltHold(true)); await cam([F[0], F[1], d || 9, p || .95, .4]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life535-' + name + '.png' }); await g(() => window.__game.gltHold(false)); };
  await cam([61.7, 116.1, 14, .9, .3]); await sim(4); let F = await A();
  ok(!F.init && F.drawn.body === 0, 'no sea cucumber while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await sim(2); F = await A(); if (F.init) await cam([F.x, F.z, 12, .95, .3]); await sim(2); F = await A();
  ok(F.init && F.k === 1 && F.drawn.body === 1 && F.fish.st === 'in' && F.drawn.fish === 0 && F.dep >= .22, 'a sea cucumber on the lagoon floor', F);
  const s0 = F.s, c0 = F.casts; await sim(20); F = await A();
  ok(Math.abs(F.s - s0) > .3 && F.casts >= c0 + 2 && F.drawn.casts >= 2, 'it crawls and leaves sand casts', { ds: F.s - s0, casts: F.casts - c0 });
  await shot('crawl', [F.x, F.z], .95, 7);
  const o0 = F.outs, i0 = F.ins; let rc = 'x'; for (let q = 0; q < 20 && rc !== 1; q++) { rc = await g(() => window.__game.gltOut()); if (rc !== 1) await sim(.5); }
  let seen = {}, shotS = false, maxD = 0;
  for (let q = 0; q < 100; q++) { await sim(.2); const s = await A(); seen[s.fish.st] = (seen[s.fish.st] || 0) + 1; maxD = Math.max(maxD, s.fish.d); if (!shotS && s.fish.st === 'swim') { shotS = true; await shot('swim', [s.x, s.z], .7, 6); } F = s; if (s.fish.st === 'in' && seen.enter) break; }
  const chron = await g(() => window.__game.chronKeys.includes('glt535'));
  ok(rc === 1 && seen.out && seen.swim && seen.home && seen.enter && F.fish.st === 'in' && F.drawn.fish === 0 && F.ins >= i0 + 1 && maxD <= .35 && chron, 'the pearlfish slips out, swims round and backs in', { rc, seen, maxD, ins: F.ins - i0, chron });
  const o1 = F.outs, t1 = F.turns; await sim(150); F = await A();
  ok(F.outs >= o1 + 3 && F.turns >= t1 + 1 && F.nC <= 8 && F.minWet >= .1, 'it goes out by itself and the cucumber turns round at the ends', { outs: F.outs - o1, turns: F.turns - t1, nC: F.nC, minWet: F.minWet });
  await cam([20, 16, 24, .8, 0]); await sim(3); F = await A();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('577 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
