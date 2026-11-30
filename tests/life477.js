// v477: vultures perch on two land 7 crowns, spread their wings in the sun, and soar in wide circles high over the forest
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life477', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.gyp477);
  const hold = async (name) => { await g(() => window.__game.gypHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life477-' + name + '.png' }); await g(() => window.__game.gypHold(false)); };
  await cam([20, 112, 14, .9, .3]); await g(() => window.__game.gypSim(4)); let F = await R();
  ok(!F.init && F.drawn.birds === 0, 'no vultures while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.gypSim(1)); F = await R();
  await cam([F.mx, F.mz - 1.2, 9, .9, .3]); await g(() => window.__game.gypSim(1.5)); F = await R();
  ok(F.init && F.k > .9 && (F.trkD === null || F.trkD >= 3.5) && (F.klbD === null || F.klbD >= 3.5) && F.drawn.birds === 3 && F.drawn.wings === 6 && F.st.every(s => s === 'perch' || s === 'sun') && F.minUp >= -.2, 'three vultures perch on two crowns', F);
  await cam([F.mx, F.mz - 1.5, 6, .9, .3]); await g(() => window.__game.gypSim(.3)); await hold('perch');
  for (let q = 0; q < 200 && !F.st.includes('sun'); q++) { await g(() => window.__game.gypSim(.1)); F = await R(); }
  const ss = F.st.includes('sun'); if (ss) { await g(() => window.__game.gypSim(.6)); await hold('sun'); }
  ok(ss && F.suns >= 1, 'one spreads its wings in the sun', { st: F.st, suns: F.suns });
  for (let q = 0; q < 40 && F.st.filter(s => s === 'perch' || s === 'sun').length < 3; q++) { await g(() => window.__game.gypSim(.5)); F = await R(); }
  const s0 = F.soars, l0 = F.lands, rc = await g(() => window.__game.gypSoar()); let so = false;
  await cam([F.mx, F.mz - 1, 13, 1.05, .3]);
  for (let q = 0; q < 40 && !so; q++) { await g(() => window.__game.gypSim(.2)); F = await R(); if (F.st.includes('soar')) { await g(() => window.__game.gypSim(1.5)); so = true; await hold('soar'); F = await R(); } }
  const chron = await g(() => window.__game.chronKeys.includes('gyp477'));
  ok(rc === 1 && so && F.soars === s0 + 1 && F.maxUp >= 3 && chron, 'one lifts off and soars in circles high over the forest', { rc, so, soars: F.soars, maxUp: F.maxUp, st: F.st, chron });
  for (let q = 0; q < 120 && F.lands < l0 + 1; q++) { await g(() => window.__game.gypSim(.25)); F = await R(); }
  ok(F.lands >= l0 + 1, 'it glides back down to its crown', { lands: F.lands, st: F.st });
  await g(() => window.__game.gypSim(150)); F = await R();
  ok(F.soars >= 8 && F.lands >= 7 && F.suns >= 8 && F.maxOff <= 2.8 && F.minUp >= -.2 && F.drawn.birds === 3, 'they keep perching, sunning and soaring', { soars: F.soars, lands: F.lands, suns: F.suns, maxOff: F.maxOff, minUp: F.minUp });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.gypSim(3)); F = await R();
  ok(F.drawn.birds === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('520 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
