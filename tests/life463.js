// v463: a black heron in the warm land lake shallows spreads its wings into an umbrella and catches a fish
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life463', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.cpl463);
  const hold = async (name) => { await g(() => window.__game.cplHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life463-' + name + '.png' }); await g(() => window.__game.cplHold(false)); };
  await cam([24.5, 113.2, 14, .8, .3]); await g(() => window.__game.cplSim(4)); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no heron while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.cplSim(1)); F = await R(); if (F.init) { await cam([F.x, F.z, 4, .75, .4]); await g(() => window.__game.cplSim(1.5)); F = await R(); }
  ok(F.init && F.k > .9 && F.dep >= .03 && F.dep <= .2 && (F.jcnD === null || F.jcnD >= 1.8) && (F.eleD === null || F.eleD >= 2) && F.drawn.body === 1 && F.drawn.head === 1, 'a black heron wades in the lake shallows', F);
  await hold('wade');
  let ru = await g(() => window.__game.cplUmbrella()); for (let q = 0; q < 20 && ru !== 1; q++) { await g(() => window.__game.cplSim(.5)); ru = await g(() => window.__game.cplUmbrella()); }
  let su = false, c0 = F.catches; F = await R();
  for (let q = 0; q < 120 && F.st !== 'pause'; q++) { await g(() => window.__game.cplSim(.1)); F = await R(); if (!su && F.um > .95 && F.st === 'canopy') { su = true; await hold('umbrella'); await cam([F.x, F.z, 4, .5, 1.6]); await hold('side'); await cam([F.x, F.z, 4, .75, .4]); } }
  const chron = await g(() => window.__game.chronKeys.includes('cpl463'));
  ok(ru === 1 && su && F.strikes >= 1 && F.catches > c0 && chron, 'it spreads its wings into an umbrella, strikes and catches a fish', { ru, su, strikes: F.strikes, catches: F.catches, chron, st: F.st });
  await g(() => window.__game.cplSim(150)); F = await R();
  ok(F.canopies >= 6 && F.catches >= 3 && F.steps >= 5 && F.dry === 0 && F.maxOff <= .6, 'more wading and umbrella fishing over time; it stays in the shallows', { canopies: F.canopies, strikes: F.strikes, catches: F.catches, steps: F.steps, dry: F.dry, maxOff: F.maxOff, bgmD: F.bgmD });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.cplSim(3)); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('506 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
