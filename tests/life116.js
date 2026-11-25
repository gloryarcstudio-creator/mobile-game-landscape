// v116: rinsing the laundry: a resident kneels at a low bank, rinses a cloth and beats it with a paddle on a stone. Forced with washNow().
// DPR=2 close-ups cropped around the resident (scr = screen position from the getter).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life116-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '116'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.wash116)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v116-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v116-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      const ok = await g(() => window.__game.washNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => window.__game.wash116.st === 'wash' && window.__game.wash116.e > 2); R = await S(); console.log(nm, 'rinse', JSON.stringify(R)); await lookAt(R.f[0], R.f[1], 9, .6, .5); await page.waitForTimeout(300); await shot('rinse');
      await lookAt(R.f[0], R.f[1], 9, 2.4, .5); await page.waitForTimeout(300); await shot('rinse2');
      await until(() => window.__game.wash116.e > 7.4); R = await S(); console.log(nm, 'beat', JSON.stringify(R)); await lookAt(R.f[0], R.f[1], 9, 1.4, .5); await page.waitForTimeout(150); await shot('beat');
      await page.waitForTimeout(250); await shot('beat2');
      await until(() => window.__game.wash116.st === 'off'); R = await S(); console.log(nm, 'done', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/бельё[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('wash116')));
    }); await pg.close(); }
};
