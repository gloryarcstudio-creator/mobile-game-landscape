// v423: a moray eel leans out of a rock hole in the atoll lagoon, snaps at fish and hides from the reef shark
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life423', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const M = () => g(() => window.__game.mrn423);
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.mrnSim(4)); let F = await M();
  ok(!F.init && F.rock === 0 && F.head === 0, 'no moray while the atoll is under clouds', F);
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.mrnSim(5)); F = await M();
  ok(F.init && F.k === 1 && F.rock === 1 && F.dep > .2 && (F.st === 'hide' || (F.L > .9 && F.head === 1 && F.segs >= 6 && F.below)), 'a rock with a hole lies on the lagoon floor and the moray leans out', F);
  for (let q = 0; q < 30 && F.st !== 'out'; q++) { await g(() => window.__game.mrnSim(1)); F = await M(); }
  let bmin = 9, bmax = 0, sway = 0, p = [F.hx, F.hz];
  for (let q = 0; q < 16; q++) { await g(() => window.__game.mrnSim(.2)); const s = await M(); if (s.st !== 'out') continue; bmin = Math.min(bmin, s.b); bmax = Math.max(bmax, s.b); sway += Math.hypot(s.hx - p[0], s.hz - p[1]); p = [s.hx, s.hz]; }
  ok(bmax - bmin > .08 && sway > .02, 'it sways and keeps opening and closing its mouth', { bmin, bmax, sway });
  F = await M(); const n0 = F.snaps;
  await g(() => { const G = window.__game; G.mrnHold(true); }); const r = await g(() => { const G = window.__game; G.mrnHold(false); const r = G.mrnSnap(); G.mrnSim(.25); G.mrnHold(true); return r; }); F = await M();
  ok(r === 1 && F.st === 'snap' && F.snaps === n0 + 1 && F.b > .6, 'it lunges with a wide bite', { r, st: F.st, b: F.b, snaps: F.snaps });
  await cam([F.hx, F.hz, 5, .5, Math.atan2(Math.cos(F.h), Math.sin(F.h)) + .55]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life423-snap.png' });
  await cam([F.rx, F.rz, 9, .95, .3]); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life423-top.png' });
  await g(() => { const G = window.__game; G.mrnHold(false); G.mrnSim(.6); }); F = await M();
  ok(F.st !== 'snap', 'and goes back to watching', { st: F.st, L: F.L });
  const s0 = F.byShark, rs = await g(() => window.__game.mrnShark()); await g(() => window.__game.mrnSim(.5)); F = await M();
  ok(rs === 1 && F.st === 'hide' && F.byShark === s0 + 1 && F.L < .2, 'it ducks into the hole when the reef shark comes', { rs, st: F.st, L: F.L, byShark: F.byShark, segs: F.segs });
  let back = false; for (let q = 0; q < 40 && !back; q++) { await g(() => window.__game.mrnSim(1)); F = await M(); back = F.st === 'out' && F.L > .9; }
  ok(back, 'and leans out again once the shark has gone', { st: F.st, L: F.L });
  F = await M(); const n1 = F.snaps; await g(() => window.__game.mrnSim(70)); F = await M();
  ok(F.snaps > n1 && F.hides >= 1, 'now and then it snaps or hides by itself', { snaps: F.snaps - n1, byFish: F.byFish, hides: F.hides, byShark: F.byShark });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.mrnSim(3)); F = await M();
  ok(F.head === 0 && F.rock === 0 && F.k === 0, 'gone when the view is in the north', { head: F.head, rock: F.rock, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('466 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
