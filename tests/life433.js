// v433: weaver birds weave hanging grass nests on a tree of the warm land; the male displays upside down and the female moves in
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life433', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.wvr433);
  await cam([30, 112, 16, .8, .3]); await g(() => window.__game.wvrSim(4)); let F = await R();
  ok(!F.init && F.drawn.birds === 0, 'no weavers while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.wvrSim(1)); F = await R(); await cam([F.tree[0], F.tree[1], 5, .35, .5]); await g(() => window.__game.wvrSim(3)); F = await R();
  ok(F.init && F.k > .9 && F.G >= 4 && F.drawn.nests === 5 && F.drawn.birds === 3 && F.nests.filter(p => p >= 1).length === 4, 'a tree with four woven nests and one begun', { tree: F.tree, c: F.c, sc: F.sc, G: F.G, nests: F.nests, drawn: F.drawn, sites: F.sites });
  let ground = 0, carry = 0, weave = 0; const t0 = F.trips, p0 = F.nests[F.b];
  for (let q = 0; q < 60; q++) { await g(() => window.__game.wvrSim(.5)); const s = await R(); const M = s.birds[0]; if (M.st === 'peck' && M.y - M.gy < .1) ground++; if (M.carry) carry++; if (M.st === 'weave') weave++; if (s.st !== 'fetch') break; }
  F = await R();
  ok(ground > 0 && carry > 0 && weave > 0 && F.trips > t0 && (F.nests[F.b] > p0 || F.st !== 'fetch'), 'the male fetches grass from the ground and weaves it into the new nest', { ground, carry, weave, trips: F.trips - t0, nests: F.nests });
  await g(() => window.__game.wvrHold(true)); await cam([F.tree[0], F.tree[1], 2.6, .3, 3.6]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life433-nests.png' }); await g(() => window.__game.wvrHold(false));
  for (let q = 0; q < 30 && F.st !== 'fetch'; q++) { await g(() => window.__game.wvrSim(1)); F = await R(); }
  const b0 = F.b, occ0 = F.occ, a0 = F.accepted, rd = await g(() => window.__game.wvrDone());
  let disp = false, up = false; for (let q = 0; q < 60 && !disp; q++) { await g(() => window.__game.wvrSim(.5)); F = await R(); disp = F.st === 'display'; up = F.birds[0].up === 1; }
  await g(() => window.__game.wvrSim(1)); F = await R();
  ok(rd === 1 && disp && F.nests[b0] === 1 && F.birds[0].st === 'display' && F.birds[0].up === 1 && F.birds[0].y > F.birds[0].gy + .15, 'the nest is done and he hangs upside down under it, flapping', { rd, st: F.st, nests: F.nests, M: F.birds[0] });
  await g(() => window.__game.wvrHold(true)); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life433-display.png' }); await g(() => window.__game.wvrHold(false));
  let insp = false; for (let q = 0; q < 40 && F.st === 'display'; q++) { await g(() => window.__game.wvrSim(.5)); F = await R(); if (F.birds[3].st === 'inspect') insp = true; }
  ok(insp && F.accepted === a0 + 1 && F.occ === b0 && F.birds[3].st === 'in' && F.st !== 'display' && F.b !== b0, 'the female inspects it and moves in; he starts the next one', { insp, accepted: F.accepted, occ0, occ: F.occ, st: F.st, b: F.b, nests: F.nests });
  let tore = false; for (let k = 0; k < 4 && !tore; k++) { for (let q = 0; q < 30 && F.st !== 'fetch'; q++) { await g(() => window.__game.wvrSim(1)); F = await R(); } if (F.st === 'tear') { tore = true; break; } await g(() => window.__game.wvrDone()); for (let q = 0; q < 80 && F.st !== 'tear'; q++) { await g(() => window.__game.wvrSim(.5)); F = await R(); if (F.st === 'tear') tore = true; } }
  let fib = 0; for (let q = 0; q < 12 && F.st === 'tear'; q++) { await g(() => window.__game.wvrSim(.5)); F = await R(); fib = Math.max(fib, F.fibres); }
  ok(tore && fib > 0 && F.tears >= 1 && F.nests.filter(p => p > 0).length === 7, 'when no spot is free he tears down an old empty nest and rebuilds it', { tore, fib, tears: F.tears, nests: F.nests, st: F.st });
  const tr = F.trips; await g(() => window.__game.wvrSim(120)); F = await R();
  ok(F.trips > tr + 5 && F.birds.every(B => B.st === 'in' || B.y > B.gy - .05), 'he keeps weaving by himself', { trips: F.trips - tr, st: F.st, nests: F.nests });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.wvrSim(3)); F = await R();
  ok(F.drawn.birds === 0 && F.drawn.nests === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('476 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
