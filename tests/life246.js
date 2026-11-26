// v246: «Море волнуется раз». moreNow() sends up to four home kids to one cell; close-ups at fixed points of the 8 s round.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life246-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '246'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.more246)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v246-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v246-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(2500); console.log(nm, 'before', JSON.stringify(await S()));
      let tot = 0; for (const [cx, cz] of [[16, 16], [21, 28], [28, 22], [12, 20]]) { await lookAt(cx, cz, 14, .6, .55); await page.waitForTimeout(300); const k = await g(() => window.__game.moreNow()); tot += k; console.log(nm, 'try', cx, cz, k); if (tot) break; }
      if (!tot) return;
      for (let k = 0; k < 25 && (await S()).kids.length < 4; k++) { await page.waitForTimeout(2500); tot += await g(() => window.__game.moreNow()); }
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      await until(() => window.__game.more246.kids.filter(k => k[0] === 'play').length >= 3, 150000); await until(() => window.__game.more246.on, 30000); R = await S();
      const c = R.cell, ci = c % 70, cj = Math.floor(c / 70), y = R.gy;
      await lookY(ci + .5, (y || 1.2) + .15, cj + .5, 5, .6, .5); await page.waitForTimeout(300);
      for (const [n, a, b] of [['sea', 1.4, 2.4], ['freeze', 4.0, 4.6], ['inspect', 5.0, 5.4], ['caught', 6.0, 6.6], ['relax', 7.5, 7.9]]) {
        await until(new Function('return (q=>q!==null&&q>=' + a + '&&q<' + b + ')(window.__game.more246.q)'), 60000); await shot(n); }
      await until(() => window.__game.more246.rounds >= 3, 150000); console.log(nm, 'rounds', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/Море волнуется[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('more246')));
      await g(() => window.__game.setSeason(3.3)); await until(() => window.__game.more246.cells === 0, 120000); console.log(nm, 'winter', JSON.stringify(await S()));
    }); await pg.close(); }
};
