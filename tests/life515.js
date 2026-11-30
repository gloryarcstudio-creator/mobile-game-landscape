// v515: two dik-diks browse at a giraffe forest edge; when the giraffe heads their way they freeze, whistle, dash zigzagging into a thicket and come back after she leaves
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life515', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.dkd515);
  const sim = s => g(s => window.__game.dkdSim(s), s);
  const camAt = (x, y, z, p, yaw, dist) => { const off = (y - 1.2) / Math.tan(p); return cam([x - Math.sin(yaw) * off, z - Math.cos(yaw) * off, dist || 9, p, yaw]); };
  const pair = N => { const x = (N.A[0].x + N.A[1].x) / 2, z = (N.A[0].z + N.A[1].z) / 2; return camAt(x, 1.3, z, .45, .3); };
  const hold = async (name, aim) => { await g(() => window.__game.dkdHold(true)); if (aim) await aim(await R()); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life515-' + name + '.png' }); await g(() => window.__game.dkdHold(false)); };
  await cam([30, 112, 14, .8, .3]); await sim(4); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no dik-diks while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await sim(.5); F = await R(); if (F.init) await cam([F.A[0].x, F.A[0].z, 12, .8, .3]); await sim(1.5); F = await R();
  ok(F.init && F.k > .9 && F.drawn.body === 2 && F.drawn.legs === 8 && F.site !== F.grfCur && F.off === 0, 'two dik-diks browse at a forest edge away from the giraffe', F);
  await hold('browse', pair);
  const d0 = F.dashes, b0 = F.backs, rc = await g(() => window.__game.dkdScare()); let sa = false, sd = false, sh = false;
  for (let q = 0; q < 700 && !(F.st === 'browse' && F.backs > b0); q++) { await sim(q < 200 ? .05 : .25); F = await R();
    if (!sh && F.st === 'hide') { sh = true; await hold('hide', pair); }
    if (!sa && F.st === 'alert') { sa = true; await hold('alert', pair); }
    if (!sd && F.st === 'dash' && F.A.every(A => A.st === 'dash')) { await sim(.7); sd = true; await hold('dash', pair); } }
  const chron = await g(() => window.__game.chronKeys.includes('dkd515'));
  ok(rc === 1 && sa && sd && sh && F.st === 'browse' && F.dashes === d0 + 1 && F.backs === b0 + 1 && chron, 'they freeze, whistle, dash zigzagging into the thicket and walk back', { rc, sa, sd, sh, st: F.st, dashes: F.dashes, backs: F.backs, hd: F.hd, chron });
  await hold('after', pair);
  await sim(240); F = await R();
  ok(F.dashes >= d0 + 2 && F.backs >= b0 + 2 && F.minGrf >= .6 && F.maxOff <= .15 && F.off === 0, 'they hide whenever the giraffe comes and return after she leaves', { dashes: F.dashes, backs: F.backs, hides: F.hides, alerts: F.alerts, nS: F.nS, site: F.site, grfCur: F.grfCur, minGrf: F.minGrf, maxOff: F.maxOff, off: F.off });
  await cam([20, 16, 24, .8, 0]); await sim(3); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('558 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
