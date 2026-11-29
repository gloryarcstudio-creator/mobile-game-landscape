// v413: corals and reef fish in the lagoon of the coral atoll
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life413', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  await cam([61.5, 116, 14, .9, .3]); await g(() => window.__game.krlSim(5)); let K = await g(() => window.__game.krl413);
  ok(K.cells === 0 && K.fish === 0 && K.k === 0, 'nothing while the atoll is under clouds', K);
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); });
  await g(() => window.__game.krlSim(6)); K = await g(() => window.__game.krl413);
  const nc = K.corals[0] + K.corals[1] + K.corals[2];
  ok(K.cells >= 10 && nc >= 20 && K.corals.every(n => n > 0) && K.fish === 14 && K.k === 1 && K.gaps.every(v => v > 0), 'corals on the lagoon floor and two schools of fish', { cells: K.cells, corals: K.corals, fish: K.fish, k: K.k, lc: K.lc, minGap: Math.min(...K.gaps) });
  const s0 = K.schools; await g(() => window.__game.krlSim(12)); K = await g(() => window.__game.krl413);
  const moved = K.schools.map((s, i) => Math.hypot(s[0] - s0[i][0], s[1] - s0[i][1]));
  ok(moved.some(d => d > .5), 'the schools swim around the lagoon', { s0, s1: K.schools, moved });
  await cam([K.lc[0], K.lc[1], 9, .95, .3]); await g(() => { const G = window.__game; G.krlSim(2); G.krlHold(true); }); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life413-near.png' });
  await cam([K.lc[0], K.lc[1] + 3, 22, .8, 0]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life413-lagoon.png' });
  await g(() => window.__game.krlHold(false)); await cam([20, 16, 24, .8, 0]); await g(() => window.__game.krlSim(4)); K = await g(() => window.__game.krl413);
  ok(K.fish === 0 && K.k === 0 && !K.vis, 'gone when the view is in the north', { fish: K.fish, k: K.k, vis: K.vis });
  console.log('help count', await g(() => document.body.innerHTML.includes('456 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
