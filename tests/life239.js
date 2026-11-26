// v239: dodgeball. Three kids on a lawn: two at the ends throw a ball at the one in the middle, who dodges; a hit rotates the roles.
// Forced with dodgeNow() (sends up to three home kids); close-ups at fixed points of the 10 s round.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life239-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '239'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.dodge239)));
      const shot = async (n, p) => { const R = await S(); await page.screenshot({ path: SP + 'v239-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v239-' + nm + '-' + n + '.json', JSON.stringify(p || R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); console.log(nm, 'before', JSON.stringify(await S()));
      let tot = 0; for (const [cx, cz] of [[16, 16], [21, 28], [28, 22], [12, 20], [20, 14], [15, 35]]) {
        await lookAt(cx, cz, 14, .6, .55); await page.waitForTimeout(300); const ok = await g(() => window.__game.dodgeNow()); tot += ok; console.log(nm, 'try', cx, cz, ok); if (tot >= 3) break; }
      if (!tot) return;
      for (let k = 0; k < 50 && (await S()).kids.length < 3; k++) { await page.waitForTimeout(3000); await g(() => window.__game.dodgeNow()); }
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      await until(() => window.__game.dodge239.m >= 2, 200000); R = await S(); console.log(nm, 'two', JSON.stringify(R));
      if (R.m === 2) { const c = R.cell, ci = c % 70, cj = Math.floor(c / 70); await lookY(ci + .5, 1.25, cj + .5, 9, R.a - Math.PI / 2, .42); await until(() => { const q = window.__game.dodge239.q; return q !== null && q % 1.6 > .7 && q % 1.6 < .9; }, 30000); await shot('catch'); }
      await until(() => window.__game.dodge239.m === 3, 200000); R = await S(); console.log(nm, 'three', JSON.stringify(R));
      const c = R.cell, ci = c % 70, cj = Math.floor(c / 70);
      await lookY(ci + .5, 1.25, cj + .5, 5.5, R.a + Math.PI / 2, .45); await page.waitForTimeout(300);
      for (const [n, a, b] of [['dodge1', .75, .95], ['dodge2', 2.75, 2.95], ['dodge3', 4.75, 4.95], ['hit', 6.8, 7.0], ['swap', 9.0, 9.3]]) {
        await until(new Function('return (q=>q!==null&&q>=' + a + '&&q<' + b + ')(window.__game.dodge239.q)'), 60000); await shot(n); }
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/вышибал[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('dodge239')));
      await g(() => window.__game.setSeason(3.3)); await until(() => window.__game.dodge239.games === 0, 120000); console.log(nm, 'winter', JSON.stringify(await S()));
    }); await pg.close(); }
};
