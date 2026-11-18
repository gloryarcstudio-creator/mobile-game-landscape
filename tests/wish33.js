// v33: residents' wishes: generation, each type's completion, journal buttons, save/load, chip after the goals
const SP = require('path').join(__dirname, 'shots') + '/';
module.exports = async (run) => {
  for (const [nm, w, h] of [['land', 844, 390], ['port', 390, 844]]) await run('wish33-' + nm, w, h, async (page) => {
    const O = { force: true, timeout: 15000 }, out = [], KEY = 'living-landscape-proto-v4';
    const toastTxt = () => page.evaluate(() => document.getElementById('toast').textContent);
    await page.evaluate(() => { localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); document.getElementById('help').hidden = true; });
    await page.evaluate(() => { const g = window.__game; g.build('house'); g.sim(30); g.build('lumber'); g.sim(20); });
    out.push('before goal 8: wish=' + await page.evaluate(() => { const g = window.__game; g.wishT = 0; g.sim(3); return JSON.stringify(g.wish); }));
    await page.evaluate(() => { const g = window.__game; g.setGoals(7); g.wishT = 2; g.sim(4); });
    out.push('auto wish: ' + await page.evaluate(() => { const w = window.__game.wish; return w ? w.ty + ' | ' + w.t + ' | gift ' + w.gift : 'none'; }) + ' | toast: ' + await toastTxt());
    // every type through the forced generator
    const r = await page.evaluate(() => { const g = window.__game, res = [], hs = g.buildings.find(b => b.t === 'house'), hall = g.buildings[0];
      const around = (b, r, fn) => { for (let y = b.j - r; y <= b.j + 1 + r; y++) for (let x = b.i - r; x <= b.i + 1 + r; x++) if (fn(x, y)) return true; return false; };
      const finish = (label) => { const before = g.wishN, v = g.wishVal(); g.sim(2); res.push(label + ' -> ' + v + ' done ' + (g.wishN - before) + ' | ' + document.getElementById('toast').textContent); };
      g.wood = 40; g.stone = 40;
      let t = g.wishNow('decor'); const w = g.wish; let n = 0; around(hs, 3, (x, y) => { if (n < 1 && g.decorPut(w.dk, x, y)) n++; return n >= 1; }); finish(t);
      t = g.wishNow('path'); if (t) { const a = g.wish; around(a, 1, (x, y) => !!g.pathAt(x, y) && g.wishVal().startsWith('1')); finish(t); } else res.push('path: not offered');
      t = g.wishNow('flowers'); n = 0; around(hall, 4, (x, y) => { if (n < 3 && g.decorPut('flower', x, y)) n++; return n >= 3; }); finish(t);
      t = g.wishNow('shore'); { let put = false; for (let c = 0; c < 1200 && !put; c++) { const x = c % 50, y = (c - x) / 50, h = g.heights; if (h[c] >= 2) for (const d of [[1, 0], [-1, 0], [0, 1], [0, -1]]) { const a = x + d[0], b = y + d[1]; if (a >= 0 && b >= 0 && a < 50 && b < 24 && h[b * 50 + a] <= 1) { put = g.decorPut('bench', x, y); break; } } } finish(t + ' put=' + put); }
      t = g.wishNow('hill'); if (t) { n = 0; around(hall, 4, (x, y) => { const c = y * 50 + x; if (n < 3 && g.heights[c] >= 2 && g.heights[c] < 5 && !around({ i: x - 1, j: y - 1 }, 0, () => false) && (x < hall.i - 1 || x > hall.i + 2)) { g.heights[c]++; n++; } return n >= 3; }); finish(t); } else res.push('hill: not offered');
      t = g.wishNow('pond'); if (t) { const a = g.wish; n = 0; around(a, 4, (x, y) => { const c = y * 50 + x; if (n < 3 && g.heights[c] === 2 && (x < a.i - 1 || x > a.i + 2)) { g.heights[c] = 1; n++; } return n >= 3; }); finish(t); } else res.push('pond: not offered');
      res.push('square offered without a quarry: ' + (g.wishNow('square') || 'no') + ' / fence without a farm: ' + (g.wishNow('fence') || 'no'));
      return res; });
    out.push(...r);
    out.push('wishN=' + await page.evaluate(() => window.__game.wishN + ' wood ' + window.__game.wood + ' stone ' + window.__game.stone));
    // journal with an active wish, buttons, marker
    await page.evaluate(() => { const g = window.__game; g.wishNow('decor'); const b = g.wish; g.cam.tx = b.i + 1; g.cam.tz = b.j + 1; g.cam.dist = 16; g.applyCam(); });
    await page.waitForTimeout(6000); await page.screenshot({ path: SP + 'f33-' + nm + '-mark.png' });
    await page.click('#taskBtn', O); await page.waitForTimeout(600); await page.screenshot({ path: SP + 'f33-' + nm + '-journal.png' });
    out.push('journal head: ' + await page.evaluate(() => [...document.querySelectorAll('#jList > *')].slice(0, 3).map(e => e.textContent).join(' || ')));
    await page.click('#wShow', O); await page.waitForTimeout(1500);
    out.push('show: journal hidden ' + await page.evaluate(() => document.getElementById('journal').hidden + ' ui ' + JSON.stringify(window.__game.ui)) + ' toast: ' + await toastTxt());
    await page.screenshot({ path: SP + 'f33-' + nm + '-show.png' });
    // save and reload keeps the wish and the counter
    const saved = await page.evaluate(k => { window.__game.save(); const s = JSON.parse(localStorage.getItem(k)); return 'wi ' + (s.wi && s.wi.ty) + ' wn ' + s.wn; }, KEY);
    await page.reload(); await page.waitForTimeout(3500);
    await page.evaluate(() => { for (const id of ['help', 'news']) document.getElementById(id).hidden = true; });
    out.push('saved ' + saved + ' | after reload: ' + await page.evaluate(() => { const g = window.__game; return (g.wish && g.wish.ty) + ' n ' + g.wishN; }));
    await page.click('#taskBtn', O); await page.waitForTimeout(600); await page.click('#wSkip', O); await page.waitForTimeout(500);
    out.push('skip: wish ' + await page.evaluate(() => JSON.stringify(window.__game.wish)) + ' toast: ' + await toastTxt());
    // after all goals the chip shows the wish; the 13th deed counts wishes
    await page.evaluate(() => { const g = window.__game; g.setGoals(14); document.getElementById('finale').hidden = true; g.wishNow('flowers'); });
    await page.waitForTimeout(1500); await page.evaluate(() => { document.getElementById('finale').hidden = true; });
    out.push('chip: ' + await page.evaluate(() => document.getElementById('taskBtn').textContent));
    await page.screenshot({ path: SP + 'f33-' + nm + '-chip.png' });
    await page.click('#taskBtn', O); await page.waitForTimeout(600);
    out.push('deed row: ' + await page.evaluate(() => [...document.querySelectorAll('#jList .goal')].map(e => e.textContent).filter(t => t.includes('просьб')).join(' || ')));
    console.log(out.join('\n'));
  });
};
