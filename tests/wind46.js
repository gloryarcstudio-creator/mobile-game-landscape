// v46: the wind, kites, umbrellas, the dog, pigeons, sunflowers, the turning vane, the building list with two tabs
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { const pg = await run('wind46-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; });
    const look = (p, d, yaw) => g(([p, d, yaw]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; if (yaw !== undefined) G.cam.yaw = yaw; G.applyCam(); }, [p, d, yaw]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    await hide();
    await g(() => { const G = window.__game; G.setSeason(1.5); G.setEve(0); G.weather('clear', 999); G.windSet(.9, .8); G.sim(6); });
    // new decorations near the hall and the houses with children
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['doghouse', 'dovecote', 'sunflowers', 'vane']) { for (let r = 2; r <= 8; r++) { const q = G.freeInland(9, 14, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } } return L; });
    console.log(nm, 'placed:', JSON.stringify(spots));
    // kites: children go to open meadows on a windy summer day
    await g(() => { const G = window.__game; G.sim(25); G.kidSim(10); G.windSet(.9, .8); });
    console.log(nm, 'kids before kites:', JSON.stringify((await g(() => window.__game.kids)).map(k => k[2] + '/' + k[3])), await g(() => window.__game.festInfo));
    let ks = 0; for (let q = 0; q < 8 && ks < 2; q++) { await g(() => { const G = window.__game; G.kitesNow(); G.kidSim(8); }); ks = (await g(() => window.__game.kites)).length; }
    await page.waitForTimeout(1500); await g(() => window.__game.kitesUp()); await page.waitForTimeout(800);
    console.log(nm, 'kites:', JSON.stringify(await g(() => window.__game.kites)), 'kids:', JSON.stringify((await g(() => window.__game.kids)).map(k => k[2] + '/' + k[3])));
    const ka = await g(() => window.__game.kiteAt());
    if (ka) { await look(ka, nm === 'p' ? 14 : 12); await page.waitForTimeout(1500); await page.screenshot({ path: SP + 'w46-' + nm + '-kite.png' }); }
    console.log(nm, 'wind:', JSON.stringify(await g(() => window.__game.wind)), 'vanes', await g(() => window.__game.vanes));
    // the dog: let it settle, then tap it
    await g(() => { const G = window.__game; G.kidsPlay(); G.kidSim(6); }); await page.waitForTimeout(3000);
    console.log(nm, 'dogs:', JSON.stringify(await g(() => window.__game.dogs)));
    const dog = spots.find(p => p[2] === 'doghouse');
    if (dog) { await look(dog, 9); await page.waitForTimeout(1500); const ds = await g(() => window.__game.dogScreen()); if (ds[0]) { await page.mouse.click(ds[0][0], ds[0][1]); await page.waitForTimeout(400); console.log(nm, 'tap dog:', await toast()); }
      if (nm === 'l') await page.screenshot({ path: SP + 'w46-l-dog.png', clip: { x: 247, y: 70, width: 350, height: 250 } }); }
    // pigeons and sunflowers
    console.log(nm, 'pigeons:', await g(() => window.__game.pigeons));
    if (nm === 'l') for (const k of ['dovecote', 'sunflowers', 'vane']) { const p = spots.find(q => q[2] === k); if (!p) continue; await look(p, 9); await page.waitForTimeout(1500); await page.screenshot({ path: SP + 'w46-l-' + k + '.png', clip: { x: 247, y: 40, width: 350, height: 280 } }); }
    const sf = []; for (const sn of [0.5, 1.5, 2.5, 3.5]) { await g(v => window.__game.setSeason(v), sn); await page.waitForTimeout(600); sf.push(sn + ': ' + await g(() => window.__game.sunflowers)); }
    console.log(nm, 'sunflowers by season:', sf.join(' | '));
    if (nm === 'l') { await g(() => window.__game.setSeason(2.5)); const p = spots.find(q => q[2] === 'sunflowers'); if (p) { await look(p, 9); await page.waitForTimeout(1200); await page.screenshot({ path: SP + 'w46-l-sunflowers-autumn.png', clip: { x: 247, y: 40, width: 350, height: 280 } }); } }
    // rain: umbrellas
    await g(() => { const G = window.__game; G.setSeason(1.5); G.setWeather('rain'); });
    let um = 0; for (let q = 0; q < 14 && um < 3; q++) { await page.waitForTimeout(1500); um = await g(() => window.__game.umbrellas); }
    console.log(nm, 'rain:', await g(() => window.__game.weatherNow), 'umbrellas', um);
    if (um) { await look([12, 14], nm === 'p' ? 13 : 10); await page.waitForTimeout(1200); await page.screenshot({ path: SP + 'w46-' + nm + '-rain.png' }); }
    await g(() => { const G = window.__game; G.weather('clear', 999); });
    // the building list: two tabs
    await hide(); await page.click('[data-mode="build"]', { force: true }); await page.waitForTimeout(200); await page.click('#placeBtn', { force: true }); await page.waitForTimeout(400);
    const vis = () => g(() => [...document.querySelectorAll('#catList .item')].filter(b => b.offsetParent).length);
    console.log(nm, 'catalog: all', await g(() => document.querySelectorAll('#catList .item').length), 'visible', await vis(), 'tabs', await g(() => [...document.querySelectorAll('.ctab')].map(b => b.textContent + ':' + b.getAttribute('aria-selected')).join(' ')));
    await page.screenshot({ path: SP + 'w46-' + nm + '-cat-b.png' });
    await page.click('.ctab[data-tab="d"]'); await page.waitForTimeout(300);
    console.log(nm, 'decor tab visible', await vis(), 'groups', await g(() => [...document.querySelectorAll('#catList .csec:not([hidden]) .lh')].map(e => e.textContent).join(' / ')));
    await page.screenshot({ path: SP + 'w46-' + nm + '-cat-d.png' });
    await page.click('#catList .item:has-text("Собачья будка")'); await page.waitForTimeout(300);
    console.log(nm, 'picked:', await g(() => document.getElementById('placeBtn').textContent));
    await page.click('#placeBtn', { force: true }); await page.waitForTimeout(300);
    console.log(nm, 'reopened on tab:', await g(() => document.querySelector('.ctab[aria-selected="true"]').textContent));
    await hide(); await page.click('[data-mode="cam"]', { force: true }).catch(() => {});
    if (nm === 'l') for (const ty of ['dog', 'sunflower', 'decor']) console.log(nm, 'wish', ty, ':', await g(t => { window.__game.setSeason(0.5); return window.__game.wishNow(t); }, ty));
    console.log(nm, 'chron:', JSON.stringify((await g(() => window.__game.chron)).slice(-6)));
  }); await pg.close(); }
};
