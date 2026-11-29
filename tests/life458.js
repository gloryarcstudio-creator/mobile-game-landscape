// v458: seahorses in a seagrass tuft in the atoll lagoon: they dance holding tails and the male releases fry
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life458', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.kon458);
  const hold = async (name) => { await g(() => window.__game.konHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life458-' + name + '.png' }); await g(() => window.__game.konHold(false)); };
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.konSim(4)); let F = await R();
  ok(!F.init && F.drawn.horses === 0, 'no seahorses while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.konSim(2)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .9 && F.inL && F.dep >= .45 && F.dep <= .85 && F.coral >= .25 && far(F.gel, .8) && far(F.gby, .8) && far(F.lnf, .8) && far(F.moray, .8) && far(F.amf, .8) && far(F.dgn, 1.2) && far(F.rkb, .8) && far(F.spn, .8) && far(F.chs, .8) && F.drawn.horses === 2 && F.drawn.grass === 14, 'two seahorses hold seagrass blades in the lagoon', F);
  await cam([F.x, F.z, 2.5, .8, .4]); await hold('grass');
  const rd = await g(() => window.__game.konDance()); let sd = false;
  for (let q = 0; q < 120 && F.st !== 'back'; q++) { await g(() => window.__game.konSim(.2)); F = await R(); if (!sd && F.st === 'dance' && F.glow > .9) { await g(() => window.__game.konSim(2)); sd = true; await hold('dance'); } }
  const chron = await g(() => window.__game.chronKeys.includes('kon458'));
  ok(rd === 1 && sd && F.glow > .8 && chron, 'they brighten and dance holding tails', { rd, sd, glow: F.glow, chron, st: F.st });
  for (let q = 0; q < 60 && F.st !== 'hold'; q++) { await g(() => window.__game.konSim(.25)); F = await R(); }
  const rb = await g(() => window.__game.konBirth()); F = await R(); let sb = false;
  for (let q = 0; q < 60 && F.st === 'birth'; q++) { await g(() => window.__game.konSim(.2)); F = await R(); if (!sb && F.drawn.fry >= 4) { sb = true; await hold('fry'); } }
  ok(F.st === 'hold' && rb === 1 && F.fry >= 6 && sb, 'the male releases tiny fry from his pouch', { rb, fry: F.fry, sb, st: F.st });
  await g(() => window.__game.konSim(150)); F = await R();
  ok(F.dances >= 5 && F.births >= 2 && F.minY >= .12 && F.maxY <= -.06, 'more dances and fry over time; they stay between sand and surface', { dances: F.dances, births: F.births, fry: F.fry, minY: F.minY, maxY: F.maxY });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.konSim(3)); F = await R();
  ok(F.drawn.horses === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('501 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
