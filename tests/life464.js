// v464: a banded sea krait swims to the atoll shore, coils on warm rocks, then slides back and swims off
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life464', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.plh464);
  const hold = async (name) => { await g(() => window.__game.plhHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life464-' + name + '.png' }); await g(() => window.__game.plhHold(false)); };
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.plhSim(4)); let F = await R();
  ok(!F.init && F.drawn.rocks === 0, 'no sea krait while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.plhSim(2)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .9 && F.up >= .03 && F.up <= .3 && F.rays >= 1 && far(F.ftnD, 2) && far(F.skrD, 1.5) && far(F.kkrD, 2) && far(F.brcD, 2.5) && F.drawn.rocks === 1 && F.st === 'away', 'warm rocks on the atoll shore wait for the krait', F);
  await cam([F.x, F.z, 4, .8, .4]);
  const rc = await g(() => window.__game.plhCome()); let ss = false, sr = false;
  for (let q = 0; q < 200 && F.st !== 'slide'; q++) { await g(() => window.__game.plhSim(.2)); F = await R();
    if (!ss && F.st === 'swimIn' && F.trail >= 60) { ss = true; await hold('swim'); }
    if (!sr && F.st === 'rest') { sr = true; await g(() => window.__game.plhSim(1)); await hold('coil'); } }
  const chron = await g(() => window.__game.chronKeys.includes('plh464'));
  ok(rc === 1 && ss && sr && F.rests >= 1 && F.flicks >= 1 && F.drawn.body === 16 && chron, 'it swims in, crawls onto the rocks and rests coiled, flicking its tongue', { rc, ss, sr, rests: F.rests, flicks: F.flicks, chron, st: F.st });
  for (let q = 0; q < 200 && F.st !== 'away'; q++) { await g(() => window.__game.plhSim(.25)); F = await R(); }
  ok(F.st === 'away' && F.drawn.body === 0 && F.drawn.rocks === 1, 'it slides back, swims off and dives', { st: F.st, drawn: F.drawn });
  await g(() => window.__game.plhSim(150)); F = await R();
  ok(F.visits >= 3 && F.rests >= 2 && F.flicks >= 6 && F.minUp >= .005 && F.landMax <= .6, 'more visits over time; it keeps above the ground and near its rocks', { visits: F.visits, rests: F.rests, flicks: F.flicks, minUp: F.minUp, landMax: F.landMax });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.plhSim(3)); F = await R();
  ok(F.drawn.rocks === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('507 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
