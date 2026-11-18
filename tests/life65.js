// v65: the rope swing on the shore (children swing out over the pond and jump in), the stilts stand (children stride round
// it on stilts), the grindstone (a resident sharpens an axe, sparks fly); the horse-drawn sleigh in winter; jerboas on the
// sandy terraces, seals on the shore of the snowy valley; notebook 115, catalog 93
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const only = process.env.ONLY ? process.env.ONLY.split(',') : null;
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { if (only && !only.includes(nm)) continue; const pg = await run('life65-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; });
    const look = (p, d) => g(([p, d]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; G.applyCam(); }, [p, d]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = (n, clip) => page.screenshot(clip ? { path: SP + 'v65-' + nm + '-' + n + '.png', clip } : { path: SP + 'v65-' + nm + '-' + n + '.png' });
    const CL = { x: 247, y: 40, width: 350, height: 280 };
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.sim(25); }); await page.waitForTimeout(1500); await hide();
    console.log(nm, 'notebook total:', JSON.stringify((await g(() => window.__game.obs)).total));
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['stilts', 'grindstone']) { for (let r = 2; r <= 9; r++) { const q = G.freeInland(10 + L.length * 3, 14 - L.length, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } }
      for (let n = 0; n < 12; n++) { const q = G.shoreFree(n); if (q && G.putDecor(q[0], q[1], 'ropeswing')) { L.push([q[0], q[1], 'ropeswing']); break; } } return L; });
    console.log(nm, 'placed:', JSON.stringify(spots)); const at = k => spots.find(q => q[2] === k);
    // the rope swing: two children take turns, swing out and jump into the pond
    { let n = 0; for (let k = 0; k < 6 && n < 2; k++) { n += await g(() => window.__game.rsKids()); await g(() => window.__game.kidSim(1)); } console.log(nm, 'kids to the rope swing:', n);
      let q = null; for (let k = 0; k < 40; k++) { await g(() => window.__game.kidSim(.5)); await page.waitForTimeout(150); q = await g(() => window.__game.ropeswing); if (q.states[0] && q.states[0].startsWith('swing')) break; }
      console.log(nm, 'swinging:', JSON.stringify(q)); if (nm === 'l') { await look(at('ropeswing'), 6); await page.waitForTimeout(500); await shot('rs-a', CL); }
      for (let k = 0; k < 60; k++) { await page.waitForTimeout(300); q = await g(() => window.__game.ropeswing); if (q.jumps >= 1 && q.states[0].startsWith('swim')) break; }
      console.log(nm, 'jumped:', JSON.stringify(q), '| toast', await toast()); if (nm === 'l') { await shot('rs-b', CL); }
      for (let k = 0; k < 90; k++) { await page.waitForTimeout(400); q = await g(() => window.__game.ropeswing); if (q.jumps >= 2) break; }
      console.log(nm, 'rope swing later:', JSON.stringify(q), '| kids say:', JSON.stringify((await g(() => window.__game.kidsSay())).filter(s => /тарзан/.test(s))));
      for (let k = 0; k < 4; k++) await g(() => window.__game.kidSim(10)); }
    // the stilts
    { let n = 0; for (let k = 0; k < 6 && n < 3; k++) { n += await g(() => window.__game.stlKids()); await g(() => window.__game.kidSim(1)); } console.log(nm, 'kids to the stilts:', n);
      let q = null; for (let k = 0; k < 30; k++) { await g(() => window.__game.kidSim(.5)); await page.waitForTimeout(150); q = await g(() => window.__game.stilts); if (q.walkers >= 3) break; }
      await page.waitForTimeout(1500); console.log(nm, 'stilts:', JSON.stringify(await g(() => window.__game.stilts)), '| kids say:', JSON.stringify((await g(() => window.__game.kidsSay())).filter(s => /ходул/.test(s))));
      if (nm === 'l') { await look(at('stilts'), 6); await page.waitForTimeout(700); await shot('stl-a', CL); await page.waitForTimeout(500); await shot('stl-b', CL); } }
    // the grindstone
    { console.log(nm, 'to the grindstone:', await g(() => window.__game.restNow(91, 1)));
      let q = null; for (let k = 0; k < 14; k++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(300); q = await g(() => window.__game.grindstone); if (q.at) break; }
      if (nm === 'l') { await look(at('grindstone'), 5); } await page.waitForTimeout(2500); console.log(nm, 'grindstone:', JSON.stringify(await g(() => window.__game.grindstone)));
      if (nm === 'l') { await shot('gr-a', CL); await page.waitForTimeout(400); await shot('gr-b', CL); }
      for (let k = 0; k < 12; k++) { await g(() => window.__game.sim(2)); q = await g(() => window.__game.grindstone); if (q.made) break; } await page.waitForTimeout(1000);
      console.log(nm, 'grindstone later:', JSON.stringify(await g(() => window.__game.grindstone)), '| toast', await toast(), '| statuses:', JSON.stringify((await g(() => window.__game.folkSay())).filter(s => /точ/.test(s)))); }
    // the winter sleigh
    { await g(() => { const G = window.__game; G.setSeason(3.5); }); await look(at('stilts'), 14); await page.waitForTimeout(9000); console.log(nm, 'sleigh:', JSON.stringify(await g(() => window.__game.sleigh)));
      if (nm === 'l') { const p = await g(() => window.__game.life65XY('sleigh')); if (p) { await look(p, 6); await page.waitForTimeout(1500); await shot('sleigh-a', CL); await page.waitForTimeout(2500); await shot('sleigh-b', CL); } }
      await page.waitForTimeout(5000); console.log(nm, 'sleigh later:', JSON.stringify(await g(() => window.__game.sleigh)));
      await g(() => { const G = window.__game; G.setSeason(1.4); }); await page.waitForTimeout(6000); console.log(nm, 'sleigh in summer:', JSON.stringify(await g(() => window.__game.sleigh))); }
    // jerboas on the sand, seals in the snowy valley
    for (const [k, kind] of [['sand', 'jerboa'], ['snow', 'seal']]) {
      await g(k => window.__game.setBiome(k), k); await look(kind === 'seal' ? at('ropeswing') : at('stilts'), 14); await page.waitForTimeout(7000);
      console.log(nm, 'biome', k, JSON.stringify(await g(() => window.__game.life65)));
      if (nm === 'l') { const p = await g(k => window.__game.life65XY(k), kind); if (p) { await look(p, 5); await page.waitForTimeout(1500); await shot('life-' + kind, CL); await page.waitForTimeout(2500); await shot('life-' + kind + '2', CL); } }
      await page.waitForTimeout(6000); if (kind === 'seal') for (let q = 0; q < 25; q++) { const x = await g(() => window.__game.life65); if (x.dives >= 1) break; await page.waitForTimeout(1000); }
      console.log(nm, 'biome', k, 'later', JSON.stringify(await g(() => window.__game.life65))); }
    await g(() => window.__game.setBiome('meadow')); await page.waitForTimeout(3000); console.log(nm, 'meadow life:', JSON.stringify(await g(() => window.__game.life65)));
    if (nm === 'l') { for (const ty of ['ropeswing', 'stilts', 'grindstone']) console.log(nm, 'wish', ty, ':', await g(t => window.__game.wishNow(t), ty)); }
    // the notebook, the building list and the news
    await hide(); await page.click('#taskBtn', { force: true }); await page.waitForTimeout(500); await page.click('#jObsBtn', { force: true }); await page.waitForTimeout(500);
    console.log(nm, 'notebook:', JSON.stringify(await g(() => { const L = document.getElementById('obsList'), c = document.querySelector('#obsSh .card'); return { rows: L.querySelectorAll('.goal').length, seen: L.querySelectorAll('.goal:not(.dim)').length, overflow: c.scrollWidth - c.clientWidth }; })), JSON.stringify((await g(() => window.__game.obs)).seen.filter(k => ['ropeswing', 'stilts', 'grind', 'sleigh', 'jerboa', 'seal'].includes(k))));
    await hide();
    await page.click('[data-mode="build"]', { force: true }); await page.waitForTimeout(700); await page.click('#placeBtn', { force: true }); await page.waitForTimeout(400); await page.click('.ctab[data-tab="d"]'); await page.waitForTimeout(300);
    console.log(nm, 'catalog items', await g(() => document.querySelectorAll('#catList .item').length), 'new badges', await g(() => [...document.querySelectorAll('#catList .nwb')].map(e => e.parentElement.textContent).join(', ')));
    if (nm === 'l') { await page.waitForTimeout(1500); await g(() => { const e = [...document.querySelectorAll('#catList .item')].find(b => b.textContent.includes('Тарзанка')); if (e) e.scrollIntoView({ block: 'center' }); }); await page.waitForTimeout(400); await shot('cat'); }
    await hide(); await page.click('[data-mode="camera"]', { force: true }).catch(() => {});
    await g(() => { document.getElementById('news').hidden = false; }); console.log(nm, 'news first:', (await g(() => document.querySelector('#news .list .goal span').textContent)).slice(0, 60)); await hide();
    console.log(nm, 'chron:', JSON.stringify((await g(() => window.__game.chron)).slice(-14)));
  }); await pg.close(); }
};
