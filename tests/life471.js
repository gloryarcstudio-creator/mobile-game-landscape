// v471: two turacos hop about the forest crowns on the warm land, call, and fly crown to crown flashing crimson wings
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life471', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.trk471);
  const hold = async (name) => { await g(() => window.__game.trkHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life471-' + name + '.png' }); await g(() => window.__game.trkHold(false)); };
  await cam([20, 112, 14, .9, .3]); await g(() => window.__game.trkSim(4)); let F = await R();
  ok(!F.init && F.drawn.birds === 0, 'no turacos while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.trkSim(1)); F = await R();
  await cam([F.cx, F.cz, 12, .9, .3]); await g(() => window.__game.trkSim(2)); F = await R();
  ok(F.init && F.k > .9 && F.far && (F.leoD === null || F.leoD >= 3) && (F.glgD === null || F.glgD >= 3) && (F.okpD === null || F.okpD >= 3) && F.drawn.birds === 2, 'two turacos sit on the forest crowns', F);
  await cam([F.cx, F.cz - 1.2, 4.5, .8, .3]); await g(() => window.__game.trkSim(.5)); await hold('sit');
  const rc = await g(() => window.__game.trkFly()); let sf = false;
  for (let q = 0; q < 30 && F.flights < 1; q++) { await g(() => window.__game.trkSim(.1)); F = await R();
    if (!sf && F.st.includes('fly') && F.drawn.wings >= 2) { await g(() => window.__game.trkSim(.2)); sf = true; await hold('fly'); } }
  const chron = await g(() => window.__game.chronKeys.includes('trk471'));
  ok(rc === 1 && sf && F.flights === 1 && chron, 'one flies to another crown with crimson wings open', { rc, sf, flights: F.flights, chron, st: F.st });
  await g(() => window.__game.trkSim(120)); F = await R();
  ok(F.flights >= 12 && F.hops >= 40 && F.calls >= 20 && F.minUp >= 0 && F.maxOff <= 2.6, 'they keep hopping, calling and flying between the three crowns', { flights: F.flights, hops: F.hops, calls: F.calls, minUp: F.minUp, maxOff: F.maxOff });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.trkSim(3)); F = await R();
  ok(F.drawn.birds === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('514 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
