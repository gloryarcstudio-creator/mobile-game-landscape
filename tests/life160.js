// v160: the sower: after a ploughing a resident with a basket walks the furrows and broadcasts grain; rooks peck; shoots come up in rows.
// The ploughing is forced with ploughNow() and filled at once with ploughFill(), then sowNow(); DPR=2 close-ups of the throw, the rooks and the shoots.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life160-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '160'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.sow160)));
      const shot = n => page.screenshot({ path: SP + 'v160-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(.25); G.setEve(0); G.weather('clear', 999); G.cam.dist = 16; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(3000);
      let ok = 0; for (const [cx, cz] of [[21, 28], [28, 22], [16, 16], [15, 35], [30, 36], [8, 30], [34, 14], [40, 30], [22, 12], [10, 24]]) { if (ok) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.ploughNow(); }, [cx, cz]); console.log(nm, 'plough try', cx, cz, ok); }
      if (!ok) return; let P = JSON.parse(await g(() => JSON.stringify(window.__game.plough159))); await lookAt(P.share[0] + 1.5, P.share[1] + .7, 12, .6, .55);
      console.log(nm, 'fill', await g(() => window.__game.ploughFill())); await page.waitForTimeout(1500); let R = await S(); console.log(nm, 'ploughed', JSON.stringify(R));
      ok = await g(() => window.__game.sowNow()); R = await S(); console.log(nm, 'sow start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => window.__game.sow160.st === 'sow', 200000); await page.waitForTimeout(2500); R = await S(); console.log(nm, 'sowing', JSON.stringify(R));
      await lookAt(R.pos[0], R.pos[1], 5.5, .6, .4); await until(() => window.__game.sow160.seeds > 4, 20000); R = await S(); console.log(nm, 'throw', JSON.stringify(R)); await shot('throw');
      await until(() => window.__game.sow160.k >= 2, 400000); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'k2', JSON.stringify(R)); await lookAt(R.pos[0], R.pos[1], 7, 1.6, .6); await page.waitForTimeout(400); await shot('rooks');
      await until(() => window.__game.sow160.st === 'off', 400000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      await until(() => window.__game.sow160.shoots > 60, 400000); await page.waitForTimeout(1000); R = await S(); console.log(nm, 'shoots', JSON.stringify(R)); P = JSON.parse(await g(() => JSON.stringify(window.__game.plough159)));
      await lookAt(P.x0[0] + P.L / 2 * P.dir[0] + P.dir[1], P.x0[1] + P.L / 2 * P.dir[1] + P.dir[0], 6, .6, .5); await page.waitForTimeout(500); await shot('shoots');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/посеяли[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('sow160')));
    }); await pg.close(); }
};
