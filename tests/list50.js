// v50: pictures in the building list, autumn leaf piles with children, ducklings in spring, ice fishing in winter
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { const pg = await run('list50-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; });
    const look = (p, d) => g(([p, d]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; G.applyCam(); }, [p, d]);
    const shot = (n, clip) => page.screenshot(clip ? { path: SP + 'w50-' + nm + '-' + n + '.png', clip } : { path: SP + 'w50-' + nm + '-' + n + '.png' });
    const CL = { x: 247, y: 40, width: 350, height: 280 };
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.5); G.setEve(0); G.weather('clear', 999); G.sim(25); }); await page.waitForTimeout(1500); await hide();
    // the building list with pictures
    await page.click('[data-mode="build"]', { force: true }); await page.waitForTimeout(700); await page.click('#placeBtn', { force: true });
    const t0 = Date.now(); let th = null; for (let q = 0; q < 40; q++) { await page.waitForTimeout(250); th = await g(() => window.__game.thumbs); if (!th.queue && !th.live) break; }
    const pics = () => g(() => { const L = [...document.querySelectorAll('#catList .item')]; return { items: L.length, withPic: L.filter(b => { const i = b.querySelector('img.th'); return i && i.src.startsWith('data:image/png'); }).length, hidden: L.filter(b => { const i = b.querySelector('img.th'); return i && i.style.visibility === 'hidden'; }).map(b => b.children[0].textContent) }; });
    console.log(nm, 'thumbnails:', JSON.stringify(th), 'in', Date.now() - t0, 'ms |', JSON.stringify(await pics()));
    await shot('cat-b');
    await page.click('.ctab[data-tab="d"]'); await page.waitForTimeout(500); console.log(nm, 'decor tab:', JSON.stringify(await pics()), '| thumbs', JSON.stringify(await g(() => window.__game.thumbs)));
    await shot('cat-d');
    { const sz = await g(() => { const i = document.querySelector('#catList .csec:not([hidden]) img.th'), r = i.getBoundingClientRect(), b = i.parentElement.getBoundingClientRect(); return [Math.round(r.width), Math.round(r.height), Math.round(b.width), Math.round(b.height), Math.round(i.parentElement.scrollWidth - i.parentElement.clientWidth)]; }); console.log(nm, 'picture size / item size / overflow:', JSON.stringify(sz)); }
    await page.click('#catList .item:has-text("Домик на дереве")'); await page.waitForTimeout(300); console.log(nm, 'picked:', await g(() => document.getElementById('placeBtn').textContent));
    await page.click('#placeBtn', { force: true }); await page.waitForTimeout(400); console.log(nm, 'reopened, pictures at once:', JSON.stringify(await pics()));
    await hide(); await page.click('[data-mode="cam"]', { force: true }).catch(() => {});
    // autumn: leaf piles and children jumping into them
    await g(() => { const G = window.__game; G.setSeason(2.5); G.setEve(0); G.weather('clear', 999); G.sim(25); }); await page.waitForTimeout(1500);
    console.log(nm, 'piles made:', await g(() => window.__game.pileNow(3)));
    { let pl = null; for (let q = 0; q < 10; q++) { await g(() => window.__game.leafKids()); await g(() => window.__game.kidSim(6)); await page.waitForTimeout(1000); pl = await g(() => window.__game.piles); if (pl.kids >= 1 && pl.jumps >= 2) break; } console.log(nm, 'leaf piles:', JSON.stringify(pl)); }
    { const p = await g(() => window.__game.pileXY()); if (p && nm === 'l') { await look(p, 9); await page.waitForTimeout(1300); await shot('leaves', CL); } }
    // spring: ducklings behind the duck
    await g(() => window.__game.setSeason(0.5)); { let d = null; for (let q = 0; q < 16; q++) { await page.waitForTimeout(1200); d = await g(() => window.__game.ducklings); if (d.k > .9) break; } console.log(nm, 'ducklings:', JSON.stringify(d)); }
    { const p = await g(() => window.__game.duckXY()); if (p && nm === 'l') { await look(p, 9); await page.waitForTimeout(1500); await shot('ducklings', CL); } }
    // winter: ice fishing on a pond dug for the test
    console.log(nm, 'pond:', await g(() => window.__game.digTestPond()));
    await g(() => window.__game.setSeason(3.5)); await page.waitForTimeout(5000);
    { let n = 0; for (let q = 0; q < 8 && !n; q++) { await g(() => window.__game.sim(6)); n = await g(() => window.__game.iceFishNow()); if (!n) await page.waitForTimeout(1500); } console.log(nm, 'ice fishers sent:', n, JSON.stringify(await g(() => window.__game.water)));
      let f = null; for (let q = 0; q < 12; q++) { await page.waitForTimeout(1500); f = await g(() => window.__game.iceFish); if (f.some(x => x.startsWith('рыбачит'))) break; } console.log(nm, 'ice fishing:', JSON.stringify(f));
      const p = await g(() => window.__game.iceFishXY()); if (p) { await look(p, 9); await page.waitForTimeout(6000); console.log(nm, 'ice fishing later:', JSON.stringify(await g(() => window.__game.iceFish))); if (nm === 'l') await shot('icefish', CL); } }
    await g(() => { document.getElementById('news').hidden = false; }); console.log(nm, 'news first:', (await g(() => document.querySelector('#news .list .goal span').textContent)).slice(0, 50)); await hide();
    console.log(nm, 'chron:', JSON.stringify((await g(() => window.__game.chron)).slice(-6)));
  }); await pg.close(); }
};
