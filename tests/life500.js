// v500: a pair of white terns keeps an egg on a bare twig atop an atoll tree; one fishes over the sea, returns with fish and they change places
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life500', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.wtn500);
  const hold = async (name) => { await g(() => window.__game.wtnHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life500-' + name + '.png' }); await g(() => window.__game.wtnHold(false)); };
  const atEgg = (F, p) => { const yaw = Math.atan2(F.sd[0], F.sd[1]), off = (F.egg[1] + .1 - 1.2) / Math.tan(p); return cam([F.egg[0] - Math.sin(yaw) * off, F.egg[2] - Math.cos(yaw) * off, 9, p, yaw]); };
  await cam([61.7, 112, 14, .9, .3]); await g(() => window.__game.wtnSim(4)); let F = await R();
  ok(!F.init && F.drawn.birds === 0, 'no white terns while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.wtnSim(1)); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.wtnSim(2)); F = await R();
  ok(F.init && F.k > .9 && F.cSea < -.2 && F.drawn.birds === 2 && F.drawn.twig === 1 && F.drawn.egg === 1 && F.st === 'sit' && F.P[0].st === 'sit' && F.P[1].st === 'fish', 'a white tern sits on an egg on a twig atop an atoll tree, its mate fishing', F);
  await atEgg(F, .6); await g(() => window.__game.wtnSim(.3)); await hold('sit');
  await cam([F.C[0], F.C[1], 10, .7, .3]); await g(() => window.__game.wtnSim(.5)); await hold('fish');
  const s0 = F.swaps, rb = await g(() => window.__game.wtnBack()); await atEgg(F, .6); let sh = false, sf = false;
  for (let q = 0; q < 200 && F.swaps === s0; q++) { await g(() => window.__game.wtnSim(.05)); F = await R();
    if (!sh && F.st === 'hover') { sh = true; await hold('hover'); }
    if (!sf && F.st === 'feed') { await g(() => window.__game.wtnSim(.4)); sf = true; F = await R(); await hold('feed'); } }
  const chron = await g(() => window.__game.chronKeys.includes('wtn500'));
  ok(rb === 1 && sh && sf && F.swaps === s0 + 1 && F.feeds >= 1 && F.sit === 1 && chron, 'its mate hovers back with fish, feeds it and they change places', { rb, sh, sf, swaps: F.swaps, feeds: F.feeds, sit: F.sit, st: F.st, chron });
  for (let q = 0; q < 60 && F.st !== 'sit'; q++) { await g(() => window.__game.wtnSim(.1)); F = await R(); }
  ok(F.st === 'sit' && F.P[1].st === 'sit' && F.P[0].st === 'fish' && !F.fish, 'the other one flies out to fish', { st: F.st, P: F.P });
  await g(() => window.__game.wtnSim(150)); F = await R();
  ok(F.swaps >= 5 && F.feeds >= 5 && F.dips >= 10 && F.minFly >= .03 && F.maxR <= 4.2 && F.drawn.egg === 1, 'they keep taking turns on the egg', { swaps: F.swaps, feeds: F.feeds, dips: F.dips, laps: F.laps, minFly: F.minFly, maxR: F.maxR });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.wtnSim(3)); F = await R();
  ok(F.drawn.birds === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('543 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
