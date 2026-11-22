// v101: in the late-winter thaw a slab of snow slides down a house roof, tips over the eave and drops with a puff, leaving a heap.
// Forced with roofSnowNow(). DPR=2 close-ups of the slide, the fall and the heap.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life101-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '101'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.roofsnow101)));
      const shot = n => page.screenshot({ path: SP + 'v101-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(3.5); G.setEve(0); G.weather('clear', 999); });
      await lookAt(14, 16, 24, .4, .86); await page.waitForTimeout(1500);
      for (let round = 0; round < 2; round++) {
        let ok = await g(() => window.__game.roofSnowNow()); let R = await S(); console.log(nm, 'start', round, ok, JSON.stringify(R)); if (!ok) return;
        const cx = R.house[0] + 1, cz = R.house[1] + 1, yaw = (R.face[0] === 'x' ? (R.face[1] > 0 ? Math.PI / 2 : -Math.PI / 2) : (R.face[1] > 0 ? 0 : Math.PI)) + .55;
        await lookAt(cx, cz, 9, yaw, .42); await page.waitForTimeout(100);
        await until(() => window.__game.roofsnow101.ph === 0 && window.__game.roofsnow101.t > 1.9); R = await S(); console.log(nm, 'slide', JSON.stringify(R)); await shot('slide' + round);
        await until(() => window.__game.roofsnow101.ph === 1); await page.waitForTimeout(120); R = await S(); console.log(nm, 'fall', JSON.stringify(R)); await shot('fall' + round);
        await until(() => !window.__game.roofsnow101.on); await page.waitForTimeout(150); R = await S(); console.log(nm, 'land', JSON.stringify(R)); await shot('land' + round);
        await page.waitForTimeout(2500); await shot('heap' + round);
        await lookAt(14 + round * 8, 16, 24, .4 + round, .86); await page.waitForTimeout(800);
      }
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/с крыши[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('roofsnow101')));
    }); await pg.close(); }
};
