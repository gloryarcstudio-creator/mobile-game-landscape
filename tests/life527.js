// v527: a monk seal sleeps on the atoll beach, flicks sand onto its back, humps down to the sea, swims and hauls out again
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life527', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.mns527);
  const sim = s => g(s => window.__game.mnsSim(s), s);
  const shot = async (name, F) => { await g(() => window.__game.mnsHold(true)); await cam([F.x, F.z, 9, .55, F.a + Math.PI / 2 + .5]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life527-' + name + '.png' }); await g(() => window.__game.mnsHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await sim(4); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no seal while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await sim(2); F = await R(); if (F.init) await cam([F.B[0], F.B[1], 12, .8, .3]); await sim(2); F = await R();
  ok(F.init && F.k > .9 && F.ground && F.e >= .3 && F.e <= 1.8 && F.cr >= .15 && F.nest >= 1.29 && F.nest <= 4.01 && (F.turtle === null || F.turtle >= 1) && F.drawn.body === 1 && F.drawn.fl === 2, 'a monk seal on the turtle beach', F);
  for (let q = 0; q < 40 && F.st !== 'rest'; q++) { await sim(.5); F = await R(); }
  const f0 = F.flicks; let sand = 0, roll = 0; for (let q = 0; q < 24; q++) { await sim(.25); const s = await R(); sand = Math.max(sand, s.drawn.sand); if (s.st === 'rest') roll = Math.max(roll, s.roll); F = s; if (s.st !== 'rest') break; }
  ok(F.flicks > f0 && sand >= 4 && roll >= .55 && F.offB < .05 && F.maxDry >= .02, 'it sleeps on its side and flicks sand onto its back', { flicks: F.flicks - f0, sand, roll, offB: F.offB, maxDry: F.maxDry });
  await shot('rest', F);
  for (let q = 0; q < 40 && F.st !== 'rest'; q++) { await sim(.5); F = await R(); }
  const rc = await g(() => window.__game.mnsGo()); const seen = {}; let lag = 0, maxU = 0, sw = false, sh = false, dryInSwim = 0;
  for (let q = 0; q < 160; q++) { await sim(.25); const s = await R(); seen[s.st] = (seen[s.st] || 0) + 1; if (s.lagoon) lag++; maxU = Math.max(maxU, s.u);
    if (s.st === 'swim' && s.y >= s.water) dryInSwim++;
    if (!sh && s.st === 'hump' && s.u > .2) { sh = true; await shot('hump', s); }
    if (!sw && s.st === 'swim' && seen.swim > 12) { sw = true; await shot('swim', s); }
    F = s; if (s.st === 'rest' && q > 5) break; }
  ok(rc === 1 && ['turn', 'hump', 'swim', 'home', 'back', 'settle'].every(k => seen[k]) && lag === 0 && dryInSwim === 0 && maxU >= F.e + .5 && F.st === 'rest' && F.offB < .05 && F.roll >= .55 && sh && sw,
    'it rolls over, humps to the sea, swims and comes back to its spot', { rc, seen, lag, dryInSwim, maxU, e: F.e, st: F.st, offB: F.offB, roll: F.roll, minWet: F.minWet });
  const s0 = F.swims; await sim(80); F = await R();
  ok(F.swims >= s0 + 2, 'it goes for a swim now and then by itself', { swims: F.swims - s0 });
  const chron = await g(() => window.__game.chronKeys.includes('mns527'));
  ok(chron, 'the chronicle notes the sand flick', { chron });
  await cam([20, 16, 24, .8, 0]); await sim(3); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('569 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
