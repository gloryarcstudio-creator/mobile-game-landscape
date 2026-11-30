// v510: sanderlings run up ahead of each swash and chase the backwash down beside the v496 turnstones on the atoll
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life510', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.psk510);
  const sim = s => g(s => window.__game.pskSim(s), s);
  const hold = async (name) => { await g(() => window.__game.pskHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life510-' + name + '.png' }); await g(() => window.__game.pskHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await sim(4); let F = await R();
  ok(!F.init && F.drawn.birds === 0, 'no sanderlings while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.kmsSim(1)); await sim(.2); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await sim(2); F = await R();
  const below = F.B.every(b => b[1] <= b[2] + .02);
  ok(F.init && F.k > .9 && F.drawn.birds === 4 && (F.drawn.foam === 12 || F.dir === 0) && F.minDry >= 0 && below, 'four sanderlings on the bank near the turnstones', F);
  const yaw = Math.atan2(F.wd[0], F.wd[1]);
  await cam([F.x + F.wd[0] * F.L[7], F.z + F.wd[1] * F.L[7], 9, .7, yaw]);
  await g(() => window.__game.pskWave()); await sim(.1);
  let sw = false; for (let q = 0; q < 60 && !sw; q++) { await sim(.05); F = await R(); if (F.dir < 0 && F.sw < .1) { sw = true; await hold('wave'); } }
  let sc = false; for (let q = 0; q < 80 && !sc; q++) { await sim(.05); F = await R(); if (F.dir > 0 && F.sw > .02) { sc = true; await hold('chase'); } }
  let sp = false; for (let q = 0; q < 80 && !sp; q++) { await sim(.05); F = await R(); if (F.dir === 0) { sp = true; await sim(.3); await hold('probe'); } }
  F = await R(); const chron = await g(() => window.__game.chronKeys.includes('psk510'));
  ok(sw && sc && sp && F.flees >= 1 && F.chases >= 1 && F.drawn.sheet === 0 && chron, 'they flee the wave, chase the backwash and probe the sand', { sw, sc, sp, flees: F.flees, chases: F.chases, pecks: F.pecks, drawn: F.drawn, chron });
  await sim(150); F = await R();
  ok(F.waves >= 20 && F.chases >= 18 && F.flees >= 18 && F.pecks >= 100 && F.maxWet <= .03 && F.minSep >= .08 && F.minDry >= 0 && F.maxOff <= .7, 'they keep running with the waves', { waves: F.waves, chases: F.chases, flees: F.flees, pecks: F.pecks, maxWet: F.maxWet, minSep: F.minSep, minDry: F.minDry, maxOff: F.maxOff });
  await cam([20, 16, 24, .8, 0]); await sim(3); F = await R();
  ok(F.drawn.birds === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('553 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
