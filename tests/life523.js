// v523: upside-down jellyfish lie on the sandy floor of the atoll lagoon and pulse; now and then one turns over and swims to a new spot
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life523', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const A = () => g(() => window.__game.csp523);
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.cspSim(4)); let F = await A();
  ok(!F.init && F.drawn.bells === 0, 'no jellyfish while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.cspSim(2)); F = await A();
  if (F.init) await cam([F.x, F.z, 12, .95, .3]); await g(() => window.__game.cspSim(2)); F = await A();
  const n = F.J.length;
  ok(F.init && F.k === 1 && n >= 4 && F.drawn.bells === n && F.drawn.arms === n && F.dep >= .28 && F.dep <= .8 && F.gap >= .13 && F.cor >= .12
    && ['kon', 'chs', 'trd', 'amf'].every(k => F.far[k] === null || F.far[k] >= .7) && F.J.every(J => J.off <= .43 && J.wet),
    'a patch of jellyfish on the sandy lagoon floor', F);
  let idle = false; for (let q = 0; q < 30 && !idle; q++) { await g(() => window.__game.cspSim(.5)); F = await A(); idle = F.J.every(J => J.st === 'rest'); }
  ok(idle && F.J.every(J => J.lift === 0 && J.flip === 0), 'they lie upside down on the sand', F.J.map(J => J.st));
  await g(() => window.__game.cspHold(true)); await cam([F.x, F.z, 5, .95, .5]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life523-rest.png' }); await g(() => window.__game.cspHold(false));
  F = await A(); const s0 = F.swims, l0 = F.lands, before = F.J.map(J => [J.x, J.z]);
  const rs = await g(() => window.__game.cspSwim()); F = await A();
  const who = F.J.findIndex(J => J.st !== 'rest');
  let maxLift = 0, maxFlip = 0, wet = true, shot = false, others = 0, path = 0, last = before[who] || [0, 0];
  for (let q = 0; q < 40; q++) { await g(() => window.__game.cspSim(.25)); const s = await A(); const J = s.J[who]; if (!J) break;
    maxLift = Math.max(maxLift, J.lift); maxFlip = Math.max(maxFlip, J.flip); if (!s.J.every(x => x.wet)) wet = false;
    path += Math.hypot(J.x - last[0], J.z - last[1]); last = [J.x, J.z];
    s.J.forEach((x, i) => { if (i !== who && x.st === 'rest' && Math.hypot(x.x - before[i][0], x.z - before[i][1]) > .001) others++; });
    if (!shot && J.st === 'swim' && J.lift > .05) { shot = true; await g(() => window.__game.cspHold(true)); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life523-swim.png' }); await g(() => window.__game.cspHold(false)); }
    if (J.st === 'rest' && q > 4) break; }
  F = await A(); const J = F.J[who] || {}, moved = who >= 0 ? Math.hypot(J.x - before[who][0], J.z - before[who][1]) : 0;
  ok(rs === 1 && who >= 0 && maxLift >= .05 && maxFlip >= 6 && wet && shot && J.st === 'rest' && J.lift === 0 && J.flip === 0 && moved >= .18 && moved <= .4 && J.off <= .43 && F.gap >= .13 && F.swims >= s0 + 1 && F.lands >= l0 + 1,
    'one lifts off, turns right side up, swims to a new spot and settles upside down again', { rs, who, maxLift, maxFlip, wet, shot, st: J.st, moved, path, off: J.off, gap: F.gap, others });
  ok(others === 0, 'the others stay put meanwhile', { others });
  const s1 = F.swims; await g(() => window.__game.cspSim(50)); F = await A();
  ok(F.swims >= s1 + 2 && F.gap >= .13 && F.J.every(J => J.off <= .43 && J.wet), 'now and then one swims by itself', { swims: F.swims - s1, gap: F.gap });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.cspSim(3)); F = await A();
  ok(F.drawn.bells === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('565 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
