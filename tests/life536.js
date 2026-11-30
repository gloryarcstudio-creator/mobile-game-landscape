// v536: a cloud of red-billed queleas settles on the warm-land meadow, feeds as a rolling carpet and lifts off all at once
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life536', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.qla536);
  const sim = s => g(s => window.__game.qlaSim(s), s);
  const shot = async (name, p, pitch, d) => { await g(() => window.__game.qlaHold(true)); await cam([p[0], p[1], d || 10, pitch || .55, .4]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life536-' + name + '.png' }); await g(() => window.__game.qlaHold(false)); };
  await cam([30, 112, 14, .8, .3]); await sim(4); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no queleas while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await sim(.5); F = await R(); if (F.init) await cam([F.x, F.z, 12, .7, .3]); await sim(1.5); F = await R();
  ok(F.init && F.k > .9 && F.st === 'away' && F.drawn.body === 0, 'a feeding strip on the warm land, flock away', F);
  let rc = 'x'; for (let q = 0; q < 10 && rc !== 1; q++) { rc = await g(() => window.__game.qlaCome()); if (rc !== 1) await sim(.5); }
  let seen = {}, shotA = false, shotF = false, span = 0, maxHop = 0;
  for (let q = 0; q < 140; q++) { await sim(.2); const s = await R(); seen[s.st] = (seen[s.st] || 0) + 1; if (s.st === 'feed') { span = Math.max(span, s.span); maxHop = Math.max(maxHop, s.hop); }
    if (!shotA && s.st === 'swirl') { shotA = true; await shot('swirl', [s.x, s.z], .45, 11); }
    if (!shotF && s.st === 'feed' && s.u > 4) { shotF = true; await shot('feed', [s.x, s.z], .6, 8); await shot('feed2', [s.x, s.z], .25, 7); }
    F = s; if (s.st === 'away' && seen.out) break; }
  const chron = await g(() => window.__game.chronKeys.includes('qla536'));
  ok(rc === 1 && seen.in && seen.swirl && seen.down && seen.feed && seen.up && seen.out && F.st === 'away' && F.drawn.body === 0, 'the flock flies in, swirls, feeds and flies off', { rc, seen });
  ok(F.leaps >= 20 && maxHop >= 1 && span <= 1.4 && F.maxBehind <= 1.1 && F.minUp >= -.01 && shotF && chron, 'it rolls across the meadow, back birds flying over to the front', { leaps: F.leaps, maxHop, span, maxBehind: F.maxBehind, minUp: F.minUp, chron });
  const v1 = F.visits; await sim(120); F = await R();
  ok(F.visits >= v1 + 2, 'the flock comes back by itself', { visits: F.visits - v1 });
  await cam([20, 16, 24, .8, 0]); await sim(3); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('578 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
