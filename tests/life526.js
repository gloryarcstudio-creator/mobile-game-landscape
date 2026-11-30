// v526: sandgrouse fly in to the warm spring, drink at the rim, a male soaks his belly feathers in the water, then they all fly off
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life526', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.rbk526);
  const sim = s => g(s => window.__game.rbkSim(s), s);
  const shot = async (name, F, yaw) => { await g(() => window.__game.rbkHold(true)); await cam([F.c[0], F.c[1], 9, .5, yaw || .4]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life526-' + name + '.png' }); await g(() => window.__game.rbkHold(false)); };
  await cam([24, 108, 14, .8, .3]); await sim(4); let F = await R();
  ok(F.st === 'away' && F.drawn.body === 0 && !F.spring, 'no sandgrouse while the warm land is under clouds', { st: F.st, drawn: F.drawn, spring: F.spring });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(3500);
  F = await R(); if (F.spring) await cam([F.spring[0], F.spring[1], 12, .7, .4]);
  for (let q = 0; q < 120 && F.st !== 'away'; q++) { await sim(.5); F = await R(); }
  const rc = await g(() => window.__game.rbkCome()); F = await R();
  const seen = {}; let ring = [], minRim = 9, maxHd = 0, wings = 0, maxIn = 0, sd = false, ss = false, sf = false, drawnMax = 0, bands = 0;
  for (let q = 0; q < 200; q++) { await sim(.2); const s = await R(); s.A.forEach(A => { seen[A.st] = (seen[A.st] || 0) + 1; if (A.st === 'walk' && !ring.includes(A.rc) && A.rc > .65) ring.push(A.rc); if (A.st === 'drink') { minRim = Math.min(minRim, A.rc); maxHd = Math.max(maxHd, A.hd); } if (A.st === 'soak') maxIn = Math.max(maxIn, .44 - A.rc); });
    wings = Math.max(wings, s.drawn.wings); drawnMax = Math.max(drawnMax, s.drawn.body); bands = Math.max(bands, s.drawn.band);
    if (!sf && s.st === 'in' && s.A.filter(A => A.st === 'fly' && A.y - s.c[2] < 1).length >= 3) { sf = true; await shot('arrive', s); }
    if (!sd && s.A.filter(A => A.st === 'drink').length >= 4) { sd = true; await shot('drink', s); }
    if (!ss && s.A.some(A => A.st === 'soak' && A.crouch > .9)) { ss = true; await shot('soak', s, 1.2); }
    F = s; if (s.st === 'away' && q > 5) break; }
  const chron = await g(() => window.__game.chronKeys.includes('rbk526'));
  ok(rc === 1 && drawnMax === 6 && bands === 3 && wings >= 4 && ['fly', 'walk', 'drink', 'wade', 'soak', 'out', 'wait', 'off'].every(k => seen[k]) && minRim >= .5 && maxHd >= .95 && maxIn >= .15 && sd && ss && chron,
    'six sandgrouse fly in, drink at the rim, a male soaks in the water', { rc, drawnMax, bands, wings, seen, minRim, maxHd, maxIn, sf, sd, ss, chron });
  ok(F.st === 'away' && F.drawn.body === 0 && F.soaks >= 1, 'then they all fly off', { st: F.st, drawn: F.drawn, soaks: F.soaks });
  const v0 = F.visits; await sim(100); F = await R();
  ok(F.visits >= v0 + 2, 'they come back now and then', { visits: F.visits - v0 });
  await cam([20, 16, 24, .8, 0]); await sim(3); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('568 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
