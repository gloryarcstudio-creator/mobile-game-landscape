// v51: the notebook of sightings, the fire pit with an accordion, the rocking chair, the rowan through the seasons with bullfinches, sledding children
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { const pg = await run('sight51-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; });
    const look = (p, d) => g(([p, d]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; G.applyCam(); }, [p, d]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = (n, clip) => page.screenshot(clip ? { path: SP + 'w51-' + nm + '-' + n + '.png', clip } : { path: SP + 'w51-' + nm + '-' + n + '.png' });
    const CL = { x: 247, y: 40, width: 350, height: 280 };
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.5); G.setEve(0); G.weather('clear', 999); G.sim(25); }); await page.waitForTimeout(2500);
    console.log(nm, 'notebook at start:', JSON.stringify(await g(() => window.__game.obs)), '| toast', (await toast()).slice(0, 90));
    // noticing: forget everything, then bring the camera to the hens
    await g(() => window.__game.obsForget()); await page.waitForTimeout(300);
    { const p = await g(() => window.__game.obsPos('hen')); console.log(nm, 'hen at', JSON.stringify(p && p.map(v => +v.toFixed(1)))); await look([30, 2], 40); await page.waitForTimeout(800); console.log(nm, 'far away, seen:', JSON.stringify((await g(() => window.__game.obs)).seen));
      if (p) { await look([p[0] - .5, p[2] - .5], 10); await page.waitForTimeout(1500); const o = await g(() => window.__game.obs); console.log(nm, 'close to the hens, seen:', JSON.stringify(o.seen), '| queue', JSON.stringify(o.queue)); await page.waitForTimeout(3500); console.log(nm, 'toast:', await toast()); } }
    // three new decorations by the houses
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['rocker', 'firepit', 'rowan']) { for (let r = 2; r <= 9; r++) { const q = G.freeInland(10 + L.length * 2, 14 - L.length, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } } return L; });
    console.log(nm, 'placed:', JSON.stringify(spots)); const at = k => spots.find(q => q[2] === k);
    // the rocking chair
    console.log(nm, 'to the rocker:', await g(() => window.__game.restNow(50, 1)));
    { let r = null; for (let q = 0; q < 10; q++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(400); r = await g(() => window.__game.rockers); if (r.sit) break; } await page.waitForTimeout(1200); r = await g(() => window.__game.rockers); console.log(nm, 'rocker:', JSON.stringify(r)); }
    if (nm === 'l') { await look(at('rocker'), 9); await page.waitForTimeout(1200); await shot('rocker', CL); }
    // the rowan in summer
    if (nm === 'l') { await look(at('rowan'), 9); await page.waitForTimeout(1200); await shot('rowan-summer', CL); }
    // evening at the fire pit
    await g(() => window.__game.setEve(1)); await page.waitForTimeout(2500);
    console.log(nm, 'to the fire:', await g(() => window.__game.restNow(51, 3)));
    { let f = null; for (let q = 0; q < 12; q++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(500); f = await g(() => window.__game.fires); if (f.sit >= 2 && f.acc) break; } await page.waitForTimeout(1500); f = await g(() => window.__game.fires); console.log(nm, 'fire pit:', JSON.stringify(f), '| toast', await toast()); }
    if (nm === 'l') { await look(at('firepit'), 9); await page.waitForTimeout(2000); await shot('fire', CL); }
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(2500); console.log(nm, 'fire by day in summer:', JSON.stringify(await g(() => window.__game.fires)));
    // the rowan through the seasons; bullfinches in winter
    for (const [sn, sv] of [['spring', .5], ['autumn', 2.5], ['winter', 3.5]]) { await g(v => window.__game.setSeason(v), sv); await page.waitForTimeout(sn === 'winter' ? 6000 : 2500);
      console.log(nm, 'rowan', sn, JSON.stringify(await g(() => window.__game.rowans))); if (nm === 'l') { await look(at('rowan'), 9); await page.waitForTimeout(1500); await shot('rowan-' + sn, CL); } }
    // sledding
    console.log(nm, 'slopes:', await g(() => window.__game.slopes()));
    { let n = 0; for (let q = 0; q < 6 && n < 2; q++) { n += await g(() => window.__game.sledNow()); await g(() => window.__game.kidSim(6)); } console.log(nm, 'sent to sled:', n);
      let sl = null; for (let q = 0; q < 10; q++) { await g(() => window.__game.kidSim(4)); await page.waitForTimeout(800); sl = await g(() => window.__game.sleds); if (sl.runs >= 2) break; } console.log(nm, 'sleds:', JSON.stringify(sl));
      const p = await g(() => window.__game.sledXY()); if (p) { await look(p, 9); await page.waitForTimeout(2500); console.log(nm, 'sleds later:', JSON.stringify(await g(() => window.__game.sleds))); if (nm === 'l') await shot('sled', CL); } }
    // the notebook in the journal
    await hide(); await page.click('#taskBtn', { force: true }); await page.waitForTimeout(500);
    console.log(nm, 'journal row:', await g(() => { const r = document.getElementById('jObs'); return r ? r.textContent : null; }));
    await page.click('#jObsBtn', { force: true }); await page.waitForTimeout(500);
    console.log(nm, 'notebook:', JSON.stringify(await g(() => { const L = document.getElementById('obsList'), c = document.querySelector('#obsSh .card'); return { rows: L.querySelectorAll('.goal').length, seen: L.querySelectorAll('.goal:not(.dim)').length, heads: [...L.querySelectorAll('.lh')].map(e => e.textContent).join(','), sum: document.getElementById('obsSum').textContent.slice(0, 40), overflow: c.scrollWidth - c.clientWidth }; })));
    await shot('notebook');
    await page.click('#obsClose', { force: true }); await page.waitForTimeout(400); console.log(nm, 'back to journal:', await g(() => !document.getElementById('journal').hidden));
    await hide();
    console.log(nm, 'notebook now:', JSON.stringify(await g(() => window.__game.obs)));
    // the building list and the news
    await page.click('[data-mode="build"]', { force: true }); await page.waitForTimeout(700); await page.click('#placeBtn', { force: true }); await page.waitForTimeout(400); await page.click('.ctab[data-tab="d"]'); await page.waitForTimeout(300);
    console.log(nm, 'catalog items', await g(() => document.querySelectorAll('#catList .item').length), 'new badges', await g(() => [...document.querySelectorAll('#catList .nwb')].map(e => e.parentElement.textContent).join(', ')));
    if (nm === 'l') { await page.waitForTimeout(1500); await g(() => { const e = [...document.querySelectorAll('#catList .item')].find(b => b.textContent.includes('Рябина')); if (e) e.scrollIntoView({ block: 'center' }); }); await page.waitForTimeout(400); await shot('cat'); }
    await hide(); await page.click('[data-mode="cam"]', { force: true }).catch(() => {});
    await g(() => { document.getElementById('news').hidden = false; }); console.log(nm, 'news first:', (await g(() => document.querySelector('#news .list .goal span').textContent)).slice(0, 60)); await hide();
    if (nm === 'l') { for (const ty of ['rocker', 'fire', 'rowan']) { console.log(nm, 'wish', ty, ':', await g(t => window.__game.wishNow(t), ty)); } }
    console.log(nm, 'chron:', JSON.stringify((await g(() => window.__game.chron)).slice(-7)));
  }); await pg.close(); }
};
