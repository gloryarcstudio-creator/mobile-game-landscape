// v459: a ground pangolin at a termite mound in a warm land forest clearing licks up termites and rolls into a ball for a honey badger
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life459', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.pgl459);
  const hold = async (name) => { await g(() => window.__game.pglHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life459-' + name + '.png' }); await g(() => window.__game.pglHold(false)); };
  await cam([25, 112, 14, .8, .3]); await g(() => window.__game.pglSim(4)); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no pangolin while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await g(() => window.__game.pglSim(1)); F = await R(); if (F.init) { await cam([F.x, F.z, 4, .75, .5]); await g(() => window.__game.pglSim(1.5)); F = await R(); }
  ok(F.init && F.k > .9 && F.far === true && (F.dkbD === null || F.dkbD >= 2.5) && (F.agmD === null || F.agmD >= 2.5) && (F.nktD === null || F.nktD >= 2.5) && F.trees >= 2 && F.trees <= 6 && F.close === 0 && F.drawn.body === 1 && F.drawn.mound === 1 && F.drawn.badger === 0, 'a pangolin by a termite mound in a forest clearing', F);
  let dg = false; for (let q = 0; q < 120 && !dg; q++) { await g(() => window.__game.pglSim(.25)); F = await R(); if (F.st === 'dig' && F.ter >= 4 && F.lick > .3) { dg = true; await cam([F.x, F.z, 3.2, .55, .9]); await hold('dig'); } }
  await g(() => window.__game.pglSim(20)); F = await R();
  ok(dg && F.visits >= 1 && F.licks >= 3 && F.onLv && F.ball === 0, 'it digs the mound and licks up termites', { dg, visits: F.visits, licks: F.licks, onLv: F.onLv, st: F.st, maxOff: F.maxOff });
  await cam([F.x, F.z, 4, .75, .5]);
  let rt = await g(() => window.__game.pglBadger()); for (let q = 0; q < 30 && rt !== 1 && rt !== 'Медоед уже здесь'; q++) { await g(() => window.__game.pglSim(.5)); rt = await g(() => window.__game.pglBadger()); }
  let sb = false, l0 = F.leaves; for (let q = 0; q < 200 && F.leaves <= l0; q++) { await g(() => window.__game.pglSim(.15)); F = await R(); if (!sb && F.ball === 1 && F.B.st === 'paw') { sb = true; await cam([F.x, F.z, 3.2, .6, 1.6]); await hold('ball'); await cam([F.x, F.z, 4, .75, .5]); } }
  const chron = await g(() => window.__game.chronKeys.includes('pgl459'));
  ok((rt === 1 || rt === 'Медоед уже здесь') && sb && F.paws >= 3 && F.leaves > l0 && chron, 'a honey badger comes, the pangolin rolls into a ball, the badger pats it and gives up', { rt, sb, paws: F.paws, rolls: F.rolls, leaves: F.leaves, chron, B: F.B });
  await g(() => window.__game.pglSim(10)); F = await R();
  ok(!F.B.on && F.ball === 0 && F.drawn.body === 1 && F.drawn.ball === 0 && F.drawn.badger === 0 && F.onLv, 'the badger is gone and the pangolin unrolls', { B: F.B, ball: F.ball, st: F.st, drawn: F.drawn, onLv: F.onLv });
  await g(() => window.__game.pglSim(150)); F = await R();
  ok(F.badgers >= 3 && F.leaves >= 3 && F.visits >= 6 && F.licks >= 20 && F.maxOff <= 1.9 && F.onLv, 'more digging and badgers over time; it keeps near the mound', { badgers: F.badgers, leaves: F.leaves, visits: F.visits, licks: F.licks, rolls: F.rolls, maxOff: F.maxOff, onLv: F.onLv });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.pglSim(3)); F = await R();
  ok(F.drawn.body === 0 && F.drawn.mound === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('502 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
