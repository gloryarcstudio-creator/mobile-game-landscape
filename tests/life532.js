// v532: a hamerkop on the warm land wades in the shallows for frogs and carries sticks to its huge domed nest in a tree
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life532', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.hmk532);
  const sim = s => g(s => window.__game.hmkSim(s), s);
  const camAt = (x, y, z, p, yaw, dist) => { const off = (y - 1.2) / Math.tan(p); return cam([x - Math.sin(yaw) * off, z - Math.cos(yaw) * off, dist || 9, p, yaw]); };
  const shot = async (name, b, p, yaw) => { await g(() => window.__game.hmkHold(true)); await camAt(b[0], b[1], b[2], p || .45, yaw === undefined ? .3 : yaw, 9); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life532-' + name + '.png' }); await g(() => window.__game.hmkHold(false)); };
  await cam([30, 112, 14, .8, .3]); await sim(4); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no hamerkop while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await sim(.5); F = await R(); if (F.init) await cam([F.tx, F.tz, 12, .8, .3]); await sim(1.5); F = await R();
  ok(F.init && F.k > .9 && F.nW >= 6 && F.nD >= 4 && F.drawn.body === 1 && F.drawn.nest === 1 && F.n === 6, 'a hamerkop with a nest by the water on the warm land', F);
  const s0 = F.stabs; let moved = 0, p = [F.x, F.z], deep = 0;
  for (let q = 0; q < 40; q++) { await sim(.5); const s = await R(); if (s.st === 'wade') { moved += Math.hypot(s.x - p[0], s.z - p[1]); } p = [s.x, s.z]; F = s; }
  ok(moved > .3 && F.stabs > s0 && F.maxDepth <= .1, 'it wades in the shallows and stabs for frogs', { moved, stabs: F.stabs - s0, maxDepth: F.maxDepth });
  await shot('wade', [F.x, F.y + .15, F.z], .35, Math.atan2(F.x - F.tx, F.z - F.tz));
  let rc = 'x'; for (let q = 0; q < 30 && rc !== 1; q++) { rc = await g(() => window.__game.hmkStick()); if (rc !== 1) await sim(.5); }
  F = await R(); const n0 = F.n; let seen = {}, carry = false, shotF = false, shotN = false;
  for (let q = 0; q < 120; q++) { await sim(.2); const s = await R(); seen[s.st] = (seen[s.st] || 0) + 1; if (s.stick && s.st === 'fly') carry = true;
    if (!shotF && s.st === 'fly' && s.stick && s.drawn.wings === 2) { shotF = true; await shot('fly', [s.x, s.y, s.z], .3, F.yaw); }
    if (!shotN && s.st === 'add') { shotN = true; await shot('nest', [s.x, s.y, s.z], .3, F.yaw); }
    F = s; if (s.st === 'wade' && seen.add) break; }
  const chron = await g(() => window.__game.chronKeys.includes('hmk532'));
  ok(rc === 1 && seen.fly && seen.pick && seen.add && carry && F.n === n0 + 1 && F.st === 'wade' && F.maxAlt >= .3 && chron, 'it fetches a stick and works it into the nest', { rc, seen, carry, n: F.n, maxAlt: F.maxAlt, chron });
  await shot('nest2', [F.N[0], F.N[1], F.N[2]], .2, F.yaw + .5);
  const a1 = F.added; await sim(120); F = await R();
  ok(F.added >= a1 + 3 && F.n <= 24 && F.maxDepth <= .1,  'it keeps building by itself', { added: F.added - a1, n: F.n, maxDepth: F.maxDepth });
  await cam([20, 16, 24, .8, 0]); await sim(3); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('574 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
