// v158: cockchafers buzz in loops around the crown of a broadleaf tree near the view on late-spring evenings, settle on the leaves, fly off.
// Forced with chaferNow() at several camera spots; DPR=2 close-ups of the swarm in flight and with beetles on the crown.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life158-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '158'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.chafer158)));
      const shot = n => page.screenshot({ path: SP + 'v158-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(.75); G.setEve(.55); G.weather('clear', 999); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .5; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[28, 22], [16, 16], [21, 28], [15, 35], [30, 36], [8, 30], [34, 14], [40, 30], [22, 12], [10, 24]]) { if (ok) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.chaferNow(); }, [cx, cz]); R = await S(); console.log(nm, 'try', cx, cz, ok, R.why); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await lookAt(R.tree[0], R.tree[1], 9, .6, .4);
      await page.waitForTimeout(4000); R = await S(); console.log(nm, 'swarm', JSON.stringify(R)); await shot('swarm');
      await lookAt(R.tree[0], R.tree[1], 5, .6, .25);
      await page.waitForTimeout(1500); R = await S(); console.log(nm, 'close', JSON.stringify(R)); await shot('close');
      await until(() => window.__game.chafer158.landed > 0, 60000); await page.waitForTimeout(1200); R = await S(); console.log(nm, 'landed', JSON.stringify(R)); await shot('landed');
      await g(() => { window.__game.setEve(.95); }); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'night', JSON.stringify(R)); await shot('night');
      await g(() => { window.__game.setEve(0); }); await page.waitForTimeout(800); R = await S(); console.log(nm, 'leaving', JSON.stringify(R)); await until(() => !window.__game.chafer158.on, 150000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/майские жуки[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('chafer158')));
    }); await pg.close(); }
};
