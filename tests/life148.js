// v148: the kestrel hovers over a meadow facing the wind, drops into the grass and carries off a vole.
// Forced with kestrelNow(true) at several camera spots; DPR=2 close-ups of the first and last hover, the bird on the ground and the take-off.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life148-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '148'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.kestrel148)));
      const shot = n => page.screenshot({ path: SP + 'v148-' + nm + '-' + n + '.png' });
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(1.5); G.setEve(0); G.weather('clear', 999); G.windSet(.8, .4); G.cam.dist = 11; G.cam.yaw = .6; G.cam.pitch = .45; G.applyCam(); });
      await page.waitForTimeout(2500); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[16, 16], [15, 35], [28, 22], [40, 30], [22, 12], [10, 24]]) { if (ok) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.kestrelNow(true); }, [cx, cz]); console.log(nm, 'try', cx, cz, ok); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => window.__game.kestrel148.st === 'hover', 60000); await page.waitForTimeout(900); R = await S(); console.log(nm, 'hover1', JSON.stringify(R)); await shot('hover1');
      await until(() => window.__game.kestrel148.st === 'hover' && window.__game.kestrel148.hov === 3, 150000); await page.waitForTimeout(600); R = await S(); console.log(nm, 'hover3', JSON.stringify(R)); await shot('hover3');
      await until(() => window.__game.kestrel148.st === 'ground', 60000); await page.waitForTimeout(500); R = await S(); console.log(nm, 'ground', JSON.stringify(R)); await shot('ground');
      await until(() => window.__game.kestrel148.st === 'out', 30000); await page.waitForTimeout(1200); R = await S(); console.log(nm, 'out', JSON.stringify(R)); await shot('out');
      await until(() => !window.__game.kestrel148.on, 60000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/пустельг[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('kestrel148')));
    }); await pg.close(); }
};
