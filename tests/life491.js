// v491: guineafowl peck on a Smoky Hill slope patch and now and then dash off together, two fluttering up
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life491', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const camAt = (F, p) => { const yaw = Math.atan2(F.x - 44.6, F.z - 115.4), off = (F.y + .3 - 1.2) / Math.tan(p); return cam([F.x - Math.sin(yaw) * off, F.z - Math.cos(yaw) * off, 9, p, yaw]); };
  const R = () => g(() => window.__game.csr491);
  const hold = async (name) => { await g(() => window.__game.csrHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life491-' + name + '.png' }); await g(() => window.__game.csrHold(false)); };
  await cam([42, 112, 14, .9, .3]); await g(() => window.__game.csrSim(4)); let F = await R();
  ok(!F.init && F.drawn.birds === 0, 'no guineafowl while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.csrSim(1)); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.csrSim(1)); F = await R();
  const far = (v, m) => v === null || v >= m;
  ok(F.init && F.k > .9 && F.dc >= 3.5 && F.dc <= 10 && F.n >= 60 && far(F.chtD, 4) && far(F.gzlD, 4) && far(F.klpD, 3) && far(F.dmnD, 3) && F.drawn.birds === 7, 'a flock of guineafowl on the hill slope', F);
  await camAt(F, 1.0); await g(() => window.__game.csrSim(3)); await hold('peck');
  for (let q = 0; q < 60 && F.st !== 'peck'; q++) { await g(() => window.__game.csrSim(.2)); F = await R(); }
  const r0 = F.runs, rc = await g(() => window.__game.csrRun()); let sd = false;
  for (let q = 0; q < 160 && !(F.st === 'peck' && F.runs > r0); q++) { await g(() => window.__game.csrSim(.05)); F = await R();
    if (!sd && F.drawn.wings >= 2 && F.birds.filter(b => b === 'dash').length >= 3) { sd = true; await hold('dash'); } }
  const chron = await g(() => window.__game.chronKeys.includes('csr491'));
  ok(rc === 1 && F.runs === r0 + 1 && sd && F.st === 'peck' && F.maxUp >= .15 && chron, 'they look up and dash off together, two fluttering', { rc, runs: F.runs, sd, st: F.st, maxUp: F.maxUp, flutters: F.flutters, chron });
  await g(() => window.__game.csrSim(150)); F = await R();
  ok(F.runs >= 8 && F.flutters >= 14 && F.walks >= 60 && F.pecks >= 300 && F.maxOff <= .95 && F.maxGap <= .01, 'they keep pecking and dashing about the slope', { runs: F.runs, flutters: F.flutters, walks: F.walks, pecks: F.pecks, maxOff: F.maxOff, maxGap: F.maxGap });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.csrSim(3)); F = await R();
  ok(F.drawn.birds === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('534 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
