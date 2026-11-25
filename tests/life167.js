// v167: a cat and a butterfly: a butterfly flutters to a cat by a house; the cat watches, crouches, wiggles and pounces; the
// butterfly flutters up. Forced with catflyNow(); DPR=2 close-ups centred on the cat.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life167-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '167'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.catfly167)));
      const shot = n => page.screenshot({ path: SP + 'v167-' + nm + '-' + n + '.png' });
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(4000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[16, 16], [20, 14], [14, 12], [21, 28], [28, 22], [15, 35]]) { ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.catflyNow(); }, [cx, cz]); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; await page.waitForTimeout(1500); }
      if (ok !== 1) return;
      R = await S(); await g(([x, z, hx, hz]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = 9; G.cam.pitch = .5; let by = 0, bd = -9; const dx = x - hx, dz = z - hz, l = Math.hypot(dx, dz) || 1;
        for (let y = 0; y < 6.28; y += .2) { G.cam.yaw = y; G.applyCam(); const c = G.catfly167.camDir, cl = Math.hypot(c[0], c[1]) || 1, d = (c[0] * dx + c[1] * dz) / cl / l; if (d > bd) { bd = d; by = y; } }
        G.cam.yaw = by + .5; G.applyCam(); }, [R.catPos[0], R.catPos[1], R.home[0], R.home[1]]);
      await until(() => window.__game.catfly167.st === 'hover', 60000); await page.waitForTimeout(500); R = await S(); console.log(nm, 'hover', JSON.stringify(R)); await shot('hover');
      await until(() => window.__game.catfly167.hunt === 'crouch', 90000); await page.waitForTimeout(900); R = await S(); console.log(nm, 'crouch', JSON.stringify(R)); await shot('crouch');
      await until(() => window.__game.catfly167.hunt === 'pounce', 30000); await page.waitForTimeout(100); R = await S(); console.log(nm, 'pounce', JSON.stringify(R)); await shot('pounce');
      await until(() => window.__game.catfly167.hunt === 'look', 30000); await page.waitForTimeout(300); R = await S(); console.log(nm, 'look', JSON.stringify(R)); await shot('look');
      await until(() => !window.__game.catfly167.on, 180000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/бабочк[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('catfly167')));
    }); await pg.close(); }
};
