// v163: anthills at forest edges near the view: ants run along trails to the nearest trunks (some carry needles home), crawl over the
// mound; in winter a snow cap covers it. anthillHere() forces the nearest suitable cell; close-ups in summer and winter.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life163-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '163'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.anthill163)));
      const shot = n => page.screenshot({ path: SP + 'v163-' + nm + '-' + n + '.png' });
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(4000); let R = await S(); console.log(nm, 'natural', JSON.stringify(R));
      let ok = -1; for (const [cx, cz] of [[28, 22], [15, 35], [16, 16], [21, 28], [30, 36], [8, 30], [34, 14]]) {
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.anthillHere(); }, [cx, cz]);
        await page.waitForTimeout(1500); R = await S(); console.log(nm, 'try', cx, cz, ok, JSON.stringify(R)); if (ok >= 0 && R.n) break; }
      if (!R.n) return;
      const hl = R.hills.find(q => true);
      await g(([x, z]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = 7; G.cam.pitch = .6; G.applyCam(); }, hl);
      await page.waitForTimeout(4000); R = await S(); console.log(nm, 'close', JSON.stringify(R)); await shot('summer');
      await g(() => { const G = window.__game; G.cam.dist = 13; G.applyCam(); }); await page.waitForTimeout(2500); await shot('summer-wide');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/муравейник[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('anthill163')));
      await g(() => { const G = window.__game; G.setSeason(3.5); G.cam.dist = 7; G.applyCam(); });
      await page.waitForFunction(() => window.__game.anthill163.snow > 0 && /snow (0\.[6-9]|1)/.test(window.__game.season), null, { timeout: 120000, polling: 200 }).catch(() => console.log(nm, 'no snow'));
      await page.waitForTimeout(3000); R = await S(); console.log(nm, 'winter', JSON.stringify(R), await g(() => window.__game.season), 'den', await g(() => JSON.stringify(window.__game.bear84 || null).slice(0, 200))); await shot('winter');
    }); await pg.close(); }
};
