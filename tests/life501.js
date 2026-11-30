// v501: a drongo perches by the meerkats, hawks insects, and with a false alarm call sends them into their burrows to steal a grub
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life501', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.drg501);
  const hold = async (name) => { await g(() => window.__game.drgHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life501-' + name + '.png' }); await g(() => window.__game.drgHold(false)); };
  await cam([30, 112, 16, .8, .3]); await g(() => window.__game.drgSim(3)); let F = await R();
  ok(!F.init && F.drawn.bird === 0, 'no drongo while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.drgSim(1)); F = await R();
  await cam([F.x, F.z, 11, .8, .3]); await g(() => window.__game.drgSim(2)); F = await R();
  ok(F.init && F.k > .9 && F.drawn.bird === 1 && F.drawn.perch === 1 && F.mD >= .95 && F.mD <= 1.45 && F.bD >= .6, 'a drongo sits on a dead stick by the meerkat burrows', F);
  await cam([F.x, F.z, 9, .45, .3]); await g(() => window.__game.drgSim(.3)); await hold('perch');
  let ss = false; for (let q = 0; q < 200 && !ss; q++) { await g(() => window.__game.drgSim(.05)); F = await R(); if (F.st === 'sally') { await g(() => window.__game.drgSim(.4)); ss = true; await hold('sally'); } }
  for (let q = 0; q < 60 && F.st !== 'perch'; q++) { await g(() => window.__game.drgSim(.1)); F = await R(); }
  const a0 = F.srkAlarms, s0 = F.steals; let rc = '';
  for (let q = 0; q < 120 && rc !== 1; q++) { rc = await g(() => window.__game.drgTrick()); if (rc !== 1) { await g(() => window.__game.drgSim(.25)); } }
  await cam([F.x, F.z, 9, .6, .3]); let sp = false, se = false;
  for (let q = 0; q < 200 && !(F.st === 'perch' && F.steals > s0); q++) { await g(() => window.__game.drgSim(.05)); F = await R();
    if (!sp && F.st === 'pick') { sp = true; await hold('pick'); }
    if (!se && F.st === 'eat') { await g(() => window.__game.drgSim(.3)); se = true; await hold('eat'); } }
  const chron = await g(() => window.__game.chronKeys.includes('drg501'));
  ok(rc === 1 && F.srkAlarms === a0 + 1 && sp && se && F.steals === s0 + 1 && chron, 'a false alarm sends the meerkats underground and the drongo steals the grub', { rc, alarms: F.srkAlarms, sp, se, steals: F.steals, meerkats: F.meerkats, chron });
  await g(() => window.__game.drgSim(150)); F = await R();
  ok(F.tricks >= 4 && F.steals >= F.tricks - 1 && F.sallies >= 12 && F.maxR <= 2.3, 'it keeps hawking insects and tricking the meerkats', { tricks: F.tricks, steals: F.steals, sallies: F.sallies, snaps: F.snaps, maxR: F.maxR, alarms: F.srkAlarms });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.drgSim(3)); F = await R();
  ok(F.drawn.bird === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('544 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
