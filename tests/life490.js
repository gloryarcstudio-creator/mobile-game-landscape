// v490: a humphead wrasse patrols the outer reef of the atoll with three little followers and crunches sea urchins
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life490', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.npl490);
  const hold = async (name) => { await g(() => window.__game.nplHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life490-' + name + '.png' }); await g(() => window.__game.nplHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await g(() => window.__game.nplSim(4)); let F = await R();
  ok(F.drawn.fish === 0 && F.crunches === 0, 'no wrasse while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.nplSim(1)); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.nplSim(1.5)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .9 && F.loop >= 4 && far(F.tngD, 3) && far(F.lumD, 2.5) && far(F.fzlD, 3) && F.drawn.fish === 1 && F.drawn.followers === 3, 'a big wrasse and three followers on the outer reef', F);
  await cam([F.fx, F.fz, 9, .9, .3]); await g(() => window.__game.nplSim(.5)); F = await R(); await cam([F.fx, F.fz, 9, .9, .3]); await hold('swim');
  for (let q = 0; q < 40 && F.st !== 'swim'; q++) { await g(() => window.__game.nplSim(.2)); F = await R(); }
  const c0 = F.crunches, rc = await g(() => window.__game.nplCrunch()); await g(() => window.__game.nplSim(.8)); F = await R(); await cam([F.fx, F.fz, 9, .9, .3]); await hold('crunch'); F = await R();
  const bitsDrawn = F.drawn.bits;
  for (let q = 0; q < 40 && F.st !== 'swim'; q++) { await g(() => window.__game.nplSim(.1)); F = await R(); }
  const chron = await g(() => window.__game.chronKeys.includes('npl490'));
  ok(rc === 1 && F.crunches === c0 + 1 && bitsDrawn >= 10 && F.st === 'swim' && chron, 'it noses down and crunches an urchin, bits drifting off', { rc, crunches: F.crunches, bitsDrawn, st: F.st, chron });
  await g(() => window.__game.nplSim(150)); F = await R();
  ok(F.crunches >= 10 && F.moves >= 15 && F.bits >= 120 && F.maxOff <= 2.0 && F.minDep >= .02, 'it keeps patrolling the reef', { crunches: F.crunches, moves: F.moves, bits: F.bits, maxOff: F.maxOff, minDep: F.minDep });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.nplSim(3)); F = await R();
  ok(F.drawn.fish === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('533 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
