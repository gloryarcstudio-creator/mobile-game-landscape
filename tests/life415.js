// v415: hermit crabs on the sand of the coral atoll
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life415', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  await cam([57, 116, 12, .8, .3]); await g(() => window.__game.otsSim(5)); let O = await g(() => window.__game.ots415);
  ok(!O.C && O.bodies === 0 && O.k === 0, 'nothing while the atoll is under clouds', O);
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); });
  await g(() => window.__game.otsSim(6)); O = await g(() => window.__game.ots415);
  ok(O.C && O.k === 1 && O.bodies === 4 && O.shells === 5 && O.crabs.every(c => c.good), 'four hermit crabs and an empty shell on the beach', O);
  const p0 = O.crabs.map(c => [c.x, c.z]); await g(() => window.__game.otsSim(12)); O = await g(() => window.__game.ots415);
  ok(O.crabs.some((c, i) => Math.hypot(c.x - p0[i][0], c.z - p0[i][1]) > .3) && O.crabs.every(c => c.good), 'they wander about on the sand', O.crabs);
  await cam([O.C[0], O.C[1], 5, .85, .3]); await g(() => window.__game.otsSim(1)); await g(() => window.__game.otsHold(true)); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life415-crabs.png' });
  await g(() => window.__game.otsHold(false)); const r = await g(() => window.__game.otsSwap()); let out = null;
  for (let q = 0; q < 60 && !out; q++) { await g(() => window.__game.otsSim(.5)); O = await g(() => window.__game.ots415); if (O.crabs.some(c => c.st === 'out') && O.tail === 1) out = O; }
  ok((r === 1 || r === 'Уже меняются') && out, 'the crab with the tightest shell crawls out', { r, out });
  await g(() => window.__game.otsSim(.6)); await g(() => window.__game.otsHold(true)); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life415-swap.png' });
  await g(() => { const G = window.__game; G.otsHold(false); G.otsSim(3); }); O = await g(() => window.__game.ots415);
  const sizes = O.crabs.map(c => c.s).sort();
  ok(O.swaps >= 1 && O.E.s < 1.12 && sizes.includes(1.12) && O.tail === 0, 'it moved into the bigger shell and left the old one', { swaps: O.swaps, E: O.E, sizes });
  for (let q = 0; q < 6; q++) { await g(() => window.__game.otsSwap()); await g(() => window.__game.otsSim(12)); }
  O = await g(() => window.__game.ots415); ok(O.swaps >= 4 && O.crabs.every(c => c.good || c.st !== 'stop'), 'a chain of swaps and a new shell washes up', { swaps: O.swaps, wash: O.wash, E: O.E, bad: O.bad });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.otsSim(4)); O = await g(() => window.__game.ots415);
  ok(O.bodies === 0 && O.k === 0, 'gone when the view is in the north', { bodies: O.bodies, k: O.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('458 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
