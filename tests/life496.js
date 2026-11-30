// v496: ruddy turnstones run along the atoll waterline, flip shells over, and now and then the flock swings a loop over the water
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life496', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.kms496);
  const hold = async (name) => { await g(() => window.__game.kmsHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life496-' + name + '.png' }); await g(() => window.__game.kmsHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await g(() => window.__game.kmsSim(4)); let F = await R();
  ok(!F.init && F.drawn.birds === 0, 'no turnstones while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.kmsSim(1)); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.kmsSim(2)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .9 && F.n >= 16 && far(F.mdkD, 3) && far(F.ghcD, 2.5) && far(F.skrD, 2.5) && far(F.htcD, 2.5) && F.drawn.birds === 5 && F.drawn.shells >= 3 && F.st === 'feed' && F.onWet, 'five turnstones and some shells on the wet edge of the atoll', F);
  const yaw = Math.atan2(F.wd[0], F.wd[1]);
  await cam([F.x, F.z, 9, .75, yaw]); await g(() => window.__game.kmsSim(.3)); await hold('feed');
  let sf = false; for (let q = 0; q < 300 && !sf; q++) { await g(() => window.__game.kmsSim(.05)); F = await R(); if (F.birds.includes('flip')) { sf = true; await hold('flip'); } }
  await g(() => window.__game.kmsSim(1)); F = await R(); const chron = await g(() => window.__game.chronKeys.includes('kms496'));
  ok(sf && F.flips >= 1 && F.shellsFlipped >= 1 && F.walks >= 3 && chron, 'they run about and flip shells over with their bills', { sf, flips: F.flips, shellsFlipped: F.shellsFlipped, walks: F.walks, pecks: F.pecks, chron });
  for (let q = 0; q < 40 && F.st !== 'feed'; q++) { await g(() => window.__game.kmsSim(.2)); F = await R(); }
  const f0 = F.flushes, rc = await g(() => window.__game.kmsFlush()); await g(() => window.__game.kmsSim(1.4)); F = await R();
  ok(rc === 1 && F.flushes === f0 + 1 && F.st === 'fly' && F.drawn.wings === 10, 'the flock takes off together', { rc, st: F.st, drawn: F.drawn });
  await cam([F.x + F.wd[0] * .9, F.z + F.wd[1] * .9, 10, .7, .3]); await hold('fly');
  for (let q = 0; q < 40 && F.st !== 'feed'; q++) { await g(() => window.__game.kmsSim(.1)); F = await R(); }
  ok(F.st === 'feed' && F.landings >= 1 && F.onWet && F.drawn.wings === 0 && F.minFly >= .25, 'swings a loop over the water and lands on the edge again', { st: F.st, landings: F.landings, onWet: F.onWet, minFly: F.minFly });
  await g(() => window.__game.kmsSim(150)); F = await R();
  ok(F.flushes >= 6 && F.landings >= 6 && F.flips >= 15 && F.walks >= 80 && F.pecks >= 80 && F.maxOff <= 1.25 && F.maxGap <= .03 && F.onWet, 'they keep feeding, flipping shells and flying loops', { flushes: F.flushes, landings: F.landings, flips: F.flips, walks: F.walks, pecks: F.pecks, maxOff: F.maxOff, maxGap: F.maxGap, onWet: F.onWet });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.kmsSim(3)); F = await R();
  ok(F.drawn.birds === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('539 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
