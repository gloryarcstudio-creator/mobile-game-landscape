// v39: collections of finds, the finds cabinet, hares; on a developed settlement, three screen sizes
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) await run('finds39-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(3000);
    const hide = () => page.evaluate(() => { for (const id of ['help', 'news', 'finale', 'journal']) document.getElementById(id).hidden = true; });
    await hide();
    const g = (f, a) => page.evaluate(f, a);
    console.log(nm, 'start', await g(() => window.__game.finds + ' | museum lock: ' + window.__game.whyNot('museum')));
    // three finds the natural way: a rigged roll for each source
    await g(() => { const G = window.__game; G.giveFind(2, 3); G.giveFind(3, 0); G.giveFind(0, 1); });
    await page.waitForTimeout(1200);
    console.log(nm, 'toast:', await g(() => document.getElementById('toast').textContent));
    await g(() => { const G = window.__game; G.giveFind(4, 2); });
    console.log(nm, 'after 4:', await g(() => window.__game.finds + ' | museum lock: "' + window.__game.whyNot('museum') + '"'));
    // a whole collection: gift and toast
    const res0 = await g(() => window.__game.planks);
    await g(() => { const G = window.__game; G.giveFind(1, 0); G.giveFind(1, 1); G.giveFind(1, 2); G.giveFind(1, 3); });
    console.log(nm, 'shards done, planks', res0, '->', await g(() => window.__game.planks + ' | ' + window.__game.finds + ' | deeds ' + window.__game.deeds.slice(16).join(' ')));
    await page.waitForTimeout(13000);
    console.log(nm, 'toast later:', await g(() => document.getElementById('toast').textContent));
    // the cabinet
    const sp = await g(() => window.__game.spot('museum'));
    const ok = await g(sp => { const G = window.__game, [i, j] = sp.split(',').map(Number); G.give(20, 20, 20, 0); return G.buildAt('museum', i, j); }, sp);
    await g(() => { const G = window.__game; G.finishAll(); G.sim(4); });
    const mi = await g(() => { const G = window.__game, k = G.buildings.findIndex(b => b.t === 'museum'); return [k, G.buildings[k] && G.buildings[k].done]; });
    console.log(nm, 'museum at', sp, ok, mi, 'comfort', await g(() => window.__game.comfortInfo));
    await g(() => { const G = window.__game; G.sim(40); });
    console.log(nm, 'visitors:', await g(() => JSON.stringify(window.__game.resting()) + ' | ' + window.__game.folk.map((f, k) => window.__game.folkStatus(k)).filter(t => t.includes('коллекц')).join('; ')));
    await hide();
    await g(k => { const G = window.__game, b = G.buildings[k]; G.cam.tx = b.i + 1; G.cam.tz = b.j + 1.5; G.cam.dist = 8; G.applyCam(); }, mi[0]);
    await page.waitForTimeout(3500);
    await page.screenshot({ path: SP + 's39-' + nm + '-museum.png' });
    // tap the cabinet: panel and its button
    const pos = await g(k => { const G = window.__game, b = G.buildings[k]; return G.project(b.i + 1, b.j + 1); }, mi[0]);
    if (pos) { await page.mouse.click(pos[0], pos[1]); await page.waitForTimeout(600); }
    console.log(nm, 'panel:', await g(() => document.getElementById('panel').hidden ? 'hidden' : document.getElementById('pName').textContent + ' | ' + document.getElementById('pInfo').textContent + ' | btn ' + document.getElementById('pAct').textContent));
    await page.screenshot({ path: SP + 's39-' + nm + '-panel.png' });
    await g(() => window.__game.openFinds());
    await page.waitForTimeout(800);
    await page.screenshot({ path: SP + 's39-' + nm + '-journal.png' });
    console.log(nm, 'journal finds:', await g(() => { const h = document.getElementById('jFinds'); let t = h ? h.textContent : 'none', e = h && h.nextElementSibling; for (let n = 0; e && n < 6; n++, e = e.nextElementSibling) t += ' || ' + e.textContent; return t; }));
    await hide();
    // hares
    await g(() => { const G = window.__game; G.sim(8); });
    const hs = await g(() => window.__game.hares);
    console.log(nm, 'hares:', JSON.stringify(hs));
    if (hs.length) {
      await g(p => { const G = window.__game; G.cam.tx = p[0]; G.cam.tz = p[1] + .6; G.cam.dist = 5; G.applyCam(); }, hs[0]);
      await page.waitForTimeout(2500); await page.screenshot({ path: SP + 's39-' + nm + '-hare.png' });
      await g(() => window.__game.setSeason(3.5)); await page.waitForTimeout(6000);
      const h2 = await g(() => window.__game.hares);
      if (h2.length) { await g(p => { const G = window.__game; G.cam.tx = p[0]; G.cam.tz = p[1] + .6; G.applyCam(); }, h2[0]); await page.waitForTimeout(1500); }
      await page.screenshot({ path: SP + 's39-' + nm + '-hare-winter.png' });
    }
  });
};
