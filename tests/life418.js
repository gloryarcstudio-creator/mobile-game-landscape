// v418: a blacktip reef shark in the atoll lagoon; the reef fish scatter from it
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life418', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.aklSim(5)); let A = await g(() => window.__game.akl418);
  ok(!A.init && A.body === 0 && A.k === 0, 'no shark while the atoll is under clouds', A);
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(500);
  await g(() => window.__game.aklSim(6)); A = await g(() => window.__game.akl418);
  ok(A.init && A.k === 1 && A.body === 1 && A.inL, 'a reef shark swims in the lagoon', A);
  let outs = 0, fins = 0, moved = 0, p = [A.x, A.z];
  for (let q = 0; q < 30; q++) { await g(() => window.__game.aklSim(1)); const s = await g(() => window.__game.akl418); if (!s.inL) outs++; if (s.fin) fins++; moved += Math.hypot(s.x - p[0], s.z - p[1]); p = [s.x, s.z]; }
  A = await g(() => window.__game.akl418);
  ok(outs === 0 && moved > 5 && fins >= 10 && A.out < 5, 'it patrols inside the lagoon with its fin out', { outs, fins, moved, out: A.out, dives: A.dives });
  const sc0 = A.scat, r = await g(() => window.__game.aklNear()); await g(() => window.__game.aklSim(2.2)); A = await g(() => window.__game.akl418);
  ok(r === 1 && A.scat > sc0 && A.sc.some(v => v > 0), 'the fish scatter when it comes close', { r, sc0, scat: A.scat, sc: A.sc });
  await g(() => { const G = window.__game; G.aklNear(); G.aklSim(3.2); G.aklHold(true); }); await cam([A.x, A.z, 9, 1.0, .3]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life418-shark.png' });
  await g(() => window.__game.aklHold(false)); await cam([20, 16, 24, .8, 0]); await g(() => window.__game.aklSim(4)); A = await g(() => window.__game.akl418);
  ok(A.body === 0 && A.k === 0, 'gone when the view is in the north', { body: A.body, k: A.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('461 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
