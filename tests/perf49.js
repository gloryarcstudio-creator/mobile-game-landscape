// per-frame cost of every update function on a developed settlement with children, new decorations and evening life
const fs = require('fs');
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  await run('perf49', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    await g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    for (const [season, eve, label] of [[1.5, 1, 'summer evening'], [3.5, 1, 'winter evening'], [0.5, 0, 'spring day']]) {
      await g(([s, e]) => { const G = window.__game; G.setSeason(s); G.setEve(e); G.weather('clear', 999); G.sim(10); }, [season, eve]);
      await g(() => { const G = window.__game; for (const k of ['seesaw', 'treehouse', 'mailbox', 'hammock', 'picnic', 'pinwheel', 'feeder', 'fir', 'storknest']) { for (let r = 2; r <= 9; r++) { const q = G.freeInland(12, 14, r); if (q && G.putDecor(q[0], q[1], k)) break; } } });
      await page.waitForTimeout(3000); await g(() => window.__perfInit()); await page.waitForTimeout(12000);
      const r = await g(() => { const P = window.__perf, F = P.frames || 1, L = Object.keys(P.t).map(k => [k, P.t[k] / F]).sort((a, b) => b[1] - a[1]); const tot = L.reduce((s, x) => s + (['tickWorld', 'updateFolk'].includes(x[0]) || !x[0].startsWith('update') && x[0] !== 'drawFolk' ? 0 : x[1]), 0);
        return 'frames ' + P.frames + ' render ' + (P.render / F).toFixed(2) + ' ms | update* total ~' + tot.toFixed(2) + ' ms | top: ' + L.slice(0, 12).map(x => x[0] + ' ' + x[1].toFixed(3)).join(', '); });
      console.log(label + ': ' + r);
    }
  });
};
