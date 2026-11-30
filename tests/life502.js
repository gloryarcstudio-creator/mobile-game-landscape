// v502: a crab plover strolls the atoll beach by the ghost crabs, runs at a crab, the crabs vanish and it probes a burrow in vain
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life502', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.drm502);
  const side = (F, p) => cam([F.x, F.z, 9, p, -F.h]);
  const hold = async (name, F) => { await g(() => window.__game.drmHold(true)); if (F) { const N = await R(); await side(N, .55); } await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life502-' + name + '.png' }); await g(() => window.__game.drmHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await g(() => window.__game.drmSim(4)); let F = await R();
  ok(!F.init && F.drawn === 0, 'no crab plover while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.drmSim(1)); F = await R();
  await cam([F.ghc[0], F.ghc[1], 12, .9, .3]); await g(() => window.__game.drmSim(2)); F = await R();
  ok(F.init && F.k > .9 && F.n >= 8 && F.holeD >= .3 && F.drawn === 1 && F.off === 0, 'a crab plover on the beach by the ghost crabs', F);
  await side(F, .55); await g(() => window.__game.drmSim(.2)); await hold('stand', 1);
  let w = false; for (let q = 0; q < 80 && !w; q++) { await g(() => window.__game.drmSim(.1)); F = await R(); if (F.st === 'walk') { await g(() => window.__game.drmSim(.4)); w = true; await hold('walk', 1); } }
  for (let q = 0; q < 60 && F.ghcSt !== 'out'; q++) { await g(() => window.__game.drmSim(.2)); F = await R(); }
  for (let q = 0; q < 40 && !(F.st === 'stand' || F.st === 'walk'); q++) { await g(() => window.__game.drmSim(.2)); F = await R(); }
  const h0 = F.hunts, p0 = F.probes, s0 = F.ghcScares, rc = await g(() => window.__game.drmHunt()); F = await R();
  let sr = false, sp = false, ss = false;
  for (let q = 0; q < 120 && !(F.probes > p0 && F.st === 'walk'); q++) { await g(() => window.__game.drmSim(.05)); F = await R();
    if (!sr && F.st === 'run' && F.ghcSt === 'scare') { sr = true; await hold('run', 1); }
    if (!sp && F.st === 'probe') { await g(() => window.__game.drmSim(.15)); sp = true; await hold('probe', 1); }
    if (!ss && F.st === 'shake') { ss = true; } }
  const chron = await g(() => window.__game.chronKeys.includes('drm502'));
  ok(rc === 1 && F.hunts === h0 + 1 && F.ghcScares > s0 && sr && sp && ss && F.probes === p0 + 1 && F.minHole <= .2 && chron, 'it runs at a crab, the crabs vanish, it probes a burrow and gives up', { rc, hunts: F.hunts, ghcScares: F.ghcScares, sr, sp, ss, probes: F.probes, minHole: F.minHole, chron });
  await g(() => window.__game.drmSim(150)); F = await R();
  ok(F.hunts >= 6 && F.probes >= 6 && F.walks >= 20 && F.off === 0 && F.maxOff <= 2.0, 'it keeps strolling and hunting on the beach', { hunts: F.hunts, probes: F.probes, walks: F.walks, off: F.off, maxOff: F.maxOff });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.drmSim(3)); F = await R();
  ok(F.drawn === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('545 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
