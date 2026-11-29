// v437: a lioness rests in a tree's shade on the warm land while her two cubs chase, wrestle, pounce on her tail and nap
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life437', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.lns437);
  await cam([30, 112, 14, .8, .3]); await g(() => window.__game.lnsSim(4)); let F = await R();
  ok(!F.init && F.drawn.lion === 0, 'no lions while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.lnsSim(1)); F = await R(); await cam([F.x, F.z, 7, .55, .5]); await g(() => window.__game.lnsSim(2)); F = await R();
  ok(F.init && F.k > .9 && F.drawn.lion === 1 && F.drawn.cubs === 2 && F.near >= 3 && F.cubs.every(c => c.good), 'a lioness lies in the shade of a tree with two cubs', { x: F.x, z: F.z, tree: F.tree, C: F.C, rr: F.rr, near: F.near, sites: F.sites, cubs: F.cubs });
  await g(() => window.__game.lnsPlay('chase', 30)); let off = 0, ins = 0, mv = 0, p = F.cubs.map(c => [c.x, c.z]);
  for (let q = 0; q < 16; q++) { await g(() => window.__game.lnsSim(.5)); const s = await R(); s.cubs.forEach((c, i) => { if (!c.good) off++; if (c.dM < .45) ins++; mv += Math.hypot(c.x - p[i][0], c.z - p[i][1]); }); p = s.cubs.map(c => [c.x, c.z]); }
  F = await R();
  ok(F.chases >= 1 && mv > 4 && off === 0 && ins === 0, 'the cubs chase each other on the grass', { ph: F.ph, chases: F.chases, mv, off, ins, gap: F.gap });
  await g(() => window.__game.lnsHold(true)); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life437-chase.png' }); await g(() => window.__game.lnsHold(false));
  await g(() => window.__game.lnsPlay('wrestle', 30)); let up = 0; for (let q = 0; q < 12; q++) { await g(() => window.__game.lnsSim(.5)); const s = await R(); if (s.cubs.some(c => c.pitch > .3)) up++; }
  F = await R(); await g(t => window.__game.lnsSim(t), Math.max(0, F.t - 1)); F = await R();
  ok(up > 2 && F.gap < .4 && F.cubs.some(c => Math.abs(c.roll) > .5), 'they wrestle, rearing up, and one rolls over', { up, gap: F.gap, cubs: F.cubs });
  await g(() => window.__game.lnsPlay('pounce', 30)); let leap = false, hy = 0;
  for (let q = 0; q < 40 && F.pounces === 0; q++) { await g(() => window.__game.lnsSim(.25)); F = await R(); F.cubs.forEach(c => { if (c.st === 'leap') { leap = true; hy = Math.max(hy, c.y); } }); }
  await g(() => window.__game.lnsSim(.25)); F = await R();
  ok(leap && hy > .1 && F.pounces === 1 && F.jerk > 0 && F.cubs.some(c => c.st === 'tumble' && c.dT < .2), 'a cub creeps up and pounces on her tail tip', { leap, hy, pounces: F.pounces, jerk: F.jerk, cubs: F.cubs });
  await g(() => window.__game.lnsHold(true)); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life437-pounce.png' }); await g(() => window.__game.lnsHold(false));
  await g(() => window.__game.lnsPlay('nap', 60)); for (let q = 0; q < 20; q++) { await g(() => window.__game.lnsSim(.5)); F = await R(); if (F.cubs.every(c => c.st === 'nap' && c.lie > .9)) break; }
  ok(F.cubs.every(c => c.st === 'nap' && c.lie > .9 && c.dM < .8 && c.good), 'then they curl up by her side', { cubs: F.cubs });
  let yawn = false, lick = false; const y0 = F.yawns; for (let q = 0; q < 60 && !(yawn && lick); q++) { await g(() => window.__game.lnsSim(.5)); F = await R(); if (F.jaw > .7) yawn = true; if (F.lick > 0) lick = true; if (F.ph !== 'nap') await g(() => window.__game.lnsPlay('nap', 60)); }
  ok(yawn && F.yawns > y0, 'she yawns wide now and then', { yawn, yawns: F.yawns - y0 });
  ok(lick, 'and licks a sleeping cub', { lick, licks: F.licks });
  if (F.jaw < .5) for (let q = 0; q < 60; q++) { await g(() => window.__game.lnsSim(.25)); F = await R(); if (F.jaw > .8) break; }
  await g(() => window.__game.lnsHold(true)); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life437-yawn.png' }); await g(() => window.__game.lnsHold(false));
  const n0 = F.chases + F.wrestles + F.pounces; off = 0; for (let q = 0; q < 12; q++) { await g(() => window.__game.lnsSim(10)); const s = await R(); s.cubs.forEach(c => { if (!c.good) off++; }); F = s; }
  ok(F.chases + F.wrestles + F.pounces > n0 + 2 && off === 0, 'the cubs keep playing by themselves', { games: F.chases + F.wrestles + F.pounces - n0, off });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.lnsSim(3)); F = await R();
  ok(F.drawn.lion === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('480 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
