// v449: an African fish eagle by the warm land lake calls from its tree, dives for a fish and eats it on the crown
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life449', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.orl449);
  await cam([25, 112, 14, .8, .3]); await g(() => window.__game.orlSim(4)); let F = await R();
  ok(!F.init && F.drawn.bird === 0, 'no eagle while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.orlSim(1)); F = await R(); await cam([F.tree[0], F.tree[1], 9, .35, .5]); await g(() => window.__game.orlSim(1.5)); F = await R();
  ok(F.init && F.k > .9 && F.F >= 4 && F.fd >= 1.2 && F.fd <= 6 && F.st === 'perch' && F.onTop < .05 && F.drawn.bird === 1 && F.drawn.wings === 0 && (F.eleD === null || F.eleD >= 1.5), 'a fish eagle on a tree crown by the lake', F);
  await g(() => window.__game.orlHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life449-perch.png' }); await g(() => window.__game.orlHold(false));
  let r = await g(() => window.__game.orlCall()); await g(() => window.__game.orlSim(.8)); await g(() => window.__game.orlHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life449-call.png' }); await g(() => window.__game.orlHold(false)); F = await R();
  ok(r === 1 && F.calls >= 1, 'it throws its head back and calls', { r, calls: F.calls });
  await g(() => window.__game.orlSim(1.5)); r = await g(() => window.__game.orlHunt()); F = await R();
  let shotD = false, shotG = false, shotE = false;
  for (let q = 0; q < 200 && (F.catches < 1 || F.st !== 'perch' || !shotE); q++) { await g(() => window.__game.orlSim(.15)); F = await R();
    if (!shotD && F.st === 'dive' && F.u > .5) { shotD = true; await g(() => window.__game.orlHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life449-dive.png' }); await g(() => window.__game.orlHold(false)); }
    if (!shotG && F.st === 'climb' && F.u < .4) { shotG = true; await g(() => window.__game.orlHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life449-grab.png' }); await g(() => window.__game.orlHold(false)); }
    if (!shotE && F.st === 'eat' && F.fish < .8) { shotE = true; await g(() => window.__game.orlHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life449-eat.png' }); await g(() => window.__game.orlHold(false)); } }
  ok(r === 1 && F.catches === 1 && F.eats === 1 && F.st === 'perch' && F.minY > -.01 && F.hipD >= 1.2 && shotD && shotG && shotE && F.onTop < .05, 'it dives, grabs a fish, flies back and eats it on the crown', { r, catches: F.catches, eats: F.eats, st: F.st, minY: F.minY, hipD: F.hipD, shotD, shotG, shotE });
  await g(() => window.__game.orlSim(70)); F = await R();
  ok(F.catches >= 2 && F.calls >= 4 && F.minY > -.01 && F.hipD >= 1.2, 'more calls and catches over time', { catches: F.catches, calls: F.calls, minY: F.minY, hipD: F.hipD, chron: await g(() => window.__game.obs.total) });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.orlSim(3)); F = await R();
  ok(F.drawn.bird === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('492 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
