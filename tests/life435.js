// v435: a dung beetle shapes a ball at a dung pat on the warm land's meadow, rolls it away backwards and buries it
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life435', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.scb435);
  await cam([30, 112, 14, .8, .3]); await g(() => window.__game.scbSim(4)); let F = await R();
  ok(!F.init && F.drawn.pat === 0, 'no beetle while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.scbSim(1)); F = await R(); await cam([F.C[0], F.C[1], 6, .6, .5]); await g(() => window.__game.scbSim(2)); F = await R();
  ok(F.init && F.k > .9 && F.drawn.pat === 1 && F.near >= 3 && (F.tree === null || F.tree >= 2.5), 'a dung pat on the open meadow', { C: F.C, near: F.near, tree: F.tree, sites: F.sites, st: F.st });
  for (let q = 0; q < 30 && F.st === 'gone'; q++) { await g(() => window.__game.scbSim(1)); F = await R(); }
  let flewY = 0; for (let q = 0; q < 12 && F.st === 'fly'; q++) { await g(() => window.__game.scbSim(.25)); F = await R(); flewY = Math.max(flewY, F.y - F.gy); }
  ok(flewY > .15 && F.st === 'make', 'a beetle flies in and lands by the pat', { flewY, st: F.st });
  await g(() => window.__game.scbSim(3)); F = await R();
  ok(F.st === 'make' && F.grow > .4 && F.grow < 1 && F.drawn.ball === 1, 'it shapes a ball of dung', { grow: F.grow, drawn: F.drawn });
  await g(() => window.__game.scbSim(3)); F = await R(); const b0 = F.fromC;
  let off = 0, back = 0, dance = 0; for (let q = 0; q < 12; q++) { await g(() => window.__game.scbSim(.5)); const s = await R(); if (!s.good) off++; if (s.st === 'roll') back++; if (s.st === 'dance') dance++; }
  F = await R();
  ok(F.grow === 1 && F.fromC > b0 + .2 && off === 0 && back > 3, 'it rolls the ball away, walking backwards', { from: [b0, F.fromC], off, back, st: F.st });
  await cam([F.ball[0], F.ball[1], 3, .45, .5]); await g(() => window.__game.scbHold(true)); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life435-roll.png' }); await g(() => window.__game.scbHold(false));
  for (let q = 0; q < 40 && F.st !== 'dance'; q++) { await g(() => window.__game.scbSim(.25)); F = await R(); }
  await g(() => window.__game.scbSim(.6)); F = await R();
  ok(F.st === 'dance' && F.y > F.gy + .1 && F.dances >= 1, 'now and then it climbs on top of the ball to look around', { st: F.st, y: F.y, gy: F.gy, dances: F.dances });
  await g(() => window.__game.scbHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life435-dance.png' }); await g(() => window.__game.scbHold(false));
  let dig = false, sp = 0; for (let q = 0; q < 80 && F.st !== 'gone'; q++) { await g(() => window.__game.scbSim(.5)); F = await R(); if (F.st === 'dig') { dig = true; sp = Math.max(sp, F.specks); } }
  ok(dig && sp > 0 && F.st === 'gone' && F.buried >= 1 && F.drawn.body === 0 && F.drawn.ball === 0 && F.drawn.pat === 1, 'at the end of its way it buries the ball', { dig, sp, st: F.st, buried: F.buried, drawn: F.drawn });
  const n0 = F.balls; await g(() => window.__game.scbSim(90)); F = await R();
  ok(F.balls >= n0 + 1 && F.buried >= 2, 'later another beetle comes', { balls: F.balls - n0, buried: F.buried, st: F.st });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.scbSim(3)); F = await R();
  ok(F.drawn.pat === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('478 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
