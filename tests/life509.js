// v509: a Nile monitor basks by the mongoose mound, waddles over to dig into it, the mongooses hide, and it hisses and leaves
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life509', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.vrn509);
  const aim = F => { const x = (F.x + F.mng[0]) / 2, z = (F.z + F.mng[1]) / 2, p = .5, yaw = -F.h + 1.571, off = (F.y + .15 - 1.2) / Math.tan(p); return cam([x - Math.sin(yaw) * off, z - Math.cos(yaw) * off, 9, p, yaw]); };
  const hold = async (name) => { await g(() => window.__game.vrnHold(true)); await aim(await R()); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life509-' + name + '.png' }); await g(() => window.__game.vrnHold(false)); };
  await cam([20, 112, 14, .9, .3]); await g(() => window.__game.vrnSim(4)); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no monitor while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  for (let q = 0; q < 6 && !F.init; q++) { await g(() => window.__game.vrnSim(2)); F = await R(); }
  if (F.init) await cam([F.mng[0], F.mng[1], 12, .9, .3]); await g(() => window.__game.vrnSim(1)); F = await R();
  ok(F.init && F.k > .9 && F.st === 'bask' && F.drawn.body === 1 && F.drawn.legs === 4 && Math.hypot(F.x - F.mng[0], F.z - F.mng[1]) >= 1.5, 'a Nile monitor basks near the mongoose mound', F);
  await hold('bask');
  for (let q = 0; q < 80 && F.mngSt !== 'forage'; q++) { await g(() => window.__game.vrnSim(.5)); F = await R(); }
  const a0 = F.mngAlarms, rc = await g(() => window.__game.vrnCome()); F = await R(); let sa = false, sd = false, sh = false;
  for (let q = 0; q < 600 && !(F.st === 'bask' && F.backs >= 1); q++) { await g(() => window.__game.vrnSim(.1)); F = await R();
    if (!sa && F.mngSt === 'alarm') { sa = true; await hold('alarm'); }
    if (!sd && F.st === 'dig' && F.drawn.dirt >= 3) { sd = true; await hold('dig'); }
    if (!sh && F.st === 'hiss') { await g(() => window.__game.vrnSim(.3)); sh = true; await hold('hiss'); } }
  const chron = await g(() => window.__game.chronKeys.includes('vrn509'));
  ok(rc === 1 && sa && sd && sh && F.mngAlarms > a0 && F.alarms >= 1 && F.digs === 1 && F.hisses === 1 && F.st === 'bask' && chron, 'it digs into the mound, the mongooses hide, then it hisses and goes back', { rc, sa, sd, sh, alarms: F.alarms, mngAlarms: F.mngAlarms, digs: F.digs, hisses: F.hisses, st: F.st, chron });
  await g(() => window.__game.vrnSim(150)); F = await R();
  ok(F.visits >= 3 && F.digs >= 3 && F.hisses >= 3 && F.backs >= 3 && F.minMound >= .6 && F.maxGap <= .03 && F.off === 0, 'it keeps coming back to dig', { visits: F.visits, digs: F.digs, hisses: F.hisses, backs: F.backs, alarms: F.alarms, minMound: F.minMound, maxGap: F.maxGap, off: F.off });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.vrnSim(3)); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('552 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
