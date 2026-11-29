// v426: a giraffe and her young browse leaves from the trees at the warm land's forest edges
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life426', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.grf426);
  await cam([20, 112, 16, .8, .3]); await g(() => window.__game.grfSim(4)); let F = await R();
  ok(!F.init && F.body === 0, 'no giraffes while the warm land is under clouds', { init: F.init, body: F.body });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.grfSim(1)); F = await R(); await cam([F.x, F.z, 12, .6, .4]); await g(() => window.__game.grfSim(3)); F = await R();
  ok(F.init && F.k > .9 && F.body === 2 && F.legs === 8 && F.S.length >= 2 && F.st === 'browse' && F.tree && F.tree[2], 'a giraffe and her young stand at a forest edge by a tree', { S: F.S, st: F.st, tree: F.tree, sites: F.sites });
  ok(F.headY > 1.2 && F.toTree < .8 && F.youngHeadY > .6 && F.youngD < 1.1 && F.leaves > 0, 'she reaches up into the crown and browses, leaves flutter down', { headY: F.headY, toTree: F.toTree, youngHeadY: F.youngHeadY, youngD: F.youngD, leaves: F.leaves });
  await g(() => window.__game.grfHold(true));
  await cam([F.x, F.z, 9, .35, Math.atan2(-Math.cos(F.h + .9), -Math.sin(F.h + .9))]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life426-browse.png' });
  await cam([F.x, F.z, 11, .75, .4]); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life426-top.png' });
  await g(() => window.__game.grfHold(false));
  const c0 = F.cur, r = await g(() => window.__game.grfGo()); let off = 0, maxY = 0;
  for (let q = 0; q < 40 && (F.st !== 'browse' || F.cur === c0); q++) { await g(() => window.__game.grfSim(1)); F = await R(); if (!F.onLand) { off++; console.log('off at', F.x, F.z, F.st); } maxY = Math.max(maxY, F.youngD); }
  ok(r === 1 && F.st === 'browse' && F.cur !== c0 && off === 0 && maxY < 1.6 && F.tree && F.tree[2], 'they walk along the edge to the next tree, the young following', { r, st: F.st, cur: F.cur, off, maxY, tree: F.tree });
  const b0 = F.browses; await g(() => window.__game.grfSim(60)); F = await R();
  ok(F.browses > b0, 'and move on by themselves', { browses: F.browses - b0, walks: F.walks });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.grfSim(3)); F = await R();
  ok(F.body === 0 && F.k === 0, 'gone when the view is in the north', { body: F.body, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('469 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
