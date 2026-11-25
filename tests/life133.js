// v133: two hares box on a spring meadow, chase in a circle, box again, run off. Forced with hareBoxNow().
// DPR=2 close-ups cropped around the lek centre (scr from the getter).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life133-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '132'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.harebox133)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v133-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v133-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); console.log(nm, n, JSON.stringify(R)); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(0.3); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      await lookAt(26, 31, 14, .6, .5); await page.waitForTimeout(600); // meadows away from the village
      const ok = await g(() => window.__game.hareBoxNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      const [cx, cz] = R.centre; await lookAt(cx, cz, 9, 2.6, .45);
      await until(() => window.__game.harebox133.st === 'box' && window.__game.harebox133.u > .5, 30000); await shot('box1');
      await lookAt(cx, cz, 9, 3.6, .4); await page.waitForTimeout(300); await shot('box1b');
      await lookAt(cx, cz, 9, 2.6, .45);
      await until(() => window.__game.harebox133.st === 'chase' && window.__game.harebox133.u > 1, 30000); await shot('chase');
      await until(() => window.__game.harebox133.st === 'box' && window.__game.harebox133.n === 1 && window.__game.harebox133.u > .8, 30000); await shot('box2');
      await lookAt(cx, cz, 9, 5.0, .5); await page.waitForTimeout(300); await shot('box2b');
      await until(() => window.__game.harebox133.st === 'out', 40000); await page.waitForTimeout(400); await shot('out'); await page.waitForTimeout(500); await shot('out2');
      await until(() => window.__game.harebox133.st === 'off', 30000); R = await S(); console.log(nm, 'gone', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/зайц[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('harebox133')));
    }); await pg.close(); }
};
