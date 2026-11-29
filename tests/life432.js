// v432: a warthog family grazes on its knees on the warm land's meadow and bolts for the burrow with tails up
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life432', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.wtg432);
  await cam([30, 112, 16, .8, .3]); await g(() => window.__game.wtgSim(4)); let F = await R();
  ok(!F.init && F.bodies === 0, 'no warthogs while the warm land is under clouds', { init: F.init, bodies: F.bodies });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.wtgSim(1)); F = await R(); await cam([F.N[0], F.N[1], 8, .6, .5]); await g(() => window.__game.wtgSim(4)); F = await R();
  ok(F.init && F.k > .9 && F.bodies === 4 && F.legs === 16 && F.n >= 16 && F.near >= 3 && F.st === 'graze' && F.A.every(a => a.good), 'a sow and three piglets by their burrow on the meadow', { N: F.N, n: F.n, near: F.near, sites: F.sites, A: F.A });
  let kneel = 0, off = 0, moved = 0, p = F.A.map(a => [a.x, a.z]);
  for (let q = 0; q < 24; q++) { await g(() => window.__game.wtgSim(.5)); const s = await R(); s.A.forEach((a, i) => { if (a.kn > .8) kneel++; if (!a.good) off++; moved += Math.hypot(a.x - p[i][0], a.z - p[i][1]); }); p = s.A.map(a => [a.x, a.z]); if (s.st !== 'graze') break; }
  F = await R();
  ok(kneel > 30 && off === 0 && moved > .2 && F.A.every(a => a.tail < .2), 'they graze on their front knees and shuffle about, tails down', { kneel, off, moved, tails: F.A.map(a => a.tail) });
  await g(() => window.__game.wtgHold(true)); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life432-graze.png' }); await g(() => window.__game.wtgHold(false));
  for (let q = 0; q < 20 && F.st !== 'graze'; q++) { await g(() => window.__game.wtgSim(1)); F = await R(); }
  const r0 = F.runs, rs = await g(() => window.__game.wtgScare()); await g(() => window.__game.wtgSim(.6)); F = await R();
  ok(rs === 1 && F.st === 'run' && F.runs === r0 + 1 && F.A.every(a => a.tail > .8) && F.dust > 0, 'startled, they run for the burrow with their tails straight up', { rs, st: F.st, tails: F.A.map(a => a.tail), dust: F.dust });
  await g(() => window.__game.wtgHold(true)); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life432-run.png' }); await g(() => window.__game.wtgHold(false));
  let order = [], backing = false; off = 0;
  for (let q = 0; q < 60 && F.st === 'run'; q++) { await g(() => window.__game.wtgSim(.25)); F = await R(); F.A.forEach((a, i) => { if (a.st === 'in' && !order.includes(i)) order.push(i); if (!a.good) off++; }); if (F.A[0].st === 'back') backing = true; }
  ok(F.st === 'hide' && order.length === 4 && order[3] === 0 && backing && off === 0 && F.bodies === 0, 'the piglets dive in head first, the sow backs in last', { st: F.st, order, backing, off, bodies: F.bodies });
  for (let q = 0; q < 20 && F.st !== 'peep'; q++) { await g(() => window.__game.wtgSim(.5)); F = await R(); }
  await g(() => window.__game.wtgSim(1.2)); F = await R();
  ok(F.st === 'peep' && F.bodies === 1 && F.A[0].in > .4 && F.A[0].in < .7, 'after a while the sow peeps out', { st: F.st, bodies: F.bodies, in: F.A[0].in });
  await g(() => window.__game.wtgHold(true)); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life432-peep.png' }); await g(() => window.__game.wtgHold(false));
  off = 0; for (let q = 0; q < 40 && F.st !== 'graze'; q++) { await g(() => window.__game.wtgSim(.5)); F = await R(); F.A.forEach(a => { if (!a.good) off++; }); }
  ok(F.st === 'graze' && F.bodies === 4 && off === 0 && F.A.every(a => a.in < .05 && a.d > .3), 'then the whole family comes out and grazes again', { st: F.st, bodies: F.bodies, off, A: F.A });
  const n0 = F.runs; await g(() => window.__game.wtgSim(140)); F = await R();
  ok(F.runs >= n0 + 2 && F.A.every(a => a.good), 'now and then they bolt by themselves', { runs: F.runs - n0, st: F.st });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.wtgSim(3)); F = await R();
  ok(F.bodies === 0 && F.k === 0, 'gone when the view is in the north', { bodies: F.bodies, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('475 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
