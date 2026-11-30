// v540: a pack of wild dogs rests on the land 7 meadow; they rise, greet each other twittering and run a lap together
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life540', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const A = () => g(() => window.__game.lcn540);
  const shot = async (name, F, p, d, y) => { await g(() => window.__game.lcnHold(true)); await cam([F[0], F[1], d || 6, p || .6, y === undefined ? .4 : y]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life540-' + name + '.png' }); await g(() => window.__game.lcnHold(false)); };
  await cam([30, 112, 14, .9, .3]); await g(() => window.__game.lcnSim(4)); let F = await A();
  ok(!F.init && F.drawn.body === 0, 'no wild dogs while land 7 is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.lcnSim(9)); F = await A();
  if (F.init) await cam([F.x, F.z, 12, .8, .3]); await g(() => window.__game.lcnSim(2)); F = await A();
  ok(F.init && F.k === 1 && F.drawn.body === 5 && F.drawn.legs === 20 && F.st === 'rest' && F.D.every(d => d.lie > .9) && F.off === 0, 'a pack of five lies on the meadow', F);
  await shot('rest', [F.x, F.z]); await shot('rest2', [F.x, F.z], .3, 4, 1.9);
  let rc = 'x'; for (let q = 0; q < 30 && rc !== 1; q++) { rc = await g(() => window.__game.lcnRally()); if (rc !== 1) await g(() => window.__game.lcnSim(.5)); }
  const t0 = F.tw, l0 = F.laps; let seen = {}, shotG = false, shotR = false, minTail = 0;
  for (let q = 0; q < 400; q++) { await g(() => window.__game.lcnSim(.05)); const s = await A(); seen[s.st] = (seen[s.st] || 0) + 1; minTail = Math.min(minTail, ...s.D.map(d => d.tail));
    if (!shotG && s.st === 'greet' && seen.greet > 8) { shotG = true; await shot('greet', [s.x, s.z], .45, 3.5); }
    if (!shotR && s.st === 'run' && s.D.every(d => d.run > 1.5)) { shotR = true; await shot('run', [s.x, s.z], .7, 6); } F = s; if (s.st === 'rest' && seen.back) break; }
  await g(() => window.__game.lcnSim(1.5)); { const s = await A(); F.D = s.D; }
  const chron = await g(() => window.__game.chronKeys.includes('lcn540'));
  ok(rc === 1 && seen.up && seen.greet && seen.run && seen.back && F.st === 'rest' && F.tw >= t0 + 6 && F.laps >= l0 + 5 && minTail <= -1.6 && F.off === 0 && F.D.every(d => d.lie > .9) && chron && shotG && shotR,
    'they rise, greet twittering, run a lap and lie down again', { rc, shotG, shotR, lie: F.D.map(d => d.lie), seen, tw: F.tw - t0, laps: F.laps - l0, minTail, off: F.off, chron });
  const r1 = F.rallies; await g(() => window.__game.lcnSim(90)); F = await A();
  ok(F.rallies >= r1 + 2 && F.off === 0, 'they rally now and then by themselves', { rallies: F.rallies - r1, off: F.off });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.lcnSim(3)); F = await A();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('582 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
