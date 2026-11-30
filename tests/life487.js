// v487: Thomson's gazelles graze on the Smoky Hill slope and now and then stot on stiff legs
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life487', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const camAt = (F, p) => { const yaw = Math.atan2(F.x - 44.6, F.z - 115.4), off = (F.y + .3 - 1.2) / Math.tan(p); return cam([F.x - Math.sin(yaw) * off, F.z - Math.cos(yaw) * off, 9, p, yaw]); };
  const R = () => g(() => window.__game.gzl487);
  const hold = async (name) => { await g(() => window.__game.gzlHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life487-' + name + '.png' }); await g(() => window.__game.gzlHold(false)); };
  await cam([42, 112, 14, .9, .3]); await g(() => window.__game.gzlSim(4)); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no gazelles while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.gzlSim(1)); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.gzlSim(1)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .9 && F.dc >= 3.5 && F.dc <= 10 && F.n >= 80 && far(F.chtD, 4) && far(F.klpD, 3) && far(F.dmnD, 3) && F.drawn.body === 5 && F.drawn.neck === 5 && F.drawn.horns === 1, 'a small herd of gazelles on the hill slope', F);
  await camAt(F, 1.0); await g(() => window.__game.gzlSim(3)); await hold('graze');
  for (let q = 0; q < 60 && F.st !== 'graze'; q++) { await g(() => window.__game.gzlSim(.2)); F = await R(); }
  const s0 = F.stots, rc = await g(() => window.__game.gzlStot()); let sa = false, sb = false;
  for (let q = 0; q < 120 && !(F.st === 'graze' && F.bounces > 0); q++) { await g(() => window.__game.gzlSim(.05)); F = await R();
    if (!sa && F.anim.every(a => a === 'alert')) { sa = true; await hold('alert'); }
    if (!sb && F.anim.filter(a => a === 'stot').length >= 3 && q > 2) { sb = true; await hold('stot'); } }
  const chron = await g(() => window.__game.chronKeys.includes('gzl487'));
  ok(rc === 1 && F.stots === s0 + 1 && sb && F.bounces >= 15 && F.maxUp >= .2 && chron, 'they lift their heads and stot on stiff legs, then graze again', { rc, stots: F.stots, sa, sb, bounces: F.bounces, maxUp: F.maxUp, st: F.st, chron });
  await g(() => window.__game.gzlSim(150)); F = await R();
  ok(F.stots >= 6 && F.bounces >= 100 && F.walks >= 30 && F.maxOff <= 1.0 && F.maxGap <= .03, 'they keep grazing and stotting on the slope', { stots: F.stots, bounces: F.bounces, walks: F.walks, maxOff: F.maxOff, maxGap: F.maxGap });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.gzlSim(3)); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('530 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
