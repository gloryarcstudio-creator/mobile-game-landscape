// v503: red-billed oxpeckers ride the zebras, peck ticks and hop over their backs, circle when the herd gallops and land back
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life503', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.oxp503);
  const camAt = (x, y, z, p, yaw) => { const off = (y + .05 - 1.2) / Math.tan(p); return cam([x - Math.sin(yaw) * off, z - Math.cos(yaw) * off, 9, p, yaw]); };
  const zside = F => camAt(F.z0.x, F.z0.y + .45, F.z0.z, .35, -F.z0.h);
  const hold = async (name, aim) => { await g(() => window.__game.oxpHold(true)); if (aim) await aim(await R()); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life503-' + name + '.png' }); await g(() => window.__game.oxpHold(false)); };
  await cam([20, 112, 14, .9, .3]); await g(() => window.__game.oxpSim(4)); let F = await R();
  ok(!F.init && F.drawn.birds === 0, 'no oxpeckers while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.oxpSim(1)); F = await R();
  if (F.z0) await cam([F.z0.x, F.z0.z, 12, .9, .3]); await g(() => window.__game.oxpSim(1)); F = await R();
  ok(F.init && F.k > .9 && F.drawn.birds === 3 && F.drawn.wings === 0 && F.onZebra && F.B.every(s => ['ride', 'peck', 'hop', 'look'].includes(s)), 'three oxpeckers ride the zebras', F);
  await zside(F); await g(() => window.__game.oxpSim(.2)); await hold('ride', zside);
  let sp = false; for (let q = 0; q < 100 && !sp; q++) { await g(() => window.__game.oxpSim(.05)); F = await R(); if (F.B[0] === 'peck') { await g(() => window.__game.oxpSim(.1)); sp = true; await hold('peck', zside); } }
  const chron = await g(() => window.__game.chronKeys.includes('oxp503'));
  ok(sp && F.pecks >= 1 && chron, 'they peck ticks on the zebras', { sp, pecks: F.pecks, hops: F.hops, chron });
  for (let q = 0; q < 80 && F.zbrMode !== 'calm'; q++) { await g(() => window.__game.oxpSim(.2)); F = await R(); }
  const f0 = F.flees, l0 = F.lands, rc = await g(() => window.__game.oxpScare()); let so = false, sl = false;
  for (let q = 0; q < 300 && !(F.zbrMode === 'calm' && F.lands >= l0 + 3 && F.B.every(s => s !== 'orbit' && s !== 'to')); q++) { await g(() => window.__game.oxpSim(.05)); F = await R();
    if (!so && F.B.every(s => s === 'orbit')) { await g(() => window.__game.oxpSim(.6)); so = true; await hold('circle', async N => { const c = N.P.reduce((a, p) => [a[0] + p[0] / 3, a[1] + p[1] / 3, a[2] + p[2] / 3], [0, 0, 0]); await camAt(c[0], c[1] - .3, c[2], .3, .3); }); } }
  ok(rc === 1 && so && F.flees >= f0 + 3 && F.lands >= l0 + 3 && F.onZebra && F.minFH >= .5, 'the herd gallops off, the birds circle over it and land back', { rc, so, flees: F.flees, lands: F.lands, B: F.B, onZebra: F.onZebra, minFH: F.minFH, maxFH: F.maxFH });
  await zside(F); await hold('back', zside);
  await g(() => window.__game.oxpSim(150)); F = await R();
  ok(F.pecks >= 30 && F.hops >= 30 && F.moves >= 4 && F.lands >= F.moves + 3 && F.onZebra && F.minFH >= .4 && F.maxSurf <= .35 && F.drawn.birds === 3, 'they keep pecking, hopping and flying between the zebras', { pecks: F.pecks, hops: F.hops, looks: F.looks, moves: F.moves, flees: F.flees, lands: F.lands, runs: F.zbrRuns, minFH: F.minFH, maxSurf: F.maxSurf });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.oxpSim(3)); F = await R();
  ok(F.drawn.birds === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('546 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
