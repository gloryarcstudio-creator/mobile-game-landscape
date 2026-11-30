// v506: brown noddies rest on the sea by the tuna, fly up when the tuna boil, dip for baitfish and settle back
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life506', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.nod506);
  const aim = (x, y, z, p, yaw) => { const off = (y - 1.2) / Math.tan(p); return cam([x - Math.sin(yaw) * off, z - Math.cos(yaw) * off, 9, p, yaw]); };
  const mid = F => { const c = F.P.reduce((a, p) => [a[0] + p[0] / 5, a[1] + p[1] / 5, a[2] + p[2] / 5], [0, 0, 0]); return c; };
  const hold = async (name, at) => { await g(() => window.__game.nodHold(true)); await at(await R()); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life506-' + name + '.png' }); await g(() => window.__game.nodHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await g(() => window.__game.nodSim(4)); let F = await R();
  ok(!F.init && F.drawn.birds === 0, 'no noddies while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.nodSim(1)); F = await R();
  for (let q = 0; q < 40 && F.tunSt !== 'calm'; q++) { await g(() => window.__game.nodSim(.5)); F = await R(); }
  for (let q = 0; q < 40 && !F.B.every(s => s === 'sit'); q++) { await g(() => window.__game.nodSim(.5)); F = await R(); }
  await cam([F.raft[0], F.raft[1], 12, .9, .3]); await g(() => window.__game.nodSim(1)); F = await R();
  ok(F.init && F.k > .9 && F.raftSea && F.B.every(s => s === 'sit') && F.drawn.birds === 5 && F.drawn.wings === 0, 'five noddies rest on the sea off the atoll', F);
  await hold('raft', N => { const c = mid(N); return aim(c[0], .95, c[2], .45, .3); });
  const u0 = F.ups, rc = await g(() => window.__game.nodBoil()); F = await R(); let sh = false, sd = false;
  for (let q = 0; q < 200 && !(F.tunSt === 'calm' && F.B.every(s => s === 'sit')); q++) { await g(() => window.__game.nodSim(.05)); F = await R();
    if (!sh && F.B.every(s => s === 'hover')) { sh = true; await hold('hover', N => aim(N.boil[0], 1.25, N.boil[1], .3, .3)); }
    if (!sd && F.fish > 0) { sd = true; await hold('catch', N => aim(N.boil[0], 1.25, N.boil[1], .3, .3)); } }
  const chron = await g(() => window.__game.chronKeys.includes('nod506'));
  ok(rc === 1 && F.ups >= u0 + 5 && sh && F.dips >= 2 && F.lands >= 5 && F.B.every(s => s === 'sit'), 'they fly up over the boil, dip for fish and settle back', { rc, ups: F.ups, sh, sd, dips: F.dips, catches: F.catches, lands: F.lands, B: F.B, chron });
  for (let n = 0; n < 4 && !chron && F.catches === 0; n++) { await g(() => window.__game.nodSim(30)); F = await R(); }
  ok(F.catches >= 1 && await g(() => window.__game.chronKeys.includes('nod506')), 'a noddy snatches a little fish', { catches: F.catches });
  await g(() => window.__game.nodSim(150)); F = await R();
  ok(F.seen >= 5 && F.dips >= 30 && F.catches >= 8 && F.lands >= 25 && F.minFly >= .02 && F.maxOff <= 2.5 && F.drawn.birds === 5, 'they fish over every boil', { seen: F.seen, dips: F.dips, catches: F.catches, lands: F.lands, minFly: F.minFly, maxOff: F.maxOff });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.nodSim(3)); F = await R();
  ok(F.drawn.birds === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('549 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
