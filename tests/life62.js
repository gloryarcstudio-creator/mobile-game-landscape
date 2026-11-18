// v62: the archery target (four shots, arrows pulled out, the archer leaves), the gazebo (neighbours talk, shelter from the rain without umbrellas,
// a lantern at night), the rocking horse with a child, Maslenitsa at the end of winter (effigy, pancakes, round dance, burning), monkeys in the jungle,
// reindeer in the snowy valley; notebook 97, catalog 84
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const only = process.env.ONLY ? process.env.ONLY.split(',') : null;
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { if (only && !only.includes(nm)) continue; const pg = await run('life62-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; });
    const look = (p, d) => g(([p, d]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; G.applyCam(); }, [p, d]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = (n, clip) => page.screenshot(clip ? { path: SP + 'v62-' + nm + '-' + n + '.png', clip } : { path: SP + 'v62-' + nm + '-' + n + '.png' });
    const CL = { x: 247, y: 40, width: 350, height: 280 };
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.sim(25); }); await page.waitForTimeout(1500); await hide();
    console.log(nm, 'notebook total:', JSON.stringify((await g(() => window.__game.obs)).total));
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['archery', 'gazebo', 'rockhorse']) { for (let r = 2; r <= 9; r++) { const q = G.freeInland(10 + L.length * 2, 14 - L.length, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } } return L; });
    console.log(nm, 'placed:', JSON.stringify(spots)); const at = k => spots.find(q => q[2] === k);
    // the archer and the neighbours in the gazebo
    console.log(nm, 'to the target:', await g(() => window.__game.restNow(80, 1)), 'to the gazebo:', await g(() => window.__game.restNow(81, 3)));
    { let q = null; for (let k = 0; k < 16; k++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(400); q = await g(() => [window.__game.archery, window.__game.gazebo]); if (q[0].archers && q[1].sitting >= 2) break; }
      console.log(nm, 'started:', JSON.stringify(q));
      if (nm === 'l') { await look(at('archery'), 7); for (let k = 0; k < 30; k++) { await page.waitForTimeout(150); const a = await g(() => window.__game.archery.stuck[0] || 0); if (a >= 2) break; } await shot('arc-draw', CL); }
      await page.waitForTimeout(5000); console.log(nm, 'archery:', JSON.stringify(await g(() => window.__game.archery)), '| gazebo:', JSON.stringify(await g(() => window.__game.gazebo)), '| toast', await toast());
      if (nm === 'l') { await look(at('archery'), 7); await page.waitForTimeout(600); await shot('arc-hits', CL); await look(at('gazebo'), 7); await page.waitForTimeout(800); await shot('gaz', CL); } }
    // a child on the rocking horse
    { let n = 0; for (let k = 0; k < 6 && n < 1; k++) { n += await g(() => window.__game.rhKids()); await g(() => window.__game.kidSim(4)); } console.log(nm, 'kids to the horse:', n);
      let q = null; for (let k = 0; k < 12; k++) { await g(() => window.__game.kidSim(2)); await page.waitForTimeout(500); q = await g(() => window.__game.rockhorse); if (q.riders >= 1 && q.amp[0] > .1) break; }
      console.log(nm, 'horse:', JSON.stringify(q), '| kids say:', JSON.stringify((await g(() => window.__game.kidsSay())).filter(s => /лошадк/.test(s))));
      if (nm === 'l') { await look(at('rockhorse'), 6); await page.waitForTimeout(700); await shot('horse-a', CL); await page.waitForTimeout(450); await shot('horse-b', CL); } }
    // the archer finishes his ends, pulls out the arrows and goes away
    { let q = null; for (let k = 0; k < 30; k++) { await page.waitForTimeout(1000); q = await g(() => window.__game.archery); if (q.pulled >= 4 && !q.archers) break; } console.log(nm, 'archery later:', JSON.stringify(q)); }
    // rain: idle residents hurry to the gazebo and fold their umbrellas there
    { const g2 = await g(() => { const G = window.__game; for (let r = 2; r <= 9; r++) { const q = G.freeInland(18, 12, r); if (q && G.putDecor(q[0], q[1], 'gazebo')) return q; } return null; }); console.log(nm, 'second gazebo:', JSON.stringify(g2), JSON.stringify(await g(() => window.__game.gazebo)));
      await g(() => { const G = window.__game; G.weather('rain', 999); }); let q = null; for (let k = 0; k < 14; k++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(300); q = await g(() => window.__game.gazebo); if (q.fromRain >= 2) break; }
      await page.waitForTimeout(1500); q = await g(() => window.__game.gazebo); console.log(nm, 'rain gazebo:', JSON.stringify(q), '| archery in rain:', await g(() => window.__game.restNow(80, 1)));
      if (nm === 'l') { await look(g2 || at('gazebo'), 8); await page.waitForTimeout(1200); await shot('gaz-rain', CL); }
      await g(() => { const G = window.__game; G.weather('clear', 999); G.setEve(.7); }); await page.waitForTimeout(1500); console.log(nm, 'evening gazebo:', JSON.stringify(await g(() => window.__game.gazebo)));
      if (nm === 'l') { await look(at('gazebo'), 7); await page.waitForTimeout(600); await shot('gaz-eve', CL); }
      await g(() => window.__game.setEve(0)); await page.waitForTimeout(500); }
    // Maslenitsa at the end of winter: effigy, pancakes, round dance, then the burning
    { await g(() => window.__game.setSeason(3.85)); await page.waitForTimeout(2500); console.log(nm, 'maslenitsa:', JSON.stringify(await g(() => window.__game.maslen)), '| toast', await toast());
      console.log(nm, 'to the effigy:', await g(() => window.__game.mslFolkNow(6))); await g(() => window.__game.sim(6)); await page.waitForTimeout(500);
      { let n = 0; for (let k = 0; k < 5 && n < 3; k++) { n += await g(() => window.__game.mslKids()); await g(() => window.__game.kidSim(4)); } for (let k = 0; k < 8; k++) { await g(() => window.__game.kidSim(2)); const q = await g(() => window.__game.maslen); if (q.kids >= 2) break; } }
      await page.waitForTimeout(2500); console.log(nm, 'feast:', JSON.stringify(await g(() => window.__game.maslen)));
      const mp = await g(() => window.__game.life62XY('msl')); if (nm === 'l' && mp) { await look(mp, 8); await page.waitForTimeout(1200); await shot('msl-feast', CL); }
      await g(() => window.__game.setSeason(3.95)); await page.waitForTimeout(8000); console.log(nm, 'burning:', JSON.stringify(await g(() => window.__game.maslen)), '| toast', await toast());
      if (nm === 'l' && mp) { await look(mp, 9); await page.waitForTimeout(300); await shot('msl-burn', CL); }
      for (let k = 0; k < 20; k++) { await page.waitForTimeout(1000); const q = await g(() => window.__game.maslen); if (q.b >= 1) break; } console.log(nm, 'burnt:', JSON.stringify(await g(() => window.__game.maslen)));
      await g(() => window.__game.setSeason(0.2)); await page.waitForTimeout(2000); await g(() => window.__game.sim(4)); await page.waitForTimeout(800); console.log(nm, 'spring after:', JSON.stringify(await g(() => window.__game.maslen)));
      await g(() => window.__game.setSeason(1.4)); await page.waitForTimeout(800); }
    // monkeys in the jungle, reindeer in the snow
    for (const [k, kind] of [['jungle', 'monkey'], ['snow', 'reindeer']]) {
      await g(k => window.__game.setBiome(k), k); await look(at('gazebo'), 14); await page.waitForTimeout(7000);
      console.log(nm, 'biome', k, JSON.stringify(await g(() => window.__game.life62)));
      if (nm === 'l') { const p = await g(k => window.__game.life62XY(k), kind); if (p) { await look(p, 8); await page.waitForTimeout(1500); await shot('life-' + kind, CL); } }
      await page.waitForTimeout(5000); console.log(nm, 'biome', k, 'later', JSON.stringify(await g(() => window.__game.life62))); }
    await g(() => window.__game.setBiome('meadow')); await page.waitForTimeout(3000); console.log(nm, 'meadow life:', JSON.stringify(await g(() => window.__game.life62)));
    if (nm === 'l') { for (const ty of ['archery', 'gazebo', 'rockhorse']) console.log(nm, 'wish', ty, ':', await g(t => window.__game.wishNow(t), ty)); }
    // the notebook, the building list and the news
    await hide(); await page.click('#taskBtn', { force: true }); await page.waitForTimeout(500); await page.click('#jObsBtn', { force: true }); await page.waitForTimeout(500);
    console.log(nm, 'notebook:', JSON.stringify(await g(() => { const L = document.getElementById('obsList'), c = document.querySelector('#obsSh .card'); return { rows: L.querySelectorAll('.goal').length, seen: L.querySelectorAll('.goal:not(.dim)').length, overflow: c.scrollWidth - c.clientWidth }; })), JSON.stringify((await g(() => window.__game.obs)).seen.filter(k => ['archery', 'gazebo', 'rockhorse', 'maslen', 'monkey', 'reindeer'].includes(k))));
    await hide();
    await page.click('[data-mode="build"]', { force: true }); await page.waitForTimeout(700); await page.click('#placeBtn', { force: true }); await page.waitForTimeout(400); await page.click('.ctab[data-tab="d"]'); await page.waitForTimeout(300);
    console.log(nm, 'catalog items', await g(() => document.querySelectorAll('#catList .item').length), 'new badges', await g(() => [...document.querySelectorAll('#catList .nwb')].map(e => e.parentElement.textContent).join(', ')));
    if (nm === 'l') { await page.waitForTimeout(1500); await g(() => { const e = [...document.querySelectorAll('#catList .item')].find(b => b.textContent.includes('Беседка')); if (e) e.scrollIntoView({ block: 'center' }); }); await page.waitForTimeout(400); await shot('cat'); }
    await hide(); await page.click('[data-mode="camera"]', { force: true }).catch(() => {});
    await g(() => { document.getElementById('news').hidden = false; }); console.log(nm, 'news first:', (await g(() => document.querySelector('#news .list .goal span').textContent)).slice(0, 60)); await hide();
    console.log(nm, 'chron:', JSON.stringify((await g(() => window.__game.chron)).slice(-14)));
  }); await pg.close(); }
};
