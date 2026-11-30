// v498: day geckos on the coconut crab's palm scurry about the trunk, snap up flies and dodge round the trunk when the crab climbs
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life498', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.gko498);
  const hold = async (name) => { await g(() => window.__game.gkoHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life498-' + name + '.png' }); await g(() => window.__game.gkoHold(false)); };
  const view = (F, i) => cam([F.pos[i][0], F.pos[i][2], 9, .36, Math.atan2(Math.cos(F.a[i]), Math.sin(F.a[i]))]);
  await cam([60, 116, 14, .8, .3]); await g(() => window.__game.gkoSim(4)); let F = await R();
  ok(!F.init && F.drawn.geckos === 0, 'no geckos while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.gkoSim(1)); F = await R(); await cam([F.palm[0], F.palm[1], 9, .3, .5]); await g(() => window.__game.gkoSim(1.5)); F = await R();
  ok(F.init && F.k > .9 && F.drawn.geckos === 2 && F.maxGap <= .002 && F.t.every(t => t >= .2 && t <= .78), 'two day geckos cling to the palm trunk', F);
  await view(F, 0); await g(() => window.__game.gkoSim(.2)); await hold('sit');
  for (let q = 0; q < 40 && F.fly; q++) { await g(() => window.__game.gkoSim(.2)); F = await R(); }
  const c0 = F.catches, rc = await g(() => window.__game.gkoFly()); F = await R(); let sa = false;
  for (let q = 0; q < 60 && F.catches === c0; q++) { await g(() => window.__game.gkoSim(.05)); F = await R(); if (!sa && F.st.includes('aim')) { sa = true; const i = F.st.indexOf('aim'); await view(F, i); await hold('aim'); } }
  await g(() => window.__game.gkoSim(.3)); const chron = await g(() => window.__game.chronKeys.includes('gko498')); F = await R();
  ok(rc === 1 && sa && F.catches === c0 + 1 && !F.fly && chron, 'a fly buzzes near, a gecko darts and snaps it up', { rc, sa, catches: F.catches, fly: F.fly, chron });
  const d0 = F.dodges, rk = await g(() => window.__game.kkrGo()); let sd = false;
  for (let q = 0; q < 400 && !(F.dodges > d0 && F.crabSt === 'home'); q++) { await g(() => window.__game.gkoSim(.25)); F = await R(); if (!sd && F.st.includes('flee')) { sd = true; const i = F.st.indexOf('flee'); await view(F, i); await hold('dodge'); } }
  ok(rk === 1 && F.dodges > d0 && sd && F.minCrab >= .05, 'when the coconut crab climbs past, they scuttle round the trunk', { rk, dodges: F.dodges, sd, minCrab: F.minCrab, crabSt: F.crabSt });
  await g(() => window.__game.gkoSim(150)); F = await R();
  ok(F.catches >= 10 && F.moves >= 30 && F.maxGap <= .002 && F.t.every(t => t >= .2 && t <= .78), 'they keep hunting flies and scurrying on the trunk', { catches: F.catches, moves: F.moves, dodges: F.dodges, flies: F.flies, maxGap: F.maxGap, minCrab: F.minCrab });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.gkoSim(3)); F = await R();
  ok(F.drawn.geckos === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('541 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
