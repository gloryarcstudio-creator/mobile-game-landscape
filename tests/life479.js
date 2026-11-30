// v479: dwarf mongooses forage around an old termite mound, a guard stands on top, and at its alarm they all dive into the holes
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life479', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.mng479);
  const hold = async (name) => { await g(() => window.__game.mngHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life479-' + name + '.png' }); await g(() => window.__game.mngHold(false)); };
  await cam([24, 112, 14, .9, .3]); await g(() => window.__game.mngSim(4)); let F = await R();
  ok(!F.init && F.drawn.mongooses === 0, 'no mongooses while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.mngSim(1)); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.mngSim(2)); F = await R();
  ok(F.init && F.k > .9 && (F.pglD === null || F.pglD >= 2.5) && (F.klpD === null || F.klpD >= 2.5) && F.drawn.mound === 1 && F.drawn.mongooses === 6 && F.A[0] === 'guard' && F.st === 'forage', 'a mongoose family forages around its termite mound, one on guard', F);
  await cam([F.x, F.z, 4, .7, .3]); await g(() => window.__game.mngSim(1.5)); await hold('forage');
  const a0 = F.alarms, rc = await g(() => window.__game.mngAlarm()); let sr = false;
  for (let q = 0; q < 40 && F.st !== 'hidden'; q++) { await g(() => window.__game.mngSim(.1)); F = await R(); if (!sr && q === 3) { sr = true; await hold('run'); } }
  const chron = await g(() => window.__game.chronKeys.includes('mng479'));
  ok(rc === 1 && F.alarms === a0 + 1 && F.st === 'hidden' && F.drawn.mongooses === 0 && chron, 'at the guard\'s squeak they all dash into the holes', { rc, alarms: F.alarms, st: F.st, drawn: F.drawn, chron });
  let sp = false; for (let q = 0; q < 120 && F.st !== 'forage'; q++) { await g(() => window.__game.mngSim(.1)); F = await R(); if (!sp && F.A.includes('peek')) { sp = true; await hold('peek'); } }
  ok(sp && F.st === 'forage' && F.drawn.mongooses === 6 && F.A[0] === 'guard', 'they peek out and come out again, the guard back on top', { sp, st: F.st, A: F.A, drawn: F.drawn });
  await g(() => window.__game.mngSim(150)); F = await R();
  ok(F.alarms >= 4 && F.outs >= 4 && F.digs >= 60 && F.maxOff <= 1.6 && F.maxGap <= .06, 'they keep foraging, hiding and coming out', { alarms: F.alarms, outs: F.outs, digs: F.digs, dashes: F.dashes, maxOff: F.maxOff, maxGap: F.maxGap });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.mngSim(3)); F = await R();
  ok(F.drawn.mongooses === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('522 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
