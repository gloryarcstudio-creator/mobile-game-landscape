// v513: two spotted hyenas lie near the lioness, slink toward her cubs, she snarls, and they run back
// v541: on the merged map the hyenas may lie 2.8–4.8 from the lioness when the grass near her is cut up
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life513', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.hyn513);
  const sim = s => g(s => window.__game.hynSim(s), s);
  const view = N => { const mx = (N.lion[0] + N.L[0]) / 2, mz = (N.lion[1] + N.L[1]) / 2, a = Math.atan2(N.L[1] - N.lion[1], N.L[0] - N.lion[0]); return cam([mx, mz, 11, .6, -a]); };
  const hold = async (name) => { await g(() => window.__game.hynHold(true)); await view(await R()); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life513-' + name + '.png' }); await g(() => window.__game.hynHold(false)); };
  await cam([30, 112, 14, .8, .3]); await sim(4); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no hyenas while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await sim(1); F = await R(); if (F.init) await cam([F.L[0], F.L[1], 12, .8, .3]); await sim(1.5); F = await R();
  const dL = Math.hypot(F.L[0] - F.lion[0], F.L[1] - F.lion[1]);
  ok(F.init && F.k > .9 && F.drawn.body === 2 && F.drawn.legs === 8 && F.A.every(A => A.st === 'lie') && dL >= 2.7 && dL <= 4.9 && F.off === 0, 'two hyenas lie in the grass near the lioness', F);
  await hold('lie');
  const rc = await g(() => window.__game.hynCome()); let sw = false, sf = false, sb = false;
  for (let q = 0; q < 300 && !(sf && sb); q++) { await sim(.05); F = await R();
    if (!sw && F.A.every(A => A.st === 'walk')) { await sim(1.5); sw = true; await hold('slink'); }
    if (!sf && F.st === 'face' && F.jaw > .5) { sf = true; await hold('snarl'); }
    if (!sb && sf && F.st === 'back' && F.A.every(A => A.st === 'flee')) { await sim(.6); sb = true; await hold('flee'); } }
  for (let q = 0; q < 100 && F.st !== 'rest'; q++) { await sim(.2); F = await R(); }
  const chron = await g(() => window.__game.chronKeys.includes('hyn513'));
  ok(rc === 1 && sw && sf && sb && F.st === 'rest' && F.snarls === 1 && F.backs === 1 && !F.lk && F.A.every(A => A.st === 'lie') && chron, 'they slink up, the lioness snarls, they run back and lie down', { rc, sw, sf, sb, st: F.st, snarls: F.snarls, hides: F.hides, backs: F.backs, lk: F.lk, chron });
  await sim(200); F = await R();
  ok(F.comes >= 5 && F.snarls >= 5 && F.backs >= 4 && F.minLion >= 1.4 && F.minCub >= .5 && F.off === 0, 'they keep coming back and get chased off', { comes: F.comes, snarls: F.snarls, hides: F.hides, backs: F.backs, minLion: F.minLion, minCub: F.minCub, off: F.off });
  await cam([20, 16, 24, .8, 0]); await sim(3); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('556 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
