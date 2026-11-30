// v473: three colobus sit on forest crowns with tails hanging, groom, and leap crown to crown
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life473', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.klb473);
  const hold = async (name) => { await g(() => window.__game.klbHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life473-' + name + '.png' }); await g(() => window.__game.klbHold(false)); };
  await cam([20, 112, 14, .9, .3]); await g(() => window.__game.klbSim(4)); let F = await R();
  ok(!F.init && F.drawn.monkeys === 0, 'no colobus while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.klbSim(1)); F = await R();
  await cam([F.cx, F.cz, 12, .9, .3]); await g(() => window.__game.klbSim(2)); F = await R();
  ok(F.init && F.k > .9 && F.far && (F.trkD === null || F.trkD >= 3.5) && F.drawn.monkeys === 3 && F.drawn.tails === 3, 'three colobus sit on the forest crowns', F);
  await cam([F.cx, F.cz - 1.2, 4.5, .8, .3]); await g(() => window.__game.klbSim(.5)); await g(() => window.__game.klbSim(.5)); await hold('sit');
  const rc = await g(() => window.__game.klbLeap()); let sf = false;
  for (let q = 0; q < 30 && F.leaps < 1; q++) { await g(() => window.__game.klbSim(.1)); F = await R();
    if (!sf && F.st.includes('leap')) { await g(() => window.__game.klbSim(.4)); sf = true; await hold('leap'); } }
  const chron = await g(() => window.__game.chronKeys.includes('klb473'));
  ok(rc === 1 && sf && F.leaps === 1 && chron, 'one leaps to another crown, cape and tail streaming', { rc, sf, leaps: F.leaps, chron, st: F.st });
  await g(() => window.__game.klbSim(120)); F = await R();
  ok(F.leaps >= 12 && F.grooms >= 3 && F.minUp >= 0 && F.maxOff <= 2.6, 'they keep grooming and leaping between the three crowns', { leaps: F.leaps, grooms: F.grooms, minUp: F.minUp, maxOff: F.maxOff });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.klbSim(3)); F = await R();
  ok(F.drawn.monkeys === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('516 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
