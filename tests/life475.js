// v475: a pair of klipspringers stand on tall rocks on the Smoky Hill, look about and bound from rock to rock
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life475', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.klp475);
  const hold = async (name) => { await g(() => window.__game.klpHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life475-' + name + '.png' }); await g(() => window.__game.klpHold(false)); };
  await cam([36, 112, 14, .9, .3]); await g(() => window.__game.klpSim(4)); let F = await R();
  ok(!F.init && F.drawn.rocks === 0, 'no klipspringers while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.klpSim(1)); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.klpSim(2)); F = await R();
  ok(F.init && F.k > .9 && F.dc >= 4 && F.dc <= 9.5 && (F.dmnD === null || F.dmnD >= 3) && (F.agmD === null || F.agmD >= 3) && F.drawn.rocks === 3 && F.drawn.antelopes === 2 && F.drawn.horns === 1, 'two klipspringers stand on tall rocks on the hill', F);
  await cam([F.x, F.z, 4, .65, .3]); await g(() => window.__game.klpSim(.5)); await hold('stand');
  for (let q = 0; q < 30 && (F = await R()).st.includes('hop'); q++) await g(() => window.__game.klpSim(.1));
  const h0 = F.hops, rc = await g(() => window.__game.klpHop()); let sh = false;
  for (let q = 0; q < 20 && F.hops < h0 + 1; q++) { await g(() => window.__game.klpSim(.1)); F = await R();
    if (!sh && F.st.includes('hop')) { await g(() => window.__game.klpSim(.2)); sh = true; await hold('hop'); } }
  const chron = await g(() => window.__game.chronKeys.includes('klp475'));
  ok(rc === 1 && sh && F.hops === h0 + 1 && new Set(F.on).size === 2 && chron, 'one bounds to the free rock and lands on its top', { rc, sh, h0, hops: F.hops, on: F.on, chron });
  await g(() => window.__game.klpSim(120)); F = await R();
  ok(F.hops >= 15 && F.looks >= 40 && F.minUp >= 0 && F.maxOff <= 1.6 && new Set(F.on).size === 2, 'they keep looking about and hopping between the three rocks, one per rock', { hops: F.hops, looks: F.looks, minUp: F.minUp, maxOff: F.maxOff, on: F.on });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.klpSim(3)); F = await R();
  ok(F.drawn.rocks === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('518 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
