// v495: cattle egrets walk by the cow elephant's feet and one rides on her back; they swap, and flutter up when she showers
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life495', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.egr495);
  const hold = async (name) => { await g(() => window.__game.egrHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life495-' + name + '.png' }); await g(() => window.__game.egrHold(false)); };
  const view = (F, p) => cam([F.mx, F.mz, 9, p, Math.PI - F.mh + .4]);
  await cam([27, 113, 16, .8, .3]); await g(() => window.__game.egrSim(3)); let F = await R();
  ok(!F.init && F.drawn.birds === 0, 'no egrets while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.egrSim(2)); F = await R();
  await cam([F.mx, F.mz, 12, .8, .3]); await g(() => window.__game.egrSim(2)); F = await R();
  ok(F.init && F.k > .9 && F.drawn.birds === 4 && F.riderSt === 'ride' && F.riderUp > .6 && F.gD.length === 3 && Math.max(...F.gD) <= 1.2 && F.calfMin >= .3 && F.eleSt === 'graze', 'four egrets: one on the cow\'s back, three by her feet', F);
  await view(F, .45); await g(() => window.__game.egrSim(.3)); await hold('graze');
  const s0 = F.swaps, rc = await g(() => window.__game.egrSwap()); let sf = false;
  for (let q = 0; q < 60; q++) { await g(() => window.__game.egrSim(.05)); F = await R(); if (!sf && F.st.filter(s => s === 'fly').length === 2) { sf = true; await hold('swap'); } if (F.st.every(s => s === 'walk' || s === 'ride')) break; }
  ok(rc === 1 && F.swaps === s0 + 1 && sf && F.riderSt === 'ride' && F.rideGap <= .001 && F.drawn.wings === 0, 'the rider flies down and another egret flies up onto her back', { rc, swaps: F.swaps, sf, st: F.st, rideGap: F.rideGap, drawn: F.drawn });
  const rg = await g(() => window.__game.eleGo()); let mid = false;
  for (let q = 0; q < 200 && F.eleSt !== 'drink'; q++) { await g(() => window.__game.egrSim(.25)); F = await R(); if (!mid && F.eleSt === 'walk' && q === 12) { mid = true; await view(F, .5); await hold('walk'); } }
  ok(rg === 1 && F.eleSt === 'drink' && F.maxRide <= .001 && F.wet === 0 && F.drawn.birds === 4, 'they keep up as she walks to the lake, the rider staying on her back', { rg, eleSt: F.eleSt, maxRide: F.maxRide, maxD: F.maxD, wet: F.wet, st: F.st });
  await view(F, .4); await g(() => window.__game.egrSim(.5)); F = await R();
  const f0 = F.flutters, rs = await g(() => window.__game.eleSpray()); let fs = false;
  for (let q = 0; q < 60 && !fs; q++) { await g(() => window.__game.egrSim(.05)); F = await R(); if (F.flutters > f0) { await g(() => window.__game.egrSim(.7)); fs = true; F = await R(); await hold('flutter'); } }
  const chron = await g(() => window.__game.chronKeys.includes('egr495'));
  ok(rs === 1 && fs && F.st.filter(s => s === 'flut').length === 4 && F.drawn.wings === 8 && chron, 'when she showers herself all egrets flutter up', { rs, fs, st: F.st, drawn: F.drawn, chron });
  for (let q = 0; q < 40 && !F.st.every(s => s === 'walk' || s === 'ride'); q++) { await g(() => window.__game.egrSim(.1)); F = await R(); }
  ok(F.st.every(s => s === 'walk' || s === 'ride') && F.riderSt === 'ride' && F.rideGap <= .001, 'and settle back, one on her back', { st: F.st, rideGap: F.rideGap });
  await g(() => window.__game.egrSim(150)); F = await R();
  ok(F.swaps >= 5 && F.pecks >= 40 && F.flutters >= 3 && F.maxRide <= .001 && F.wet === 0 && F.maxD <= 1.9 && F.calfMin >= .25, 'they keep following her, swapping and pecking', { swaps: F.swaps, pecks: F.pecks, flutters: F.flutters, flights: F.flights, maxRide: F.maxRide, wet: F.wet, maxD: F.maxD, calfMin: F.calfMin });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.egrSim(3)); F = await R();
  ok(F.drawn.birds === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('538 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
