// v111: jump rope: children skip rope near their houses, one or two side by side. Forced with jropeNow().
// DPR=2 close-ups of the rope over the head and under the feet; the notebook lists one heading per season.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life111-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '111'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.jrope111)));
      const shot = n => page.screenshot({ path: SP + 'v111-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      const ok = await g(() => window.__game.jropeNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => window.__game.jrope111.kids >= 1); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'play', JSON.stringify(R));
      await lookAt(R.pos[0], R.pos[1], 9, .5, .45); await page.waitForTimeout(200); await shot('j1');
      await page.waitForTimeout(120); await shot('j2'); await page.waitForTimeout(120); await shot('j3');
      await lookAt(R.pos[0], R.pos[1], 9, 2.1, .45); await page.waitForTimeout(150); await shot('j4');
      await until(() => window.__game.jrope111.jumps >= 14, 120000); R = await S(); console.log(nm, 'later', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/скакалку[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('jrope111')));
      await g(() => { const b = [...document.querySelectorAll('button')].find(x => /журнал/i.test(x.getAttribute('aria-label') || x.textContent)); if (b) b.click(); });
      const heads = await g(() => { if (typeof openObs === 'function') openObs(); return [...document.querySelectorAll('#obsList .lh')].map(e => e.textContent); });
      console.log(nm, 'heads', JSON.stringify(heads));
    }); await pg.close(); }
};
