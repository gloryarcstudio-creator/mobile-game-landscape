// v493: a chimpanzee family on a warm land crown: the youngster plays and somersaults by day; at dusk the mother builds a nest
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life493', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const camAt = (F, p, yaw, dist) => { const off = (F.y + .3 - 1.2) / Math.tan(p); return cam([F.x - Math.sin(yaw) * off, F.z - Math.cos(yaw) * off, dist || 9, p, yaw]); };
  const R = () => g(() => window.__game.cmp493);
  const hold = async (name) => { await g(() => window.__game.cmpHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life493-' + name + '.png' }); await g(() => window.__game.cmpHold(false)); };
  await cam([24, 112, 14, .9, .3]); await g(() => window.__game.cmpSim(4)); let F = await R();
  ok(!F.init && F.drawn.apes === 0, 'no chimpanzees while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.cmpSim(1)); F = await R();
  await camAt(F, .9, .3, 12); await g(() => window.__game.cmpSim(1)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .9 && far(F.lvbD, 3.5) && far(F.klbD, 3.5) && far(F.trkD, 3.5) && far(F.gypD, 3.5) && F.drawn.apes === 3 && F.drawn.nest === 0 && F.st === 'sit', 'a chimpanzee family sits on a crown top', F);
  await camAt(F, 1.0, .3); await g(() => window.__game.cmpSim(.5)); await hold('sit');
  for (let q = 0; q < 60 && F.st !== 'sit'; q++) { await g(() => window.__game.cmpSim(.2)); F = await R(); }
  const f0 = F.flips, rc = await g(() => window.__game.cmpPlay()); let sf = false;
  for (let q = 0; q < 120 && !(F.flips > f0 && F.st === 'sit'); q++) { await g(() => window.__game.cmpSim(.05)); F = await R(); if (!sf && F.st === 'flip') { await g(() => window.__game.cmpSim(.35)); sf = true; await hold('flip'); } }
  const chron = await g(() => window.__game.chronKeys.includes('cmp493'));
  ok(rc === 1 && sf && F.flips === f0 + 1 && F.maxOff <= .45 && chron, 'the youngster runs round its mother and turns a somersault', { rc, sf, flips: F.flips, maxOff: F.maxOff, chron });
  let sg = false; for (let q = 0; q < 300 && !sg; q++) { await g(() => window.__game.cmpSim(.1)); F = await R(); if (F.drawn.fig === 1) { await g(() => window.__game.cmpSim(.5)); sg = true; await hold('fig'); } }
  ok(sg, 'the youngster picks a fig and eats it', { sg, figs: F.figs });
  await g(() => window.__game.cmpSim(90)); F = await R();
  ok(F.plays >= 9 && F.flips >= 6 && F.figs >= 3 && F.nests === 0, 'they keep playing all day', { plays: F.plays, flips: F.flips, figs: F.figs, nests: F.nests });
  await g(() => window.__game.setEve(.8)); await pg.waitForTimeout(1200); await g(() => window.__game.cmpSim(4)); F = await R(); await hold('nest');
  ok(F.nests === 1 && F.st === 'sleep' && F.nest === 1 && F.lie >= .9 && F.drawn.nest === 1 && await g(() => window.__game.cmpPlay()) !== 1, 'at dusk the mother builds a leafy nest and they curl up', { st: F.st, nests: F.nests, nest: F.nest, lie: F.lie, drawn: F.drawn });
  await g(() => window.__game.cmpSim(20)); F = await R(); const p1 = F.plays;
  await g(() => window.__game.setEve(0)); await pg.waitForTimeout(1200); await g(() => window.__game.cmpSim(3)); F = await R();
  ok(F.plays === p1 && F.wakes === 1 && F.st === 'sit' && F.drawn.nest === 0 && F.lie === 0, 'in the morning the nest falls apart and they sit up', { plays: F.plays, wakes: F.wakes, st: F.st, drawn: F.drawn, lie: F.lie });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.cmpSim(3)); F = await R();
  ok(F.drawn.apes === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('536 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
