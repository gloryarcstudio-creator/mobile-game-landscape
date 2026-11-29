// v447: a baboon troop at a boulder on the warm land: the male yawns, two females groom, a mother carries her baby
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life447', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.bbn447);
  await cam([25, 112, 14, .8, .3]); await g(() => window.__game.bbnSim(4)); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no baboons while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.bbnSim(1)); F = await R(); await cam([F.x, F.z, 9, .35, .5]); await g(() => window.__game.bbnSim(1.5)); F = await R();
  ok(F.init && F.k > .9 && F.near >= 3 && F.drawn.body === 6 && F.drawn.limbs === 24 && F.drawn.rock === 1, 'six baboons at a boulder, clear of the other scenes', F);
  await g(() => window.__game.bbnHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life447-troop.png' });
  await cam([F.x, F.z, 9, .35, 2.3]); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life447-side.png' }); await cam([F.x, F.z, 9, .35, .5]); await g(() => window.__game.bbnHold(false));
  const r = await g(() => window.__game.bbnYawn()); await g(() => window.__game.bbnSim(.6)); F = await R();
  ok(r === 1 && F.yawn > 0 && F.drawn.mouth === 1, 'the male yawns showing his fangs', { r, yawn: F.yawn, drawn: F.drawn });
  await g(() => window.__game.bbnHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life447-yawn.png' }); await g(() => window.__game.bbnHold(false));
  let bad = 0, top = false, shotJ = false;
  for (let q = 0; q < 300 && (F.swaps < 2 || F.climbs < 2 || F.runs < 2 || F.laps < 1 || !shotJ); q++) { await g(() => window.__game.bbnSim(.5)); F = await R(); if (!F.J.good || F.J.dC > 1.25) bad++; if (F.J.y > .15 && F.J.st === 'sit') top = true;
    if (!shotJ && F.J.st === 'jump') { shotJ = true; await g(() => window.__game.bbnHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life447-jump.png' }); await g(() => window.__game.bbnHold(false)); } }
  ok(F.swaps >= 2 && F.climbs >= 2 && F.runs >= 2 && F.laps >= 1 && top && bad === 0 && F.yawns >= 2 && shotJ, 'grooming swaps, the mother walks round, the youngster climbs and runs', { swaps: F.swaps, climbs: F.climbs, runs: F.runs, laps: F.laps, top, bad, yawns: F.yawns, chron: await g(() => window.__game.obs.total) });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.bbnSim(3)); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('490 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
