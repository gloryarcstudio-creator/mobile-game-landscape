// v61: gorodki (throw, skittles fly, set up again), the puppet theatre (puppeteer, neighbours, children laughing), the loom (rows, runner rolled up),
// camels on the sands, mountain goats on the rocks, ice floes in early spring, a line for every children's game; notebook 91, catalog 81
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const only = process.env.ONLY ? process.env.ONLY.split(',') : null;
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { if (only && !only.includes(nm)) continue; const pg = await run('life61-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; });
    const look = (p, d) => g(([p, d]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; G.applyCam(); }, [p, d]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = (n, clip) => page.screenshot(clip ? { path: SP + 'v61-' + nm + '-' + n + '.png', clip } : { path: SP + 'v61-' + nm + '-' + n + '.png' });
    const CL = { x: 247, y: 40, width: 350, height: 280 };
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.sim(25); }); await page.waitForTimeout(1500); await hide();
    console.log(nm, 'notebook total:', JSON.stringify((await g(() => window.__game.obs)).total));
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['gorodki', 'puppet', 'loom']) { for (let r = 2; r <= 9; r++) { const q = G.freeInland(10 + L.length * 2, 14 - L.length, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } } return L; });
    console.log(nm, 'placed:', JSON.stringify(spots)); const at = k => spots.find(q => q[2] === k);
    // gorodki, the puppet theatre, the loom
    console.log(nm, 'to gorodki:', await g(() => window.__game.restNow(77, 1)), 'to the theatre:', await g(() => window.__game.restNow(78, 3)), 'to the loom:', await g(() => window.__game.restNow(79, 1)));
    { let q = null; for (let k = 0; k < 16; k++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(400); q = await g(() => [window.__game.gorodki, window.__game.puppets, window.__game.looms]); if (q[0].players && q[1].masters && q[2].weavers) break; }
      console.log(nm, 'started:', JSON.stringify(q));
      if (nm === 'l') { await look(at('gorodki'), 8); for (let k = 0; k < 20; k++) { await page.waitForTimeout(250); const b = await g(() => window.__game.gorodki.bat[0]); if (b === 2) break; } await shot('gor-throw', CL); await page.waitForTimeout(700); await shot('gor-hit', CL); }
      await page.waitForTimeout(6000); console.log(nm, 'gorodki:', JSON.stringify(await g(() => window.__game.gorodki)), '| theatre:', JSON.stringify(await g(() => window.__game.puppets)), '| loom:', JSON.stringify(await g(() => window.__game.looms)), '| toast', await toast());
      if (nm === 'l') { await look(at('puppet'), 8); await page.waitForTimeout(1200); await shot('pup', CL); await look(at('loom'), 8); await page.waitForTimeout(1000); await shot('loom', CL); } }
    // children come to the show
    { let n = 0; for (let k = 0; k < 6 && n < 3; k++) { n += await g(() => window.__game.pupKids()); await g(() => window.__game.kidSim(4)); } console.log(nm, 'kids to the theatre:', n);
      let q = null; for (let k = 0; k < 12; k++) { await g(() => window.__game.kidSim(3)); await page.waitForTimeout(400); q = await g(() => window.__game.puppets); if (q.kids >= 2) break; }
      console.log(nm, 'theatre with kids:', JSON.stringify(q), '| kids say:', JSON.stringify(await g(() => window.__game.kidsSay())));
      if (nm === 'l') { await look(at('puppet'), 8); await page.waitForTimeout(1500); await shot('pup-kids', CL); } }
    // let the loom finish a runner and the court be set up again
    { let q = null; for (let k = 0; k < 40; k++) { await page.waitForTimeout(1000); q = await g(() => window.__game.looms); if (q.rugs >= 1) break; if (!q.weavers) await g(() => window.__game.restNow(79, 1)); } console.log(nm, 'loom later:', JSON.stringify(q), '| toast', await toast());
      if (nm === 'l') { await look(at('loom'), 8); await page.waitForTimeout(800); await shot('loom-roll', CL); }
      console.log(nm, 'gorodki later:', JSON.stringify(await g(() => window.__game.gorodki))); }
    // camels on the sands, goats on the rocks
    for (const [k, kind] of [['sand', 'camel'], ['rock', 'ibex']]) {
      await g(k => window.__game.setBiome(k), k); await look(at('gorodki'), 14); await page.waitForTimeout(6000);
      console.log(nm, 'biome', k, JSON.stringify(await g(() => window.__game.life61)));
      if (nm === 'l') { const p = await g(k => window.__game.life61XY(k), kind); if (p) { await look(p, 9); await page.waitForTimeout(1500); await shot('life-' + kind, CL); } }
      await page.waitForTimeout(4000); console.log(nm, 'biome', k, 'later', JSON.stringify(await g(() => window.__game.life61))); }
    await g(() => window.__game.setBiome('meadow')); await page.waitForTimeout(3000); console.log(nm, 'meadow life:', JSON.stringify(await g(() => window.__game.life61)));
    // ice floes in early spring, gone in summer
    { await g(() => window.__game.setSeason(0.08)); await page.waitForTimeout(1500); const hb = await g(() => [window.__game.buildings[0].i, window.__game.buildings[0].j]); await look(hb, 16); await page.waitForTimeout(6000);
      console.log(nm, 'early spring:', JSON.stringify(await g(() => window.__game.life61)), await g(() => window.__game.season));
      if (nm === 'l') { const p = await g(() => window.__game.life61XY('floe')); if (p) { await look(p, 10); await page.waitForTimeout(1200); await shot('floes', CL); } }
      await g(() => window.__game.setSeason(0.6)); await page.waitForTimeout(6000); console.log(nm, 'late spring:', JSON.stringify(await g(() => window.__game.life61)));
      await g(() => window.__game.setSeason(1.4)); await page.waitForTimeout(800); }
    // winter: nobody plays gorodki, the theatre and the loom still work
    { await g(() => window.__game.setSeason(3.4)); await page.waitForTimeout(3000); console.log(nm, 'winter to gorodki:', await g(() => window.__game.restNow(77, 1)), 'loom:', await g(() => window.__game.restNow(79, 1)));
      await g(() => window.__game.sim(6)); await page.waitForTimeout(800); console.log(nm, 'winter gorodki:', JSON.stringify(await g(() => window.__game.gorodki)), '| loom', JSON.stringify(await g(() => window.__game.looms)));
      await g(() => window.__game.setSeason(1.4)); await page.waitForTimeout(800); }
    if (nm === 'l') { for (const ty of ['gorodki', 'puppet', 'loom']) console.log(nm, 'wish', ty, ':', await g(t => window.__game.wishNow(t), ty)); }
    // the notebook, the building list and the news
    await hide(); await page.click('#taskBtn', { force: true }); await page.waitForTimeout(500); await page.click('#jObsBtn', { force: true }); await page.waitForTimeout(500);
    console.log(nm, 'notebook:', JSON.stringify(await g(() => { const L = document.getElementById('obsList'), c = document.querySelector('#obsSh .card'); return { rows: L.querySelectorAll('.goal').length, seen: L.querySelectorAll('.goal:not(.dim)').length, overflow: c.scrollWidth - c.clientWidth }; })), JSON.stringify((await g(() => window.__game.obs)).seen.filter(k => ['gorodki', 'puppet', 'loom', 'camel', 'ibex', 'floe'].includes(k))));
    await hide();
    await page.click('[data-mode="build"]', { force: true }); await page.waitForTimeout(700); await page.click('#placeBtn', { force: true }); await page.waitForTimeout(400); await page.click('.ctab[data-tab="d"]'); await page.waitForTimeout(300);
    console.log(nm, 'catalog items', await g(() => document.querySelectorAll('#catList .item').length), 'new badges', await g(() => [...document.querySelectorAll('#catList .nwb')].map(e => e.parentElement.textContent).join(', ')));
    if (nm === 'l') { await page.waitForTimeout(1500); await g(() => { const e = [...document.querySelectorAll('#catList .item')].find(b => b.textContent.includes('Кукольный театр')); if (e) e.scrollIntoView({ block: 'center' }); }); await page.waitForTimeout(400); await shot('cat'); }
    await hide(); await page.click('[data-mode="camera"]', { force: true }).catch(() => {});
    await g(() => { document.getElementById('news').hidden = false; }); console.log(nm, 'news first:', (await g(() => document.querySelector('#news .list .goal span').textContent)).slice(0, 60)); await hide();
    console.log(nm, 'chron:', JSON.stringify((await g(() => window.__game.chron)).slice(-12)));
  }); await pg.close(); }
};
