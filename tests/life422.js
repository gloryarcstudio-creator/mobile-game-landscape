// v422: a hippo in the lake of the warm land: floats, snorts, sinks with bubbles, yawns
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life422', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  await cam([24.5, 113.2, 12, .8, .3]); await g(() => window.__game.bgmSim(5)); let B = await g(() => window.__game.bgm422);
  ok(!B.init && B.body === 0, 'no hippo while the warm land is under clouds', B);
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(500);
  await g(() => window.__game.bgmSim(5)); B = await g(() => window.__game.bgm422);
  ok(B.init && B.k === 1 && B.body === 1 && B.inL && B.cells >= 8 && B.y < .93, 'a hippo floats in the lake', B);
  let outs = 0, moved = 0, p = [B.x, B.z];
  for (let q = 0; q < 20; q++) { await g(() => window.__game.bgmSim(1)); const s = await g(() => window.__game.bgm422); if (!s.inL) outs++; moved += Math.hypot(s.x - p[0], s.z - p[1]); p = [s.x, s.z]; }
  B = await g(() => window.__game.bgm422); ok(outs === 0 && moved > .5 && B.snorts >= 1, 'it drifts about the lake and snorts', { outs, moved, snorts: B.snorts, st: B.st });
  await g(() => window.__game.bgmSim(10)); await g(() => { const G = window.__game; for (let q = 0; q < 200 && G.bgm422.st !== 'float'; q++) G.bgmSim(.1); });
  const r = await g(() => window.__game.bgmYawn()); await g(() => { const G = window.__game; G.bgmSim(1.2); G.bgmHold(true); }); B = await g(() => window.__game.bgm422);
  ok(r === 1 && B.st === 'yawn' && B.a > .7 && B.b > .35, 'it yawns hugely', B);
  await cam([B.x, B.z, 9, .5, Math.atan2(Math.cos(B.h), Math.sin(B.h)) + .5]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life422-yawn.png' });
  await g(() => { const G = window.__game; G.bgmHold(false); G.bgmSim(2); }); const r2 = await g(() => window.__game.bgmSink()); await g(() => window.__game.bgmSim(2.5)); B = await g(() => window.__game.bgm422);
  ok(r2 === 1 && B.st === 'sink' && B.y < .93 - .35 && B.drops > 0, 'it sinks under with bubbles', B);
  await g(() => window.__game.bgmSim(8)); B = await g(() => window.__game.bgm422);
  ok(B.st === 'float' && B.y > .8, 'and comes back up', { st: B.st, y: B.y });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.bgmSim(3)); B = await g(() => window.__game.bgm422);
  ok(B.body === 0 && B.k === 0, 'gone when the view is in the north', { body: B.body, k: B.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('465 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
