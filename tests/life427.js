// v427: clownfish dart above a sea anemone in the atoll lagoon and hide in its tentacles from the reef shark
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life427', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const A = () => g(() => window.__game.amf427);
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.amfSim(4)); let F = await A();
  ok(!F.init && F.nfish === 0, 'no anemone while the atoll is under clouds', { init: F.init, nfish: F.nfish });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.amfSim(5)); F = await A();
  ok(F.init && F.k === 1 && F.tent === 26 && F.nfish === 2 && F.dep >= .3 && F.moray >= 1.5 && F.below && F.above, 'a sea anemone with two clownfish on the lagoon floor', F);
  for (let q = 0; q < 20 && F.st !== 'out'; q++) { await g(() => window.__game.amfSim(1)); F = await A(); }
  let moved = 0, far = 0, out = 0, p = F.fish.map(f => [f.x, f.z]);
  for (let q = 0; q < 16; q++) { await g(() => window.__game.amfSim(.25)); const s = await A(); s.fish.forEach((f, i) => { moved += Math.hypot(f.x - p[i][0], f.z - p[i][1]); if (Math.hypot(f.x - s.cx, f.z - s.cz) > .4) far++; }); if (!s.below || !s.above) out++; p = s.fish.map(f => [f.x, f.z]); }
  ok(moved > .3 && far === 0 && out === 0, 'the clownfish dart about just above the tentacles', { moved, far, out });
  await g(() => window.__game.amfHold(true)); F = await A();
  await cam([F.cx, F.cz, 9, 1.0, Math.PI + .3]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life427-out.png' });
  await g(() => window.__game.amfHold(false));
  const s0 = F.byShark, rs = await g(() => window.__game.amfShark()); await g(() => window.__game.amfSim(1)); F = await A();
  ok(rs === 1 && F.st === 'hide' && F.byShark === s0 + 1 && F.close > .4 && F.fish.every(f => f.r < .05), 'when the shark comes they dive into the tentacles', { rs, st: F.st, close: F.close, fish: F.fish });
  await g(() => window.__game.amfHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life427-hide.png' }); await g(() => window.__game.amfHold(false));
  let back = false; for (let q = 0; q < 40 && !back; q++) { await g(() => window.__game.amfSim(1)); F = await A(); back = F.st === 'out' && F.close < .1; }
  ok(back, 'and come out again when it has gone', { st: F.st, close: F.close });
  const h0 = F.hides; await g(() => window.__game.amfSim(60)); F = await A();
  ok(F.hides > h0, 'now and then they hide by themselves', { hides: F.hides - h0, byShark: F.byShark });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.amfSim(3)); F = await A();
  ok(F.nfish === 0 && F.k === 0, 'gone when the view is in the north', { nfish: F.nfish, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('470 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
