// v521: at dusk a sea turtle crawls up the atoll beach beside the hatchling nest, digs a pit, lays her eggs, covers them and goes back to sea
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life521', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.trt521);
  const sim = s => g(s => window.__game.trtSim(s), s);
  const camAt = (x, y, z, p, yaw, dist) => { const off = (y - 1.2) / Math.tan(p); return cam([x - Math.sin(yaw) * off, z - Math.cos(yaw) * off, dist || 9, p, yaw]); };
  const side = N => { const y = 1.2 + N.pos[1] + .1, a = N.a; return camAt(N.pos[0], y, N.pos[2], .4, -a + Math.PI / 2 + .5, 5); };
  const hold = async (name, aim) => { await g(() => window.__game.trtHold(true)); if (aim) await aim(await R()); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life521-' + name + '.png' }); await g(() => window.__game.trtHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await sim(4); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no turtle while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await sim(9); F = await R(); const nc = await g(() => window.__game.trtCome());
  if (F.init) await cam([F.B[0], F.B[1], 12, .8, .3]); await sim(2); F = await R();
  ok(F.init && F.st === 'away' && nc !== 1 && F.drawn.body === 0 && F.e > .2, 'by day the beach spot is ready but no turtle comes', { init: F.init, st: F.st, nc, B: F.B, e: F.e, nest: F.nest });
  await g(() => window.__game.setEve(.45)); await pg.waitForTimeout(800);
  const rc = await g(() => window.__game.trtCome()); let ss = false, sc = false, sp = false, sl = false, sv = false, maxEggs = 0, maxTr = 0;
  for (let q = 0; q < 420 && !((F.st === 'away' || F.st === 'swimOut') && F.lays > 0); q++) { await sim(.4); F = await R(); maxEggs = Math.max(maxEggs, F.eggs); maxTr = Math.max(maxTr, F.tracks);
    if (!ss && F.st === 'swimIn' && F.drawn.body === 1) { ss = true; await hold('swim', side); }
    if (!sc && F.st === 'crawlUp' && F.u < F.e * .5) { sc = true; await hold('crawl', side); }
    if (!sp && F.st === 'pit') { await sim(1.5); sp = true; await hold('pit', side); }
    if (!sl && F.st === 'lay' && F.eggs >= 8) { sl = true; await hold('lay', side); }
    if (!sv && F.st === 'crawlDown' && F.u > F.e * .5) { sv = true; await hold('back', side); } }
  const chron = await g(() => window.__game.chronKeys.includes('trt521'));
  ok(rc === 1 && ss && sc && sp && sl && sv && F.lays >= 1 && maxEggs === 12 && maxTr >= 8 && F.maxOff <= F.e + 1.9 && chron, 'she swims in, crawls up, digs, lays twelve eggs, covers them and goes back to sea', { rc, ss, sc, sp, sl, sv, lays: F.lays, maxEggs, maxTr, maxOff: F.maxOff, minLand: F.minLand, st: F.st, chron });
  F = await R(); ok(F.drawn.patch === 1 && F.drawn.eggs === 0, 'a smoothed patch stays where the eggs are buried', F.drawn);
  await sim(400); F = await R();
  ok(F.visits >= 3 && F.lays >= 3, 'she comes back on later evenings', { visits: F.visits, lays: F.lays, st: F.st });
  await cam([20, 16, 24, .8, 0]); await sim(3); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('563 записи')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
