// v452: a Picasso triggerfish in the atoll lagoon blows jets of water at a sea urchin until it rolls over, then eats it
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life452', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.spn452);
  const hold = async (name) => { await g(() => window.__game.spnHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life452-' + name + '.png' }); await g(() => window.__game.spnHold(false)); };
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.spnSim(4)); let F = await R();
  ok(!F.init && F.drawn.fish === 0, 'no triggerfish while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.spnSim(1)); F = await R();
  const far = v => v === null || v >= .8;
  ok(F.init && F.k > .9 && F.inL && F.dep >= .4 && F.dep <= 1 && far(F.gel) && far(F.gby) && far(F.lnf) && far(F.moray) && far(F.amf) && far(F.dgn) && far(F.rkb) && F.coral >= .3 && F.U >= 2 && F.urchin.inL && F.drawn.fish === 1 && F.drawn.urchin === 1, 'a triggerfish swims over the lagoon sand near a sea urchin', F);
  await cam([F.x, F.z, 7, 1.0, .4]); await g(() => window.__game.spnSim(.5)); await hold('patrol');
  const go = await g(() => window.__game.spnGo());
  let sb = false, sr = false, minFD = 9;
  for (let q = 0; q < 200 && F.meals < 1; q++) { await g(() => window.__game.spnSim(.15)); F = await R();
    if (F.st === 'blow') minFD = Math.min(minFD, F.fD);
    if (!sb && F.st === 'blow' && F.drawn.dust > 0) { sb = true; await hold('blow'); }
    if (!sr && F.st === 'bite' && F.urchin.eat > .15) { sr = true; await hold('bite'); } }
  const chron = await g(() => window.__game.chronKeys.includes('spn452'));
  ok(go === 1 && F.blows >= 3 && F.flips >= 1 && F.meals >= 1 && F.puffs >= 3 && sb && sr && minFD < .25 && chron, 'it blows three jets, the urchin rolls over and the fish eats it', { go, blows: F.blows, flips: F.flips, meals: F.meals, puffs: F.puffs, minFD, sb, sr, chron });
  ok(!F.urchin.on && F.drawn.urchin === 0, 'the urchin is gone after the meal', F.urchin);
  await g(() => window.__game.spnSim(19)); F = await R();
  ok(F.urchin.on && F.urchin.g >= .99 && F.urchin.inL && F.drawn.urchin === 1, 'a new urchin grows on another spot', F.urchin);
  const m0 = F.meals; await g(() => window.__game.spnSim(160)); F = await R();
  ok(F.meals >= m0 + 3 && F.minY >= .05 && F.maxY < 0, 'more urchins eaten over time; the fish stays between sand and surface', { meals: F.meals - m0, minY: F.minY, maxY: F.maxY, st: F.st });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.spnSim(3)); F = await R();
  ok(F.drawn.fish === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('495 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
