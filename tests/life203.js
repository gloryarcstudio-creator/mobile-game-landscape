// v203: the snow fort. In winter kids build a half ring of snow blocks with a second row and a red flag on a lawn near the houses.
// Forced with sfortNow(); DPR=2 close-ups from the side the fort opens to; then spring melts it.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life203-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '203'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.sfort203)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v203-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v203-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(3.4); G.setEve(.1); G.weather('clear', 999); G.cam.tx = 16; G.cam.tz = 16; G.cam.dist = 12; G.cam.yaw = .6; G.cam.pitch = .5; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (let k = 0; k < 6 && !ok; k++) { ok = await g(() => window.__game.sfortNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) await page.waitForTimeout(4000); }
      await until(() => { const F = window.__game.sfort203.forts; return F.length && F[F.length - 1][1] > .2; }, 200000); R = await S();
      const c = R.forts[R.forts.length - 1][0], cx = c % 70 + .5, cz = Math.floor(c / 70) + .5; await lookAt(cx, cz, 5, .6, .55); await page.waitForTimeout(500); await shot('b1');
      await until(() => { const F = window.__game.sfort203.forts; return F.length && F[F.length - 1][1] > .65; }, 200000); await shot('b2');
      await until(() => { const F = window.__game.sfort203.forts; return F.length && F[F.length - 1][2]; }, 200000); await page.waitForTimeout(600); await shot('done');
      await lookAt(cx, cz, 5, 2.4, .5); await page.waitForTimeout(700); await shot('side');
      await lookAt(cx, cz, 9, .6, .6); await page.waitForTimeout(500); await shot('wide');
      await g(() => window.__game.setSeason(.3)); await page.waitForTimeout(4000); await lookAt(cx, cz, 5, .6, .55); await shot('melt');
      await until(() => window.__game.sfort203.forts.length === 0, 120000); R = await S(); console.log(nm, 'after', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/крепость[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('sfort203')));
    }); await pg.close(); }
};
