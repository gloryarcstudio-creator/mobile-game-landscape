// v484: a yellow school of surgeonfish grazes on the shallow outer reef of the atoll and turns as one when a swell surges over
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life484', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.tng484);
  const hold = async (name) => { await g(() => window.__game.tngHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life484-' + name + '.png' }); await g(() => window.__game.tngHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await g(() => window.__game.tngSim(4)); let F = await R();
  ok(F.drawn.fish === 0 && F.surges === 0, 'no tangs while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.tngSim(1)); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.tngSim(1.5)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .9 && F.n >= 8 && far(F.plhD, 2) && far(F.ghcD, 2) && far(F.lumD, 2.5) && F.drawn.fish === 14 && F.minDep >= .1, 'a yellow school grazes on the shallow outer reef', F);
  await cam([F.x, F.z, 4, .85, .3]); await g(() => window.__game.tngSim(.5)); await hold('graze');
  for (let q = 0; q < 40 && F.st !== 'graze'; q++) { await g(() => window.__game.tngSim(.2)); F = await R(); }
  const s0 = F.surges, rc = await g(() => window.__game.tngSurge()); await g(() => window.__game.tngSim(.6)); await hold('surge');
  for (let q = 0; q < 40 && (F = await R()).st !== 'graze'; q++) await g(() => window.__game.tngSim(.1));
  const chron = await g(() => window.__game.chronKeys.includes('tng484'));
  ok(rc === 1 && F.surges === s0 + 1 && F.st === 'graze' && chron, 'a swell sweeps the school aside and they all turn at once', { rc, surges: F.surges, st: F.st, chron });
  await g(() => window.__game.tngSim(150)); F = await R();
  ok(F.surges >= 9 && F.moves >= 10 && F.nibbles >= 200 && F.maxOff <= 1.75 && F.minDep >= .1, 'they keep grazing along the reef', { surges: F.surges, moves: F.moves, nibbles: F.nibbles, maxOff: F.maxOff, minDep: F.minDep });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.tngSim(3)); F = await R();
  ok(F.drawn.fish === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('527 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
