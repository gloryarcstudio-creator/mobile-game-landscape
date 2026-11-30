// v492: a school of hammerhead sharks circles off the atoll with fins out and now and then wheels round
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life492', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.hmr492);
  const hold = async (name) => { await g(() => window.__game.hmrHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life492-' + name + '.png' }); await g(() => window.__game.hmrHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await g(() => window.__game.hmrSim(4)); let F = await R();
  ok(F.drawn.sharks === 0 && F.turns === 0, 'no hammerheads while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.hmrSim(1)); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.hmrSim(1.5)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .9 && F.dep >= 1 && F.ml >= 3 && F.ml <= 8 && far(F.fzlD, 4) && far(F.vrtD, 3.5) && far(F.slfD, 4) && far(F.tunD, 4) && F.drawn.sharks === 6 && F.finsOut >= 3, 'a school of hammerheads circles off the atoll', F);
  await cam([F.x, F.z, 9, .9, .3]); await g(() => window.__game.hmrSim(.5)); F = await R(); await cam([F.sx, F.sz, 9, .9, .3]); await hold('circle');
  for (let q = 0; q < 40 && F.st !== 'swim'; q++) { await g(() => window.__game.hmrSim(.2)); F = await R(); }
  const t0 = F.turns, w0 = F.w, rc = await g(() => window.__game.hmrTurn()); await g(() => window.__game.hmrSim(1.6)); F = await R(); await cam([F.sx, F.sz, 9, .9, .3]); await hold('turn');
  for (let q = 0; q < 40 && (F = await R()).st !== 'swim'; q++) await g(() => window.__game.hmrSim(.2));
  await g(() => window.__game.hmrSim(1)); F = await R();
  const chron = await g(() => window.__game.chronKeys.includes('hmr492'));
  ok(rc === 1 && F.turns === t0 + 1 && Math.sign(F.w) === -Math.sign(w0) && chron, 'the school wheels round and circles the other way', { rc, turns: F.turns, w0, w: F.w, chron });
  await g(() => window.__game.hmrSim(150)); F = await R();
  ok(F.turns >= 8 && F.wakes >= 200 && F.maxOff <= 1.5 && F.minDep >= .3, 'they keep circling and wheeling', { turns: F.turns, laps: F.laps, wakes: F.wakes, maxOff: F.maxOff, minDep: F.minDep });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.hmrSim(3)); F = await R();
  ok(F.drawn.sharks === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('535 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
