// v511: a pair of ostriches grazes with the zebras, gallops along when the herd runs, and the male dances for the female
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life511', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.ost511);
  const sim = s => g(s => window.__game.ostSim(s), s);
  const camAt = (x, y, z, p, yaw) => { const off = (y - 1.2) / Math.tan(p); return cam([x - Math.sin(yaw) * off, z - Math.cos(yaw) * off, 9, p, yaw]); };
  const side = F => camAt(F.A[0].x, 1.6, F.A[0].z, .35, .4);
  const hold = async (name, aim) => { await g(() => window.__game.ostHold(true)); if (aim) await aim(await R()); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life511-' + name + '.png' }); await g(() => window.__game.ostHold(false)); };
  await cam([20, 112, 14, .9, .3]); await sim(4); let F = await R();
  ok(!F.init && F.drawn[0] === 0, 'no ostriches while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await sim(1); F = await R(); if (F.A.length) await cam([F.A[0].x, F.A[0].z, 12, .9, .3]); await sim(1); F = await R();
  const dC = O => Math.hypot(O.x - F.C[0], O.z - F.C[1]);
  ok(F.init && F.k > .9 && F.drawn.every(n => n === 6) && F.A.every(O => dC(O) >= .7 && dC(O) <= 2.2) && F.off === 0, 'a pair of ostriches grazes beside the zebras', F);
  await side(F); await sim(.2); await hold('graze', side);
  for (let q = 0; q < 80 && F.zbr !== 'calm'; q++) { await sim(.2); F = await R(); }
  let rc = 0; for (let q = 0; q < 40 && rc !== 1; q++) { rc = await g(() => window.__game.ostDance()); if (rc !== 1) await sim(.5); } F = await R(); let sd = false;
  for (let q = 0; q < 120 && !sd; q++) { await sim(.05); F = await R(); if (F.A[0].st === 'dance' && Math.abs(F.A[0].spL - F.A[0].spR) > .8) { sd = true; await hold('dance', side); } }
  for (let q = 0; q < 200 && F.A[0].st !== 'graze' && F.A[0].st !== 'look' && F.A[0].st !== 'walk'; q++) { await sim(.1); F = await R(); }
  const chron = await g(() => window.__game.chronKeys.includes('ost511'));
  ok(rc === 1 && sd && F.dances >= 1 && F.A[0].drop === 0 && chron, 'the male sits, sways his open wings and gets up again', { rc, sd, dances: F.dances, A: F.A, chron });
  const r0 = F.runs, a0 = F.ahead, zr = await g(() => window.__game.zbrRun()); let sr = false;
  for (let q = 0; q < 200 && !(F.st === 'calm' && F.runs > r0 && F.zbr === 'calm'); q++) { await sim(.05); F = await R(); if (!sr && F.A.every(O => O.st === 'run')) { await sim(.6); sr = true; await hold('run', async N => { await cam([(N.A[0].x + N.A[1].x) / 2, (N.A[0].z + N.A[1].z) / 2, 11, .7, .3]); }); } }
  ok(zr === 1 && sr && F.runs === r0 + 1 && F.ahead === a0 + 1 && F.st === 'calm', 'when the zebras gallop off the ostriches run along and get there first', { zr, sr, runs: F.runs, ahead: F.ahead, st: F.st, A: F.A });
  await side(F); await hold('after', side);
  await sim(200); F = await R();
  ok(F.dances >= 4 && F.runs >= r0 + 2 && F.grazes >= 15 && F.walks >= 8 && F.minZ >= .2 && F.maxFar <= 2.6 && F.off === 0, 'they keep grazing, running with the herd and dancing', { dances: F.dances, runs: F.runs, ahead: F.ahead, grazes: F.grazes, looks: F.looks, walks: F.walks, minZ: F.minZ, maxFar: F.maxFar, off: F.off });
  await cam([20, 16, 24, .8, 0]); await sim(3); F = await R();
  ok(F.drawn.every(n => n === 0) && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('554 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
