// v522: an old baobab on the warm-land meadow; at dusk its white flowers open and fruit bats come to drink nectar
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life522', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.bao522);
  const sim = s => g(s => window.__game.baoSim(s), s);
  const camAt = (x, y, z, p, yaw, dist) => { const off = (y - 1.2) / Math.tan(p); return cam([x - Math.sin(yaw) * off, z - Math.cos(yaw) * off, dist || 9, p, yaw]); };
  const tree = N => camAt(N.x, N.y + .8, N.z, .3, .3, 7);
  const hold = async (name, aim) => { await g(() => window.__game.baoHold(true)); if (aim) await aim(await R()); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life522-' + name + '.png' }); await g(() => window.__game.baoHold(false)); };
  await cam([30, 112, 14, .8, .3]); await sim(4); let F = await R();
  ok(!F.init && F.drawn.tree === 0, 'no baobab while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await sim(.5); F = await R(); if (F.init) await cam([F.x, F.z, 12, .8, .3]); await sim(2); F = await R();
  ok(F.init && F.k > .9 && F.drawn.tree === 1 && F.nF >= 9 && F.drawn.buds === F.nF && F.drawn.flowers === 0 && F.drawn.bats === 0, 'by day the baobab stands with green buds and no bats', F);
  await hold('day', tree);
  const rd = await g(() => window.__game.baoVisit());
  await g(() => window.__game.setEve(.5)); await pg.waitForTimeout(600); await sim(3); F = await R();
  ok(rd !== 1 && F.open === 1 && F.drawn.flowers >= 9 && F.drawn.bats === 3 && F.drawn.wings === 6, 'at dusk the flowers open and three bats circle the crown', { rd, open: F.open, bk: F.bk, drawn: F.drawn });
  await hold('dusk', tree);
  const v0 = F.visits, rc = await g(() => window.__game.baoVisit()); let sv = false;
  for (let q = 0; q < 200 && !sv; q++) { await sim(.05); F = await R(); if (F.A.some(A => A.st === 'sip')) { sv = true; await hold('sip', N => { const A = N.A.find(A => A.st === 'sip') || N.A[0]; return camAt(A.x, A.y, A.z, .25, .3, 4); }); } }
  const chron = await g(() => window.__game.chronKeys.includes('bao522'));
  ok(rc === 1 && sv && F.visits === v0 + 1 && chron, 'a bat hovers at a flower and drinks', { rc, sv, visits: F.visits, chron });
  await sim(120); F = await R();
  ok(F.visits >= v0 + 15 && F.maxR <= 1.4 && F.minY >= .7, 'the bats keep visiting the flowers', { visits: F.visits, maxR: F.maxR, minY: F.minY });
  await g(() => window.__game.setEve(0)); await pg.waitForTimeout(600); await sim(4); F = await R();
  ok(F.drawn.bats === 0 && F.drawn.flowers === 0 && F.drawn.buds >= 9, 'by day again the bats are gone and the flowers closed', { drawn: F.drawn, bk: F.bk });
  await cam([20, 16, 24, .8, 0]); await sim(3); F = await R();
  ok(F.drawn.tree === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('564 записи')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
