// v442: blue-spotted stingrays lie buried in the atoll lagoon sand, burst out, glide to another spot and bury themselves again
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life442', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.hvk442);
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.hvkSim(4)); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no rays while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.hvkSim(2)); F = await R();
  ok(F.init && F.k > .9 && F.spots >= 6 && F.R.every(r => r.inL && r.dep >= .35 && r.dep <= 1.2 && (r.gel === null || r.gel >= .8) && (r.gby === null || r.gby >= .8) && r.coral >= .35 && r.st === 'bur') && F.gap >= .5 && F.drawn.body === 2 && F.drawn.cover === 2, 'two stingrays buried in the lagoon sand', F);
  await cam([F.R[0].x, F.R[0].z, 9, 1.0, .4]); await g(() => window.__game.hvkHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life442-buried.png' }); await g(() => window.__game.hvkHold(false));
  let bad = 0, shot = false; const r0 = F.rises;
  for (let q = 0; q < 250 && (F.settles < 2 || !shot); q++) { await g(() => window.__game.hvkSim(.2)); F = await R(); bad += F.R.filter(r => !r.inL).length;
    const gl = F.R.findIndex(r => r.st === 'glide'); if (!shot && gl >= 0) { shot = true; await g(() => window.__game.hvkHold(true)); await cam([F.R[gl].x, F.R[gl].z, 9, .9, .4]); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life442-glide.png' }); await g(() => window.__game.hvkHold(false)); } }
  ok(F.rises > r0 && F.glides >= 2 && F.settles >= 2 && bad === 0 && shot, 'they burst out of the sand, glide and bury themselves again', { rises: F.rises - r0, glides: F.glides, settles: F.settles, bad, shot });
  for (let q = 0; q < 40 && !F.R.some(r => r.st === 'bur' && r.c > .9); q++) { await g(() => window.__game.hvkSim(.25)); F = await R(); }
  const b0 = F.bolts, rs = await g(() => window.__game.hvkScare()); await g(() => window.__game.hvkSim(1)); F = await R();
  ok(rs === 1 && F.bolts === b0 + 1 && F.R.some(r => r.st === 'glide') && F.maxSp >= .8, 'scared, they bolt away fast', { rs, R: F.R.map(r => r.st), maxSp: F.maxSp });
  await g(() => window.__game.hvkSim(8)); const b1 = (await R()).bolts; await g(() => window.__game.hvkSim(150)); F = await R();
  for (let q = 0; q < 40 && !F.R.every(r => r.st === 'bur'); q++) { await g(() => window.__game.hvkSim(.5)); F = await R(); }
  ok(F.bolts > b1 && F.R.every(r => r.inL && (r.st !== 'bur' || r.y < .02)), 'the reef shark passing makes them bolt', { bolts: F.bolts - b1, shark: F.shark, R: F.R });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.hvkSim(3)); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('485 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
