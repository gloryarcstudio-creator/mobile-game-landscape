// v455: sunbirds at a lion's-ear shrub by the warm land forest: they sip nectar, one male chases the other off to a tree
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life455', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.nkt455);
  const hold = async (name) => { await g(() => window.__game.nktHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life455-' + name + '.png' }); await g(() => window.__game.nktHold(false)); };
  await cam([25, 112, 14, .8, .3]); await g(() => window.__game.nktSim(4)); let F = await R();
  ok(!F.init && F.drawn.males === 0, 'no sunbirds while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.nktSim(1)); F = await R(); if (F.init) { await cam([F.x, F.z, 3, .35, .5]); await g(() => window.__game.nktSim(1.5)); F = await R(); }
  ok(F.init && F.k > .9 && F.far === true && (F.agmD === null || F.agmD >= 3) && F.trees >= 2 && F.treeD >= 1.4 && F.F >= 10 && F.drawn.shrub === 1 && F.drawn.males === 2 && F.drawn.female === 1 && F.drawn.wings === 6, 'two males and a female at a flowering shrub by the forest edge', F);
  await hold('shrub'); await cam([F.x, F.z, 2.2, .3, 2.2]); await hold('close'); await cam([F.x, F.z, 3, .35, .5]);
  await g(() => window.__game.nktSim(8)); F = await R();
  ok(F.probes >= 4 && F.flights >= 4 && F.minUp > .2, 'they sip nectar and move from whorl to whorl', { probes: F.probes, flights: F.flights, minUp: F.minUp, B: F.B });
  let rc = await g(() => window.__game.nktChase()); for (let q = 0; q < 40 && rc !== 1; q++) { await g(() => window.__game.nktSim(.5)); rc = await g(() => window.__game.nktChase()); }
  let sc = false, away = false; for (let q = 0; q < 120 && !away; q++) { await g(() => window.__game.nktSim(.15)); F = await R(); if (!sc && F.chase) { await g(() => window.__game.nktSim(1.5)); sc = true; await hold('chase'); } if (F.B[1] === 'away') away = true; }
  const chron = await g(() => window.__game.chronKeys.includes('nkt455'));
  ok((rc === 1 || rc === 'Уже гоняются') && sc && away && chron, 'one male chases the other round the shrub and off to a tree', { rc, sc, away, chron, B: F.B });
  await g(() => window.__game.nktSim(16)); F = await R();
  ok(F.aways >= 1 && F.B[1] !== 'away', 'the chased male comes back after a while', { aways: F.aways, B: F.B });
  await g(() => window.__game.nktSim(120)); F = await R();
  ok(F.chases >= 4 && F.probes >= 60 && F.maxOff <= 1.2 && F.minUp > .2, 'more sipping and chases over time; the birds keep to the shrub', { chases: F.chases, probes: F.probes, aways: F.aways, maxOff: F.maxOff, minUp: F.minUp });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.nktSim(3)); F = await R();
  ok(F.drawn.males === 0 && F.drawn.shrub === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('498 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
