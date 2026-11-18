// v56: the rabbit hutch and children watching, the goat that grazes, bleats and lies down in the evening, the telescope,
// haymaking on summer meadows, snowdrops in early spring, carollers with a star on winter evenings, six new notebook entries
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { const pg = await run('yard56-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; });
    const look = (p, d) => g(([p, d]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; G.applyCam(); }, [p, d]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = (n, clip) => page.screenshot(clip ? { path: SP + 'w56-' + nm + '-' + n + '.png', clip } : { path: SP + 'w56-' + nm + '-' + n + '.png' });
    const CL = { x: 247, y: 40, width: 350, height: 280 };
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.5); G.setEve(0); G.weather('clear', 999); G.sim(25); }); await page.waitForTimeout(1500); await hide();
    console.log(nm, 'notebook total:', JSON.stringify((await g(() => window.__game.obs)).total));
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['hutch', 'goat', 'telescope']) { for (let r = 2; r <= 9; r++) { const q = G.freeInland(10 + L.length * 2, 14 - L.length, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } } return L; });
    console.log(nm, 'placed:', JSON.stringify(spots)); const at = k => spots.find(q => q[2] === k);
    // summer: rabbits, the goat, haymaking
    await page.waitForTimeout(1500); console.log(nm, 'rabbits:', JSON.stringify(await g(() => window.__game.rabbits)));
    { console.log(nm, 'kids to the rabbits:', await g(() => window.__game.rabKids())); let q = null; for (let k = 0; k < 12; k++) { await g(() => window.__game.kidSim(3)); await page.waitForTimeout(400); q = await g(() => window.__game.rabbits); if (q.kids) break; } console.log(nm, 'rabbits later:', JSON.stringify(q)); if (nm === 'l') { await look(at('hutch'), 9); await page.waitForTimeout(1000); await shot('rabbits', CL); } }
    { await g(() => window.__game.goatBleat()); await look(at('goat'), 9); await page.waitForTimeout(2500); console.log(nm, 'goat:', JSON.stringify(await g(() => window.__game.goats))); if (nm === 'l') await shot('goat', CL); }
    { let n = 0; for (let k = 0; k < 6 && n < 2; k++) { n += await g(() => window.__game.hayNow()); await g(() => window.__game.sim(1)); } console.log(nm, 'sent to mow:', n);
      let q = null; for (let k = 0; k < 14; k++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(600); q = await g(() => window.__game.hay); if (q.mowers && q.rows >= 2) break; } console.log(nm, 'hay:', JSON.stringify(q));
      const p = await g(() => window.__game.hayXY()); if (p) { await look(p, 9); await page.waitForTimeout(1500); console.log(nm, 'hay later:', JSON.stringify(await g(() => window.__game.hay))); if (nm === 'l') await shot('hay', CL); } }
    if (nm === 'l') { for (const ty of ['hutch', 'goat', 'telescope']) console.log(nm, 'wish', ty, ':', await g(t => window.__game.wishNow(t), ty)); }
    // summer evening: the telescope, the goat lies down, rabbits go in
    await g(() => window.__game.setEve(.8)); await page.waitForTimeout(1000); console.log(nm, 'to the telescope:', await g(() => window.__game.restNow(67, 1)));
    { let q = null; for (let k = 0; k < 12; k++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(400); q = await g(() => window.__game.tele); if (q.gazers) break; } await page.waitForTimeout(2500); console.log(nm, 'telescope:', JSON.stringify(await g(() => window.__game.tele)), '| goats', JSON.stringify(await g(() => window.__game.goats)), '| rabbits', JSON.stringify(await g(() => window.__game.rabbits)));
      if (nm === 'l') { await look(at('telescope'), 9); await page.waitForTimeout(800); await shot('telescope', CL); } }
    await g(() => window.__game.setEve(0));
    // early spring: snowdrops
    await g(() => window.__game.setSeason(.04)); await page.waitForTimeout(6000); console.log(nm, 'snowdrops:', JSON.stringify(await g(() => window.__game.snowdrops)));
    { const p = await g(() => window.__game.sdXY()); if (p && nm === 'l') { await look(p, 9); await page.waitForTimeout(800); await shot('snowdrops', CL); } }
    await g(() => window.__game.setSeason(.6)); await page.waitForTimeout(5000); console.log(nm, 'snowdrops later in spring:', JSON.stringify(await g(() => window.__game.snowdrops)));
    // winter evening: carollers
    await g(() => { window.__game.setSeason(3.5); window.__game.setEve(.5); }); await page.waitForTimeout(3000); await g(() => window.__game.carolNow());
    { let q = null; for (let k = 0; k < 12; k++) { await page.waitForTimeout(800); q = await g(() => window.__game.carol); if (q.on && q.k > .8) break; } console.log(nm, 'carol:', JSON.stringify(q), '| toast', await toast());
      const p = await g(() => window.__game.carolXY()); if (p) { await look(p, 9); await page.waitForTimeout(1200); if (nm === 'l') await shot('carol', CL); for (let k = 0; k < 16; k++) { await page.waitForTimeout(1000); q = await g(() => window.__game.carol); if (q.walking) break; } console.log(nm, 'carol later:', JSON.stringify(q)); const p2 = await g(() => window.__game.carolXY()); if (p2 && nm === 'l') { await look(p2, 9); await page.waitForTimeout(800); await shot('carol-walk', CL); } } }
    await g(() => window.__game.setEve(0));
    // the notebook, the building list and the news
    await hide(); await page.click('#taskBtn', { force: true }); await page.waitForTimeout(500); await page.click('#jObsBtn', { force: true }); await page.waitForTimeout(500);
    console.log(nm, 'notebook:', JSON.stringify(await g(() => { const L = document.getElementById('obsList'), c = document.querySelector('#obsSh .card'); return { rows: L.querySelectorAll('.goal').length, seen: L.querySelectorAll('.goal:not(.dim)').length, overflow: c.scrollWidth - c.clientWidth }; })), JSON.stringify((await g(() => window.__game.obs)).seen));
    await hide();
    await page.click('[data-mode="build"]', { force: true }); await page.waitForTimeout(700); await page.click('#placeBtn', { force: true }); await page.waitForTimeout(400); await page.click('.ctab[data-tab="d"]'); await page.waitForTimeout(300);
    console.log(nm, 'catalog items', await g(() => document.querySelectorAll('#catList .item').length), 'new badges', await g(() => [...document.querySelectorAll('#catList .nwb')].map(e => e.parentElement.textContent).join(', ')));
    if (nm === 'l') { await page.waitForTimeout(1500); await g(() => { const e = [...document.querySelectorAll('#catList .item')].find(b => b.textContent.includes('Крольчатник')); if (e) e.scrollIntoView({ block: 'center' }); }); await page.waitForTimeout(400); await shot('cat'); }
    await hide(); await page.click('[data-mode="cam"]', { force: true }).catch(() => {});
    await g(() => { document.getElementById('news').hidden = false; }); console.log(nm, 'news first:', (await g(() => document.querySelector('#news .list .goal span').textContent)).slice(0, 60)); await hide();
    console.log(nm, 'chron:', JSON.stringify((await g(() => window.__game.chron)).slice(-9)));
  }); await pg.close(); }
};
