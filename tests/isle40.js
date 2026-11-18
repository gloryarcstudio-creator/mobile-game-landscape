// v40: the far islet and the observatory, the five new decorations, stars on the water
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  // 1) a new game: the islet is there but hidden; restoring the tower reveals it
  await run('isle40-new', 844, 390, async (page) => {
    await page.evaluate(() => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); });
    await page.reload(); await page.waitForTimeout(3000);
    const g = (f, a) => page.evaluate(f, a);
    await g(() => { for (const id of ['help', 'news', 'finale', 'journal']) document.getElementById(id).hidden = true; });
    console.log('new game:', await g(() => window.__game.isle + ' | obs ' + JSON.stringify(window.__game.buildings.find(b => b.t === 'obs'))));
    await g(() => { const G = window.__game; G.cam.tx = 29; G.cam.tz = 20; G.cam.dist = 12; G.applyCam(); }); await page.waitForTimeout(2500);
    await page.screenshot({ path: SP + 's40-new-clouds.png' });
    await g(() => { const G = window.__game; G.reveal(); G.give(60, 60, 60, 0); G.restore('tower'); G.finishB('tower'); });
    await page.waitForTimeout(7000);
    console.log('after tower:', await g(() => window.__game.isle + ' | toast: ' + document.getElementById('toast').textContent));
    await page.waitForTimeout(3000); await page.screenshot({ path: SP + 's40-new-revealed.png' });
  });
  // 2) a developed settlement from before version 40
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) await run('isle40-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(2000);
    const g = (f, a) => page.evaluate(f, a);
    console.log(nm, 'old save:', await g(() => window.__game.isle));
    await page.waitForTimeout(3000);
    console.log(nm, 'toast:', await g(() => document.getElementById('toast').textContent + ' | ' + window.__game.isle));
    await g(() => { for (const id of ['help', 'news', 'finale', 'journal']) document.getElementById(id).hidden = true; });
    if (nm === 'l') {
      // a bridge from the garden island, then the observatory
      const br = await g(() => { const G = window.__game; G.give(40, 40, 40, 0); return G.isleBridge(); });
      console.log(nm, 'bridge:', br);
      const pos = await g(() => { const G = window.__game, b = G.buildings.find(x => x.t === 'obs'); return G.project(b.i + 1, b.j + 1); });
      await g(() => { const G = window.__game; G.cam.tx = 29; G.cam.tz = 20.5; G.cam.dist = 9; G.applyCam(); }); await page.waitForTimeout(2500);
      const pos2 = await g(() => { const G = window.__game, b = G.buildings.find(x => x.t === 'obs'); return G.project(b.i + 1, b.j + 1); });
      await page.mouse.click(pos2[0], pos2[1]); await page.waitForTimeout(700);
      console.log(nm, 'obs panel:', await g(() => document.getElementById('pName').textContent + ' | ' + document.getElementById('pInfo').textContent + ' | ' + document.getElementById('pAct').textContent));
      await page.screenshot({ path: SP + 's40-ruin.png' });
      await g(() => { const G = window.__game; G.restore('obs'); });
      for (let k = 0; k < 8; k++) { await g(() => window.__game.sim(10)); const st = await g(() => { const b = window.__game.buildings.find(x => x.t === 'obs'); return b.done ? 'done' : (b.prog || 0).toFixed(2); }); if (st === 'done') break; if (k === 7) console.log(nm, 'obs not finished:', st); }
      console.log(nm, 'obs:', await g(() => JSON.stringify(window.__game.buildings.find(x => x.t === 'obs')) + ' | deeds ' + window.__game.deeds.slice(16).join(' ')));
      await page.waitForTimeout(6000);
      console.log(nm, 'toast:', await g(() => document.getElementById('toast').textContent));
      await g(() => { const G = window.__game; for (const id of ['help', 'news', 'finale', 'journal']) document.getElementById(id).hidden = true; G.cam.tx = 29; G.cam.tz = 20.5; G.cam.dist = 7; G.applyCam(); document.getElementById('panel').hidden = true; }); await page.waitForTimeout(2500);
      await page.screenshot({ path: SP + 's40-obs-day.png' });
      await g(() => window.__game.setEve(1)); await page.waitForTimeout(4000);
      console.log(nm, 'stars:', await g(() => window.__game.stars));
      await page.screenshot({ path: SP + 's40-obs-eve.png' });
      await g(() => { const G = window.__game; G.cam.tx = 20; G.cam.tz = 14; G.cam.dist = 22; G.applyCam(); }); await page.waitForTimeout(2500);
      await page.screenshot({ path: SP + 's40-stars.png' });
      await g(() => window.__game.setEve(0));
      // the new decorations near the hall
      const put = await g(() => { const G = window.__game, h = G.buildings[0], out = []; G.give(30, 30, 30, 0);
        for (const k of ['swing', 'scarecrow', 'arch', 'woodpile', 'birdbath']) { let ok = false; for (let r = 2; r <= 5 && !ok; r++) for (let y = h.j - r; y <= h.j + 1 + r && !ok; y++) for (let x = h.i - r; x <= h.i + 1 + r && !ok; x++) if (G.decorPut(k, x, y)) { ok = true; out.push(k + '@' + x + ',' + y); } if (!ok) out.push(k + ' failed'); } return out; });
      console.log(nm, 'decor:', put.join(' '));
      const sw = put[0].split('@')[1].split(',').map(Number);
      await g(p => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + 1; G.cam.dist = 6; G.applyCam(); }, sw); await page.waitForTimeout(2500);
      await page.screenshot({ path: SP + 's40-decor.png' });
      await g(() => window.__game.sim(60));
      console.log(nm, 'swing:', await g(() => window.__game.folk.map((f, k) => window.__game.folkStatus(k)).filter(t => t.includes('качел')).join('; ') || 'nobody on the swing yet'));
      console.log(nm, 'scarecrow wish:', await g(() => window.__game.wishNow('scare')));
    } else {
      await g(() => { const G = window.__game; G.cam.tx = 29; G.cam.tz = 20.5; G.cam.dist = 10; G.applyCam(); }); await page.waitForTimeout(2500);
      await page.screenshot({ path: SP + 's40-' + nm + '-isle.png' });
      await g(() => { const G = window.__game; G.openCat ? 0 : 0; document.getElementById('placeBtn') && 0; });
    }
  });
};
