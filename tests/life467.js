// v467: rock hyraxes bask on warm rocks on the Smoky Hill; an eagle circles, the sentinel squeaks, they hide in a crevice, then come back
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life467', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.dmn467);
  const hold = async (name) => { await g(() => window.__game.dmnHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life467-' + name + '.png' }); await g(() => window.__game.dmnHold(false)); };
  await cam([36, 112, 14, .9, .3]); await g(() => window.__game.dmnSim(4)); let F = await R();
  ok(!F.init && F.drawn.rocks === 0, 'no hyraxes while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.dmnSim(1)); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.dmnSim(2)); F = await R();
  ok(F.init && F.k > .9 && F.dc >= 4 && F.dc <= 9.5 && F.nb >= 1 && (F.agmD === null || F.agmD >= 3) && (F.leoD === null || F.leoD >= 2.5) && F.drawn.hyrax === 4 && F.drawn.rocks === 1 && F.drawn.eagle === 0 && F.st === 'bask', 'four hyraxes bask on a rock pile on the hill', F);
  await cam([F.x, F.z, 4, .7, .3]); await g(() => window.__game.dmnSim(1)); await hold('bask');
  const rc = await g(() => window.__game.dmnEagle()); let se = false, sp = false;
  for (let q = 0; q < 400 && !(F.st === 'bask' && F.backs >= 1); q++) { await g(() => window.__game.dmnSim(.1)); F = await R();
    if (!se && F.st === 'hidden' && F.drawn.eagle === 1) { se = true; await cam([F.x, F.z, 9, .3, .3]); await hold('eagle'); await cam([F.x, F.z, 4, .7, .3]); }
    if (!sp && F.st === 'peek') { await g(() => window.__game.dmnSim(.8)); sp = true; await hold('peek'); } }
  const chron = await g(() => window.__game.chronKeys.includes('dmn467'));
  ok(rc === 1 && se && sp && F.alarms === 1 && F.hides === 1 && F.peeks === 1 && F.backs === 1 && F.drawn.hyrax === 4 && chron, 'an eagle circles; they squeak, hide in the crevice, peek and climb back', { rc, se, sp, alarms: F.alarms, hides: F.hides, peeks: F.peeks, backs: F.backs, drawn: F.drawn, chron, st: F.st });
  await g(() => window.__game.dmnSim(150)); F = await R();
  ok(F.alarms >= 4 && F.hides >= 4 && F.backs >= 3 && F.maxOff <= .55 && F.minUp >= -.03 && F.eMin >= 1.6, 'eagles keep coming; the hyraxes stay on their rocks and the eagle stays high', { alarms: F.alarms, hides: F.hides, backs: F.backs, maxOff: F.maxOff, minUp: F.minUp, eMin: F.eMin });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.dmnSim(3)); F = await R();
  ok(F.drawn.rocks === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('510 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
