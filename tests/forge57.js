// v57: the anvil (a resident hammers, sparks fly), the spinning wheel, the evening bell, soap bubbles, moths at the lanterns,
// dewy cobwebs on fences and in the grass, the jam basin now found by residents on their own, six new notebook entries
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { const pg = await run('forge57-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; });
    const look = (p, d) => g(([p, d]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; G.applyCam(); }, [p, d]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = (n, clip) => page.screenshot(clip ? { path: SP + 'f57-' + nm + '-' + n + '.png', clip } : { path: SP + 'f57-' + nm + '-' + n + '.png' });
    const CL = { x: 247, y: 40, width: 350, height: 280 };
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.5); G.setEve(0); G.weather('clear', 999); G.sim(25); }); await page.waitForTimeout(1500); await hide();
    console.log(nm, 'notebook total:', JSON.stringify((await g(() => window.__game.obs)).total));
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['anvil', 'spinwheel', 'bell', 'jam']) { for (let r = 2; r <= 9; r++) { const q = G.freeInland(10 + L.length * 2, 14 - L.length, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } } return L; });
    console.log(nm, 'placed:', JSON.stringify(spots)); const at = k => spots.find(q => q[2] === k);
    await page.waitForTimeout(2500); console.log(nm, 'bell after placing:', JSON.stringify(await g(() => window.__game.bells)));
    // the smith and the spinner
    console.log(nm, 'to the anvil:', await g(() => window.__game.restNow(68, 1)), 'to the wheel:', await g(() => window.__game.restNow(69, 1)));
    { let q = null; for (let k = 0; k < 14; k++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(400); q = await g(() => [window.__game.anvils, window.__game.spinwheels]); if (q[0].smiths && q[1].spinners) break; }
      await page.waitForTimeout(4000); console.log(nm, 'anvil:', JSON.stringify(await g(() => window.__game.anvils)), '| wheel:', JSON.stringify(await g(() => window.__game.spinwheels)));
      if (nm === 'l') { await look(at('anvil'), 9); await page.waitForTimeout(1200); await shot('anvil', CL); await look(at('spinwheel'), 9); await page.waitForTimeout(800); await shot('wheel', CL); } }
    // the jam basin is now chosen by residents on their own in summer
    { let j = null; for (let k = 0; k < 20; k++) { await g(() => window.__game.sim(3)); await page.waitForTimeout(300); j = await g(() => window.__game.jam); if (j.cooks) break; } console.log(nm, 'jam on its own:', JSON.stringify(j)); }
    // soap bubbles
    { let n = 0; for (let k = 0; k < 6 && n < 2; k++) { n += await g(() => window.__game.bubNow()); await g(() => window.__game.kidSim(4)); } console.log(nm, 'kids to the bubbles:', n);
      let q = null; for (let k = 0; k < 14; k++) { await g(() => window.__game.kidSim(3)); await page.waitForTimeout(400); q = await g(() => window.__game.bubbles); if (q.shown >= 4) break; } console.log(nm, 'bubbles:', JSON.stringify(q));
      const p = await g(() => window.__game.bubXY()); if (p) { await look(p, 9); await page.waitForTimeout(600); if (nm === 'l') await shot('bubbles', CL); } }
    if (nm === 'l') { for (const ty of ['anvil', 'spinwheel', 'bell']) console.log(nm, 'wish', ty, ':', await g(t => window.__game.wishNow(t), ty)); }
    // a summer evening: the bell rings and moths circle the lanterns
    { const lamp = await g(() => { const G = window.__game; for (let r = 1; r <= 6; r++) { const q = G.freeInland(14, 12, r); if (q && G.putDecor(q[0], q[1], 'lantern')) return q; } return null; }); console.log(nm, 'lantern:', JSON.stringify(lamp));
      const b0 = (await g(() => window.__game.bells)).strokes; await g(() => window.__game.setEve(.8)); await page.waitForTimeout(3500); console.log(nm, 'bell at evening:', JSON.stringify(await g(() => window.__game.bells)), 'strokes before', b0, '| toast', await toast());
      if (nm === 'l') { await look(at('bell'), 9); await g(() => window.__game.bellNow()); await page.waitForTimeout(1500); await shot('bell', CL); }
      await page.waitForTimeout(3000); console.log(nm, 'moths:', JSON.stringify(await g(() => window.__game.moths)));
      if (nm === 'l' && lamp) { await look(lamp, 9); await page.waitForTimeout(800); await shot('moths', CL); } }
    await g(() => window.__game.setEve(0));
    // autumn: dewy cobwebs on a short fence and in the grass
    { const fence = await g(() => { const G = window.__game; for (let r = 1; r <= 8; r++) { const q = G.freeInland(18, 10, r); if (q && G.putDecor(q[0], q[1], 'fence')) { let n = 1; for (let d = 1; d <= 3; d++) if (G.putDecor(q[0] + d, q[1], 'fence')) n++; return [q[0], q[1], n]; } } return null; }); console.log(nm, 'fence:', JSON.stringify(fence));
      await g(() => window.__game.setSeason(2.15)); await page.waitForTimeout(9000); console.log(nm, 'cobwebs:', JSON.stringify(await g(() => window.__game.webs)));
      const p = await g(() => window.__game.webXY()); if (p && nm === 'l') { await look(p, 9); await page.waitForTimeout(800); await shot('webs', CL); }
      await g(() => window.__game.setSeason(3.3)); await page.waitForTimeout(6000); console.log(nm, 'cobwebs in winter:', JSON.stringify(await g(() => window.__game.webs))); }
    // the notebook, the building list and the news
    await hide(); await page.click('#taskBtn', { force: true }); await page.waitForTimeout(500); await page.click('#jObsBtn', { force: true }); await page.waitForTimeout(500);
    console.log(nm, 'notebook:', JSON.stringify(await g(() => { const L = document.getElementById('obsList'), c = document.querySelector('#obsSh .card'); return { rows: L.querySelectorAll('.goal').length, seen: L.querySelectorAll('.goal:not(.dim)').length, overflow: c.scrollWidth - c.clientWidth }; })), JSON.stringify((await g(() => window.__game.obs)).seen));
    await hide();
    await page.click('[data-mode="build"]', { force: true }); await page.waitForTimeout(700); await page.click('#placeBtn', { force: true }); await page.waitForTimeout(400); await page.click('.ctab[data-tab="d"]'); await page.waitForTimeout(300);
    console.log(nm, 'catalog items', await g(() => document.querySelectorAll('#catList .item').length), 'new badges', await g(() => [...document.querySelectorAll('#catList .nwb')].map(e => e.parentElement.textContent).join(', ')));
    if (nm === 'l') { await page.waitForTimeout(1500); await g(() => { const e = [...document.querySelectorAll('#catList .item')].find(b => b.textContent.includes('Наковальня')); if (e) e.scrollIntoView({ block: 'center' }); }); await page.waitForTimeout(400); await shot('cat'); }
    await hide(); await page.click('[data-mode="cam"]', { force: true }).catch(() => {});
    await g(() => { document.getElementById('news').hidden = false; }); console.log(nm, 'news first:', (await g(() => document.querySelector('#news .list .goal span').textContent)).slice(0, 60)); await hide();
    console.log(nm, 'chron:', JSON.stringify((await g(() => window.__game.chron)).slice(-9)));
  }); await pg.close(); }
};
