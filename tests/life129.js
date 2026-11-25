// v129: a kid rolls a wooden hoop with a stick round a lawn by the houses. Forced with hoopNow(); DPR=2 close-ups around the kid.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life129-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '117'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.hoop129)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v129-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v129-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(.7); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (let k = 0; k < 20 && !ok; k++) { ok = await g(() => window.__game.hoopNow()); if (!ok) await page.waitForTimeout(500); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => window.__game.hoop129.shown >= 1, 90000); await page.waitForTimeout(800); R = await S(); console.log(nm, 'play', JSON.stringify(R));
      const c = [(R.pos[0] + R.pos[2]) / 2, (R.pos[1] + R.pos[3]) / 2];
      await lookAt(c[0], c[1], 9, .6, .55); await page.waitForTimeout(150); await shot('h1');
      await page.waitForTimeout(600); await shot('h2');
      await lookAt(c[0], c[1], 9, 2.4, .5); await page.waitForTimeout(150); await shot('h3');
      await until(() => window.__game.hoop129.laps >= 3, 120000); R = await S(); console.log(nm, 'later', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/обруч[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('hoop129')));
    }); await pg.close(); }
};
