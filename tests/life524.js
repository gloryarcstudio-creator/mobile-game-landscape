// v524: speckled mousebirds huddle in a row on a warm-land bush top, swap places, and fly in single file to the next bush
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life524', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.msb524);
  const sim = s => g(s => window.__game.msbSim(s), s);
  const camAt = (x, y, z, p, yaw, dist) => { const off = (y - 1.2) / Math.tan(p); return cam([x - Math.sin(yaw) * off, z - Math.cos(yaw) * off, dist || 9, p, yaw]); };
  const hold = async (name, F, f, p) => { await g(() => window.__game.msbHold(true)); if (F) await camAt(F[0], F[1] - .05, F[2], p || .3, Math.atan2(Math.cos(f), Math.sin(f)), 9); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life524-' + name + '.png' }); await g(() => window.__game.msbHold(false)); };
  await cam([24, 108, 14, .8, .3]); await sim(4); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no mousebirds while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await sim(.5); F = await R(); if (F.init) await cam([F.x, F.z, 12, .8, .3]); await sim(1.5); F = await R();
  const dOk = F.dist && F.dist.every(v => v >= 1.2 && v <= 4.5);
  ok(F.init && F.k > .9 && F.bushes.length === 3 && dOk && (F.shrike === null || F.shrike >= 2) && F.drawn.body === 5 && F.drawn.tail === 5 && F.drawn.wings === 0, 'five mousebirds on a trio of warm-land bushes', F);
  let idle = false; for (let q = 0; q < 30 && !idle; q++) { await sim(.5); F = await R(); idle = F.st === 'sit' && F.A.every(A => A.st === 'sit') && F.off < .01; }
  ok(idle && F.gap >= .035 && F.gap <= .09 && F.A.every(A => A.b === F.cur), 'they sit huddled in a row on the bush top', { gap: F.gap, off: F.off, A: F.A.map(A => A.slot) });
  await hold('sit', F.top, F.face);
  const w0 = F.swaps; await sim(10); F = await R();
  ok(F.swaps > w0, 'now and then two neighbours swap places', { swaps: F.swaps - w0 });
  for (let q = 0; q < 30 && !(F.st === 'sit' && F.A.every(A => A.st === 'sit')); q++) { await sim(.5); F = await R(); }
  const c0 = F.cur, f0 = F.flights, l0 = F.landed, rc = await g(() => window.__game.msbFly());
  let shot = false, maxFly = 0, order = [], wings = 0, path = [];
  for (let q = 0; q < 80; q++) { await sim(.1); const s = await R(); const fl = s.A.filter(A => A.st === 'fly'); maxFly = Math.max(maxFly, fl.length); wings = Math.max(wings, s.drawn.wings);
    s.A.forEach((A, i) => { if (A.st === 'fly' && !order.includes(i)) order.push(i); });
    if (!shot && fl.length >= 3) { shot = true; const mid = fl[1]; await hold('fly', [mid.x, mid.y, mid.z], s.face, .8); }
    F = s; if (s.st === 'sit' && q > 3) break; }
  ok(rc === 1 && order.length === 5 && maxFly >= 2 && maxFly <= 5 && wings >= 4 && shot && F.st === 'sit' && F.cur !== c0 && F.flights === f0 + 1 && F.landed >= l0 + 5 && F.maxAlt >= .1,
    'they fly one after another to another bush', { rc, order, maxFly, wings, cur: [c0, F.cur], flights: F.flights - f0, landed: F.landed - l0, maxAlt: F.maxAlt });
  await sim(1.5); F = await R();
  ok(F.A.every(A => A.b === F.cur && A.st === 'sit') && F.off < .03 && F.gap >= .035, 'and huddle up again on the new bush', { off: F.off, gap: F.gap });
  await hold('land', F.top, F.face);
  const chron = await g(() => window.__game.chronKeys.includes('msb524'));
  const f1 = F.flights; await sim(45); F = await R();
  ok(F.flights >= f1 + 2 && chron, 'they move on by themselves; the chronicle notes it', { flights: F.flights - f1, chron });
  await cam([20, 16, 24, .8, 0]); await sim(3); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('566 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
