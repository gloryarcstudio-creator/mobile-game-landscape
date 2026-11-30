// v485: a mother cheetah sits on a boulder on the Smoky Hill while two cubs chase round it, pounce, tumble and climb up beside her
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life485', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const camAt = (F, p) => { const yaw = Math.atan2(F.x - 44.6, F.z - 115.4), off = (F.y + .3 - 1.2) / Math.tan(p); return cam([F.x - Math.sin(yaw) * off, F.z - Math.cos(yaw) * off, 9, p, yaw]); };
  const R = () => g(() => window.__game.cht485);
  const hold = async (name) => { await g(() => window.__game.chtHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life485-' + name + '.png' }); await g(() => window.__game.chtHold(false)); };
  await cam([36, 112, 14, .9, .3]); await g(() => window.__game.chtSim(4)); let F = await R();
  ok(!F.init && F.drawn.cats === 0, 'no cheetahs while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.chtSim(1)); F = await R();
  await cam([F.x, F.z, 12, .9, .3]); await g(() => window.__game.chtSim(1)); F = await R();
  ok(F.init && F.k > .9 && F.dc >= 4 && F.dc <= 9.5 && (F.klpD === null || F.klpD >= 3) && (F.dmnD === null || F.dmnD >= 3) && F.drawn.cats === 3 && F.drawn.mantles === 2 && F.drawn.rock === 1, 'a mother cheetah on a boulder on the hill, two cubs by it', F);
  await camAt(F, 1.0); await g(() => window.__game.chtSim(.3)); await hold('rest');
  for (let q = 0; q < 60 && F.st !== 'rest'; q++) { await g(() => window.__game.chtSim(.2)); F = await R(); }
  const p0 = F.plays, rc = await g(() => window.__game.chtPlay()); F = await R(); let sc = false, st = false;
  for (let q = 0; q < 160 && !(F.st === 'rest' && F.plays > p0 && (F.tumbles > 0 || F.climbs > 0)); q++) { await g(() => window.__game.chtSim(.1)); F = await R();
    if (!sc && F.st === 'chase') { await g(() => window.__game.chtSim(.4)); sc = true; await hold('chase'); }
    if (!st && F.st === 'tumble') { await g(() => window.__game.chtSim(.3)); st = true; await hold('tumble'); } }
  const chron = await g(() => window.__game.chronKeys.includes('cht485'));
  ok(rc === 1 && sc && st && F.pounces >= 1 && F.tumbles >= 1 && chron, 'the cubs chase round the boulder, pounce and tumble', { rc, sc, st, pounces: F.pounces, tumbles: F.tumbles, chron });
  let su = false; for (let q = 0; q < 400 && !su; q++) { await g(() => window.__game.chtSim(.1)); F = await R(); if (F.cubs.includes('sitTop')) { su = true; await hold('climb'); } }
  ok(su, 'a cub climbs up to sit beside its mother', { su, cubs: F.cubs, climbs: F.climbs });
  await g(() => window.__game.chtSim(150)); F = await R();
  ok(F.plays >= 10 && F.tumbles >= 6 && F.climbs >= 3 && F.laps >= 5 && F.maxGap <= .03 && F.maxOff <= 1.0, 'they keep playing round the boulder', { plays: F.plays, tumbles: F.tumbles, climbs: F.climbs, laps: F.laps, maxGap: F.maxGap, maxOff: F.maxOff });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.chtSim(3)); F = await R();
  ok(F.drawn.cats === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('528 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
