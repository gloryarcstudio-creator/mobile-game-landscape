// v539: a sea hare grazes an algae patch on the atoll lagoon floor; a wrasse nips it, it inks and flaps away
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life539', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const A = () => g(() => window.__game.apl539);
  const shot = async (name, F, p, d, y) => { await g(() => window.__game.aplHold(true)); await cam([F[0], F[1], d || 3, p || 1.1, y === undefined ? .4 : y]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life539-' + name + '.png' }); await g(() => window.__game.aplHold(false)); };
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.aplSim(4)); let F = await A();
  ok(!F.init && F.drawn.body === 0, 'no sea hare while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.aplSim(2)); F = await A();
  if (F.init) await cam([F.x, F.z, 8, 1, .3]); await g(() => window.__game.aplSim(2)); F = await A();
  ok(F.init && F.k === 1 && F.drawn.body === 1 && F.drawn.flaps === 2 && F.drawn.algae === 7 && F.dep >= .22 && F.dep <= .9, 'a sea hare by its algae patch', F);
  let a0 = F.a; await g(() => window.__game.aplSim(8)); F = await A();
  ok(F.st === 'crawl' && F.a - a0 > .3 && F.maxFloat < .01 && F.minWet >= .05, 'it crawls round the patch on the floor', { da: F.a - a0, maxFloat: F.maxFloat, minWet: F.minWet });
  await shot('crawl', [F.hx, F.hz]); await shot('crawl2', [F.hx, F.hz], .55, 2.2);
  let rc = 'x'; for (let q = 0; q < 30 && rc !== 1; q++) { rc = await g(() => window.__game.aplPoke()); if (rc !== 1) await g(() => window.__game.aplSim(.5)); }
  const i0 = F.inks; let seen = {}, fishSeen = {}, shotN = false, shotI = false;
  for (let q = 0; q < 300; q++) { await g(() => window.__game.aplSim(.05)); const s = await A(); seen[s.st] = (seen[s.st] || 0) + 1; fishSeen[s.fish] = (fishSeen[s.fish] || 0) + 1;
    if (!shotN && s.fish === 'in' && s.drawn.fish === 1) { const fx = await g(() => 0); shotN = true; await shot('fish', [s.hx, s.hz], .7, 3); }
    if (!shotI && s.st === 'swim' && s.drawn.ink >= 10 && s.lift > .06) { shotI = true; await shot('ink', [s.hx, s.hz], .6, 2.6); await shot('ink2', [s.hx, s.hz], 1.2, 3.2); }
    F = s; if (seen.swim && s.st === 'crawl' && s.fish === 'off') break; }
  const chron = await g(() => window.__game.chronKeys.includes('apl539'));
  ok(rc === 1 && fishSeen.in && fishSeen.nip && fishSeen.away && seen.swim && F.st === 'crawl' && F.inks === i0 + 1 && F.maxPuffs >= 10 && F.maxLift >= .08 && F.minWet >= .05 && chron && shotI,
    'a wrasse nips it, it inks and flaps away, then settles', { rc, seen, fishSeen, inks: F.inks - i0, maxPuffs: F.maxPuffs, maxLift: F.maxLift, minWet: F.minWet, chron, shotN, shotI });
  const k1 = F.pokes; await g(() => window.__game.aplSim(70)); F = await A();
  ok(F.pokes >= k1 + 2 && F.minWet >= .05 && F.maxFloat < .01, 'it gets nipped now and then', { pokes: F.pokes - k1, minWet: F.minWet });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.aplSim(3)); F = await A();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('581 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
