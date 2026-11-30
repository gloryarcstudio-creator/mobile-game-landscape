// v504: a reef heron wades the atoll shallows by the mudskippers, stirs the bottom with a foot and spears a little fish
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life504', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.rfh504);
  const side = F => { const p = .4, yaw = -F.h, off = (F.y + .2 - 1.2) / Math.tan(p); return cam([F.x - Math.sin(yaw) * off, F.z - Math.cos(yaw) * off, 9, p, yaw]); };
  const hold = async (name) => { await g(() => window.__game.rfhHold(true)); await side(await R()); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life504-' + name + '.png' }); await g(() => window.__game.rfhHold(false)); };
  await cam([61.7, 112, 14, .9, .3]); await g(() => window.__game.rfhSim(4)); let F = await R();
  ok(!F.init && F.drawn.bird === 0, 'no reef heron while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.rfhSim(1)); F = await R();
  await cam([F.mdk[0], F.mdk[1], 12, .9, .3]); await g(() => window.__game.rfhSim(2)); F = await R();
  ok(F.init && F.k > .9 && F.n >= 6 && F.dep >= .02 && F.dep <= .13 && F.drawn.bird === 1 && F.drawn.legs === 2, 'a reef heron stands in the shallows by the mudskippers', F);
  for (let q = 0; q < 60 && F.st !== 'stand'; q++) { await g(() => window.__game.rfhSim(.1)); F = await R(); }
  await hold('stand');
  const s0 = F.strikes, c0 = F.catches, rc = await g(() => window.__game.rfhHunt()); F = await R(); let ss = false, sk = false, sw = false;
  for (let q = 0; q < 120 && !(F.strikes > s0 && (F.st === 'stand' || F.st === 'walk')); q++) { await g(() => window.__game.rfhSim(.05)); F = await R();
    if (!ss && F.st === 'stir' && q > 2) { ss = true; await hold('stir'); }
    if (!sk && F.st === 'strike') { sk = true; await hold('strike'); }
    if (!sw && F.st === 'swallow') { await g(() => window.__game.rfhSim(.35)); sw = true; await hold('swallow'); } }
  for (let n = 0; n < 6 && F.catches === c0; n++) { for (let q = 0; q < 200 && !(F.st === 'stand' || F.st === 'walk'); q++) { await g(() => window.__game.rfhSim(.1)); F = await R(); } await g(() => window.__game.rfhHunt());
    for (let q = 0; q < 80 && !(F.st === 'stand' || F.st === 'walk'); q++) { await g(() => window.__game.rfhSim(.05)); F = await R(); if (!sw && F.st === 'swallow') { await g(() => window.__game.rfhSim(.35)); sw = true; await hold('swallow'); } } }
  const chron = await g(() => window.__game.chronKeys.includes('rfh504'));
  ok(rc === 1 && ss && sk && F.strikes > s0 && F.darts >= 2 && F.catches > c0 && sw && chron, 'it stirs the bottom, little fish dart off and it spears one', { rc, ss, sk, sw, strikes: F.strikes, darts: F.darts, catches: F.catches, misses: F.misses, chron });
  await g(() => window.__game.rfhSim(150)); F = await R();
  ok(F.stirs >= 12 && F.strikes >= 12 && F.catches >= 5 && F.misses >= 1 && F.walks >= 10 && F.off === 0 && F.minDep >= .01 && F.maxDep <= .14 && F.maxOff <= 1.7, 'it keeps wading and fishing in the shallows', { stirs: F.stirs, strikes: F.strikes, catches: F.catches, misses: F.misses, walks: F.walks, off: F.off, minDep: F.minDep, maxDep: F.maxDep, maxOff: F.maxOff });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.rfhSim(3)); F = await R();
  ok(F.drawn.bird === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('547 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
