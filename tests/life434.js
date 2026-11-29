// v434: parrotfish crunch coral in the atoll lagoon and let out clouds of white sand
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life434', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.prf434);
  await cam([61.7, 116.1, 14, .9, .3]); await g(() => window.__game.prfSim(4)); let F = await R();
  ok(!F.init && F.body === 0, 'no parrotfish while the atoll is under clouds', { init: F.init, body: F.body });
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(800);
  await g(() => window.__game.prfSim(5)); F = await R();
  ok(F.init && F.k === 1 && F.body === 2 && F.corals >= 10 && F.fish.every(f => f.inL && f.y > f.floor), 'two parrotfish among the corals of the lagoon', { corals: F.corals, fish: F.fish });
  let bites0 = F.bites, out = 0, low = 0, biting = 0;
  for (let q = 0; q < 40; q++) { await g(() => window.__game.prfSim(.5)); const s = await R(); s.fish.forEach(f => { if (!f.inL) out++; if (f.y < f.floor + .03) low++; if (f.st === 'bite') biting++; }); }
  F = await R();
  ok(F.bites > bites0 && biting > 0 && out === 0 && low === 0, 'they swim from coral to coral and crunch off bits', { bites: F.bites - bites0, biting, out, low, gap: F.gap });
  for (let q = 0; q < 40 && F.fish[0].st !== 'bite'; q++) { await g(() => window.__game.prfSim(.25)); F = await R(); }
  await g(() => window.__game.prfSim(.4)); F = await R();
  ok(F.fish[0].st === 'bite' && F.fish[0].dc < .25 && F.chips > 0, 'a fish holds its beak to the coral and white chips fly', { f0: F.fish[0], chips: F.chips });
  await g(() => window.__game.prfHold(true)); await cam([F.fish[0].x, F.fish[0].z, 4, 1.0, Math.PI + .3]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life434-bite.png' }); await g(() => window.__game.prfHold(false));
  for (let q = 0; q < 20 && F.fish[0].st !== 'swim'; q++) { await g(() => window.__game.prfSim(.5)); F = await R(); }
  for (let q = 0; q < 20 && F.fish[0].poop > 0; q++) { await g(() => window.__game.prfSim(.5)); F = await R(); }
  const p0 = F.poops, rp = await g(() => window.__game.prfPoop()); await g(() => window.__game.prfSim(1.4)); F = await R();
  ok(rp === 1 && F.poops === p0 + 1 && F.sand > 8, 'it lets out a cloud of fine white sand', { rp, sand: F.sand });
  await g(() => window.__game.prfHold(true)); await cam([F.fish[0].x, F.fish[0].z, 4, 1.0, Math.PI + .3]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life434-sand.png' }); await g(() => window.__game.prfHold(false));
  await g(() => window.__game.prfSim(6)); F = await R();
  ok(F.settled > 5, 'the sand drifts down and settles on the floor', { sand: F.sand, settled: F.settled });
  const n0 = F.poops, b0 = F.bites; await g(() => window.__game.prfSim(60)); F = await R();
  ok(F.poops >= n0 + 2 && F.bites > b0 + 6 && F.fish.every(f => f.inL), 'they keep grazing the reef by themselves', { poops: F.poops - n0, bites: F.bites - b0 });
  await cam([20, 16, 24, .8, 0]); await g(() => window.__game.prfSim(3)); F = await R();
  ok(F.body === 0 && F.k === 0, 'gone when the view is in the north', { body: F.body, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('477 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
