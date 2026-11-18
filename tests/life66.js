// v66: the ring toss (two children take turns throwing rings onto pegs), the cabbage tub (in autumn a resident chops cabbage
// and packs it into the tub), the ski rack (in winter residents ski out and back and leave tracks); hide-and-seek among the
// houses; climbers on the rocky edge, morpho butterflies in the jungle; notebook 121, catalog 96
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname,'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const only = process.env.ONLY ? process.env.ONLY.split(',') : null;
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { if (only && !only.includes(nm)) continue; const pg = await run('life66-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; });
    const look = (p, d) => g(([p, d]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; G.applyCam(); }, [p, d]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = (n, clip) => page.screenshot(clip ? { path: SP + 'v66-' + nm + '-' + n + '.png', clip } : { path: SP + 'v66-' + nm + '-' + n + '.png' });
    const CL = { x: 247, y: 40, width: 350, height: 280 };
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.sim(25); }); await page.waitForTimeout(1500); await hide();
    console.log(nm, 'notebook total:', JSON.stringify((await g(() => window.__game.obs)).total));
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['ringtoss', 'cabbage', 'skirack']) { for (let r = 2; r <= 9; r++) { const q = G.freeInland(10 + L.length * 3, 14 - L.length, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } } return L; });
    console.log(nm, 'placed:', JSON.stringify(spots)); const at = k => spots.find(q => q[2] === k);
    // the ring toss: two children take turns
    { let n = 0; for (let k = 0; k < 6 && n < 2; k++) { n += await g(() => window.__game.rtKids()); await g(() => window.__game.kidSim(1)); } console.log(nm, 'kids to the ring toss:', n);
      let q = null; for (let k = 0; k < 30; k++) { await g(() => window.__game.kidSim(.5)); await page.waitForTimeout(150); q = await g(() => window.__game.ringtoss); if (q.players >= 2) break; }
      for (let k = 0; k < 40; k++) { await page.waitForTimeout(400); q = await g(() => window.__game.ringtoss); if (q.throws >= 4 && q.hits >= 1) break; }
      console.log(nm, 'ring toss:', JSON.stringify(q), '| toast', await toast(), '| kids say:', JSON.stringify((await g(() => window.__game.kidsSay())).filter(s => /кольц/.test(s))));
      if (nm === 'l') { await look(at('ringtoss'), 5); await page.waitForTimeout(500); await shot('rt-a', CL); await page.waitForTimeout(450); await shot('rt-b', CL); }
      for (let k = 0; k < 4; k++) await g(() => window.__game.kidSim(10)); console.log(nm, 'ring toss after:', JSON.stringify(await g(() => window.__game.ringtoss))); }
    // hide-and-seek
    { let ok = false; for (let k = 0; k < 6 && !ok; k++) { ok = await g(() => window.__game.hideNow()); if (!ok) await g(() => window.__game.kidSim(4)); } console.log(nm, 'hide-and-seek started:', ok, JSON.stringify(await g(() => window.__game.hide)));
      let q = null, seen = {}; for (let k = 0; k < 160; k++) { await page.waitForTimeout(400); q = await g(() => window.__game.hide); if (!seen[q.ph]) { seen[q.ph] = 1; console.log(nm, ' phase', q.ph, JSON.stringify(q)); const p = await g(() => window.__game.life66XY('hide'));
          if (nm === 'l' && p && (q.ph === 'count' || q.ph === 'seek')) { await look(p, 6); await page.waitForTimeout(q.ph === 'count' ? 3500 : 800); await shot('hide-' + q.ph, CL); if (q.ph === 'count') console.log(nm, ' kids say:', JSON.stringify((await g(() => window.__game.kidsSay())).filter(s => /прят|вод|счит/.test(s)))); }
          if (q.ph === 'seek' && nm === 'l') { await page.waitForTimeout(3000); await shot('hide-seek2', CL); } }
        if (q.ph === 'none' && seen.end) break; }
      console.log(nm, 'hide-and-seek after:', JSON.stringify(q), '| toast', await toast()); }
    // autumn: the cabbage tub
    { await g(() => { const G = window.__game; G.setSeason(2.4); }); await page.waitForTimeout(3000); console.log(nm, 'to the cabbage tub:', await g(() => window.__game.restNow(93, 1)));
      let q = null; for (let k = 0; k < 14; k++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(300); q = await g(() => window.__game.cabbage); if (q.at) break; }
      if (nm === 'l') await look(at('cabbage'), 5); await page.waitForTimeout(3000); console.log(nm, 'cabbage:', JSON.stringify(await g(() => window.__game.cabbage)), '| statuses:', JSON.stringify((await g(() => window.__game.folkSay())).filter(s => /капуст/.test(s))));
      if (nm === 'l') { await shot('cab-a', CL); await page.waitForTimeout(250); await shot('cab-b', CL); }
      for (let k = 0; k < 30; k++) { await g(() => window.__game.sim(1)); await page.waitForTimeout(200); q = await g(() => window.__game.cabbage); if (q.made) break; }
      console.log(nm, 'cabbage later:', JSON.stringify(q), '| toast', await toast()); if (nm === 'l') { await page.waitForTimeout(2500); await shot('cab-c', CL); }
      if (nm === 'l') console.log(nm, 'wish cabbage:', await g(() => window.__game.wishNow('cabbage'))); }
    // winter: skiers and their tracks
    { await g(() => { const G = window.__game; G.setSeason(3.5); }); await page.waitForTimeout(9000); console.log(nm, 'to the ski rack:', await g(() => window.__game.restNow(94, 2)));
      let q = null; for (let k = 0; k < 14; k++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(300); q = await g(() => window.__game.skis); if (q.skiers) break; }
      console.log(nm, 'skis:', JSON.stringify(q)); if (nm === 'l') await look(at('skirack'), 6);
      for (let k = 0; k < 20; k++) { await page.waitForTimeout(500); q = await g(() => window.__game.skis); if (q.tracks > 20) break; }
      console.log(nm, 'skis later:', JSON.stringify(q), '| statuses:', JSON.stringify((await g(() => window.__game.folkSay())).filter(s => /лыж/.test(s))));
      if (nm === 'l') { await shot('ski-a', CL); await page.waitForTimeout(1500); await shot('ski-b', CL); }
      if (nm === 'l') console.log(nm, 'wish skirack:', await g(() => window.__game.wishNow('skirack')));
      await g(() => { const G = window.__game; G.setSeason(1.4); }); await page.waitForTimeout(6000); console.log(nm, 'skis in summer:', JSON.stringify(await g(() => window.__game.skis)), 'cabbage', JSON.stringify(await g(() => window.__game.cabbage))); }
    // climbers on the rocky edge, morpho in the jungle
    for (const [k, kind] of [['rock', 'climber'], ['jungle', 'morpho']]) {
      await g(k => window.__game.setBiome(k), k); await look(at('ringtoss'), 14); await page.waitForTimeout(7000);
      console.log(nm, 'biome', k, JSON.stringify(await g(() => window.__game.life66)));
      if (nm === 'l') { const p = await g(k => window.__game.life66XY(k), kind); if (p) { await look(p, kind === 'climber' ? 6 : 4); await page.waitForTimeout(1500); await shot('life-' + kind, CL); await page.waitForTimeout(kind === 'climber' ? 6000 : 1500); await shot('life-' + kind + '2', CL); } }
      await page.waitForTimeout(6000); if (kind === 'climber') for (let q = 0; q < 30; q++) { const x = await g(() => window.__game.life66); if (x.climbs >= 1) break; await page.waitForTimeout(1000); }
      console.log(nm, 'biome', k, 'later', JSON.stringify(await g(() => window.__game.life66))); }
    await g(() => window.__game.setBiome('meadow')); await page.waitForTimeout(3000); console.log(nm, 'meadow life:', JSON.stringify(await g(() => window.__game.life66)));
    if (nm === 'l') console.log(nm, 'wish ringtoss:', await g(() => window.__game.wishNow('ringtoss')));
    // the notebook, the building list and the news
    await hide(); await page.click('#taskBtn', { force: true }); await page.waitForTimeout(500); await page.click('#jObsBtn', { force: true }); await page.waitForTimeout(500);
    console.log(nm, 'notebook:', JSON.stringify(await g(() => { const L = document.getElementById('obsList'), c = document.querySelector('#obsSh .card'); return { rows: L.querySelectorAll('.goal').length, seen: L.querySelectorAll('.goal:not(.dim)').length, overflow: c.scrollWidth - c.clientWidth }; })), JSON.stringify((await g(() => window.__game.obs)).seen.filter(k => ['ringtoss', 'cabbage', 'ski', 'hide', 'climber', 'morpho'].includes(k))));
    await hide();
    await page.click('[data-mode="build"]', { force: true }); await page.waitForTimeout(700); await page.click('#placeBtn', { force: true }); await page.waitForTimeout(400); await page.click('.ctab[data-tab="d"]'); await page.waitForTimeout(300);
    console.log(nm, 'catalog items', await g(() => document.querySelectorAll('#catList .item').length), 'new badges', await g(() => [...document.querySelectorAll('#catList .nwb')].map(e => e.parentElement.textContent).join(', ')));
    if (nm === 'l') { await page.waitForTimeout(1500); await g(() => { const e = [...document.querySelectorAll('#catList .item')].find(b => b.textContent.includes('Кольцеброс')); if (e) e.scrollIntoView({ block: 'center' }); }); await page.waitForTimeout(400); await shot('cat'); }
    await hide(); await page.click('[data-mode="camera"]', { force: true }).catch(() => {});
    await g(() => { document.getElementById('news').hidden = false; }); console.log(nm, 'news first:', (await g(() => document.querySelector('#news .list .goal span').textContent)).slice(0, 60)); await hide();
    console.log(nm, 'chron:', JSON.stringify((await g(() => window.__game.chron)).slice(-14)));
  }); await pg.close(); }
};
