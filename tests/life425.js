// v425: a herd of zebras grazes on the warm land's meadow, one rolls in the dust, the herd gallops off
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life425', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const Z = () => g(() => window.__game.zbr425);
  await cam([34, 110, 16, .8, .3]); await g(() => window.__game.zbrSim(4)); let F = await Z();
  ok(!F.init && F.body === 0, 'no zebras while the warm land is under clouds', { init: F.init, body: F.body });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.zbrSim(1)); F = await Z();
  await cam([F.A[0], F.A[1], 12, .7, .4]); await g(() => window.__game.zbrSim(2)); F = await Z();
  ok(F.init && F.k > .9 && F.body === 5 && F.legs === 20 && F.zs.every(z => z.good), 'five zebras on the meadow', { A: F.A, B: F.B, sites: F.sites, zs: F.zs.map(z => [z.x, z.z, z.st]) });
  let bad = 0, moved = 0, grazeLow = 0, p = F.zs.map(z => [z.x, z.z]);
  for (let q = 0; q < 24; q++) { await g(() => window.__game.zbrSim(1)); const s = await Z(); s.zs.forEach((z, i) => { if (!z.good) bad++; moved += Math.hypot(z.x - p[i][0], z.z - p[i][1]); if (z.st === 'graze' && z.hd < -1.2 && z.mz < .14) grazeLow++; }); p = s.zs.map(z => [z.x, z.z]); }
  F = await Z();
  ok(bad === 0 && moved > 1 && grazeLow > 10 && F.zs.every(z => Math.hypot(z.x - F.A[0], z.z - F.A[1]) < 2.2), 'they graze with heads down and stroll about', { bad, moved, grazeLow, mz: F.zs.map(z => z.mz) });
  await g(() => window.__game.zbrHold(true)); await pg.waitForTimeout(1000); await pg.screenshot({ path: SP + 'life425-herd.png' });
  const rr = await g(() => { const G = window.__game; G.zbrHold(false); const r = G.zbrRoll(); G.zbrSim(2.6); G.zbrHold(true); return r; }); F = await Z();
  const R = F.zs.find(z => z.st === 'roll');
  ok(rr === 1 && R && R.r > 1.3 && F.dust > 3, 'one lies down and rolls in the dust', { rr, roller: R, dust: F.dust });
  if (R) { await cam([R.x, R.z, 9, .6, Math.PI / 2]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life425-roll.png' }); }
  await g(() => { const G = window.__game; G.zbrHold(false); G.zbrSim(4.5); }); F = await Z();
  ok(F.zs.every(z => z.st !== 'roll' && z.r === 0), 'and gets back up', F.zs.map(z => [z.st, z.r]));
  const at0 = F.at, ru = await g(() => window.__game.zbrRun()); await g(() => window.__game.zbrSim(1)); F = await Z();
  ok(ru === 1 && F.mode === 'run' && F.at !== at0 && F.zs.filter(z => z.st === 'run').length >= 3, 'the herd bolts off at a gallop', { ru, mode: F.mode, at: F.at, st: F.zs.map(z => z.st) });
  await cam([(F.A[0] + F.B[0]) / 2, (F.A[1] + F.B[1]) / 2, 11, .55, .5]); await g(() => window.__game.zbrHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life425-run.png' }); await g(() => window.__game.zbrHold(false));
  bad = 0; for (let q = 0; q < 12 && F.mode === 'run'; q++) { await g(() => window.__game.zbrSim(1)); F = await Z(); F.zs.forEach(z => { if (!z.good) bad++; }); }
  const C = F.at === 'A' ? F.A : F.B;
  ok(F.mode === 'calm' && bad === 0 && F.zs.every(z => Math.hypot(z.x - C[0], z.z - C[1]) < 1.8), 'and settles at the other end of the meadow', { mode: F.mode, bad, C, zs: F.zs.map(z => [z.x, z.z]) });
  const r0 = F.rolls, n0 = F.runs; await g(() => window.__game.zbrSim(120)); F = await Z();
  ok(F.rolls > r0 && F.runs > n0, 'rolls and gallops come by themselves', { rolls: F.rolls - r0, runs: F.runs - n0 });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.zbrSim(3)); F = await Z();
  ok(F.body === 0 && F.k === 0, 'gone when the view is in the north', { body: F.body, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('468 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
