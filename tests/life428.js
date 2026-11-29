// v428: meerkats dig by their burrows, one stands guard, at the alarm all dive into the burrows and pop up again
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life428', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const K = () => g(() => window.__game.srk428);
  await cam([34, 110, 16, .8, .3]); await g(() => window.__game.srkSim(4)); let F = await K();
  ok(!F.init && F.body === 0, 'no meerkats while the warm land is under clouds', { init: F.init, body: F.body });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.srkSim(1)); F = await K(); await cam([F.M[0][0], F.M[0][1], 9, .55, .5]); await g(() => window.__game.srkSim(2)); F = await K();
  ok(F.init && F.k > .9 && F.mounds === 2 && F.body === 5 && F.m[F.guard].st === 'guard', 'five meerkats by two burrow mounds, one on guard', { M: F.M, sites: F.sites, m: F.m.map(m => [m.st, m.up]) });
  let bad = 0, dug = 0, stood = 0, guardUp = 0, far = 0;
  for (let q = 0; q < 24; q++) { await g(() => window.__game.srkSim(.5)); const s = await K(); if (s.mode !== 'calm') continue; s.m.forEach((m, i) => { if (!m.good) bad++; if (m.st === 'dig') dug++; if (m.st === 'stand' && m.up > .8) stood++; if (Math.hypot(m.x - s.M[m.home][0], m.z - s.M[m.home][1]) > .9) far++; }); if (s.m[s.guard].up > .8) guardUp++; }
  F = await K();
  ok(bad === 0 && far === 0 && dug > 10 && guardUp > 15, 'they dig about their burrows while the guard stands upright', { bad, far, dug, stood, guardUp });
  await g(() => window.__game.srkHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life428-dig.png' }); await g(() => window.__game.srkHold(false));
  const a0 = F.alarms, ra = await g(() => window.__game.srkAlarm()); let hid = false;
  for (let q = 0; q < 20 && !hid; q++) { await g(() => window.__game.srkSim(.25)); F = await K(); hid = F.hidden === 5; }
  ok(ra === 1 && F.alarms === a0 + 1 && hid && F.body === 0, 'at the alarm chirp all dash into the burrows', { ra, mode: F.mode, hidden: F.hidden, body: F.body });
  let popped = false, up1 = 0; for (let q = 0; q < 40 && !popped; q++) { await g(() => window.__game.srkSim(.25)); F = await K(); if (F.m.some(m => m.st === 'look' && m.up > .8)) up1++; if (up1 === 1) { await g(() => window.__game.srkHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life428-pop.png' }); await g(() => window.__game.srkHold(false)); up1++; } popped = F.mode === 'calm'; }
  ok(popped && up1 > 0 && F.hidden === 0 && F.body === 5, 'they pop up one by one, look about and go back to digging', { mode: F.mode, up1, hidden: F.hidden });
  const n0 = F.alarms; await g(() => window.__game.srkSim(70)); F = await K();
  ok(F.alarms > n0, 'alarms come by themselves', { alarms: F.alarms - n0, mode: F.mode });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.srkSim(3)); F = await K();
  ok(F.body === 0 && F.k === 0, 'gone when the view is in the north', { body: F.body, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('471 запись')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
