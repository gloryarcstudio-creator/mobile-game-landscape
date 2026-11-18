// v48: hammock and picnic table (residents rest there), pinwheels in the wind, puddles after the rain with children jumping, geese flying over, the «новое» badge
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { const pg = await run('rest48-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; });
    const look = (p, d, yaw) => g(([p, d, yaw]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; if (yaw !== undefined) G.cam.yaw = yaw; G.applyCam(); }, [p, d, yaw]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = (n, clip) => page.screenshot(clip ? { path: SP + 'w48-' + nm + '-' + n + '.png', clip } : { path: SP + 'w48-' + nm + '-' + n + '.png' });
    const CL = { x: 247, y: 40, width: 350, height: 280 };
    await hide();
    await g(() => { const G = window.__game; G.setSeason(1.5); G.setEve(0); G.weather('clear', 999); G.windSet(.9, .8); G.sim(25); });
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['hammock', 'picnic', 'pinwheel']) { for (let r = 2; r <= 8; r++) { const q = G.freeInland(10 + L.length * 2, 14, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } } return L; });
    console.log(nm, 'placed:', JSON.stringify(spots));
    const at = k => spots.find(q => q[2] === k);
    // residents rest in the hammock and at the picnic table
    const hm = at('hammock'), pc = at('picnic');
    if (hm) console.log(nm, 'hammock:', await g(p => window.__game.restAt(p[0], p[1]), hm));
    if (pc) { const L = []; for (let q = 0; q < 4; q++) L.push(await g(p => window.__game.restAt(p[0], p[1]), pc)); console.log(nm, 'picnic:', L.join(' | ')); }
    console.log(nm, 'resting there:', JSON.stringify(await g(() => window.__game.rests)));
    if (nm === 'l') { for (const k of ['hammock', 'picnic']) { const p = at(k); if (!p) continue; await look(p, 9); await page.waitForTimeout(1500); await shot(k, CL); } }
    { const L = []; for (let q = 0; q < 4; q++) { await g(() => window.__game.sim(15)); L.push((await g(() => window.__game.rests)).length); } console.log(nm, 'resting there over time (sim):', L.join(' ')); }
    // pinwheel: turns faster in a strong wind
    { const p = at('pinwheel'); if (p) { await look(p, 9); await g(() => window.__game.windSet(.9, .15)); await page.waitForTimeout(300); const a0 = (await g(() => window.__game.pinwheels)).a; await page.waitForTimeout(2000); const a1 = (await g(() => window.__game.pinwheels)).a;
      await g(() => window.__game.windSet(.9, .9)); await page.waitForTimeout(300); const b0 = (await g(() => window.__game.pinwheels)).a; await page.waitForTimeout(2000); const b1 = (await g(() => window.__game.pinwheels)).a;
      console.log(nm, 'pinwheel:', JSON.stringify(await g(() => window.__game.pinwheels)), 'turn in 2 s: calm', (a1 - a0).toFixed(2), 'windy', (b1 - b0).toFixed(2)); if (nm === 'l') await shot('pinwheel', CL); } }
    // rain makes puddles by the houses
    await g(() => { const G = window.__game; G.weather('rain', 999); });
    { let pd = null; for (let q = 0; q < 16; q++) { await page.waitForTimeout(1500); pd = await g(() => window.__game.puddles); if (pd.n && pd.max > .3) break; } console.log(nm, 'rain puddles:', JSON.stringify(pd)); }
    await g(() => { const G = window.__game; G.weather('clear', 999); G.pudNow(); G.kidSim(4); });
    { let pd = null; for (let q = 0; q < 10; q++) { await g(() => window.__game.pudKids()); await g(() => window.__game.kidSim(6)); await page.waitForTimeout(1200); pd = await g(() => window.__game.puddles); if (pd.kids >= 1 && pd.jumps >= 2) break; }
      console.log(nm, 'puddle kids:', JSON.stringify(pd), 'kids:', JSON.stringify((await g(() => window.__game.kids)).map(k => k[2] + '/' + k[3]))); }
    { const where = await g(() => window.__game.pudAtXY()); if (where && nm === 'l') { await look(where, 9); await page.waitForTimeout(1200); await shot('puddles', CL); } }
    // geese over the valley in autumn
    await g(() => { const G = window.__game; G.setSeason(2.5); }); await page.waitForTimeout(800);
    await g(() => window.__game.geeseNow()); await page.waitForTimeout(1500);
    console.log(nm, 'geese:', JSON.stringify(await g(() => window.__game.geese)), 'on screen', JSON.stringify((await g(() => window.__game.geeseScreen()) || []).map(Math.round)), '| toast', await toast());
    await shot('geese');
    await page.waitForTimeout(3000); console.log(nm, 'geese later:', JSON.stringify(await g(() => window.__game.geese)));
    // the building list marks the new decorations
    await hide(); await page.click('[data-mode="build"]', { force: true }); await page.waitForTimeout(200); await page.click('#placeBtn', { force: true }); await page.waitForTimeout(400);
    await page.click('.ctab[data-tab="d"]'); await page.waitForTimeout(300);
    console.log(nm, 'catalog items', await g(() => document.querySelectorAll('#catList .item').length), 'new badges', await g(() => [...document.querySelectorAll('#catList .nwb')].filter(e => e.offsetParent).map(e => e.parentElement.textContent).join(', ')), 'groups', await g(() => [...document.querySelectorAll('#catList .csec:not([hidden]) .lh')].map(e => e.textContent).join(' / ')));
    await g(() => { const e = [...document.querySelectorAll('#catList .item')].find(b => b.textContent.includes('Гамак')); if (e) e.scrollIntoView({ block: 'center' }); }); await page.waitForTimeout(300); await shot('catalog');
    await page.click('#catList .item:has-text("Гамак")'); await page.waitForTimeout(300); console.log(nm, 'picked:', await g(() => document.getElementById('placeBtn').textContent));
    await hide(); await page.click('[data-mode="cam"]', { force: true }).catch(() => {});
    // the news sheet
    await g(() => { document.getElementById('news').hidden = false; }); console.log(nm, 'news first:', (await g(() => document.querySelector('#news .list .goal span').textContent)).slice(0, 60)); await hide();
    if (nm === 'l') { for (const [ty, sn] of [['hammock', 1.5], ['picnic', 1.5]]) { await g(s => window.__game.setSeason(s), sn); await page.waitForTimeout(800); console.log(nm, 'wish', ty, ':', await g(t => window.__game.wishNow(t), ty)); } }
    console.log(nm, 'chron:', JSON.stringify((await g(() => window.__game.chron)).slice(-6)));
  }); await pg.close(); }
};
