// v134: a kid runs up and slides along an ice strip on the snow, sometimes falls on its back; the next run goes back. Forced with glideNow().
// DPR=2 close-ups cropped around the ice strip (scr = screen position from the getter).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life134-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '133'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.glide134)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v134-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v134-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); console.log(nm, n, JSON.stringify(R)); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(3.4); G.setEve(0); G.weather("clear", 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      const ok = await g(() => window.__game.glideNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => { const P = window.__game.glide134; return P.kids > 0 && P.pos; }, 90000); R = await S(); console.log(nm, 'play', JSON.stringify(R));
      const c = R.cell, cx = c % 70 + .5, cz = Math.floor(c / 70) + .5; await lookAt(cx, cz, 9, .6, .5);
      const at = async (lo, hi, n, yaw, extra) => { if (yaw !== undefined) await lookAt(cx, cz, 9, yaw, .5); await until(new Function('const G=window.__game.glide134, v=G.v; return v!==null&&v>' + lo + '&&v<' + hi + (extra || '') + ';'), 40000); await shot(n); };
      await at(.6, .9, 'runup'); await at(1.5, 1.8, 'glide1'); await at(2.0, 2.3, 'glide2'); await at(2.6, 2.9, 'after');
      await at(1.4, 1.7, 'glide3', 2.4); await at(1.9, 2.2, 'glide4');
      await at(2.6, 3.0, 'fall', 4.2, '&&G.kid[2]<-1'); await at(3.2, 3.45, 'getup');
      await page.waitForTimeout(4000); R = await S(); console.log(nm, 'later', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/ледян[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('glide134')));
    }); await pg.close(); }
};
