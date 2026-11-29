// v431: a dugong grazes seagrass on the atoll lagoon floor and rises to the surface to breathe
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life431', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const D = () => g(() => window.__game.dgn431);
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.dgnSim(4)); let F = await D();
  ok(!F.init && F.body === 0, 'no dugong while the atoll is under clouds', { init: F.init, body: F.body });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.dgnSim(5)); F = await D();
  ok(F.init && F.k === 1 && F.body === 1 && F.blades >= 30 && F.dep >= .28 && F.dep <= 1.3 && F.moray >= 1.5 && F.anem >= 1.2 && F.st === 'graze', 'a dugong on a seagrass patch in the lagoon', F);
  let moved = 0, outL = 0, low = 0, puffs = 0, p = [F.x, F.z];
  for (let q = 0; q < 20; q++) { await g(() => window.__game.dgnSim(1)); const s = await D(); moved += Math.hypot(s.x - p[0], s.z - p[1]); p = [s.x, s.z]; if (!s.inL) outL++; if (s.st === 'graze' && s.y - s.floor < .3) low++; puffs = Math.max(puffs, s.puffs); if (s.st !== 'graze') break; }
  F = await D();
  ok(moved > .1 && outL === 0 && low > 5 && puffs > 2, 'it creeps along the floor grazing and stirs up sand', { moved, outL, low, puffs, grazed: F.grazed, short: F.short });
  await g(() => window.__game.dgnHold(true)); F = await D();
  await cam([F.x, F.z, 7, 1.0, Math.PI + .3]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life431-graze.png' });
  await g(() => window.__game.dgnHold(false));
  for (let q = 0; q < 10 && F.st !== 'graze'; q++) { await g(() => window.__game.dgnSim(1)); F = await D(); }
  const b0 = F.breaths, rb = await g(() => window.__game.dgnBreath()); let top = false, spray = 0;
  for (let q = 0; q < 40 && !top; q++) { await g(() => window.__game.dgnSim(.25)); F = await D(); top = F.st === 'breathe'; spray = Math.max(spray, F.spray); }
  ok(rb === 1 && top && F.breaths === b0 + 1 && F.y > .8 && F.spray > 0, 'it swims up to the surface and breathes out a spray', { rb, st: F.st, y: F.y, floor: F.floor, spray: F.spray });
  await g(() => window.__game.dgnHold(true)); await cam([F.x, F.z, 7, .7, Math.PI + .3]); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life431-breathe.png' }); await g(() => window.__game.dgnHold(false));
  let back = false; for (let q = 0; q < 30 && !back; q++) { await g(() => window.__game.dgnSim(.5)); F = await D(); back = F.st === 'graze' && F.y - F.floor < .3; }
  ok(back, 'and dives back down to the grass', { st: F.st, y: F.y, floor: F.floor });
  const n0 = F.breaths; await g(() => window.__game.dgnSim(100)); F = await D();
  ok(F.breaths >= n0 + 2 && F.inL && F.grazed > 0, 'about every half a minute it comes up by itself', { breaths: F.breaths - n0, grazed: F.grazed, short: F.short, inL: F.inL });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.dgnSim(3)); F = await D();
  ok(F.body === 0 && F.k === 0, 'gone when the view is in the north', { body: F.body, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('474 записи')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
