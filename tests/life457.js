// v457: a crested porcupine in a warm land forest clearing raises its quills and chases off a jackal
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life457', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.dkb457);
  const hold = async (name) => { await g(() => window.__game.dkbHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life457-' + name + '.png' }); await g(() => window.__game.dkbHold(false)); };
  await cam([25, 112, 14, .8, .3]); await g(() => window.__game.dkbSim(4)); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no porcupine while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.dkbSim(1)); F = await R(); if (F.init) { await cam([F.x, F.z, 3.5, .75, .5]); await g(() => window.__game.dkbSim(1.5)); F = await R(); }
  ok(F.init && F.k > .9 && F.far === true && (F.agmD === null || F.agmD >= 2.5) && (F.nktD === null || F.nktD >= 2.5) && F.trees >= 2 && F.trees <= 5 && F.close === 0 && F.drawn.body === 1 && F.drawn.quills === 1 && F.drawn.burrow === 1 && F.drawn.jackal === 0, 'a porcupine at its burrow in a forest clearing', F);
  await hold('burrow');
  await g(() => window.__game.dkbSim(20)); F = await R();
  ok(F.digs >= 1 && F.onLv && F.raise === 0, 'it wanders and digs by the burrow', { digs: F.digs, onLv: F.onLv, st: F.st, maxOff: F.maxOff });
  let rt = await g(() => window.__game.dkbThreat()); for (let q = 0; q < 30 && rt !== 1 && rt !== 'Шакал уже здесь'; q++) { await g(() => window.__game.dkbSim(.5)); rt = await g(() => window.__game.dkbThreat()); }
  let sg = false, f0 = F.flees; for (let q = 0; q < 200 && F.flees <= f0; q++) { await g(() => window.__game.dkbSim(.15)); F = await R(); if (!sg && F.raise > .95 && F.J.st === 'circle') { sg = true; await cam([F.x, F.z, 3, .6, 1.8]); await hold('quills'); await cam([F.x, F.z, 3.5, .75, .5]); } }
  const chron = await g(() => window.__game.chronKeys.includes('dkb457'));
  ok((rt === 1 || rt === 'Шакал уже здесь') && sg && F.rattles >= 1 && F.flees > f0 && chron, 'a jackal comes, the porcupine raises its quills, rattles and chases it off', { rt, sg, rattles: F.rattles, flees: F.flees, chron, J: F.J });
  await g(() => window.__game.dkbSim(8)); F = await R();
  ok(!F.J.on && F.raise < .1 && F.drawn.jackal === 0, 'the jackal is gone and the quills go down', { J: F.J, raise: F.raise, drawn: F.drawn });
  await g(() => window.__game.dkbSim(150)); F = await R();
  ok(F.threats >= 4 && F.flees >= 4 && F.digs >= 5 && F.maxOff <= 1.4, 'more digging and jackals over time; it keeps near the burrow', { threats: F.threats, flees: F.flees, digs: F.digs, drops: F.drops, maxOff: F.maxOff });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.dkbSim(3)); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('500 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
