// v514: rainbow lorikeets clamber and hang upside down in an atoll tree, and the flock whirls round the tree and lands back
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life514', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.lrk514);
  const sim = s => g(s => window.__game.lrkSim(s), s);
  const camAt = (x, y, z, p, yaw, dist) => { const off = (y - 1.2) / Math.tan(p); return cam([x - Math.sin(yaw) * off, z - Math.cos(yaw) * off, dist || 9, p, yaw]); };
  const crown = N => camAt(N.top[0], N.top[1], N.top[2], .4, .3);
  const ring = N => camAt(N.x, N.top[1] + .3, N.z, .35, .3, 11);
  const hold = async (name, aim) => { await g(() => window.__game.lrkHold(true)); if (aim) await aim(await R()); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life514-' + name + '.png' }); await g(() => window.__game.lrkHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await sim(4); let F = await R();
  ok(!F.init && F.drawn.birds === 0, 'no lorikeets while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await sim(.5); F = await R(); if (F.init) await cam([F.x, F.z, 12, .8, .3]); await sim(1.5); F = await R();
  ok(F.init && F.k > .9 && F.drawn.birds === 5 && F.uniq === 5 && F.onSpots && F.st === 'perch' && Math.hypot(F.x - F.wtn[0], F.z - F.wtn[1]) >= 2.5, 'five lorikeets perch in the crown of an atoll tree', F);
  await hold('perch', crown);
  let sh = false; for (let q = 0; q < 300 && !sh; q++) { await sim(.05); F = await R(); if (F.st === 'perch' && F.hang.some(h => h > .95)) { sh = true; await hold('hang', crown); } }
  for (let q = 0; q < 60 && F.st !== 'perch'; q++) { await sim(.2); F = await R(); }
  const f0 = F.flights, l0 = F.landings, rc = await g(() => window.__game.lrkFly()); let sw = false;
  for (let q = 0; q < 140 && !(F.st === 'perch' && F.landings > l0); q++) { await sim(.05); F = await R(); if (!sw && F.st === 'fly' && F.u > 2.4) { sw = true; await hold('whirl', ring); } }
  await hold('back', crown); const chron = await g(() => window.__game.chronKeys.includes('lrk514'));
  ok(sh && rc === 1 && sw && F.flights === f0 + 1 && F.landings === l0 + 1 && F.minFly >= .15 && F.maxR <= 1.35 && F.uniq === 5 && F.onSpots && chron, 'they hang upside down, whirl round the tree and land back', { sh, rc, sw, flights: F.flights, landings: F.landings, minFly: F.minFly, maxR: F.maxR, uniq: F.uniq, chron });
  await sim(150); F = await R();
  ok(F.flights >= 6 && F.landings >= 6 && F.hops >= 20 && F.hangs >= 15 && F.uniq === 5 && F.onSpots, 'they keep clambering and whirling', { flights: F.flights, landings: F.landings, hops: F.hops, hangs: F.hangs, uniq: F.uniq, minFly: F.minFly, maxR: F.maxR });
  await cam([20, 16, 24, .8, 0]); await sim(3); F = await R();
  ok(F.drawn.birds === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('557 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
