// v451: a jacana family on lily pads at the warm land lake; the father hides his chicks under his wings
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life451', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.jcn451);
  await cam([25, 112, 14, .8, .3]); await g(() => window.__game.jcnSim(4)); let F = await R();
  ok(!F.init && F.drawn.adult === 0, 'no jacanas while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.jcnSim(1)); F = await R(); await cam([F.x, F.z, 9, .35, .5]); await g(() => window.__game.jcnSim(1.5)); F = await R();
  ok(F.init && F.k > .9 && F.pads >= 8 && F.gap >= .17 && F.depth[0] >= .06 && F.deepD >= 1.6 && (F.eleD === null || F.eleD >= 2) && F.A.on && F.C.every(c => c.on) && F.drawn.adult === 1 && F.drawn.chicks === 2 && F.drawn.legs === 6, 'a jacana father and two chicks on lily pads in the shallows', F);
  await g(() => window.__game.jcnHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life451-pads.png' }); await g(() => window.__game.jcnHold(false));
  let off = 0, minHip = 99;
  for (let q = 0; q < 120; q++) { await g(() => window.__game.jcnSim(.25)); F = await R(); if (F.st === 'calm' && F.A.st !== 'walk' && !F.A.on) off++; if (F.hippo !== null) minHip = Math.min(minHip, F.hippo); if (F.st !== 'calm') break; }
  ok(F.walks >= 3 && off === 0 && minHip >= 1.2, 'he walks from pad to pad and stops only on pads; the hippo keeps away', { walks: F.walks, pecks: F.pecks, off, minHip });
  const r = await g(() => window.__game.jcnHide()); let hid = false;
  for (let q = 0; q < 40 && !hid; q++) { await g(() => window.__game.jcnSim(.25)); F = await R(); hid = F.st === 'hide'; }
  ok((r === 1 || r === 'Уже прячутся') && hid && F.A.tent > .9 && F.C.every(c => c.tuck === 1 && c.dA < .06), 'the chicks run to him and hide under his wings, legs dangling', { r, st: F.st, A: F.A, C: F.C });
  await g(() => window.__game.jcnHold(true)); await cam([F.x, F.z, 9, .15, 1.4]); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life451-hide.png' }); await cam([F.x, F.z, 9, .35, .5]); await g(() => window.__game.jcnHold(false));
  await g(() => window.__game.jcnSim(9)); F = await R();
  ok(F.st === 'calm' && F.C.every(c => c.tuck === 0) && F.A.tent < .1, 'they come out again', { st: F.st, A: F.A, C: F.C });
  await g(() => window.__game.jcnSim(60)); F = await R();
  ok(F.hides >= 2 && F.walks >= 8 && (F.hippo === null || F.hippo >= 1.2), 'more walks and hides over time', { hides: F.hides, walks: F.walks, chron: await g(() => window.__game.obs.total) });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.jcnSim(3)); F = await R();
  ok(F.drawn.adult === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('494 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
