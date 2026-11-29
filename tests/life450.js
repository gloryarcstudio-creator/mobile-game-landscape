// v450: fiddler crabs on the atoll's wet sand wave their big claws, scoop sand and hide in their burrows when scared
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life450', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.skr450);
  await cam([60, 116, 14, .8, .3]); await g(() => window.__game.skrSim(4)); let F = await R();
  ok(!F.init && F.drawn.crabs === 0, 'no fiddler crabs while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.skrSim(1)); F = await R(); await cam([F.x, F.z, 9, .45, .5]); await g(() => window.__game.skrSim(1.5)); F = await R();
  const males = F.C.filter(c => c.male).length;
  ok(F.init && F.k > .9 && F.n >= 6 && F.n <= 8 && F.gap >= .2 && (F.kkr === null || F.kkr >= 1.8) && F.drawn.crabs === F.n && F.drawn.big === males && F.drawn.small === males + 2 * (F.n - males) && F.drawn.burrows === F.n && F.C.every(c => c.good && c.dB <= .13), 'six to eight fiddler crabs by their burrows on the sandy strip', F);
  let shotW = false;
  for (let q = 0; q < 200 && (F.waves < 8 || F.pellets < 6 || !shotW); q++) { await g(() => window.__game.skrSim(.2)); F = await R();
    if (!shotW && F.waves >= 2) { shotW = true; await g(() => window.__game.skrHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life450-wave.png' }); await g(() => window.__game.skrHold(false)); } }
  ok(F.waves >= 8 && F.pellets >= 6 && F.C.every(c => c.good && c.dB <= .13) && shotW, 'males wave, all scoop sand and leave pellets, staying by their burrows', { waves: F.waves, scoops: F.scoops, pellets: F.pellets, C: F.C });
  await g(() => { const G = window.__game; G.skrHold(true); }); await cam([F.x, F.z, 9, .2, 2]); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life450-low.png' }); await cam([F.x, F.z, 9, .45, .5]); await g(() => window.__game.skrHold(false));
  const r = await g(() => window.__game.skrScare()); await g(() => window.__game.skrSim(1.5)); F = await R();
  ok(r === 1 && F.C.every(c => c.st === 'hide' || c.st === 'sink') && F.drawn.crabs <= 3, 'scared, they dash into their burrows', { r, C: F.C, drawn: F.drawn });
  await g(() => window.__game.skrHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life450-hidden.png' }); await g(() => window.__game.skrHold(false));
  await g(() => window.__game.skrSim(8)); F = await R();
  ok(F.st === 'calm' && F.C.every(c => c.st === 'out' && c.out === 1) && F.drawn.crabs === F.n && F.emerges >= 1, 'they come out again', { st: F.st, C: F.C, emerges: F.emerges });
  await g(() => window.__game.skrSim(60)); F = await R();
  ok(F.scares >= 2 && F.C.every(c => c.good && c.dB <= .13), 'more scares over time, all still home', { scares: F.scares, hides: F.hides, emerges: F.emerges, waves: F.waves, chron: await g(() => window.__game.obs.total) });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.skrSim(3)); F = await R();
  ok(F.drawn.crabs === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('493 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
