// v417: a chameleon on a branch at a forest edge of the warm land
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life417', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  await cam([13, 114, 14, .8, .3]); await g(() => window.__game.chmSim(5)); let C = await g(() => window.__game.chm417);
  ok(!C.C && C.parts[1] === 0 && C.k === 0, 'nothing while the warm land is under clouds', C);
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(500);
  await g(() => window.__game.chmSim(5)); C = await g(() => window.__game.chm417);
  ok(C.C && C.good && C.k === 1 && C.parts.join() === '1,1,2,2', 'a chameleon on a branch next to a tree', C);
  const u0 = C.u, c0 = C.col; await g(() => window.__game.chmSim(25)); C = await g(() => window.__game.chm417);
  ok(Math.abs(C.u - u0) > .02 && C.col !== c0, 'it creeps along the branch and changes colour', { u0, u1: C.u, c0, c1: C.col, st: C.st, catches: C.catches });
  const n0 = C.catches; await cam([C.C[0], C.C[1], 9, .6, C.ry]);
  await g(() => { const G = window.__game; G.chmFly(); G.chmHold(true); }); let near = null, shoot = null;
  for (let q = 0; q < 220; q++) { await g(() => { const G = window.__game; G.chmHold(false); G.chmSim(.05); G.chmHold(true); }); const s = await g(() => window.__game.chm417);
    if (s.st === 'near' && !near) { near = s; await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life417-near.png' }); }
    if (s.tongue === 1 && !shoot) { shoot = s; await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life417-shoot.png' }); }
    if (s.catches > n0) break; }
  await g(() => window.__game.chmHold(false));
  ok(near && near.fly === 1 && shoot && shoot.tongue === 1, 'a fly comes close and the tongue shoots out', { near: near && near.st, shoot });
  C = await g(() => window.__game.chm417);
  ok(C.catches === n0 + 1 && C.fly === 0 && C.tongue === 0 && C.st === 'wait', 'the fly is caught', { catches: C.catches, n0, st: C.st });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.chmSim(4)); C = await g(() => window.__game.chm417);
  ok(C.parts[1] === 0 && C.k === 0, 'gone when the view is in the north', { parts: C.parts, k: C.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('460 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
