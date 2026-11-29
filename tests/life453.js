// v453: agamas on boulders at the foot of the smoking hill: the male nods, females snap flies, a rival is nodded away
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life453', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.agm453);
  const hold = async (name) => { await g(() => window.__game.agmHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life453-' + name + '.png' }); await g(() => window.__game.agmHold(false)); };
  await cam([40, 115, 14, .8, .3]); await g(() => window.__game.agmSim(4)); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no agamas while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.agmSim(1)); F = await R(); if (F.init) { await cam([F.x, F.z, 5, .5, .5]); await g(() => window.__game.agmSim(1.5)); F = await R(); }
  ok(F.init && F.k > .9 && F.dc >= 4.5 && F.dc <= 9.5 && F.flat && F.nb >= 3 && F.rv >= 1.4 && F.far >= 3 && F.lava >= 1.5 && F.spring >= 2.5 && F.spots >= 5 && F.drawn.rocks === 3 && F.drawn.body === 4 && F.drawn.head === 4 && F.m.onRock > .15, 'four agamas on three dark rocks at the foot of the smoking hill', F);
  await hold('rocks'); await cam([F.x, F.z, 4, .4, 2.4]); await hold('side'); await cam([F.x, F.z, 4, .45, .5]);
  let sb = false; for (let q = 0; q < 120 && F.bobs < 1; q++) { await g(() => window.__game.agmSim(.15)); F = await R(); if (!sb && F.m.st === 'bob') { await g(() => window.__game.agmSim(.3)); sb = true; await hold('bob'); } }
  ok(F.bobs >= 1 && sb, 'the male does push-ups and nods on the big rock', { bobs: F.bobs, sb, col: F.col });
  for (let q = 0; q < 80 && F.snaps < 1; q++) { await g(() => window.__game.agmSim(.5)); F = await R(); }
  ok(F.snaps >= 1 && F.runs >= 1, 'a female darts at a fly that lands by her and snaps it', { snaps: F.snaps, runs: F.runs, F: F.F });
  await g(() => window.__game.agmSim(.1)); const rr = await g(() => window.__game.agmRival()); let sd = false, d0 = F.duels;
  for (let q = 0; q < 120 && F.duels <= d0; q++) { await g(() => window.__game.agmSim(.15)); F = await R(); if (!sd && F.rival.st === 'face' && F.m.st === 'duel') { await g(() => window.__game.agmSim(.6)); sd = true; await hold('duel'); } }
  const chron = await g(() => window.__game.chronKeys.includes('agm453'));
  ok((rr === 1 || rr === 'Уже спорят') && F.duels > d0 && sd && chron, 'a rival male comes, they nod at each other and the rival runs off', { rr, duels: F.duels, sd, chron, rival: F.rival });
  await g(() => window.__game.agmSim(5)); F = await R();
  ok(F.rival.st === 'gone' && F.drawn.body === 4, 'the rival is gone again', { rival: F.rival, drawn: F.drawn });
  const day = F.col; await g(() => window.__game.setEve(1)); await pg.waitForTimeout(500); await g(() => window.__game.agmSim(2)); F = await R(); await hold('dusk');
  ok(F.warm < .2 && F.col !== day, 'at dusk the male turns dull brown', { warm: F.warm, day, dusk: F.col });
  await g(() => window.__game.setEve(0)); await pg.waitForTimeout(500); await g(() => window.__game.agmSim(140)); F = await R();
  ok(F.bobs >= 6 && F.snaps >= 3 && F.duels >= 2 && F.maxOff <= 1.8 && F.minAbove >= -.005, 'more nods, flies and rivals over time; the lizards stay at the rocks', { bobs: F.bobs, snaps: F.snaps, duels: F.duels, runs: F.runs, maxOff: F.maxOff, minAbove: F.minAbove });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.agmSim(3)); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('496 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
