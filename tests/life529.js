// v529: spiny lobsters march in single file across the atoll lagoon floor from one coral head to another and back
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life529', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const A = () => g(() => window.__game.lng529);
  const shot = async (name, F) => { await g(() => window.__game.lngHold(true)); await cam([F[0], F[1], 9, .95, .4]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life529-' + name + '.png' }); await g(() => window.__game.lngHold(false)); };
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.lngSim(4)); let F = await A();
  ok(!F.init && F.drawn.body === 0, 'no lobsters while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.lngSim(2)); F = await A();
  if (F.init) await cam([F.a[0], F.a[1], 12, .95, .3]); await g(() => window.__game.lngSim(2)); F = await A();
  ok(F.init && F.k === 1 && F.drawn.body === 5 && F.drawn.ant === 10 && F.len >= 1.5 && F.len <= 3.4 && F.dep.every(x => x >= .3 && x <= 1.2), 'five lobsters by a coral in the lagoon', { why: F.why, a: F.a, b: F.b, len: F.len, dep: F.dep, drawn: F.drawn });
  const den = s => s.L.every(l => l.dc[s.side] <= .3);
  ok(F.st === 'rest' && den(F), 'they rest round the first coral', F.L.map(l => l.dc));
  await shot('rest', F.a);
  const m0 = F.marches, rc = await g(() => window.__game.lngGo());
  let seen = {}, line = 0, shotM = false, arrived = false;
  for (let q = 0; q < 140 && !arrived; q++) { await g(() => window.__game.lngSim(.5)); const s = await A(); s.L.forEach(l => seen[l.st] = (seen[l.st] || 0) + 1);
    const nl = s.L.filter(l => l.st === 'line').length; line = Math.max(line, nl);
    if (!shotM && nl >= 4) { shotM = true; const L = s.L.filter(l => l.st === 'line'); await shot('march', [(L[0].x + L[L.length - 1].x) / 2, (L[0].z + L[L.length - 1].z) / 2]); }
    F = s; if (s.st === 'rest' && s.marches > m0) arrived = true; }
  const chron = await g(() => window.__game.chronKeys.includes('lng529'));
  ok((rc === 1 || rc === 'Лангусты уже идут') && arrived && line >= 4 && seen.join && seen.line && seen.out && F.minGap >= .22 && F.maxGap <= .3 && F.minWet >= .1 && F.minUp >= .03 && F.maxUp <= .06 && shotM && chron,
    'they walk in a queue one gap apart along the floor', { rc, arrived, line, seen, minGap: F.minGap, maxGap: F.maxGap, minWet: F.minWet, up: [F.minUp, F.maxUp], chron });
  await g(() => window.__game.lngSim(3)); F = await A();
  ok(F.side === 1 && F.st === 'rest' && den(F), 'they settle round the other coral', { side: F.side, dc: F.L.map(l => l.dc) });
  await shot('there', F.b);
  const m1 = F.marches; await g(() => window.__game.lngSim(80)); F = await A();
  ok(F.marches >= m1 + 1 && F.arr >= 2 && F.minGap >= .22, 'they march back by themselves', { marches: F.marches - m1, arr: F.arr, side: F.side, minGap: F.minGap });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.lngSim(3)); F = await A();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('571 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
