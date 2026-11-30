// v528: a lilac-breasted roller on a warm-land bush drops into the grass for insects and tumbles down from a high display flight
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life528', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.rks528);
  const sim = s => g(s => window.__game.rksSim(s), s);
  const camAt = (x, y, z, p, yaw, dist) => { const off = (y - 1.2) / Math.tan(p); return cam([x - Math.sin(yaw) * off, z - Math.cos(yaw) * off, dist || 9, p, yaw]); };
  const hold = async (name, b, p) => { await g(() => window.__game.rksHold(true)); await camAt(b[0], b[1] - .05, b[2], p || .35, .3, 9); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life528-' + name + '.png' }); await g(() => window.__game.rksHold(false)); };
  await cam([30, 112, 14, .8, .3]); await sim(4); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no roller while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await sim(.5); F = await R(); if (F.init) await cam([F.x, F.z, 12, .8, .3]); await sim(1.5); F = await R();
  ok(F.init && F.k > .9 && F.nP >= 8 && F.drawn.body === 1 && F.drawn.tail === 1 && (F.shrike === null || F.shrike >= 2.5) && (F.msb === null || F.msb >= 2), 'a roller sits on a warm-land bush', F);
  for (let q = 0; q < 40 && F.st !== 'perch'; q++) { await sim(.25); F = await R(); }
  await hold('perch', F.top);
  const d0 = F.drops; let down = false, peck = false; for (let q = 0; q < 120; q++) { await sim(.1); const s = await R(); if (s.st === 'down') down = true; if (s.st === 'peck') peck = true; F = s; if (s.drops > d0 && s.st === 'perch' && peck) break; }
  ok(down && peck && F.st === 'perch' && F.minUp >= -.02, 'it drops into the grass, pecks and flies back to its perch', { down, peck, st: F.st, minUp: F.minUp });
  for (let q = 0; q < 40 && F.st !== 'perch'; q++) { await sim(.25); F = await R(); }
  const rc = await g(() => window.__game.rksShow()); const seen = {}; let sc = false, stb = false, wings = 0, maxRoll = 0;
  for (let q = 0; q < 80; q++) { await sim(.1); const s = await R(); seen[s.st] = (seen[s.st] || 0) + 1; wings = Math.max(wings, s.drawn.wings); maxRoll = Math.max(maxRoll, Math.abs(s.roll));
    if (!sc && s.st === 'climb' && s.b[1] - s.top[1] > 1) { sc = true; await hold('climb', s.b, .25); }
    if (!stb && s.st === 'tumble' && Math.abs(s.roll) > .8) { stb = true; await hold('tumble', s.b, .3); }
    F = s; if (s.st === 'perch' && q > 5) break; }
  const chron = await g(() => window.__game.chronKeys.includes('rks528'));
  ok(rc === 1 && seen.climb && seen.tumble && seen.land && F.st === 'perch' && F.maxAlt >= 1.5 && F.maxRoll >= 1.1 && wings === 2 && sc && stb && chron, 'it climbs high and tumbles down rocking side to side', { rc, seen, maxAlt: F.maxAlt, maxRoll: F.maxRoll, wings, sc, stb, chron });
  const s0 = F.shows, dd = F.drops; await sim(70); F = await R();
  ok(F.shows >= s0 + 2 && F.drops >= dd + 3 && F.minUp >= -.02, 'it hunts and displays by itself', { shows: F.shows - s0, drops: F.drops - dd, minUp: F.minUp });
  await cam([20, 16, 24, .8, 0]); await sim(3); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('570 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
