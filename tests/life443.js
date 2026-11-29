// v443: a secretary bird strides over the warm land's meadow and stamps on grasshoppers with quick kicks
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life443', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.skt443);
  await cam([25, 112, 14, .8, .3]); await g(() => window.__game.sktSim(4)); let F = await R();
  ok(!F.init && F.drawn.bird === 0, 'no secretary bird while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.sktSim(1)); F = await R(); await cam([F.C[0], F.C[1], 9, .45, .5]); await g(() => window.__game.sktSim(2)); F = await R();
  ok(F.init && F.k > .9 && F.near >= 3 && F.good && F.drawn.bird === 1 && F.drawn.legs === 2, 'a secretary bird on the meadow', F);
  let shotS = false, shotW = false, bad = 0;
  for (let q = 0; q < 500 && (F.catches < 4 || !shotS || !shotW); q++) { await g(() => window.__game.sktSim(.2)); F = await R(); if (!F.good) bad++;
    if (!shotS && F.st === 'stamp' && F.hopper) { shotS = true; await g(() => window.__game.sktHold(true)); await cam([F.x, F.z, 9, .35, .5]); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life443-stamp.png' }); await g(() => window.__game.sktHold(false)); }
    if (!shotW && F.st === 'flap' && F.drawn.wings === 2) { shotW = true; await g(() => window.__game.sktHold(true)); await cam([F.x, F.z, 9, .35, .5]); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life443-wings.png' }); await g(() => window.__game.sktHold(false)); } }
  ok(F.walks >= 3 && F.looks >= 3 && F.maxR <= 1.4 && bad === 0, 'it strides about, stops and peers into the grass', { walks: F.walks, looks: F.looks, maxR: F.maxR, bad });
  ok(F.stamps >= 4 && F.kicks >= 12 && F.catches >= 4 && shotS, 'it stamps on grasshoppers with quick kicks and swallows them', { stamps: F.stamps, kicks: F.kicks, catches: F.catches, shotS });
  ok(F.flaps >= 1 && shotW, 'now and then it spreads its wings', { flaps: F.flaps, shotW });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.sktSim(3)); F = await R();
  ok(F.drawn.bird === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('486 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
