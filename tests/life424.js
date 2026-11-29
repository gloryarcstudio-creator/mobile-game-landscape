// v424: a cow elephant and her calf walk to the warm land's lake, drink and shower themselves with water
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life424', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const E = () => g(() => window.__game.ele424);
  await cam([27, 113, 16, .8, .3]); await g(() => window.__game.eleSim(4)); let F = await E();
  ok(!F.init && F.body === 0, 'no elephants while the warm land is under clouds', F);
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.eleSim(2)); F = await E();
  ok(F.init && F.k > .9 && F.body === 2 && F.segs === 14 && F.onLand && F.st === 'graze', 'a cow elephant and her calf graze on the meadow near the lake', F);
  await cam([(F.home[0] + F.shore[0]) / 2, (F.home[1] + F.shore[1]) / 2, 13, .75, .3]); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life424-graze.png' });
  const r = await g(() => window.__game.eleGo()); let off = 0, maxD = 0;
  for (let q = 0; q < 40 && F.st !== 'drink'; q++) { await g(() => window.__game.eleSim(1)); F = await E(); if (!F.onLand) off++; maxD = Math.max(maxD, F.calfD); }
  ok(r === 1 && F.st === 'drink' && off === 0 && Math.hypot(F.x - F.shore[0], F.z - F.shore[1]) < .1 && maxD < 1.3, 'they walk to the shore, the calf following', { r, st: F.st, off, maxD, x: F.x, z: F.z, shore: F.shore, trips: F.trips });
  let tmin = 9, tmax = -9; for (let q = 0; q < 12; q++) { await g(() => window.__game.eleSim(.2)); F = await E(); tmin = Math.min(tmin, F.tip[1] - F.y); tmax = Math.max(tmax, F.tip[1] - F.y); }
  ok(F.st === 'drink' && F.calfD < 1.2 && tmin < 0 && tmax > tmin + .2, 'the cow dips her trunk to the water and lifts it to drink', { tmin, tmax, calfD: F.calfD });
  await g(() => { const G = window.__game; G.eleHold(true); }); const rs = await g(() => { const G = window.__game; G.eleHold(false); const r = G.eleSpray(); G.eleSim(1.3); G.eleHold(true); return r; }); F = await E();
  ok(rs === 1 && F.st === 'spray' && F.tip[1] > F.y + .5 && F.drops > 5, 'she raises her trunk and showers her back', { rs, st: F.st, tip: F.tip, y: F.y, drops: F.drops, tth: F.tth });
  await cam([F.x, F.z, 9, .38, Math.atan2(Math.cos(F.h), Math.sin(F.h)) + 1.1]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life424-spray.png' });
  await cam([F.x, F.z, 10, .9, .4]); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life424-top.png' });
  await g(() => window.__game.eleHold(false)); let home = false; off = 0;
  for (let q = 0; q < 50 && !home; q++) { await g(() => window.__game.eleSim(1)); F = await E(); if (!F.onLand) off++; home = F.st === 'graze'; }
  ok(home && off === 0 && F.sprays >= 2 && Math.hypot(F.x - F.home[0], F.z - F.home[1]) < .1, 'after drinking they walk back to the meadow', { st: F.st, off, sprays: F.sprays, drinks: F.drinks });
  await g(() => window.__game.eleSim(70)); F = await E();
  ok(F.trips >= 2, 'and come back to the lake by themselves', { trips: F.trips, st: F.st });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.eleSim(3)); F = await E();
  ok(F.body === 0 && F.k === 0, 'gone when the view is in the north', { body: F.body, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('467 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
