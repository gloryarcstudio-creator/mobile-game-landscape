// v461: a leopard rests on an acacia limb at the warm land forest edge, climbs down, prowls and climbs back
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life461', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.leo461);
  const hold = async (name) => { await g(() => window.__game.leoHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life461-' + name + '.png' }); await g(() => window.__game.leoHold(false)); };
  await cam([25, 112, 14, .8, .3]); await g(() => window.__game.leoSim(4)); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no leopard while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.leoSim(1)); F = await R(); if (F.init) { await cam([F.x, F.z, 4.5, .7, .5]); await g(() => window.__game.leoSim(1.5)); F = await R(); }
  ok(F.init && F.k > .9 && F.far === true && (F.pglD === null || F.pglD >= 2.5) && (F.dkbD === null || F.dkbD >= 2.5) && F.trees >= 1 && F.trees <= 7 && F.close === 0 && F.drawn.body === 1 && F.drawn.tree === 1 && F.st === 'lie' && F.lie === 1, 'a leopard lies on an acacia limb at the forest edge', F);
  await hold('limb');
  await g(() => window.__game.leoSim(16)); F = await R();
  ok(F.yawns >= 1 && F.st === 'lie', 'it yawns on its limb', { yawns: F.yawns, st: F.st });
  const rd = await g(() => window.__game.leoDown()); let sd = false, sp = false, u0 = F.ups;
  for (let q = 0; q < 400 && F.ups <= u0; q++) { await g(() => window.__game.leoSim(.15)); F = await R();
    if (!sd && F.st === 'down' && F.hy < .5) { sd = true; await hold('down'); }
    if (!sp && F.st === 'prowl') { sp = true; await g(() => window.__game.leoSim(1)); await hold('prowl'); } }
  const chron = await g(() => window.__game.chronKeys.includes('leo461'));
  ok(rd === 1 && sd && sp && F.downs >= 1 && F.prowls >= 2 && F.ups > u0 && F.st === 'lie' && chron && F.minY >= .05, 'it climbs down head first, prowls round and climbs back to lie down', { rd, sd, sp, downs: F.downs, prowls: F.prowls, ups: F.ups, st: F.st, chron, minY: F.minY });
  await g(() => window.__game.leoSim(200)); F = await R();
  ok(F.downs >= 3 && F.ups >= 3 && F.maxOff <= 1.5 && F.minY >= .05, 'more trips down over time; it keeps near its tree', { downs: F.downs, ups: F.ups, prowls: F.prowls, yawns: F.yawns, maxOff: F.maxOff, minY: F.minY, st: F.st });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.leoSim(3)); F = await R();
  ok(F.drawn.body === 0 && F.drawn.tree === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('504 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
