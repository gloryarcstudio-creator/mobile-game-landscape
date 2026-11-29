// v436: a coconut crab climbs a beach palm on the atoll, snips a coconut, cracks it open and eats
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life436', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.kkr436);
  await cam([60, 116, 14, .8, .3]); await g(() => window.__game.kkrSim(4)); let F = await R();
  ok(!F.init && F.drawn.palm === 0, 'no crab or palm while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.kkrSim(1)); F = await R(); await cam([F.P[0], F.P[1], 7, .5, .5]); await g(() => window.__game.kkrSim(2)); F = await R();
  ok(F.init && F.k > .9 && F.drawn.palm === 1 && F.drawn.rocks === 1 && F.drawn.nuts === 3 && F.st === 'home' && Math.hypot(F.B[0] - F.P[0], F.B[1] - F.P[1]) >= 1.4, 'a palm with three coconuts and the crab in its crevice', { P: F.P, B: F.B, sites: F.sites, drawn: F.drawn, crownY: F.crownY });
  await g(() => window.__game.kkrHold(true)); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life436-home.png' }); await g(() => window.__game.kkrHold(false));
  const rg = await g(() => window.__game.kkrGo()); let off = 0;
  for (let q = 0; q < 60 && F.st !== 'climb'; q++) { await g(() => window.__game.kkrSim(.5)); F = await R(); if (F.st === 'walk' && !F.good) off++; }
  await g(() => window.__game.kkrSim(4)); F = await R();
  ok(rg === 1 && F.st === 'climb' && off === 0 && F.y > F.gy + .2, 'it walks to the palm and climbs the trunk', { rg, st: F.st, off, y: F.y, gy: F.gy });
  for (let q = 0; q < 40 && F.st !== 'snip'; q++) { await g(() => window.__game.kkrSim(.5)); F = await R(); }
  ok(F.st === 'snip' && F.y > F.crownY - .4, 'up at the crown it snips at a coconut', { st: F.st, y: F.y, crownY: F.crownY });
  await g(() => window.__game.kkrHold(true)); await cam([F.x, F.z, 6, .3, .5]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life436-snip.png' }); await g(() => window.__game.kkrHold(false));
  let fell = false, landed = false; for (let q = 0; q < 30 && !landed; q++) { await g(() => window.__game.kkrSim(.25)); F = await R(); if (F.co && F.co.st === 'fall') fell = true; if (F.co && F.co.st === 'ground') landed = true; }
  ok(fell && landed && F.nuts === 2 && F.cuts === 1 && F.co.y - F.co.gy < .15, 'the coconut falls with a thud onto the sand', { co: F.co, nuts: F.nuts });
  for (let q = 0; q < 60 && F.st !== 'crack'; q++) { await g(() => window.__game.kkrSim(.5)); F = await R(); }
  await g(() => window.__game.kkrSim(2)); F = await R();
  ok(F.st === 'crack' && Math.abs(F.y - F.gy) < .05 && F.bits > 0, 'it climbs down and cracks the coconut with its claws', { st: F.st, bits: F.bits, y: F.y, gy: F.gy });
  await g(() => window.__game.kkrHold(true)); await cam([F.x, F.z, 6, .45, .5]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life436-crack.png' }); await g(() => window.__game.kkrHold(false));
  for (let q = 0; q < 30 && F.st !== 'eat'; q++) { await g(() => window.__game.kkrSim(.5)); F = await R(); }
  ok(F.st === 'eat' && F.co.st === 'open' && F.drawn.halves === 2, 'the coconut splits in two and the crab eats', { st: F.st, co: F.co, drawn: F.drawn });
  off = 0; for (let q = 0; q < 60 && F.st !== 'home'; q++) { await g(() => window.__game.kkrSim(.5)); F = await R(); if (F.st === 'back' && !F.good) off++; }
  ok(F.st === 'home' && off === 0 && F.eats === 1, 'then it goes back to its crevice', { st: F.st, off, eats: F.eats });
  await g(() => window.__game.kkrSim(15)); F = await R();
  ok(F.co === null && F.drawn.halves === 0, 'the empty halves are gone after a while', { co: F.co, drawn: F.drawn });
  const c0 = F.cuts; await g(() => window.__game.kkrSim(150)); F = await R();
  ok(F.cuts >= c0 + 2 && F.nuts >= 1, 'it goes for coconuts by itself and new ones grow', { cuts: F.cuts - c0, nuts: F.nuts, st: F.st });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.kkrSim(3)); F = await R();
  ok(F.drawn.crab === 0 && F.drawn.palm === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('479 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
