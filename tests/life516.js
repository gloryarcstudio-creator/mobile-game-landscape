// v516: a frigatebird soars over the atoll, chases a tropicbird coming up with a fish, makes it drop the fish and snatches it in the air
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life516', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.frb516);
  const sim = s => g(s => window.__game.frbSim(s), s);
  const W = () => g(() => window.__game.lift345 && 0);
  const camAt = (x, y, z, p, yaw, dist) => { const off = y / Math.tan(p); return cam([x - Math.sin(yaw) * off, z - Math.cos(yaw) * off, dist || 9, p, yaw]); };
  const bird = N => camAt(N.F[0], N.F[1], N.F[2], .42, .3, 8);
  const hold = async (name, aim) => { await g(() => window.__game.frbHold(true)); if (aim) await aim(await R()); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life516-' + name + '.png' }); await g(() => window.__game.frbHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await sim(4); let F = await R();
  ok(F.drawn.body === 0, 'no frigatebird while the atoll is under clouds', { on: F.on, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await sim(.5); const T = await g(() => window.__game.ftn454); await cam([T.x, T.z, 16, .8, .3]); await sim(2); F = await R();
  ok(F.on && F.k > .9 && F.st === 'soar' && F.drawn.body === 1 && F.drawn.wings === 2 && F.F[1] > 3, 'a frigatebird soars high over the atoll', F);
  await hold('soar', bird);
  const c0 = F.caught, d0 = F.drops, rc = await g(() => window.__game.frbRob()); let sw = false, st = false, sg = false, toSea = false, maxFish = -9, minFish = 9;
  for (let q = 0; q < 900 && !(F.caught > c0 && F.st === 'soar'); q++) { await sim(.05); F = await R();
    if (!sw && F.st === 'wait') { sw = true; await hold('wait', bird); }
    if (!st && F.st === 'tug') { await sim(.3); st = true; await hold('tug', bird); }
    if (F.st === 'grab') { if (F.ftnSt === 'toSea') toSea = true; if (F.fish) { maxFish = Math.max(maxFish, F.fish[1]); minFish = Math.min(minFish, F.fish[1]); } if (!sg && F.fish) { sg = true; await hold('drop', bird); } } }
  const chron = await g(() => window.__game.chronKeys.includes('frb516'));
  ok(rc === 1 && sw && st && sg && toSea && F.drops === d0 + 1 && F.caught === c0 + 1 && minFish >= .1 && chron, 'it waits by the dive, tugs the tropicbird, makes it drop the fish and snatches it', { rc, sw, st, sg, toSea, drops: F.drops, caught: F.caught, misses: F.misses, maxFish, minFish, chron, st2: F.st });
  await sim(.3); F = await R(); await hold('climb', bird);
  const f0 = F.ftnFeeds; await sim(300); F = await R();
  ok(F.tries >= 3 && F.caught >= c0 + 2 && F.misses <= F.tries / 2 && F.minUp >= .15 && F.ftnFeeds > f0, 'it keeps robbing now and then, never touching the water, and the chick still gets fed', { tries: F.tries, drops: F.drops, caught: F.caught, misses: F.misses, minUp: F.minUp, feeds: F.ftnFeeds, dives: F.ftnDives });
  await cam([20, 16, 24, .8, 0]); await sim(3); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('559 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
