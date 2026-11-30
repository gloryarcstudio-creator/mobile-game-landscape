// v534: elephant shrews on the warm land dash along their own trails between bushes and sweep fallen leaves off them with their feet
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life534', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.sng534);
  const sim = s => g(s => window.__game.sngSim(s), s);
  const shot = async (name, p, pitch, d) => { await g(() => window.__game.sngHold(true)); await cam([p[0], p[1], d || 9, pitch || .6, .4]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life534-' + name + '.png' }); await g(() => window.__game.sngHold(false)); };
  await cam([30, 112, 14, .8, .3]); await sim(4); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no elephant shrews while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await sim(.5); F = await R(); if (F.init) await cam([F.B[0][0], F.B[0][1], 12, .8, .3]); await sim(1.5); F = await R();
  ok(F.init && F.k > .9 && F.nT >= 1 && F.drawn.body === 2 && F.drawn.trail >= 10 && F.lens.every(l => l >= .55), 'two elephant shrews with trails between bushes', F);
  const d0 = F.dashes; let seen = {}; for (let q = 0; q < 50; q++) { await sim(.5); const s = await R(); s.A.forEach(a => seen[a.st] = (seen[a.st] || 0) + 1); F = s; }
  ok(F.dashes >= d0 + 3 && seen.hide && seen.dash && F.maxOff <= .01 && F.minUp >= 0 && F.maxSp >= 1, 'they hide by the bushes and dash along the trails', { dashes: F.dashes - d0, seen, maxOff: F.maxOff, minUp: F.minUp, maxSp: F.maxSp });
  await shot('trails', F.B[0], .9, 8);
  let rc = 'x'; for (let q = 0; q < 30 && rc !== 1; q++) { rc = await g(() => window.__game.sngSweep()); if (rc !== 1) await sim(.25); }
  const w0 = F.sweeps; let sw = false, shotS = false;
  for (let q = 0; q < 40; q++) { await sim(.1); const s = await R(); const a = s.A.find(a => a.st === 'sweep'); if (a) { sw = true; if (!shotS) { shotS = true; await shot('sweep', [a.x, a.z], .45, 7); } } F = s; if (sw && !a) break; }
  const chron = await g(() => window.__game.chronKeys.includes('sng534'));
  ok(rc === 1 && sw && F.sweeps > w0 && shotS && chron, 'one sweeps a leaf off its trail', { rc, sw, sweeps: F.sweeps - w0, chron });
  const w1 = F.sweeps; await sim(150); F = await R();
  ok(F.sweeps >= w1 + 2 && F.fallen >= 10 && F.leaves <= 8 && F.maxOff <= .01, 'leaves fall and get swept by themselves', { sweeps: F.sweeps - w1, fallen: F.fallen, leaves: F.leaves, freezes: F.freezes });
  await cam([20, 16, 24, .8, 0]); await sim(3); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('576 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
