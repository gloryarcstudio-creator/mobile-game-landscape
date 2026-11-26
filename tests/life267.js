// v267: puffins on a high bank above the sea: they stand by their burrows, fly a lap over the sea and bring fish. Forced with pfnNow();
// pfnHold(1) freezes the scene clock and pfnTo(i,kind,e) steps it to a phase of bird i for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life267-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '267'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.puffin267)));
      const shot = async (n, key) => { const R = await S(); await page.screenshot({ path: SP + 'v267-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v267-' + nm + '-' + n + '.json', JSON.stringify(R[key || 'scr'] || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      const to = (i, k, e) => g(([i, k, e]) => window.__game.pfnTo(i, k, e), [i, k, e]);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.2); G.setEve(.2); G.weather('clear', 999); });
      await page.waitForTimeout(2000); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6;
      for (let pass = 0; pass < 2 && ok !== 1; pass++) for (let z = 6; z < 72 && ok !== 1; z += 9) for (let x = 6; x < 68 && ok !== 1; x += 9) for (const yw of [.6, 2.2, 3.8, 5.4]) {
        if (ok === 1) break; await lookAt(x, z, 14, yw, .55); await page.waitForTimeout(pass ? 2500 : 1200); ok = await g(() => window.__game.pfnNow()); if (ok === 1) { yaw = yw; console.log(nm, 'try', x, z, yw, ok); } }
      if (ok !== 1) { console.log(nm, 'no site', JSON.stringify(await S())); return; }
      await g(() => window.__game.pfnHold(1));
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      const [cx, cz, y0] = R.cell, [dx, dz] = R.dir;
      await lookY(cx + dx * .3, y0, cz + dz * .3, 4.2, yaw, .42); await g(() => window.__game.pfnStep(1)); await page.waitForTimeout(2500); await shot('colony');
      await g(() => window.__game.pfnFly(0));
      await to(0, 'fly', .06); await page.waitForTimeout(2500); await shot('takeoff', 'scrF');
      await lookY(cx + dx * 2.2, y0 - 1, cz + dz * 2.2, 7, yaw, .5);
      await to(0, 'fly', .3); await page.waitForTimeout(2500); await shot('sea', 'scrF');
      await to(0, 'fly', .47); await page.waitForTimeout(2500); await shot('dip', 'scrF');
      R = await S(); const b = R.birds[0]; await lookY(b[2], b[4], b[3], 3.6, yaw, .45);
      await to(0, 'fly', .52); await page.waitForTimeout(2500); await shot('fish', 'scrF');
      await lookY(cx, y0, cz, 3.8, yaw, .42);
      await to(0, 'walk', .5); await page.waitForTimeout(2500); await shot('back');
      await to(0, 'in', .45); await page.waitForTimeout(2500); await shot('burrow');
      await g(() => window.__game.pfnHold(0)); await page.waitForTimeout(6000);
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/Тупики[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('puffin267')));
      await g(() => window.__game.pfnStep(120)); await page.waitForTimeout(1500); console.log(nm, 'after', JSON.stringify(await S()));
      await g(() => window.__game.setSeason(2.3)); await page.waitForTimeout(2500); console.log(nm, 'autumn', JSON.stringify(await S()), await g(() => window.__game.pfnNow()));
    }); await pg.close(); }
};
