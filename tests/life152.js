// v152: two residents saw firewood with a two-man saw by a house in autumn: a log on a sawhorse, three chocks fall onto a pile.
// Forced with sawNow() at several camera spots; DPR=2 close-ups of the sawing, a falling chock, the stacking and the props left behind.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life152-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '152'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.saw152)));
      const shot = n => page.screenshot({ path: SP + 'v152-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(2.4); G.setEve(0); G.weather('clear', 999); G.cam.dist = 16; G.cam.yaw = .6; G.cam.pitch = .6; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[21, 28], [15, 35], [30, 36], [28, 22], [16, 16], [8, 30], [34, 14], [40, 30], [22, 12], [10, 24]]) { if (ok) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.sawNow(); }, [cx, cz]); R = await S(); console.log(nm, 'try', cx, cz, ok, R.why); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await lookAt(R.site[0], R.site[1], 12, .6, .55);
      await until(() => window.__game.saw152.st !== 'go', 120000); R = await S(); console.log(nm, 'arrived', JSON.stringify(R));
      await lookAt(R.site[0], R.site[1], 5.5, .6, .62);
      await until(() => window.__game.saw152.st === 'saw', 20000); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'saw', JSON.stringify(R)); await shot('saw');
      await until(() => window.__game.saw152.st === 'drop', 30000); await page.waitForTimeout(250); R = await S(); console.log(nm, 'drop', JSON.stringify(R)); await shot('drop');
      await until(() => window.__game.saw152.st === 'saw' && window.__game.saw152.cuts === 1, 30000); await page.waitForTimeout(2500); R = await S(); console.log(nm, 'saw2', JSON.stringify(R)); await shot('saw2');
      await until(() => window.__game.saw152.st === 'stack', 90000); await page.waitForTimeout(500); R = await S(); console.log(nm, 'stack', JSON.stringify(R)); await shot('stack');
      await until(() => window.__game.saw152.st === 'left', 30000); await page.waitForTimeout(3000); R = await S(); console.log(nm, 'left', JSON.stringify(R)); await lookAt(R.site[0], R.site[1], 6, .6, .7); await page.waitForTimeout(300); await shot('left');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/пил[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('saw152')));
    }); await pg.close(); }
};
