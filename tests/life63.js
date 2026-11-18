// v63: the swing boat with two children, the basket maker (rows of willow, finished baskets with the season's fruit), the stage with a
// balalaika player and dancers in front; Ivan Kupala on a summer evening (flower wreaths on heads, wreaths with candles on the pond);
// flamingos in the shallows of the sandy terraces, marmots on the rocky land; notebook 103, catalog 87
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const only = process.env.ONLY ? process.env.ONLY.split(',') : null;
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { if (only && !only.includes(nm)) continue; const pg = await run('life63-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; });
    const look = (p, d) => g(([p, d]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; G.applyCam(); }, [p, d]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = (n, clip) => page.screenshot(clip ? { path: SP + 'v63-' + nm + '-' + n + '.png', clip } : { path: SP + 'v63-' + nm + '-' + n + '.png' });
    const CL = { x: 247, y: 40, width: 350, height: 280 };
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.sim(25); }); await page.waitForTimeout(1500); await hide();
    console.log(nm, 'notebook total:', JSON.stringify((await g(() => window.__game.obs)).total));
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['swingboat', 'basket', 'stage']) { for (let r = 2; r <= 9; r++) { const q = G.freeInland(10 + L.length * 2, 14 - L.length, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } } return L; });
    console.log(nm, 'placed:', JSON.stringify(spots)); const at = k => spots.find(q => q[2] === k);
    // the basket maker and the stage
    console.log(nm, 'to the bench:', await g(() => window.__game.restNow(84, 1)), 'to the stage:', await g(() => window.__game.restNow(85, 3)));
    { let q = null; for (let k = 0; k < 16; k++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(400); q = await g(() => [window.__game.basket, window.__game.stage]); if (q[0].weavers && q[1].musicians && q[1].dancers >= 2) break; }
      console.log(nm, 'started:', JSON.stringify(q));
      await page.waitForTimeout(3000); console.log(nm, 'basket:', JSON.stringify(await g(() => window.__game.basket)), '| stage:', JSON.stringify(await g(() => window.__game.stage)), '| toast', await toast());
      if (nm === 'l') { await look(at('basket'), 6); await page.waitForTimeout(700); await shot('bask-a', CL); await look(at('stage'), 7); await page.waitForTimeout(700); await shot('stage-a', CL); await page.waitForTimeout(900); await shot('stage-b', CL); await page.waitForTimeout(900); await shot('stage-c', CL); }
      for (let k = 0; k < 12; k++) { await g(() => window.__game.sim(2)); const b = await g(() => window.__game.basket); if (b.made >= 1) break; }
      await page.waitForTimeout(1500); console.log(nm, 'basket later:', JSON.stringify(await g(() => window.__game.basket)), '| stage later:', JSON.stringify(await g(() => window.__game.stage)), '| toast', await toast());
      if (nm === 'l') { await look(at('basket'), 6); await page.waitForTimeout(700); await shot('bask-b', CL); }
      console.log(nm, 'statuses:', JSON.stringify(await g(() => window.__game.folkSay ? window.__game.folkSay().filter(s => /корзин|балалайк/.test(s)) : null))); }
    // two children on the swing boat
    { let n = 0; for (let k = 0; k < 6 && n < 2; k++) { n += await g(() => window.__game.sbKids()); await g(() => window.__game.kidSim(1)); } console.log(nm, 'kids to the swing boat:', n);
      let q = null; for (let k = 0; k < 30; k++) { await g(() => window.__game.kidSim(.5)); await page.waitForTimeout(250); q = await g(() => window.__game.swingboat); if (q.riders >= 2 && q.amp[0] > .35) break; }
      console.log(nm, 'swing boat:', JSON.stringify(q), '| kids say:', JSON.stringify((await g(() => window.__game.kidsSay())).filter(s => /лодочк/.test(s))));
      if (nm === 'l') { await look(at('swingboat'), 6); await page.waitForTimeout(700); await shot('swb-a', CL); await page.waitForTimeout(550); await shot('swb-b', CL); } }
    // Ivan Kupala on a summer evening
    { await g(() => { const G = window.__game; G.setSeason(1.5); G.setEve(.72); G.weather('clear', 999); }); await page.waitForTimeout(1500); console.log(nm, 'kupala:', JSON.stringify(await g(() => window.__game.kupala)));
      console.log(nm, 'to the pond:', await g(() => window.__game.kupFolkNow(5))); await page.waitForTimeout(1200); console.log(nm, 'walking:', JSON.stringify(await g(() => window.__game.kupala)));
      let q = null; for (let k = 0; k < 20; k++) { await g(() => window.__game.sim(1.5)); await page.waitForTimeout(500); q = await g(() => window.__game.kupala); if (q.launched >= 3) break; }
      await page.waitForTimeout(3000); q = await g(() => window.__game.kupala); console.log(nm, 'wreaths:', JSON.stringify(q), '| toast', await toast());
      const kp = await g(() => window.__game.life63XY('kupala')); if (nm === 'l' && kp) { await look(kp, 7); await page.waitForTimeout(1500); await shot('kupala', CL); await look(kp, 11); await page.waitForTimeout(800); await shot('kupala-far', CL); }
      await page.waitForTimeout(6000); console.log(nm, 'wreaths later:', JSON.stringify(await g(() => window.__game.kupala)));
      await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500); console.log(nm, 'day after:', JSON.stringify(await g(() => window.__game.kupala))); }
    // flamingos on the sandy terraces, marmots on the rocky land
    for (const [k, kind] of [['sand', 'flamingo'], ['rock', 'marmot']]) {
      await g(k => window.__game.setBiome(k), k); await look(at('stage'), 14); await page.waitForTimeout(7000);
      console.log(nm, 'biome', k, JSON.stringify(await g(() => window.__game.life63)));
      if (nm === 'l') { const p = await g(k => window.__game.life63XY(k), kind); if (p) { await look(p, 6); await page.waitForTimeout(1500); await shot('life-' + kind, CL); await page.waitForTimeout(2500); await shot('life-' + kind + '2', CL); } }
      await page.waitForTimeout(6000); if (kind === 'marmot') for (let q = 0; q < 25; q++) { const x = await g(() => window.__game.life63); if (x.whistles >= 1) break; await page.waitForTimeout(1000); }
      console.log(nm, 'biome', k, 'later', JSON.stringify(await g(() => window.__game.life63))); }
    await g(() => window.__game.setBiome('meadow')); await page.waitForTimeout(3000); console.log(nm, 'meadow life:', JSON.stringify(await g(() => window.__game.life63)));
    if (nm === 'l') { for (const ty of ['swingboat', 'basket', 'stage']) console.log(nm, 'wish', ty, ':', await g(t => window.__game.wishNow(t), ty)); }
    // the notebook, the building list and the news
    await hide(); await page.click('#taskBtn', { force: true }); await page.waitForTimeout(500); await page.click('#jObsBtn', { force: true }); await page.waitForTimeout(500);
    console.log(nm, 'notebook:', JSON.stringify(await g(() => { const L = document.getElementById('obsList'), c = document.querySelector('#obsSh .card'); return { rows: L.querySelectorAll('.goal').length, seen: L.querySelectorAll('.goal:not(.dim)').length, overflow: c.scrollWidth - c.clientWidth }; })), JSON.stringify((await g(() => window.__game.obs)).seen.filter(k => ['swingboat', 'basket', 'balalaika', 'kupala', 'flamingo', 'marmot'].includes(k))));
    await hide();
    await page.click('[data-mode="build"]', { force: true }); await page.waitForTimeout(700); await page.click('#placeBtn', { force: true }); await page.waitForTimeout(400); await page.click('.ctab[data-tab="d"]'); await page.waitForTimeout(300);
    console.log(nm, 'catalog items', await g(() => document.querySelectorAll('#catList .item').length), 'new badges', await g(() => [...document.querySelectorAll('#catList .nwb')].map(e => e.parentElement.textContent).join(', ')));
    if (nm === 'l') { await page.waitForTimeout(1500); await g(() => { const e = [...document.querySelectorAll('#catList .item')].find(b => b.textContent.includes('Сцена')); if (e) e.scrollIntoView({ block: 'center' }); }); await page.waitForTimeout(400); await shot('cat'); }
    await hide(); await page.click('[data-mode="camera"]', { force: true }).catch(() => {});
    await g(() => { document.getElementById('news').hidden = false; }); console.log(nm, 'news first:', (await g(() => document.querySelector('#news .list .goal span').textContent)).slice(0, 60)); await hide();
    console.log(nm, 'chron:', JSON.stringify((await g(() => window.__game.chron)).slice(-14)));
  }); await pg.close(); }
};
