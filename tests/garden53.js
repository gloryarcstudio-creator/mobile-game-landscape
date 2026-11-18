// v53: the apple tree through the year and apple picking, the easel and a finished painting, the greenhouse by day and evening,
// the northern lights, mist over the water, dragonflies, the woodpecker, six new notebook entries
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { const pg = await run('garden53-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; });
    const look = (p, d) => g(([p, d]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; G.applyCam(); }, [p, d]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = (n, clip) => page.screenshot(clip ? { path: SP + 'w53-' + nm + '-' + n + '.png', clip } : { path: SP + 'w53-' + nm + '-' + n + '.png' });
    const CL = { x: 247, y: 40, width: 350, height: 280 };
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.5); G.setEve(0); G.weather('clear', 999); G.sim(25); }); await page.waitForTimeout(1500); await hide();
    console.log(nm, 'notebook total:', JSON.stringify((await g(() => window.__game.obs)).total));
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['apple', 'easel', 'greenhouse']) { for (let r = 2; r <= 9; r++) { const q = G.freeInland(10 + L.length * 2, 14 - L.length, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } } return L; });
    console.log(nm, 'placed:', JSON.stringify(spots)); const at = k => spots.find(q => q[2] === k);
    // summer: green apples, dragonflies, the woodpecker, painting, the greenhouse
    await page.waitForTimeout(1000); console.log(nm, 'apples in summer:', JSON.stringify(await g(() => window.__game.apples)));
    if (nm === 'l') { await look(at('apple'), 9); await page.waitForTimeout(900); await shot('apple-summer', CL); }
    { let d = []; for (let q = 0; q < 8; q++) { await g(() => window.__game.dfNow()); await page.waitForTimeout(1300); d = await g(() => window.__game.dragonflies); if (d.length >= 2) break; } console.log(nm, 'dragonflies:', JSON.stringify(d));
      const p = await g(() => window.__game.dfXY()); if (p) { await look(p, 9); await page.waitForTimeout(1500); console.log(nm, 'dragonflies later:', JSON.stringify(await g(() => window.__game.dragonflies))); if (nm === 'l') await shot('dragonfly', CL); } }
    { let wq = null; for (let q = 0; q < 6; q++) { await g(() => window.__game.wpNow()); await page.waitForTimeout(1300); wq = await g(() => window.__game.woodpecker); if (!wq.off) break; await look([8 + q * 5, 8], 16); } console.log(nm, 'woodpecker:', JSON.stringify(wq));
      for (let q = 0; q < 10; q++) { await page.waitForTimeout(800); wq = await g(() => window.__game.woodpecker); if (wq.drums >= 1) break; } console.log(nm, 'woodpecker later:', JSON.stringify(wq));
      const p = await g(() => window.__game.wpXY()); if (p && nm === 'l') { await look(p, 9); await page.waitForTimeout(700); await shot('woodpecker', CL); } }
    console.log(nm, 'to the easel:', await g(() => window.__game.restNow(57, 1)));
    { let pt = null; for (let q = 0; q < 10; q++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(400); pt = await g(() => window.__game.paints); if (pt.painters) break; } await page.waitForTimeout(2500); console.log(nm, 'painting:', JSON.stringify(await g(() => window.__game.paints)));
      console.log(nm, 'paint fast:', await g(() => window.__game.paintFast())); for (let q = 0; q < 8; q++) { await page.waitForTimeout(800); pt = await g(() => window.__game.paints); if (pt.done) break; } console.log(nm, 'painting now:', JSON.stringify(pt), '| toast', await toast());
      if (nm === 'l') { await look(at('easel'), 9); await page.waitForTimeout(900); await shot('easel', CL); } }
    console.log(nm, 'to the greenhouse:', await g(() => window.__game.restNow(58, 1)));
    { let gq = null; for (let q = 0; q < 10; q++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(400); gq = await g(() => window.__game.gh); if (gq.in) break; } await page.waitForTimeout(1500); console.log(nm, 'greenhouse:', JSON.stringify(await g(() => window.__game.gh)));
      if (nm === 'l') { await look(at('greenhouse'), 9); await page.waitForTimeout(900); await shot('greenhouse', CL); } }
    if (nm === 'l') { for (const ty of ['apple', 'easel', 'greenhouse']) console.log(nm, 'wish', ty, ':', await g(t => window.__game.wishNow(t), ty)); }
    // autumn: red apples, picking from the ladder, mist in the evening
    await g(() => window.__game.setSeason(2.5)); await page.waitForTimeout(2500); console.log(nm, 'apples in autumn:', JSON.stringify(await g(() => window.__game.apples)));
    console.log(nm, 'to the apple tree:', await g(() => window.__game.restNow(56, 1)));
    { let a = null; for (let q = 0; q < 10; q++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(400); a = await g(() => window.__game.apples); if (a.pickers) break; } await page.waitForTimeout(3000); console.log(nm, 'picking:', JSON.stringify(await g(() => window.__game.apples)));
      if (nm === 'l') { await look(at('apple'), 9); await page.waitForTimeout(800); await shot('apple-pick', CL); } }
    await g(() => window.__game.setEve(.7)); { let m = null; for (let q = 0; q < 10; q++) { await page.waitForTimeout(1000); m = await g(() => window.__game.mist); if (m.k > .6 && m.drawn > 5) break; } console.log(nm, 'mist:', JSON.stringify(m));
      const p = await g(() => window.__game.mistXY()); if (p && nm === 'l') { await look(p, 14); await page.waitForTimeout(1200); await shot('mist'); } }
    if (nm === 'l') { await look(at('greenhouse'), 9); await page.waitForTimeout(900); console.log(nm, 'greenhouse in the evening:', JSON.stringify(await g(() => window.__game.gh))); await shot('greenhouse-eve', CL); }
    // winter evening: the northern lights
    await g(() => { window.__game.setSeason(3.5); window.__game.setEve(1); }); await page.waitForTimeout(3000); await g(() => window.__game.auroraNow());
    { let a = null; for (let q = 0; q < 12; q++) { await page.waitForTimeout(1000); a = await g(() => window.__game.aurora); if (a.k > .8) break; } console.log(nm, 'aurora:', JSON.stringify(a), '| toast', await toast()); await look(at('apple'), 24); await page.waitForTimeout(1500); await shot('aurora'); }
    console.log(nm, 'apples in winter:', JSON.stringify(await g(() => window.__game.apples)));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    // the notebook, the building list and the news
    await hide(); await page.click('#taskBtn', { force: true }); await page.waitForTimeout(500); await page.click('#jObsBtn', { force: true }); await page.waitForTimeout(500);
    console.log(nm, 'notebook:', JSON.stringify(await g(() => { const L = document.getElementById('obsList'), c = document.querySelector('#obsSh .card'); return { rows: L.querySelectorAll('.goal').length, seen: L.querySelectorAll('.goal:not(.dim)').length, overflow: c.scrollWidth - c.clientWidth }; })), JSON.stringify((await g(() => window.__game.obs)).seen));
    await hide();
    await page.click('[data-mode="build"]', { force: true }); await page.waitForTimeout(700); await page.click('#placeBtn', { force: true }); await page.waitForTimeout(400); await page.click('.ctab[data-tab="d"]'); await page.waitForTimeout(300);
    console.log(nm, 'catalog items', await g(() => document.querySelectorAll('#catList .item').length), 'new badges', await g(() => [...document.querySelectorAll('#catList .nwb')].map(e => e.parentElement.textContent).join(', ')));
    if (nm === 'l') { await page.waitForTimeout(1500); await g(() => { const e = [...document.querySelectorAll('#catList .item')].find(b => b.textContent.includes('Теплица')); if (e) e.scrollIntoView({ block: 'center' }); }); await page.waitForTimeout(400); await shot('cat'); }
    await hide(); await page.click('[data-mode="cam"]', { force: true }).catch(() => {});
    await g(() => { document.getElementById('news').hidden = false; }); console.log(nm, 'news first:', (await g(() => document.querySelector('#news .list .goal span').textContent)).slice(0, 60)); await hide();
    console.log(nm, 'chron:', JSON.stringify((await g(() => window.__game.chron)).slice(-9)));
  }); await pg.close(); }
};
