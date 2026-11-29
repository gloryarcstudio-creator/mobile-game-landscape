// v439: an impala herd grazes on the warm land's meadow and now and then bounds away to the other end in huge leaps
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life439', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.imp439);
  await cam([25, 112, 14, .8, .3]); await g(() => window.__game.impSim(4)); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no impalas while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.impSim(1)); F = await R();
  await cam([F.G[F.at][0], F.G[F.at][1], 9, .6, .5]); await g(() => window.__game.impSim(3)); F = await R();
  ok(F.init && F.k > .9 && F.drawn.body === 6 && F.drawn.horns === 1 && F.near >= 3 && F.gap >= 2.5 && F.gap <= 4.5 && F.herd.every(a => a.good && a.dG < 1.2), 'a herd of six impalas grazes on the meadow', F);
  await g(() => window.__game.impHold(true)); await cam([F.herd[0].x, F.herd[0].z, 3.2, .45, .9]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life439-graze.png' }); await g(() => window.__game.impHold(false));
  const mx = (F.G[0][0] + F.G[1][0]) / 2, mz = (F.G[0][1] + F.G[1][1]) / 2; await cam([mx, mz, 8, .5, .5]);
  const at0 = F.at, r0 = F.runs, rs = await g(() => window.__game.impScare()); F = await R();
  ok(rs === 1 && F.st === 'run' && F.runs === r0 + 1 && F.at === 1 - at0, 'one snorts and the herd bolts', { rs, st: F.st, at: F.at });
  let air = 0, maxAir = 0, shot = false, bad = 0;
  for (let q = 0; q < 120 && F.st === 'run'; q++) { await g(() => window.__game.impSim(.1)); F = await R(); const n = F.herd.filter(a => a.air).length; air += n; maxAir = Math.max(maxAir, n); bad += F.herd.filter(a => !a.good && !a.air).length;
    if (!shot && n >= 3) { shot = true; await g(() => window.__game.impHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life439-leap.png' }); await g(() => window.__game.impHold(false)); } }
  ok(F.leaps >= 6 && maxAir >= 2 && F.maxH >= .3 && F.pronks >= 0, 'they bound away in big leaps, some bouncing stiff-legged', { leaps: F.leaps, pronks: F.pronks, maxH: F.maxH, maxAir, shot, dust: F.dust });
  ok(F.st === 'graze' && F.herd.every(a => a.dG < 1.2 && a.good) && bad <= 3, 'they settle at the other end of the meadow', { st: F.st, bad, herd: F.herd });
  const r1 = F.runs; await g(() => window.__game.impSim(60)); F = await R();
  ok(F.runs > r1 && F.herd.every(a => a.good), 'they bolt again on their own now and then', { runs: F.runs - r1, st: F.st, herd: F.herd });
  let pr = F.pronks; for (let q = 0; q < 4 && pr < 1; q++) { await g(() => window.__game.impSim(50)); F = await R(); pr = F.pronks; }
  ok(pr >= 1, 'some leaps are stiff-legged pronks', { pronks: pr, leaps: F.leaps });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.impSim(3)); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('482 записи')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
