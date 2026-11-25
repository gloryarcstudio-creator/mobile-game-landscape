// v136: a kid dribbles a ball round a lawn; a second kid joins and they pass it along the ground. Forced with ballNow() twice.
// DPR=2 close-ups cropped around the ball (scr from the getter).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life136-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '135'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.ball136)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v136-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v136-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); console.log(nm, n, JSON.stringify(R)); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      const ok = await g(() => window.__game.ballNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => window.__game.ball136.mode === 1 && window.__game.ball136.shown > 0, 90000); R = await S();
      const c = R.cell, cx = c % 70 + .5, cz = Math.floor(c / 70) + .5; await lookAt(cx, cz, 9, .6, .5); await page.waitForTimeout(800); await shot('solo1');
      await page.waitForTimeout(700); await shot('solo2'); await lookAt(cx, cz, 9, 2.6, .45); await page.waitForTimeout(500); await shot('solo3');
      const ok2 = await g(() => window.__game.ballNow()); console.log(nm, 'second', ok2);
      await until(() => window.__game.ball136.mode === 2, 90000); await lookAt(cx, cz, 9, .6, .5); await page.waitForTimeout(600); await shot('pair1');
      await page.waitForTimeout(500); await shot('pair2'); await page.waitForTimeout(500); await shot('pair3');
      await lookAt(cx, cz, 9, 2.6, .45); await page.waitForTimeout(700); await shot('pair4'); await page.waitForTimeout(600); await shot('pair5');
      await page.waitForTimeout(6000); R = await S(); console.log(nm, 'later', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/мяч[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('ball136')));
    }); await pg.close(); }
};
