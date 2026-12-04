// v499: a leopard tortoise plods and nibbles by the zebras, pulls into its shell when the herd gallops past, then peeps out
// v541: on the merged map the zebras can graze within .9 of it, so a walk often ends in hiding instead of grazing
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life499', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.ltr499);
  const hold = async (name) => { await g(() => window.__game.ltrHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life499-' + name + '.png' }); await g(() => window.__game.ltrHold(false)); };
  const view = F => cam([F.x, F.z, 9, .5, -F.h + .6]);
  await cam([30, 112, 16, .8, .3]); await g(() => window.__game.ltrSim(3)); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no tortoise while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.ltrSim(1)); F = await R();
  await cam([F.home[0], F.home[1], 12, .8, .3]); await g(() => window.__game.ltrSim(2)); F = await R();
  const dA = Math.hypot(F.home[0] - F.A[0], F.home[1] - F.A[1]), dB = Math.hypot(F.home[0] - F.B[0], F.home[1] - F.B[1]);
  ok(F.init && F.k > .9 && F.drawn.body === 1 && F.drawn.legs === 1 && dA >= 1.8 && dB >= 1.8 && F.hid === 0, 'a leopard tortoise on the meadow near the zebras', { ...F, dA, dB });
  await view(F); await g(() => window.__game.ltrSim(.3)); await hold('eat');
  let sw = false; for (let q = 0; q < 120 && !sw; q++) { await g(() => window.__game.ltrSim(.25)); F = await R(); if (F.st === 'walk') { await g(() => window.__game.ltrSim(1.5)); sw = true; F = await R(); await view(F); await hold('walk'); } }
  ok(sw && F.walks >= 1, 'it plods slowly to a new patch of grass', { sw, walks: F.walks, eats: F.eats });
  const h0 = F.hides, r0 = F.zbrRuns, rz = await g(() => window.__game.zbrRun()); await g(() => window.__game.ltrSim(.6)); F = await R();
  ok(rz === 1 && F.zbrRuns === r0 + 1 && F.hides === h0 + 1 && (F.st === 'in' || F.st === 'hide') && F.hid >= .95, 'when the zebras gallop off it pulls into its shell', { rz, hides: F.hides, st: F.st, hid: F.hid });
  await view(F); await hold('in');
  let sp = false; for (let q = 0; q < 200 && F.st !== 'eat'; q++) { await g(() => window.__game.ltrSim(.1)); F = await R(); if (!sp && F.st === 'peek') { await g(() => window.__game.ltrSim(.5)); sp = true; F = await R(); await hold('peek'); } }
  const chron = await g(() => window.__game.chronKeys.includes('ltr499'));
  ok(sp && F.st === 'eat' && F.hid === 0 && F.peeks >= 1 && chron, 'then it peeps out and goes back to grazing', { sp, st: F.st, hid: F.hid, peeks: F.peeks, chron });
  await g(() => window.__game.ltrSim(150)); F = await R();
  ok(F.walks >= 5 && F.eats >= 1 && F.walks <= F.eats + F.hides + 1 && F.hides >= 2 && F.peeks >= 2 && F.off === 0 && F.maxOff <= .55, 'it keeps grazing and hiding as the herd comes and goes', { walks: F.walks, eats: F.eats, hides: F.hides, peeks: F.peeks, off: F.off, maxOff: F.maxOff, zbrMin: F.zbrMin, zbrRuns: F.zbrRuns });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.ltrSim(3)); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('542 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
