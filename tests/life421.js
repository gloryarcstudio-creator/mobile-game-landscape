// v421: a pufferfish in the atoll lagoon puffs up when the reef shark comes close
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life421', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.fguSim(4)); let F = await g(() => window.__game.fgu421);
  ok(!F.init && F.body === 0, 'no pufferfish while the atoll is under clouds', F);
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(500);
  await g(() => window.__game.fguSim(5)); F = await g(() => window.__game.fgu421);
  ok(F.init && F.k === 1 && F.body === 1 && F.inL && F.below && F.above, 'a pufferfish swims in the lagoon', F);
  let outs = 0, moved = 0, p = [F.x, F.z];
  for (let q = 0; q < 20; q++) { await g(() => window.__game.fguSim(1)); const s = await g(() => window.__game.fgu421); if (!s.inL || !s.below || !s.above) outs++; moved += Math.hypot(s.x - p[0], s.z - p[1]); p = [s.x, s.z]; }
  ok(outs === 0 && moved > 1, 'it potters about among the corals', { outs, moved });
  F = await g(() => window.__game.fgu421); const n0 = F.puffs;
  await g(() => { const G = window.__game; G.fguHold(true); }); await g(() => { const G = window.__game; G.fguHold(false); G.fguPuff(); G.fguSim(.6); G.fguHold(true); }); F = await g(() => window.__game.fgu421);
  ok(F.puffs === n0 + 1 && F.sw === 1 && F.spikes === 1 && F.above, 'it puffs up into a spiky ball', F);
  await cam([F.x, F.z, 9, 1.05, .3]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life421-puff.png' });
  await g(() => { const G = window.__game; G.fguHold(false); G.fguSim(6); }); F = await g(() => window.__game.fgu421);
  ok(F.sw === 0 && F.spikes === 0, 'and deflates again', { sw: F.sw, spikes: F.spikes, p: F.p });
  const b0 = F.byShark, r = await g(() => window.__game.fguShark()); await g(() => window.__game.fguSim(.15)); F = await g(() => window.__game.fgu421);
  ok(r === 1 && F.byShark === b0 + 1 && F.p > 0, 'it puffs up when the reef shark comes close', { r, byShark: F.byShark, p: F.p });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.fguSim(3)); F = await g(() => window.__game.fgu421);
  ok(F.body === 0 && F.k === 0, 'gone when the view is in the north', { body: F.body, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('464 записи')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
