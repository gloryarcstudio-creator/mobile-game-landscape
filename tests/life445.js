// v445: carmine bee-eaters on a dead tree catch bees in the air and beat them on the branch
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life445', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.shk445);
  await cam([25, 112, 14, .8, .3]); await g(() => window.__game.shkSim(4)); let F = await R();
  ok(!F.init && F.drawn.birds === 0, 'no bee-eaters while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.shkSim(1)); F = await R(); await cam([F.x, F.z, 9, .35, .5]); await g(() => window.__game.shkSim(1)); F = await R();
  ok(F.init && F.k > .9 && F.near >= 3 && F.perches === 5 && F.drawn.tree === 1 && F.drawn.birds === 5 && F.bees === 6 && F.beeMinY >= .3 && F.B.filter(b => b.dP < .01).length >= 4, 'five bee-eaters on a dead tree, bees about', F);
  await g(() => window.__game.shkHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life445-perch.png' }); await g(() => window.__game.shkHold(false));
  let shotC = false, shotB = false, maxOut = 0;
  for (let q = 0; q < 400 && (F.catches < 4 || !shotC || !shotB); q++) { await g(() => window.__game.shkSim(.15)); F = await R(); maxOut = Math.max(maxOut, F.B.filter(b => b.st === 'chase' || b.st === 'fly').length);
    if (!shotC && F.B.some(b => b.st === 'chase')) { shotC = true; await g(() => window.__game.shkHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life445-chase.png' }); await g(() => window.__game.shkHold(false)); }
    if (!shotB && F.B.some(b => b.st === 'beat')) { shotB = true; await g(() => window.__game.shkHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life445-beat.png' }); await g(() => window.__game.shkHold(false)); } }
  ok(F.sallies >= 4 && F.catches >= 4 && F.beats >= 12 && F.maxD >= .9 && maxOut <= 2 && shotC && shotB, 'they dart out, snap bees, fly back and beat them on the branch', { sallies: F.sallies, catches: F.catches, beats: F.beats, maxD: F.maxD, maxOut, shotC, shotB });
  await g(() => window.__game.shkSim(30)); F = await R();
  ok(F.bees >= 4 && F.B.every(b => b.y > .2), 'bees come back and the birds never touch the ground', { bees: F.bees, B: F.B });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.shkSim(3)); F = await R();
  ok(F.drawn.birds === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('488 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
