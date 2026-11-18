// v55: the checkers table with a real little game, the jam basin with jars, wind chimes, icicles on the roofs and drips in a thaw,
// snow angels, paper boats, the starling murmuration on autumn evenings, six new notebook entries
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { const pg = await run('home55-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; });
    const look = (p, d) => g(([p, d]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; G.applyCam(); }, [p, d]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = (n, clip) => page.screenshot(clip ? { path: SP + 'w55-' + nm + '-' + n + '.png', clip } : { path: SP + 'w55-' + nm + '-' + n + '.png' });
    const CL = { x: 247, y: 40, width: 350, height: 280 };
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.5); G.setEve(0); G.weather('clear', 999); G.sim(25); }); await page.waitForTimeout(1500); await hide();
    console.log(nm, 'notebook total:', JSON.stringify((await g(() => window.__game.obs)).total));
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['checkers', 'jam', 'chimes']) { for (let r = 2; r <= 9; r++) { const q = G.freeInland(10 + L.length * 2, 14 - L.length, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } } return L; });
    console.log(nm, 'placed:', JSON.stringify(spots)); const at = k => spots.find(q => q[2] === k);
    // summer: checkers, jam, chimes
    console.log(nm, 'to the checkers table:', await g(() => window.__game.restNow(62, 2)));
    { let q = null; for (let k = 0; k < 12; k++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(400); q = await g(() => window.__game.checkers); if (q.players >= 2) break; } console.log(nm, 'checkers:', JSON.stringify(q));
      for (let k = 0; k < 40; k++) { await g(() => window.__game.chkFast()); await page.waitForTimeout(700); q = await g(() => window.__game.checkers); if (q.games >= 1 || q.players < 2) break; } console.log(nm, 'checkers later:', JSON.stringify(q), '| toast', await toast());
      if (nm === 'l') { await look(at('checkers'), 9); await page.waitForTimeout(800); await shot('checkers', CL); } }
    console.log(nm, 'to the jam basin:', await g(() => window.__game.restNow(63, 1)));
    { let q = null; for (let k = 0; k < 12; k++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(400); q = await g(() => window.__game.jam); if (q.cooks) break; } await page.waitForTimeout(2500); console.log(nm, 'jam:', JSON.stringify(await g(() => window.__game.jam)));
      for (let k = 0; k < 30; k++) { await page.waitForTimeout(1000); q = await g(() => window.__game.jam); if (q.made) break; } console.log(nm, 'jam later:', JSON.stringify(q), '| toast', await toast()); if (nm === 'l') { await look(at('jam'), 9); await page.waitForTimeout(800); await shot('jam', CL); } }
    { await page.waitForTimeout(500); console.log(nm, 'chimes:', JSON.stringify(await g(() => window.__game.chimes))); if (nm === 'l') { await look(at('chimes'), 9); await page.waitForTimeout(800); await shot('chimes', CL); } }
    if (nm === 'l') { for (const ty of ['checkers', 'jam', 'chimes']) console.log(nm, 'wish', ty, ':', await g(t => window.__game.wishNow(t), ty)); }
    // spring: paper boats
    await g(() => window.__game.setSeason(.5)); await page.waitForTimeout(2500);
    { let n = 0; for (let k = 0; k < 6 && n < 2; k++) { n += await g(() => window.__game.paperNow()); await g(() => window.__game.kidSim(6)); } console.log(nm, 'sent to launch boats:', n);
      let q = null; for (let k = 0; k < 14; k++) { await g(() => window.__game.kidSim(4)); await page.waitForTimeout(600); q = await g(() => window.__game.papers); if (q.made >= 1 && q.boats) break; } console.log(nm, 'paper boats:', JSON.stringify(q));
      const p = await g(() => window.__game.paperXY()); if (p) { await look(p, 9); await page.waitForTimeout(2500); console.log(nm, 'paper boats later:', JSON.stringify(await g(() => window.__game.papers))); if (nm === 'l') await shot('paper', CL); } }
    // autumn evening: the starlings
    await g(() => { window.__game.setSeason(2.5); window.__game.setEve(.5); }); await page.waitForTimeout(1500); await g(() => window.__game.murNow());
    { let q = null; for (let k = 0; k < 14; k++) { await page.waitForTimeout(1000); q = await g(() => window.__game.murmur); if (q.k > .8) break; } console.log(nm, 'starlings:', JSON.stringify(q)); await look([20, 16], 24); await page.waitForTimeout(1500); await shot('starlings'); }
    await g(() => window.__game.setEve(0));
    // winter: icicles, snow angels; a sunny thaw drips
    await g(() => window.__game.setSeason(3.5)); await page.waitForTimeout(6000);
    console.log(nm, 'icicles:', JSON.stringify(await g(() => window.__game.icicles)));
    { const p = await g(() => window.__game.iceXY()); if (p && nm === 'l') { await look(p, 9); await page.waitForTimeout(1200); await shot('icicles', CL); } }
    { let n = 0; for (let k = 0; k < 6 && n < 2; k++) { n += await g(() => window.__game.angelNow()); await g(() => window.__game.kidSim(6)); } console.log(nm, 'sent to make angels:', n);
      let q = null; for (let k = 0; k < 14; k++) { await g(() => window.__game.kidSim(3)); await page.waitForTimeout(500); q = await g(() => window.__game.angels); if (q.lying) break; } console.log(nm, 'angels:', JSON.stringify(q));
      const p = await g(() => window.__game.angelXY()); if (p) { await look(p, 9); await page.waitForTimeout(600); if (nm === 'l') await shot('angel-lying', CL); for (let k = 0; k < 8; k++) { await g(() => window.__game.kidSim(2)); await page.waitForTimeout(300); } console.log(nm, 'angels later:', JSON.stringify(await g(() => window.__game.angels))); if (nm === 'l') await shot('angels', CL); } }
    // late winter thaw, then spring: the angels melt
    await g(() => window.__game.setSeason(.15)); await page.waitForTimeout(5000); console.log(nm, 'thaw:', JSON.stringify(await g(() => window.__game.icicles)), JSON.stringify(await g(() => window.__game.angels)));
    // the notebook, the building list and the news
    await hide(); await page.click('#taskBtn', { force: true }); await page.waitForTimeout(500); await page.click('#jObsBtn', { force: true }); await page.waitForTimeout(500);
    console.log(nm, 'notebook:', JSON.stringify(await g(() => { const L = document.getElementById('obsList'), c = document.querySelector('#obsSh .card'); return { rows: L.querySelectorAll('.goal').length, seen: L.querySelectorAll('.goal:not(.dim)').length, overflow: c.scrollWidth - c.clientWidth }; })), JSON.stringify((await g(() => window.__game.obs)).seen));
    await hide();
    await page.click('[data-mode="build"]', { force: true }); await page.waitForTimeout(700); await page.click('#placeBtn', { force: true }); await page.waitForTimeout(400); await page.click('.ctab[data-tab="d"]'); await page.waitForTimeout(300);
    console.log(nm, 'catalog items', await g(() => document.querySelectorAll('#catList .item').length), 'new badges', await g(() => [...document.querySelectorAll('#catList .nwb')].map(e => e.parentElement.textContent).join(', ')));
    if (nm === 'l') { await page.waitForTimeout(1500); await g(() => { const e = [...document.querySelectorAll('#catList .item')].find(b => b.textContent.includes('шашек')); if (e) e.scrollIntoView({ block: 'center' }); }); await page.waitForTimeout(400); await shot('cat'); }
    await hide(); await page.click('[data-mode="cam"]', { force: true }).catch(() => {});
    await g(() => { document.getElementById('news').hidden = false; }); console.log(nm, 'news first:', (await g(() => document.querySelector('#news .list .goal span').textContent)).slice(0, 60)); await hide();
    console.log(nm, 'chron:', JSON.stringify((await g(() => window.__game.chron)).slice(-9)));
  }); await pg.close(); }
};
