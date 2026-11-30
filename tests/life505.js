// v505: two bat-eared foxes doze by the aardvark's burrow, pounce on a beetle, and at dusk follow the aardvark for termites
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life505', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.otc505);
  const aim = (x, y, z, yaw, p) => { const off = (y + .15 - 1.2) / Math.tan(p); return cam([x - Math.sin(yaw) * off, z - Math.cos(yaw) * off, 9, p, yaw]); };
  const atFox = (F, i) => aim(F.P[i][0], F.y, F.P[i][1], -F.P[i][2] + .5, .45);
  const atBoth = F => aim((F.P[0][0] + F.P[1][0]) / 2, F.y, (F.P[0][1] + F.P[1][1]) / 2, -F.ory.ah + .4, .5);
  const hold = async (name, at) => { await g(() => window.__game.otcHold(true)); await at(await R()); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life505-' + name + '.png' }); await g(() => window.__game.otcHold(false)); };
  await cam([24, 112, 14, .9, .3]); await g(() => window.__game.otcSim(4)); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no foxes while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.otcSim(1)); F = await R();
  await cam([F.ory.x, F.ory.z, 12, .9, .3]); await g(() => window.__game.otcSim(2)); F = await R();
  ok(F.init && F.k > .9 && F.ory.st === 'in' && F.F.every(s => s === 'lie') && F.drawn.body === 2 && F.drawn.head === 2 && F.R.length === 2, 'two bat-eared foxes doze by the aardvark burrow', F);
  await hold('rest', atBoth);
  const p0 = F.pounces, rc = await g(() => window.__game.otcWake()); let sl = false, sp = false;
  for (let q = 0; q < 300 && !(F.pounces > p0 && F.F.every(s => s === 'lie')); q++) { await g(() => window.__game.otcSim(.05)); F = await R();
    const i = F.F.findIndex(s => s === 'listen'); if (!sl && i >= 0 && q > 2) { await g(() => window.__game.otcSim(.6)); sl = true; await hold('listen', N => atFox(N, i)); }
    const j = F.F.findIndex(s => s === 'pounce'); if (!sp && j >= 0) { await g(() => window.__game.otcSim(.15)); sp = true; await hold('pounce', N => atFox(N, j)); } }
  const chron = await g(() => window.__game.chronKeys.includes('otc505'));
  ok(rc === 1 && sl && sp && F.pounces === p0 + 1 && F.rests >= 1 && F.F.every(s => s === 'lie') && chron, 'one gets up, listens for a beetle, pounces and lies down again', { rc, sl, sp, pounces: F.pounces, rests: F.rests, F: F.F, chron });
  await g(() => window.__game.setEve(.8)); await pg.waitForTimeout(1500);
  let ss = false; for (let q = 0; q < 400 && !ss; q++) { await g(() => window.__game.otcSim(.1)); F = await R(); if (F.ory.st === 'dig' && F.F.every(s => s === 'snap')) { await g(() => window.__game.otcSim(.4)); ss = true; await hold('snap', atBoth); } }
  ok(ss && F.snaps >= 2 && F.follows >= 2, 'at dusk they follow the aardvark and snap up termites while it digs', { ss, snaps: F.snaps, follows: F.follows, ory: F.ory });
  await g(() => window.__game.otcSim(120)); F = await R();
  ok(F.snaps >= 10 && F.follows >= 10 && F.maxFar <= .7 && F.maxGap <= .03 && F.minSep >= .12, 'they keep following it about all evening', { snaps: F.snaps, follows: F.follows, maxFar: F.maxFar, maxGap: F.maxGap, minSep: F.minSep, digs: F.ory.digs });
  await g(() => window.__game.setEve(0)); await pg.waitForTimeout(1500);
  for (let q = 0; q < 160 && !(F.ory.st === 'in' && F.F.every(s => s === 'lie')); q++) { await g(() => window.__game.otcSim(.25)); F = await R(); }
  ok(F.ory.st === 'in' && F.F.every(s => s === 'lie'), 'when the aardvark goes home they lie down by the burrow again', { ory: F.ory.st, F: F.F });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.otcSim(3)); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('548 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
