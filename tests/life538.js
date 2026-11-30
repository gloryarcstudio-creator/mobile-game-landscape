// v538: a kudu herd browses shrubs at a land 7 forest edge; the bull barks and they bound to the trees, then come back
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life538', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const A = () => g(() => window.__game.kdu538);
  const shot = async (name, F, p, d, y) => { await g(() => window.__game.kduHold(true)); await cam([F[0], F[1], d || 7, p || .6, y === undefined ? .4 : y]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life538-' + name + '.png' }); await g(() => window.__game.kduHold(false)); };
  await cam([30, 112, 14, .9, .3]); await g(() => window.__game.kduSim(4)); let F = await A();
  ok(!F.init && F.drawn.body === 0, 'no kudu while land 7 is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.kduSim(9)); F = await A();
  if (F.init) await cam([F.x, F.z, 12, .8, .3]); await g(() => window.__game.kduSim(2)); F = await A();
  ok(F.init && F.k === 1 && F.drawn.body === 3 && F.drawn.horns === 1 && F.drawn.legs === 12 && F.drawn.shrubs === 3 && F.trees >= 2, 'a kudu bull and two cows at a forest edge', F);
  await g(() => window.__game.kduSim(4)); F = await A();
  ok(F.st === 'browse' && F.A.every(a => a.hd < -.6) && F.off === 0 && F.maxOff <= .12, 'they browse their shrubs, heads down', { st: F.st, hd: F.A.map(a => a.hd), off: F.off, maxOff: F.maxOff });
  await shot('browse', [F.x, F.z]); await shot('browse2', [F.x, F.z], .35, 5, 1.9);
  let rc = 'x'; for (let q = 0; q < 30 && rc !== 1; q++) { rc = await g(() => window.__game.kduAlarm()); if (rc !== 1) await g(() => window.__game.kduSim(.5)); }
  const b0 = F.barks, l0 = F.leaps; let seen = {}, shotL = false, shotK = false, maxTail = 0;
  for (let q = 0; q < 300; q++) { await g(() => window.__game.kduSim(.05)); const s = await A(); seen[s.st] = (seen[s.st] || 0) + 1; maxTail = Math.min(maxTail, ...s.A.map(a => a.tail));
    if (!shotL && s.st === 'flee' && s.A[0].jy > .09) { shotL = true; await shot('leap', [s.A[0].x, s.A[0].z], .3, 5, .4); }
    if (!shotK && s.st === 'look') { shotK = true; await shot('look', [F.x, F.z], .6, 7); } F = s; if (s.st === 'browse' && seen.back) break; }
  const chron = await g(() => window.__game.chronKeys.includes('kdu538'));
  ok(rc === 1 && seen.alert && seen.flee && seen.look && seen.back && F.st === 'browse' && F.barks >= b0 + 2 && F.leaps >= l0 + 6 && F.maxUp >= .1 && maxTail <= -2 && F.off === 0 && F.minTrunk >= .29 && chron && shotL,
    'the bull barks, they bound to the trees with tails up and walk back', { rc, seen, barks: F.barks - b0, leaps: F.leaps - l0, maxUp: F.maxUp, maxTail, off: F.off, minTrunk: F.minTrunk, chron });
  const f1 = F.flees; await g(() => window.__game.kduSim(90)); F = await A();
  ok(F.flees >= f1 + 2 && F.off === 0, 'they take fright now and then by themselves', { flees: F.flees - f1, off: F.off });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.kduSim(3)); F = await A();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('580 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
