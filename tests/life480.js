// v480: ghost crabs dash sideways across the atoll beach, dig, and vanish into their burrows when startled
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life480', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.ghc480);
  const hold = async (name) => { await g(() => window.__game.ghcHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life480-' + name + '.png' }); await g(() => window.__game.ghcHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await g(() => window.__game.ghcSim(4)); let F = await R();
  ok(!F.init && F.drawn.crabs === 0, 'no ghost crabs while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.ghcSim(1)); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.ghcSim(2)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .9 && F.n >= 5 && F.y >= .03 && F.y <= .3 && far(F.htcD, 2.5) && far(F.skrD, 2) && far(F.plhD, 2) && F.drawn.crabs === 4 && F.drawn.holes === 4 && F.st === 'out' && F.onBeach, 'four ghost crabs on the atoll beach by their burrows', F);
  await cam([F.x, F.z - .3, 3.2, .8, .3]); await g(() => window.__game.ghcSim(.3)); await hold('stand');
  let sd = false; for (let q = 0; q < 60 && !sd; q++) { await g(() => window.__game.ghcSim(.05)); F = await R(); if (F.C.includes('dash')) { sd = true; await hold('dash'); } }
  ok(sd && F.dashes >= 1 && F.maxV >= 2, 'they dash sideways across the sand', { sd, dashes: F.dashes, maxV: F.maxV });
  for (let q = 0; q < 40 && F.st !== 'out'; q++) { await g(() => window.__game.ghcSim(.2)); F = await R(); }
  const s0 = F.scares, rc = await g(() => window.__game.ghcScare());
  for (let q = 0; q < 40 && F.st !== 'hidden'; q++) { await g(() => window.__game.ghcSim(.05)); F = await R(); }
  const chron = await g(() => window.__game.chronKeys.includes('ghc480'));
  ok(rc === 1 && F.scares === s0 + 1 && F.st === 'hidden' && F.drawn.crabs === 0 && F.drawn.holes === 4 && chron, 'startled, all vanish into their burrows', { rc, scares: F.scares, st: F.st, drawn: F.drawn, chron });
  let sp = false; for (let q = 0; q < 80 && F.st !== 'out'; q++) { await g(() => window.__game.ghcSim(.1)); F = await R(); if (!sp && F.C.includes('peep')) { await g(() => window.__game.ghcSim(.3)); sp = true; await hold('peep'); } }
  ok(sp && F.st === 'out' && F.drawn.crabs === 4, 'they peep out eyes first and come out again', { sp, st: F.st, C: F.C, drawn: F.drawn });
  await g(() => window.__game.ghcSim(150)); F = await R();
  ok(F.scares >= 5 && F.outs >= 5 && F.dashes >= 60 && F.digs >= 20 && F.maxOff <= 1.1 && F.maxGap <= .03 && F.onBeach, 'they keep dashing, digging and hiding on the beach', { scares: F.scares, outs: F.outs, dashes: F.dashes, digs: F.digs, maxOff: F.maxOff, maxGap: F.maxGap, onBeach: F.onBeach });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.ghcSim(3)); F = await R();
  ok(F.drawn.crabs === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('523 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
