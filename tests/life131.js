// v131: a kid throws a paper plane on a breezy day; it climbs, glides with a bank and lands; the kid runs to it, picks it up, throws it back. Forced with planeNow().
// DPR=2 close-ups cropped around the plane (scr = screen position from the getter).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life131-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '130'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.plane131)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v131-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v131-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); console.log(nm, n, JSON.stringify(R)); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); G.windSet(1.0, .6); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      const ok = await g(() => window.__game.planeNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => { const P = window.__game.plane131; return P.kids > 0 && P.pos; }, 90000); R = await S(); console.log(nm, 'play', JSON.stringify(R));
      const cx = (R.ab[0] + R.ab[2]) / 2, cz = (R.ab[1] + R.ab[3]) / 2; await lookAt(cx, cz, 9, .6, .5);
      const at = async (lo, hi, n, yaw) => { if (yaw !== undefined) await lookAt(cx, cz, 9, yaw, .5); await until(new Function('const v=window.__game.plane131.v; return v!==null&&v>' + lo + '&&v<' + hi + ';'), 30000); await shot(n); };
      await at(.4, .58, 'windup'); await at(1.1, 1.5, 'fly1'); await at(1.9, 2.3, 'fly2'); await at(2.7, 3.1, 'landed'); await at(3.4, 3.8, 'run'); await at(4.15, 4.35, 'pick');
      await at(.65, .9, 'throw2', 2.3); await at(1.3, 1.7, 'fly3'); await at(2.8, 3.3, 'landed2');
      await page.waitForTimeout(4000); R = await S(); console.log(nm, 'later', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/самолётик[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('plane131')));
    }); await pg.close(); }
};
