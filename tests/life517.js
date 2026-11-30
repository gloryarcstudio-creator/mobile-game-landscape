// v517: winged termites swarm out of the mongooses' termite mound; the mongooses rear up and catch the low ones
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life517', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.trm517);
  const sim = s => g(s => window.__game.trmSim(s), s);
  const camAt = (x, y, z, p, yaw, dist) => { const off = (y - 1.2) / Math.tan(p); return cam([x - Math.sin(yaw) * off, z - Math.cos(yaw) * off, dist || 9, p, yaw]); };
  const mound = (N, dy, dist) => camAt(N.mng[0], N.mng[2] + (dy || .4), N.mng[1], .35, .3, dist || 7);
  const hold = async (name, aim) => { await g(() => window.__game.trmHold(true)); if (aim) await aim(await R()); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life517-' + name + '.png' }); await g(() => window.__game.trmHold(false)); };
  await cam([30, 112, 14, .8, .3]); await sim(4); let F = await R();
  ok(F.drawn.body === 0, 'no termites while the warm land is under clouds', { st: F.st, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await sim(.5); F = await R(); const M = await g(() => window.__game.mng479); if (M.init) await cam([M.x, M.z, 12, .8, .3]); await sim(2); F = await R();
  ok(M.init && F.k > .9 && F.st === 'idle' && F.drawn.body === 0, 'the mound is there and quiet', F);
  for (let q = 0; q < 60 && F.mngSt !== 'forage'; q++) { await sim(.5); F = await R(); }
  const e0 = F.eaten, rc = await g(() => window.__game.trmGo()); let s1 = false, s2 = false, maxN = 0, maxHop = 0;
  for (let q = 0; q < 400 && !(F.st === 'idle' && F.emerged > 0); q++) { await sim(.05); F = await R(); maxN = Math.max(maxN, F.drawn.body); maxHop = Math.max(maxHop, F.hops);
    if (!s1 && F.drawn.body >= 18) { s1 = true; await hold('rise', N => mound(N, 1.2, 8)); }
    if (!s2 && F.hops > 0 && F.c.low > 2) { await sim(.18); s2 = true; await hold('snap', N => mound(N, .3, 6)); } }
  const chron = await g(() => window.__game.chronKeys.includes('trm517'));
  ok(rc === 1 && s1 && s2 && F.emerged === 40 && maxN >= 25 && F.maxH >= 2 && F.minLow >= .05 && F.snaps > 0 && F.st === 'idle' && F.drawn.body === 0 && chron, 'termites pour out, spiral up and fly off while the mongooses snap at the low ones', { rc, s1, s2, emerged: F.emerged, maxN, maxH: F.maxH, maxR: F.maxR, minLow: F.minLow, snaps: F.snaps, eaten: F.eaten - e0, maxHop, st: F.st, chron });
  await sim(300); F = await R();
  ok(F.swarms >= 4 && F.eaten >= 1, 'swarms come out again now and then', { swarms: F.swarms, eaten: F.eaten, snaps: F.snaps, st: F.st, mngSt: F.mngSt });
  await cam([20, 16, 24, .8, 0]); await sim(3); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('560 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
