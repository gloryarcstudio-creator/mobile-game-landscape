// v430: a rhino with oxpeckers grazes on the warm land's meadow and rolls in its mud wallow
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life430', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.rhn430);
  await cam([34, 110, 16, .8, .3]); await g(() => window.__game.rhnSim(4)); let F = await R();
  ok(!F.init && F.body === 0, 'no rhino while the warm land is under clouds', { init: F.init, body: F.body });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.rhnSim(1)); F = await R(); await cam([F.x, F.z, 10, .55, .5]); await g(() => window.__game.rhnSim(2)); F = await R();
  ok(F.init && F.k > .9 && F.body === 1 && F.pool === 1 && F.nb === 2 && F.st === 'graze' && F.hd < -.3 && F.onLand, 'a rhino grazes by its mud wallow', { H: F.H, P: F.P, sites: F.sites, st: F.st, hd: F.hd });
  let hops = 0, onBack = 0, last = F.birds.map(b => b.sp);
  for (let q = 0; q < 16; q++) { await g(() => window.__game.rhnSim(.5)); const s = await R(); s.birds.forEach((b, i) => { if (b.sp !== last[i]) hops++; if ((b.st === 'sit' || b.st === 'hop') && b.y > s.groundY + .45) onBack++; }); last = s.birds.map(b => b.sp); }
  ok(hops >= 1 && onBack > 20, 'two oxpeckers ride on its back and hop about', { hops, onBack });
  await g(() => window.__game.rhnHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life430-graze.png' }); await g(() => window.__game.rhnHold(false));
  const r = await g(() => window.__game.rhnGo()); let off = 0;
  for (let q = 0; q < 40 && F.st !== 'roll'; q++) { await g(() => window.__game.rhnSim(.5)); F = await R(); if (!F.onLand) off++; }
  await g(() => window.__game.rhnSim(2.5)); F = await R();
  ok(r === 1 && F.st === 'roll' && off === 0 && Math.hypot(F.x - F.P[0], F.z - F.P[1]) < .1 && F.lie > .9 && Math.abs(F.roll) > .1 && F.mud > .4, 'it walks to the wallow, lies down and rolls in the mud', { r, st: F.st, off, lie: F.lie, roll: F.roll, mud: F.mud });
  ok(F.birds.every(b => b.st === 'fly' && b.y > F.groundY + .6) && F.drops > 0, 'the oxpeckers fly up and circle, mud splashes', { birds: F.birds, drops: F.drops });
  await g(() => window.__game.rhnHold(true)); await cam([F.x, F.z, 9, .45, .5]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life430-roll.png' }); await g(() => window.__game.rhnHold(false));
  let home = false; off = 0; for (let q = 0; q < 40 && !home; q++) { await g(() => window.__game.rhnSim(.5)); F = await R(); if (!F.onLand) off++; home = F.st === 'graze'; }
  ok(home && off === 0 && F.mud > .5 && F.tint[0] < .85 && F.birds.every(b => b.st === 'sit' || b.st === 'hop' || b.st === 'land'), 'it gets up muddy, walks back and the birds land again', { st: F.st, mud: F.mud, tint: F.tint, birds: F.birds.map(b => b.st) });
  await g(() => window.__game.rhnHold(true)); await cam([F.x, F.z, 9, .45, .5]); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life430-muddy.png' }); await g(() => window.__game.rhnHold(false));
  const m0 = F.mud; await g(() => window.__game.rhnSim(10)); F = await R();
  ok(F.st === 'graze' && F.mud < m0 - .08, 'the mud slowly dries while it grazes', { m0, mud: F.mud });
  const r0 = F.rolls; await g(() => window.__game.rhnSim(60)); F = await R();
  ok(F.rolls > r0, 'it goes back to the wallow by itself', { rolls: F.rolls - r0, st: F.st });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.rhnSim(3)); F = await R();
  ok(F.body === 0 && F.k === 0, 'gone when the view is in the north', { body: F.body, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('473 записи')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
