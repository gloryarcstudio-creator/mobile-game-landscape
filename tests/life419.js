// v419: small lilac lightning in the dark cloud of the smoking hill at dusk
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life419', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  await cam([44.6, 115.4, 26, .45, .4]); await g(() => { const G = window.__game; G.vlkBreath(); G.vlmSim(2); }); let V = await g(() => window.__game.vlm419);
  ok(V.total === 0, 'no lightning while the warm land is under clouds', V);
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); G.windSet(0.3, .3); }); await pg.waitForTimeout(800);
  await g(() => window.__game.vlmSim(12)); await g(() => { const G = window.__game; G.vlkBreath(); G.vlmSim(1.8); }); V = await g(() => window.__game.vlm419);
  ok(V.total === 0, 'no lightning when the hill breathes by day', V);
  await g(() => window.__game.setEve(1)); await pg.waitForTimeout(800); await g(() => window.__game.vlmSim(4));
  await g(() => { const G = window.__game; G.vlkBreath(); G.vlmHold(true); }); let shot = null;
  for (let q = 0; q < 40 && !shot; q++) { await g(() => { const G = window.__game; G.vlmHold(false); G.vlmSim(.05); G.vlmHold(true); }); const s = await g(() => window.__game.vlm419); if (s.segs >= 5) shot = s; }
  if (shot) { await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life419-bolt.png' }); }
  await g(() => { const G = window.__game; G.vlmHold(false); G.vlmSim(1.6); }); V = await g(() => window.__game.vlm419);
  ok(shot && shot.flash > 0 && V.total >= 3, 'bolts flicker in the dark cloud at dusk', { shot, total: V.total });
  await g(() => window.__game.vlmSim(2)); V = await g(() => window.__game.vlm419);
  ok(V.bolts === 0 && V.segs === 0 && V.flash === 0, 'they are gone after the breath', V);
  console.log('help count', await g(() => document.body.innerHTML.includes('462 записи')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
