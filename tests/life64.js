// v64: the water wheel on the shore (turns, drips, a resident watches), giant strides with four children, the storyteller's
// bench (a reader turns pages, children listen on the rug, a lamp at night); a beekeeper with a smoker at a hive in summer;
// a sloth in the jungle trees, a dog sled in the snowy valley; notebook 109, catalog 90
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const only = process.env.ONLY ? process.env.ONLY.split(',') : null;
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { if (only && !only.includes(nm)) continue; const pg = await run('life64-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; });
    const look = (p, d) => g(([p, d]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; G.applyCam(); }, [p, d]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = (n, clip) => page.screenshot(clip ? { path: SP + 'v64-' + nm + '-' + n + '.png', clip } : { path: SP + 'v64-' + nm + '-' + n + '.png' });
    const CL = { x: 247, y: 40, width: 350, height: 280 };
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.sim(25); }); await page.waitForTimeout(1500); await hide();
    console.log(nm, 'notebook total:', JSON.stringify((await g(() => window.__game.obs)).total));
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['giantsteps', 'storybench', 'beehive']) { for (let r = 2; r <= 9; r++) { const q = G.freeInland(10 + L.length * 2, 14 - L.length, r); if (q && (k !== 'beehive' || [[1, 0], [-1, 0], [0, 1], [0, -1]].filter(d => G.freeInland(q[0] + d[0], q[1] + d[1], 0)).length >= 3) && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } }
      for (let n = 0; n < 12; n++) { const q = G.shoreFree(n); if (q && G.putDecor(q[0], q[1], 'waterwheel')) { L.push([q[0], q[1], 'waterwheel']); break; } } return L; });
    console.log(nm, 'placed:', JSON.stringify(spots)); const at = k => spots.find(q => q[2] === k);
    // the water wheel turns; a resident comes to watch it
    { await page.waitForTimeout(3000); console.log(nm, 'wheel:', JSON.stringify(await g(() => window.__game.waterwheel)), 'to the wheel:', await g(() => window.__game.restNow(86, 1)));
      let q = null; for (let k = 0; k < 14; k++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(400); q = await g(() => window.__game.waterwheel); if (q.watch) break; }
      if (at('waterwheel')) { await look(at('waterwheel'), 6); await page.waitForTimeout(2500); } console.log(nm, 'wheel later:', JSON.stringify(await g(() => window.__game.waterwheel)));
      if (nm === 'l' && at('waterwheel')) { await shot('ww-a', CL); await page.waitForTimeout(600); await shot('ww-b', CL); } }
    // giant strides with four children
    { let n = 0; for (let k = 0; k < 6 && n < 4; k++) { n += await g(() => window.__game.gsKids()); await g(() => window.__game.kidSim(1)); } console.log(nm, 'kids to the giant strides:', n);
      let q = null; for (let k = 0; k < 30; k++) { await g(() => window.__game.kidSim(.5)); await page.waitForTimeout(250); q = await g(() => window.__game.giantsteps); if (q.riders >= 3 && q.speed[0] > 1) break; }
      await page.waitForTimeout(2000); console.log(nm, 'giant strides:', JSON.stringify(await g(() => window.__game.giantsteps)), '| kids say:', JSON.stringify((await g(() => window.__game.kidsSay())).filter(s => /шаг/.test(s))));
      if (nm === 'l') { await look(at('giantsteps'), 6); await page.waitForTimeout(700); await shot('gs-a', CL); await page.waitForTimeout(450); await shot('gs-b', CL); }
      for (let k = 0; k < 4; k++) await g(() => window.__game.kidSim(10)); }
    // the storyteller reads, children come to listen
    { console.log(nm, 'to the storyteller bench:', await g(() => window.__game.restNow(88, 1)));
      let q = null; for (let k = 0; k < 14; k++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(300); q = await g(() => window.__game.story); if (q.readers) break; }
      console.log(nm, 'reader:', JSON.stringify(q)); let n = 0; for (let k = 0; k < 6 && n < 4; k++) { n += await g(() => window.__game.stKids()); await g(() => window.__game.kidSim(1)); } console.log(nm, 'kids to the story:', n);
      for (let k = 0; k < 30; k++) { await g(() => window.__game.kidSim(.5)); await page.waitForTimeout(200); q = await g(() => window.__game.story); if (q.listeners >= 3) break; }
      await page.waitForTimeout(2500); console.log(nm, 'story:', JSON.stringify(await g(() => window.__game.story)), '| toast', await toast());
      console.log(nm, 'statuses:', JSON.stringify((await g(() => window.__game.folkSay())).filter(s => /сказк|колес|пчел|улей|сот/.test(s))), '| kids say:', JSON.stringify((await g(() => window.__game.kidsSay())).filter(s => /сказк/.test(s))));
      if (nm === 'l') { await look(at('storybench'), 5); await page.waitForTimeout(800); await shot('story-a', CL); await page.waitForTimeout(3200); await shot('story-b', CL); } }
    // the beekeeper at the hive
    { console.log(nm, 'beekeeper:', JSON.stringify(await g(() => window.__game.beekeeper)), 'go:', await g(() => window.__game.beeNow()));
      let q = null; for (let k = 0; k < 16; k++) { await g(() => window.__game.sim(1.5)); await page.waitForTimeout(300); q = await g(() => window.__game.beekeeper); if (q.at) break; }
      console.log(nm, 'at the hive:', JSON.stringify(q)); if (nm === 'l' && at('beehive')) { await look(at('beehive'), 5); await page.waitForTimeout(1200); await shot('bee-a', CL); }
      for (let k = 0; k < 20; k++) { await page.waitForTimeout(600); q = await g(() => window.__game.beekeeper); if (q.honey) break; }
      console.log(nm, 'honey:', JSON.stringify(q), '| toast', await toast()); if (nm === 'l' && at('beehive')) { await page.waitForTimeout(300); await shot('bee-b', CL); }
      await page.waitForTimeout(6000); console.log(nm, 'beekeeper after:', JSON.stringify(await g(() => window.__game.beekeeper))); }
    // evening: the storyteller lamp
    { await g(() => { const G = window.__game; G.setEve(.66); }); console.log(nm, 'to the bench at eve:', await g(() => window.__game.restNow(88, 1))); for (let k = 0; k < 10; k++) { await g(() => window.__game.sim(2)); const q = await g(() => window.__game.story); if (q.readers) break; }
      await page.waitForTimeout(1500); console.log(nm, 'evening story:', JSON.stringify(await g(() => window.__game.story)));
      if (nm === 'l') { await look(at('storybench'), 5); await page.waitForTimeout(1500); await shot('story-eve', CL); }
      await g(() => window.__game.setEve(0)); }
    // winter: the wheel stops under the ice
    { await g(() => { const G = window.__game; G.setSeason(3.5); }); await page.waitForTimeout(9000); console.log(nm, 'winter wheel:', JSON.stringify(await g(() => window.__game.waterwheel)), 'ice', await g(() => window.__game.ice.slice(0, 12)));
      await g(() => { const G = window.__game; G.setSeason(1.4); }); await page.waitForTimeout(2000); }
    // a sloth in the jungle, a dog sled in the snow
    for (const [k, kind] of [['jungle', 'sloth'], ['snow', 'dogsled']]) {
      await g(k => window.__game.setBiome(k), k); await look(at('storybench'), 14); await page.waitForTimeout(7000);
      console.log(nm, 'biome', k, JSON.stringify(await g(() => window.__game.life64)));
      if (nm === 'l') { const p = await g(k => window.__game.life64XY(k), kind); if (p) { await look(p, kind === 'sloth' ? 4 : 6); await page.waitForTimeout(1500); await shot('life-' + kind, CL); await page.waitForTimeout(2500); await shot('life-' + kind + '2', CL); } }
      await page.waitForTimeout(6000); console.log(nm, 'biome', k, 'later', JSON.stringify(await g(() => window.__game.life64))); }
    await g(() => window.__game.setBiome('meadow')); await page.waitForTimeout(3000); console.log(nm, 'meadow life:', JSON.stringify(await g(() => window.__game.life64)));
    if (nm === 'l') { for (const ty of ['waterwheel', 'giantsteps', 'storybench']) console.log(nm, 'wish', ty, ':', await g(t => window.__game.wishNow(t), ty)); }
    // the notebook, the building list and the news
    await hide(); await page.click('#taskBtn', { force: true }); await page.waitForTimeout(500); await page.click('#jObsBtn', { force: true }); await page.waitForTimeout(500);
    console.log(nm, 'notebook:', JSON.stringify(await g(() => { const L = document.getElementById('obsList'), c = document.querySelector('#obsSh .card'); return { rows: L.querySelectorAll('.goal').length, seen: L.querySelectorAll('.goal:not(.dim)').length, overflow: c.scrollWidth - c.clientWidth }; })), JSON.stringify((await g(() => window.__game.obs)).seen.filter(k => ['waterwheel', 'giantsteps', 'story', 'beekeeper', 'sloth', 'dogsled'].includes(k))));
    await hide();
    await page.click('[data-mode="build"]', { force: true }); await page.waitForTimeout(700); await page.click('#placeBtn', { force: true }); await page.waitForTimeout(400); await page.click('.ctab[data-tab="d"]'); await page.waitForTimeout(300);
    console.log(nm, 'catalog items', await g(() => document.querySelectorAll('#catList .item').length), 'new badges', await g(() => [...document.querySelectorAll('#catList .nwb')].map(e => e.parentElement.textContent).join(', ')));
    if (nm === 'l') { await page.waitForTimeout(1500); await g(() => { const e = [...document.querySelectorAll('#catList .item')].find(b => b.textContent.includes('Водяное')); if (e) e.scrollIntoView({ block: 'center' }); }); await page.waitForTimeout(400); await shot('cat'); }
    await hide(); await page.click('[data-mode="camera"]', { force: true }).catch(() => {});
    await g(() => { document.getElementById('news').hidden = false; }); console.log(nm, 'news first:', (await g(() => document.querySelector('#news .list .goal span').textContent)).slice(0, 60)); await hide();
    console.log(nm, 'chron:', JSON.stringify((await g(() => window.__game.chron)).slice(-14)));
  }); await pg.close(); }
};
