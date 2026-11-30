// v530: Cape ground squirrels on the warm land forage round their burrows and sit up with the bushy tail held over the head like a sunshade
const SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life530', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  const cam = a => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a);
  const R = () => g(() => window.__game.xrs530);
  const sim = s => g(s => window.__game.xrsSim(s), s);
  const shot = async (name, p, pitch) => { await g(() => window.__game.xrsHold(true)); await cam([p[0], p[1], 9, pitch || .6, .4]); await pg.waitForTimeout(1500); await pg.screenshot({ path: SP + 'life530-' + name + '.png' }); await g(() => window.__game.xrsHold(false)); };
  await cam([30, 112, 14, .8, .3]); await sim(4); let F = await R();
  ok(!F.init && F.drawn.body === 0, 'no ground squirrels while the warm land is under clouds', { init: F.init, drawn: F.drawn });
  await g(() => { const G = window.__game; G.revealLand(7, true); G.lift345(); G.setEve(0); }); await pg.waitForTimeout(1500);
  await sim(.5); F = await R(); if (F.init) await cam([F.x, F.z, 12, .8, .3]); await sim(1.5); F = await R();
  ok(F.init && F.k > .9 && F.np >= 24 && F.drawn.body >= 3 && F.drawn.holes === 2 && F.drawn.mound === 2, 'four ground squirrels with two burrows on the warm land', F);
  const w0 = F.walks; let moved = 0, p = F.A.map(a => [a.x, a.z]);
  for (let q = 0; q < 20; q++) { await sim(.5); const s = await R(); s.A.forEach((a, i) => moved += Math.hypot(a.x - p[i][0], a.z - p[i][1])); p = s.A.map(a => [a.x, a.z]); F = s; }
  ok(moved > .5 && F.walks > w0 && F.maxR <= 1.6 && F.minUp >= .05 && F.maxUp <= .13, 'they run about and nibble round the burrows', { moved, walks: F.walks - w0, maxR: F.maxR, up: [F.minUp, F.maxUp] });
  await shot('forage', [F.x, F.z]);
  let rc = 'x'; for (let q = 0; q < 20 && rc !== 1 && rc !== 'Белка уже под зонтиком'; q++) { rc = await g(() => window.__game.xrsShade()); if (rc !== 1) await sim(.5); }
  let sh = null; for (let q = 0; q < 12; q++) { await sim(.25); F = await R(); sh = F.A.find(a => a.st === 'shade'); if (sh && sh.tk >= .95) break; }
  const chron = await g(() => window.__game.chronKeys.includes('xrs530'));
  ok(sh && sh.tk >= .95 && sh.sit >= .95 && sh.pitch >= .9 && chron, 'one sits up with the tail over its head', { rc, sh, chron });
  if (sh) { await shot('shade', [sh.x, sh.z], .35); await shot('shade2', [sh.x, sh.z], .9); }
  const d0 = F.digs, i0 = F.ins, s0 = F.shades; let sand = 0, hid = 0;
  for (let q = 0; q < 150; q++) { await sim(.5); const s = await R(); sand = Math.max(sand, s.drawn.sand); if (s.A.some(a => a.dn >= .98)) hid++; F = s; }
  ok(F.digs > d0 && F.ins > i0 && F.shades > s0 && sand >= 4 && hid > 0 && F.maxR <= 1.6, 'they dig, pop down the burrows and take shade by themselves', { digs: F.digs - d0, ins: F.ins - i0, shades: F.shades - s0, sand, hid, maxR: F.maxR });
  await cam([20, 16, 24, .8, 0]); await sim(3); F = await R();
  ok(F.drawn.body === 0 && F.k === 0, 'gone when the view is in the north', { drawn: F.drawn, k: F.k });
  console.log('help count', await g(() => document.body.innerHTML.includes('572 записей')) ? 'OK' : 'FAIL', await g(() => window.__game.obs.total));
  await pg.close();
};
