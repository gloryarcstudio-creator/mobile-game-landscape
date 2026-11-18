// v54: the pottery wheel and finished jugs, the bread oven with smoke and loaves, the children's wigwam, skipping stones,
// gulls, molehills and the mole in spring, snow shovelling and snowbanks in winter, six new notebook entries
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { const pg = await run('craft54-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; });
    const look = (p, d) => g(([p, d]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; G.applyCam(); }, [p, d]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = (n, clip) => page.screenshot(clip ? { path: SP + 'w54-' + nm + '-' + n + '.png', clip } : { path: SP + 'w54-' + nm + '-' + n + '.png' });
    const CL = { x: 247, y: 40, width: 350, height: 280 };
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.5); G.setEve(0); G.weather('clear', 999); G.sim(25); }); await page.waitForTimeout(1500); await hide();
    console.log(nm, 'notebook total:', JSON.stringify((await g(() => window.__game.obs)).total));
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['potwheel', 'oven', 'kidhut']) { for (let r = 2; r <= 9; r++) { const q = G.freeInland(10 + L.length * 2, 14 - L.length, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } } return L; });
    console.log(nm, 'placed:', JSON.stringify(spots)); const at = k => spots.find(q => q[2] === k);
    // summer: the potter, the baker, the wigwam, skipping stones, gulls
    console.log(nm, 'to the wheel:', await g(() => window.__game.restNow(59, 1)));
    { let q = null; for (let k = 0; k < 10; k++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(400); q = await g(() => window.__game.pottery); if (q.potters) break; } await page.waitForTimeout(2000); console.log(nm, 'pottery:', JSON.stringify(await g(() => window.__game.pottery)));
      await g(() => window.__game.potFast()); await page.waitForTimeout(2500); console.log(nm, 'pottery now:', JSON.stringify(await g(() => window.__game.pottery)), '| toast', await toast()); if (nm === 'l') { await look(at('potwheel'), 9); await page.waitForTimeout(800); await shot('potter', CL); } }
    console.log(nm, 'to the oven:', await g(() => window.__game.restNow(60, 1)));
    { let q = null; for (let k = 0; k < 10; k++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(400); q = await g(() => window.__game.ovens); if (q.bakers) break; } await page.waitForTimeout(3500); console.log(nm, 'oven:', JSON.stringify(await g(() => window.__game.ovens)));
      for (let k = 0; k < 12; k++) { await page.waitForTimeout(1000); q = await g(() => window.__game.ovens); if (q.bread) break; } console.log(nm, 'oven later:', JSON.stringify(q), '| toast', await toast()); if (nm === 'l') { await look(at('oven'), 9); await page.waitForTimeout(800); await shot('oven', CL); } }
    { let q = null; for (let k = 0; k < 10; k++) { await g(() => window.__game.kidSim(4)); await page.waitForTimeout(500); q = await g(() => window.__game.huts); if (q.kids) break; } console.log(nm, 'wigwam:', JSON.stringify(q)); if (nm === 'l') { await look(at('kidhut'), 9); await page.waitForTimeout(1200); await shot('wigwam', CL); } }
    { let n = 0; for (let k = 0; k < 6 && n < 2; k++) { n += await g(() => window.__game.skipNow()); await g(() => window.__game.kidSim(6)); } console.log(nm, 'sent to skip stones:', n);
      let q = null; for (let k = 0; k < 12; k++) { await g(() => window.__game.kidSim(4)); await page.waitForTimeout(700); q = await g(() => window.__game.skips); if (q.done >= 1) break; } console.log(nm, 'skips:', JSON.stringify(q));
      const p = await g(() => window.__game.skipXY()); if (p) { await look(p, 10); await page.waitForTimeout(2500); console.log(nm, 'skips later:', JSON.stringify(await g(() => window.__game.skips))); if (nm === 'l') await shot('skip', CL); } }
    { let q = null; for (let k = 0; k < 8; k++) { await g(() => window.__game.gullNow()); await page.waitForTimeout(1500); q = await g(() => window.__game.gulls); if (q.k > .5) break; await look([4 + k * 6, 4 + (k % 3) * 6], 18); } console.log(nm, 'gulls:', JSON.stringify(q));
      const p = await g(() => window.__game.gullXY()); if (p) { await look(p, 12); await page.waitForTimeout(3500); console.log(nm, 'gulls later:', JSON.stringify(await g(() => window.__game.gulls))); if (nm === 'l') await shot('gulls', CL); } }
    if (nm === 'l') { for (const ty of ['potwheel', 'kidhut']) console.log(nm, 'wish', ty, ':', await g(t => window.__game.wishNow(t), ty)); }
    // spring: molehills and the mole
    await g(() => window.__game.setSeason(.5)); await page.waitForTimeout(2000);
    { let q = null; for (let k = 0; k < 10; k++) { await g(() => window.__game.moleNow()); await page.waitForTimeout(1500); q = await g(() => window.__game.moles); if (q.peeks >= 1) break; } console.log(nm, 'moles:', JSON.stringify(q));
      const p = await g(() => window.__game.moleXY()); if (p && nm === 'l') { await look(p, 9); await page.waitForTimeout(600); await shot('mole', CL); } }
    // winter: shovelling, snowbanks; the oven glows in the evening
    await g(() => window.__game.setSeason(3.5)); await page.waitForTimeout(5000);
    { let n = 0; for (let k = 0; k < 6 && n < 2; k++) { n += await g(() => window.__game.shovelNow()); await g(() => window.__game.sim(1)); } console.log(nm, 'sent to shovel:', n);
      let q = null; for (let k = 0; k < 12; k++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(600); q = await g(() => window.__game.banks); if (q.shovelers && q.max > .3) break; } console.log(nm, 'banks:', JSON.stringify(q));
      const p = await g(() => window.__game.bankXY()); if (p) { await look(p, 9); await page.waitForTimeout(1500); if (nm === 'l') await shot('shovel', CL); } }
    if (nm === 'l') { console.log(nm, 'wish oven:', await g(() => window.__game.wishNow('oven'))); await g(() => window.__game.setEve(1)); await g(() => window.__game.restNow(60, 1)); for (let k = 0; k < 8; k++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(400); if ((await g(() => window.__game.ovens)).bakers) break; } await page.waitForTimeout(2500); await look(at('oven'), 9); await page.waitForTimeout(800); console.log(nm, 'oven in the evening:', JSON.stringify(await g(() => window.__game.ovens))); await shot('oven-eve', CL); await g(() => window.__game.setEve(0)); }
    // spring again: the snowbanks melt
    await g(() => window.__game.setSeason(.6)); await page.waitForTimeout(4000); console.log(nm, 'banks in spring:', JSON.stringify(await g(() => window.__game.banks)));
    // the notebook, the building list and the news
    await hide(); await page.click('#taskBtn', { force: true }); await page.waitForTimeout(500); await page.click('#jObsBtn', { force: true }); await page.waitForTimeout(500);
    console.log(nm, 'notebook:', JSON.stringify(await g(() => { const L = document.getElementById('obsList'), c = document.querySelector('#obsSh .card'); return { rows: L.querySelectorAll('.goal').length, seen: L.querySelectorAll('.goal:not(.dim)').length, overflow: c.scrollWidth - c.clientWidth }; })), JSON.stringify((await g(() => window.__game.obs)).seen));
    await hide();
    await page.click('[data-mode="build"]', { force: true }); await page.waitForTimeout(700); await page.click('#placeBtn', { force: true }); await page.waitForTimeout(400); await page.click('.ctab[data-tab="d"]'); await page.waitForTimeout(300);
    console.log(nm, 'catalog items', await g(() => document.querySelectorAll('#catList .item').length), 'new badges', await g(() => [...document.querySelectorAll('#catList .nwb')].map(e => e.parentElement.textContent).join(', ')));
    if (nm === 'l') { await page.waitForTimeout(1500); await g(() => { const e = [...document.querySelectorAll('#catList .item')].find(b => b.textContent.includes('Гончарный')); if (e) e.scrollIntoView({ block: 'center' }); }); await page.waitForTimeout(400); await shot('cat'); }
    await hide(); await page.click('[data-mode="cam"]', { force: true }).catch(() => {});
    await g(() => { document.getElementById('news').hidden = false; }); console.log(nm, 'news first:', (await g(() => document.querySelector('#news .list .goal span').textContent)).slice(0, 60)); await hide();
    console.log(nm, 'chron:', JSON.stringify((await g(() => window.__game.chron)).slice(-9)));
  }); await pg.close(); }
};
