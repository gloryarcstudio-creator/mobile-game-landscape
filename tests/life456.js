// v456: a cleaner station on a lagoon coral: wrasses dance, a grouper comes, opens its mouth and is cleaned
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life456', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.chs456);
  const hold = async (name) => { await g(() => window.__game.chsHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life456-' + name + '.png' }); await g(() => window.__game.chsHold(false)); };
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.chsSim(4)); let F = await R();
  ok(!F.init && F.drawn.wrasse === 0, 'no cleaner station while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.chsSim(1)); F = await R();
  const far = v => v === null || v >= .8;
  ok(F.init && F.k > .9 && F.inL && F.dep >= .5 && F.dep <= 1.1 && F.hoverCoral >= .25 && far(F.gel) && far(F.gby) && far(F.lnf) && far(F.moray) && far(F.amf) && far(F.dgn) && far(F.rkb) && far(F.spn) && F.drawn.wrasse === 2 && F.drawn.grouper === 0, 'two cleaner wrasses dance at a lagoon coral', F);
  await cam([F.x, F.z, 5, .9, .4]); await hold('dance');
  const rc = await g(() => window.__game.chsCome()); let sc = false, sm = false;
  for (let q = 0; q < 200 && F.st !== 'leave'; q++) { await g(() => window.__game.chsSim(.15)); F = await R();
    if (!sc && F.st === 'clean' && F.jaw > .9) { sc = true; await hold('clean'); }
    if (!sm && F.W[0] === 'mouth' && F.st === 'clean') { await g(() => window.__game.chsSim(.4)); F = await R(); if (F.W[0] === 'mouth') { sm = true; await hold('mouth'); } } }
  const chron = await g(() => window.__game.chronKeys.includes('chs456'));
  ok(rc === 1 && sc && F.picks >= 4 && F.mouths >= 1 && chron, 'a grouper comes, opens its mouth and the wrasses clean it', { rc, sc, sm, picks: F.picks, mouths: F.mouths, chron });
  for (let q = 0; q < 60 && F.st !== 'away'; q++) { await g(() => window.__game.chsSim(.25)); F = await R(); }
  ok(F.st === 'away' && F.drawn.grouper === 0 && F.W.every(w => w === 'dance'), 'it swims off and the wrasses dance again', { st: F.st, W: F.W, drawn: F.drawn });
  await g(() => window.__game.chsSim(120)); F = await R();
  ok(F.visits >= 4 && F.minY >= .07, 'more visits over time; the grouper stays above the sand', { visits: F.visits, picks: F.picks, mouths: F.mouths, minY: F.minY });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.chsSim(3)); F = await R();
  ok(F.drawn.wrasse === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('499 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
