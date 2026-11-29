// v448: flying foxes hang under the fronds of the atoll palm, stretch, and fly a loop round the crown to a new frond
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life448', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.fbt448);
  await cam([60, 116, 14, .8, .3]); await g(() => window.__game.fbtSim(4)); let F = await R();
  ok(!F.init && F.drawn.bats === 0, 'no bats while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.fbtSim(1)); F = await R(); await cam([F.C[0], F.C[2], 9, .3, .5]); await g(() => window.__game.fbtSim(1.5)); F = await R();
  const gap = Math.min(...F.spots.map((p, i) => Math.min(...F.spots.filter((q, j) => j !== i).map(q => { const d = Math.abs(p[3] - q[3]) % 6.283; return Math.min(d, 6.283 - d); }))));
  const hang = F.B.filter(b => b.st === 'hang').length, used = new Set(F.B.map(b => b.s)).size;
  ok(F.init && F.k > .9 && F.spots.length === 5 && gap >= .85 && hang === 4 && used === 4 && !F.B.some(b => b.s === F.free) && F.drawn.bats === 4 && F.drawn.cloaks === 4, 'four bats hang from four of five fronds', { k: F.k, spots: F.spots, C: F.C, gap, B: F.B, free: F.free, drawn: F.drawn, scr: F.scr });
  await g(() => window.__game.fbtHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life448-hang.png' });
  await cam([F.C[0], F.C[2], 9, .1, 2.2]); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life448-low.png' }); await cam([F.C[0], F.C[2], 9, .3, .5]); await g(() => window.__game.fbtHold(false));
  const r = await g(() => window.__game.fbtGo()); await g(() => window.__game.fbtSim(3)); F = await R();
  ok(r === 1 && F.B.some(b => b.st === 'fly') && F.drawn.wings >= 1 && F.flights === 1, 'one lets go and flies round the crown', { r, B: F.B, drawn: F.drawn });
  await g(() => window.__game.fbtHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life448-fly.png' }); await g(() => window.__game.fbtHold(false));
  await g(() => window.__game.fbtSim(5.5)); F = await R(); const used2 = new Set(F.B.map(b => b.s)).size;
  ok(F.B.every(b => b.st === 'hang') && used2 === 4 && !F.B.some(b => b.s === F.free) && F.minY > .9 && F.maxR <= 1.3, 'it hangs itself on the free frond; the loop stays high and close', { B: F.B, free: F.free, minY: F.minY, maxR: F.maxR });
  let shotS = false;
  for (let q = 0; q < 300 && (F.flights < 4 || F.stretches < 3 || !shotS); q++) { await g(() => window.__game.fbtSim(.5)); F = await R();
    if (!shotS && F.sI >= 0 && F.drawn.wings >= 1 && !F.B.some(b => b.st === 'fly')) { shotS = true; await g(() => window.__game.fbtHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life448-stretch.png' }); await g(() => window.__game.fbtHold(false)); } }
  ok(F.flights >= 4 && F.stretches >= 3 && shotS && F.minY > .9 && F.maxR <= 1.3 && new Set(F.B.map(b => b.s)).size === 4, 'more flights and stretches over time', { flights: F.flights, stretches: F.stretches, minY: F.minY, maxR: F.maxR, chron: await g(() => window.__game.obs.total) });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.fbtSim(3)); F = await R();
  ok(F.drawn.bats === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('491 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
