// v508: remoras cling to the hammerheads at the surface, let go when the school turns, swim alongside and stick back on
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life508', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.rmr508);
  const atShark = (F, i) => { const A = F.sharks[i], p = .55, yaw = -A[3] + 1.2, y = .93, off = (y - 1.2) / Math.tan(p); return cam([A[0] - Math.sin(yaw) * off, A[2] - Math.cos(yaw) * off, 9, p, yaw]); };
  const hold = async (name, i) => { await g(() => window.__game.rmrHold(true)); await atShark(await R(), i); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life508-' + name + '.png' }); await g(() => window.__game.rmrHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await g(() => window.__game.rmrSim(4)); let F = await R();
  ok(!F.init && F.drawn === 0, 'no remoras while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.rmrSim(1)); F = await R();
  await cam([F.sharks[0][0], F.sharks[0][2], 12, .9, .3]); await g(() => window.__game.rmrSim(1)); F = await R();
  for (let q = 0; q < 60 && !(F.hmrSt === 'swim' && F.F.every(s => s === 'ride')); q++) { await g(() => window.__game.rmrSim(.5)); F = await R(); }
  const onSharks = F.P.every((p, i) => { const A = F.sharks[F.si[i]]; return Math.hypot(p[0] - A[0], p[2] - A[2]) < .45 && p[1] > -.1 && p[1] < .05; });
  ok(F.init && F.k > .9 && F.drawn === 4 && F.F.every(s => s === 'ride') && F.si.every(i => i % 2 === 0) && onSharks, 'four remoras cling to the sharks swimming at the surface', F);
  await hold('ride', 0);
  const l0 = F.lets, b0 = F.backs, rc = await g(() => window.__game.rmrLoose()); F = await R(); let sf = false;
  for (let q = 0; q < 200 && !(F.backs >= b0 + 4 && F.F.every(s => s === 'ride')); q++) { await g(() => window.__game.rmrSim(.05)); F = await R();
    if (!sf && F.F.every(s => s === 'free')) { sf = true; await hold('free', 0); } }
  const chron = await g(() => window.__game.chronKeys.includes('rmr508'));
  ok(rc === 1 && sf && F.lets === l0 + 4 && F.backs >= b0 + 4 && F.F.every(s => s === 'ride') && chron, 'when the school turns they let go, swim alongside and stick back on', { rc, sf, lets: F.lets, backs: F.backs, F: F.F, chron });
  await hold('back', 0);
  await g(() => window.__game.rmrSim(150)); F = await R();
  ok(F.hmrTurns >= 8 && F.lets >= 30 && F.backs >= F.lets - 4 && F.maxSep <= .45 && F.drawn === 4, 'they keep riding the school', { turns: F.hmrTurns, lets: F.lets, backs: F.backs, maxSep: F.maxSep });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.rmrSim(3)); F = await R();
  ok(F.drawn === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('551 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
