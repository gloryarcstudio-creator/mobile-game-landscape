// v211: a sow with piglets at the farm nearest the view: roots, wallows in a mud puddle, nurses the piglets. Forced with pigsNow()
// and pigsDo(); DPR=2 close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life211-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '211'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.pigs211)));
      const shot = async (n, at) => { const R = await S(); await page.screenshot({ path: SP + 'v211-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v211-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.4); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[16, 16], [28, 22], [21, 28], [20, 14], [10, 24], [24, 10], [15, 35], [30, 36], [36, 14], [8, 8]]) {
        await lookAt(cx, cz, 14, .6, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.pigsNow()); console.log(nm, 'try', cx, cz, ok, JSON.stringify((await S()).dbg)); if (ok === 1) break; }
      if (ok !== 1) return;
      await page.waitForTimeout(2500); R = await S(); console.log(nm, 'start', JSON.stringify(R)); const P = R.pud;
      const sow = async (d, p, dy) => { const Q = await S(); await lookAt(Q.sow[0], Q.sow[1], d, .6 + (dy || 0), p); };
      await sow(9, .7); await page.waitForTimeout(4000); await shot('roam');
      await g(() => window.__game.pigsDo('wallow')); await until(() => window.__game.pigs211.sow[2] === 'wallow' && window.__game.pigs211.sow[3] > 3.2, 60000);
      await lookAt(P[0], P[1], 9, .6, .7); await page.waitForTimeout(200); await shot('wallow');
      await until(() => window.__game.pigs211.sow[2] === 'wallow' && window.__game.pigs211.sow[3] > 8.2, 60000); await shot('shake');
      await until(() => window.__game.pigs211.sow[2] !== 'wallow', 60000); await page.waitForTimeout(1500); await shot('muddy');
      await g(() => window.__game.pigsDo('nurse')); await until(() => window.__game.pigs211.sow[2] === 'nurse' && window.__game.pigs211.sow[3] > 4, 60000);
      await sow(9, .75); await page.waitForTimeout(200); await shot('nurse');
      await sow(9, .55, -.7); await page.waitForTimeout(300); await shot('side');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/свинья[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('pigs211')));
      await g(() => window.__game.setSeason(3.5)); await page.waitForTimeout(2500); console.log(nm, 'winter', JSON.stringify(await S()));
    }); await pg.close(); }
};
