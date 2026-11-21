// v77: dolphins. Summer, clear: a pod of three crosses the sea in view, leaps (shots 'pod', 'jump' close-up); winter: no dolphins.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life77-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = () => g(() => JSON.stringify(window.__game.dolph77));
      const shot = n => page.screenshot({ path: SP + 'v77-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); });
      await lookAt(20, 20, 30, .3, .45); await page.waitForTimeout(1500);
      console.log(nm, 'summer', await S());
      console.log(nm, 'launch', await g(() => window.__game.dolphNow()), await S());
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 250 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 80)));
      const R = JSON.parse(await S()); if (R.mid) await lookAt(R.mid[0], R.mid[1], 22, .3, .5);
      await until(() => window.__game.dolph77.air > 0); await page.waitForTimeout(600); console.log(nm, 'pod', await S()); await shot('pod');
      const A = JSON.parse(await S()).at; await lookAt(A[0], A[1] === undefined ? A[2] : A[2], 10, .3 + Math.PI / 2, .3);
      await until(() => window.__game.dolph77.air > 0); await page.waitForTimeout(500); console.log(nm, 'jump', await S()); await shot('jump');
      await until(() => !window.__game.dolph77.pod, 90000); console.log(nm, 'pod gone', await S(), 'chron', await g(() => (window.__game.chron || []).toString().includes('дельфин')));
      await g(() => { window.__game.setSeason(3.4); }); await page.waitForTimeout(1500); console.log(nm, 'winter', await S());
    }); await pg.close(); }
};
