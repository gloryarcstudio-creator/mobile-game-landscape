// v462: barracudas mill in a ring off the atoll reef and strike a ball of sardines
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life462', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.brc462);
  const hold = async (name) => { await g(() => window.__game.brcHold(true)); await pg.waitForTimeout(1200); await pg.screenshot({ path: SP + 'life462-' + name + '.png' }); await g(() => window.__game.brcHold(false)); };
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.brcSim(4)); let F = await R();
  ok(!F.init && F.drawn.fish === 0, 'no barracudas while the atoll is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.brcSim(3)); F = await R();
  ok(F.init && F.k > .9 && F.sea === true && F.dep >= .9 && F.ml >= 1.2 && F.ml <= 2.6 && (F.ftnD === null || F.ftnD >= 2.5) && F.ba >= 1 && F.drawn.fish === 14 && F.st === 'mill', 'a barracuda school mills off the atoll reef', F);
  await cam([F.x, F.z, 3.2, .9, .4]); await g(() => window.__game.brcSim(1)); await hold('mill');
  let rb = await g(() => window.__game.brcBait()); for (let q = 0; q < 40 && rb !== 1 && rb !== 'Сардины уже здесь'; q++) { await g(() => window.__game.brcSim(.5)); rb = await g(() => window.__game.brcBait()); }
  let sb = false, ss = false, s0 = F.strikes; F = await R();
  for (let q = 0; q < 200 && !(ss && F.st === 'mill'); q++) { await g(() => window.__game.brcSim(.1)); F = await R();
    if (!sb && F.bait && F.drawn.bait >= 20 && F.st === 'mill') { sb = true; await cam([(F.x * 2 + 0) / 2, F.z, 3.6, .9, .4]); await hold('bait'); }
    if (!ss && F.strikes > s0) { ss = true; await g(() => window.__game.brcSim(.3)); await hold('strike'); } }
  const chron = await g(() => window.__game.chronKeys.includes('brc462'));
  ok((rb === 1 || rb === 'Сардины уже здесь') && sb && ss && F.st === 'mill' && chron, 'sardines come, the barracudas strike and form their ring again', { rb, sb, ss, strikes: F.strikes, st: F.st, chron });
  await g(() => window.__game.brcSim(150)); F = await R();
  ok(F.baits >= 4 && F.strikes >= 4 && F.maxTop <= -.08 && F.minDep >= .1, 'more sardines and strikes over time; fish stay in the water', { baits: F.baits, strikes: F.strikes, maxTop: F.maxTop, minDep: F.minDep });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.brcSim(3)); F = await R();
  ok(F.drawn.fish === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('505 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
