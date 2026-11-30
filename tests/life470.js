// v470: at dusk sea turtle hatchlings dig out of a nest on the atoll beach, scramble to the sea leaving tracks, swim off and dive
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life470', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.htc470);
  const hold = async (name) => { await g(() => window.__game.htcHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life470-' + name + '.png' }); await g(() => window.__game.htcHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await g(() => window.__game.htcSim(4)); let F = await R();
  ok(!F.init && F.drawn.nest === 0, 'no turtle nest while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.htcSim(1)); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.htcSim(20)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .9 && F.up >= .03 && F.up <= .25 && F.edge >= .3 && F.edge <= 1.8 && F.rays >= 1 && far(F.plhD, 2) && far(F.ftnD, 2) && far(F.skrD, 1.5) && F.st === 'ready' && F.hatches === 0 && F.drawn.nest === 1 && F.drawn.babies === 0, 'by day the nest waits in the beach sand', F);
  const day = await g(() => window.__game.htcHatch());
  await cam([F.x, F.z, 3.5, .75, .3]); await g(() => window.__game.setEve(.8)); await pg.waitForTimeout(1500);
  let sr = false, ss = false;
  for (let q = 0; q < 200 && !(F.st === 'rest'); q++) { await g(() => window.__game.htcSim(.1)); F = await R();
    if (!sr && F.st === 'run' && F.hatched >= 6 && F.reached <= 1) { sr = true; await hold('run'); }
    if (!ss && F.reached >= 3 && F.drawn.babies >= 3) { ss = true; await hold('sea'); } }
  const chron = await g(() => window.__game.chronKeys.includes('htc470'));
  ok(day !== 1 && sr && ss && F.hatches === 1 && F.hatched === 8 && F.reached === 8 && F.dived === 8 && F.drawn.tracks > 10 && F.drawn.dimple === 1 && chron, 'at dusk eight hatchlings dig out, run down to the sea, swim off and dive', { day, sr, ss, hatches: F.hatches, hatched: F.hatched, reached: F.reached, dived: F.dived, drawn: F.drawn, chron });
  await g(() => window.__game.htcSim(150)); F = await R();
  ok(F.hatches >= 3 && F.dived >= F.hatched - 8 && (F.st === 'run' || F.dived === F.hatched) && F.minUp >= -.01 && F.maxOff <= 2.5, 'at dusk the nest hatches again after a rest; babies stay on the beach path', { hatches: F.hatches, hatched: F.hatched, dived: F.dived, minUp: F.minUp, maxOff: F.maxOff });
  await g(() => window.__game.setEve(0)); await pg.waitForTimeout(1500); const h0 = F.hatches; await g(() => window.__game.htcSim(80)); F = await R();
  ok(F.hatches === h0 + (F.st === 'stir' || F.st === 'run' ? 1 : 0) && F.hatches <= h0 + 1, 'no new hatching in daylight', { h0, hatches: F.hatches, st: F.st });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.htcSim(3)); F = await R();
  ok(F.drawn.nest === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('513 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
