// v489: lovebirds sit in pairs on a warm land crown, preen each other and whirl round the tree
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life489', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const camAt = (F, p, yaw, dist) => { const off = (F.y + .3 - 1.2) / Math.tan(p); return cam([F.x - Math.sin(yaw) * off, F.z - Math.cos(yaw) * off, dist || 9, p, yaw]); };
  const R = () => g(() => window.__game.lvb489);
  const hold = async (name) => { await g(() => window.__game.lvbHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life489-' + name + '.png' }); await g(() => window.__game.lvbHold(false)); };
  await cam([24, 112, 14, .9, .3]); await g(() => window.__game.lvbSim(4)); let F = await R();
  ok(!F.init && F.drawn.birds === 0, 'no lovebirds while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.lvbSim(1)); F = await R();
  await camAt(F, .9, .3, 12); await g(() => window.__game.lvbSim(1)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .9 && far(F.trkD, 3.5) && far(F.klbD, 3.5) && far(F.gypD, 3.5) && F.drawn.birds === 8 && F.drawn.wings === 0 && F.birds.every(b => b === 'perch'), 'eight lovebirds sit in pairs on a crown top', F);
  await camAt(F, 1.0, .3); await g(() => window.__game.lvbSim(.5));
  for (let q = 0; q < 80 && (F = await R()).leaning === 0; q++) await g(() => window.__game.lvbSim(.1));
  await g(() => window.__game.lvbSim(.3)); await hold('preen'); F = await R();
  ok(F.preens >= 1 && F.leaning >= 1, 'a lovebird leans over and preens its mate', { preens: F.preens, leaning: F.leaning });
  for (let q = 0; q < 60 && F.st !== 'perch'; q++) { await g(() => window.__game.lvbSim(.2)); F = await R(); }
  const f0 = F.flushes, l0 = F.lands, rc = await g(() => window.__game.lvbFlush()); await camAt(F, .95, .3, 11);
  await g(() => window.__game.lvbSim(1.6)); await hold('whirl'); F = await R();
  const fly = F.birds.filter(b => b === 'circle' || b === 'up').length, wings = F.drawn.wings;
  for (let q = 0; q < 80 && F.st !== 'perch'; q++) { await g(() => window.__game.lvbSim(.2)); F = await R(); }
  const chron = await g(() => window.__game.chronKeys.includes('lvb489'));
  ok(rc === 1 && F.flushes === f0 + 1 && fly >= 6 && wings >= 12 && F.lands === l0 + 8 && F.st === 'perch' && chron, 'the flock bursts off, whirls round the tree and settles back', { rc, flushes: F.flushes, fly, wings, lands: F.lands, st: F.st, chron });
  await g(() => window.__game.lvbSim(150)); F = await R();
  ok(F.flushes >= 9 && F.lands >= 64 && F.preens >= 40 && F.maxUp >= .4 && F.maxUp <= 1.2 && F.maxOff <= 1.6, 'they keep preening and whirling', { flushes: F.flushes, lands: F.lands, preens: F.preens, maxUp: F.maxUp, maxOff: F.maxOff });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.lvbSim(3)); F = await R();
  ok(F.drawn.birds === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('532 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
