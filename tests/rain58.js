// v58: the rain barrel (fills in the rain, a resident waters with a can), the samovar table (two neighbours drink tea, steam),
// the fish rack (a resident hangs fish, they dry and are taken down), grasshoppers, snails after the rain, hopscotch
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { const pg = await run('rain58-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; });
    const look = (p, d) => g(([p, d]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; G.applyCam(); }, [p, d]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = (n, clip) => page.screenshot(clip ? { path: SP + 'r58-' + nm + '-' + n + '.png', clip } : { path: SP + 'r58-' + nm + '-' + n + '.png' });
    const CL = { x: 247, y: 40, width: 350, height: 280 };
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.sim(25); }); await page.waitForTimeout(1500); await hide();
    console.log(nm, 'notebook total:', JSON.stringify((await g(() => window.__game.obs)).total));
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['rainbarrel', 'samovar', 'fishrack']) { for (let r = 2; r <= 9; r++) { const q = G.freeInland(10 + L.length * 2, 14 - L.length, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } } return L; });
    console.log(nm, 'placed:', JSON.stringify(spots)); const at = k => spots.find(q => q[2] === k);
    // rain fills the barrel
    await g(() => window.__game.weather('rain', 999)); await page.waitForTimeout(9000);
    console.log(nm, 'barrel in rain:', JSON.stringify(await g(() => window.__game.barrels)), '| snails:', JSON.stringify(await g(() => window.__game.snails)));
    if (nm === 'l') { await look(at('rainbarrel'), 9); await page.waitForTimeout(1000); await shot('rain', CL); }
    await g(() => window.__game.weather('clear', 999)); await page.waitForTimeout(5000);
    console.log(nm, 'snails after rain:', JSON.stringify(await g(() => window.__game.snails)));
    { const p = await g(() => window.__game.snailXY()); if (p) { await look(p, 9); await page.waitForTimeout(1500); if (nm === 'l') await shot('snails', CL); } }
    // watering, tea and the fish rack
    await g(() => window.__game.barrelFill(.8));
    console.log(nm, 'to the barrel:', await g(() => window.__game.restNow(71, 1)), 'to the tea:', await g(() => window.__game.restNow(72, 2)), 'to the rack:', await g(() => window.__game.restNow(73, 1)));
    { let q = null; for (let k = 0; k < 16; k++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(400); q = await g(() => [window.__game.barrels, window.__game.tea, window.__game.racks]); if (q[0].pouring && q[1].sitters >= 2 && q[2].fish >= 2) break; }
      await page.waitForTimeout(3000); console.log(nm, 'barrel:', JSON.stringify(await g(() => window.__game.barrels)), '| tea:', JSON.stringify(await g(() => window.__game.tea)), '| rack:', JSON.stringify(await g(() => window.__game.racks)), '| toast', await toast());
      if (nm === 'l') { await look(at('rainbarrel'), 9); await page.waitForTimeout(1200); await shot('water', CL); await look(at('samovar'), 9); await page.waitForTimeout(1200); await shot('tea', CL); await look(at('fishrack'), 9); await page.waitForTimeout(800); await shot('rack', CL); } }
    // dried fish are taken down
    { await g(() => window.__game.sim(30)); await g(() => window.__game.rackAge(400)); await page.waitForTimeout(1200); if (nm === 'l') { await look(at('fishrack'), 9); await page.waitForTimeout(800); await shot('dry', CL); }
      console.log(nm, 'to the rack again:', await g(() => window.__game.restNow(73, 1))); let q = null; for (let k = 0; k < 14; k++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(300); q = await g(() => window.__game.racks); if (q.taken) break; } await g(() => window.__game.sim(8)); await page.waitForTimeout(800); console.log(nm, 'rack after:', JSON.stringify(await g(() => window.__game.racks))); }
    // hopscotch
    { let n = 0; for (let k = 0; k < 6 && n < 2; k++) { n += await g(() => window.__game.hopNow()); await g(() => window.__game.kidSim(4)); } console.log(nm, 'kids to hopscotch:', n);
      let q = null; for (let k = 0; k < 14; k++) { await g(() => window.__game.kidSim(3)); await page.waitForTimeout(400); q = await g(() => window.__game.hopscotch); if (q.shown && q.kids) break; } console.log(nm, 'hopscotch:', JSON.stringify(q));
      const p = await g(() => window.__game.hopXY()); if (p) { await look(p, 9); await page.waitForTimeout(1500); if (nm === 'l') await shot('hop', CL); } }
    // grasshoppers in the summer grass near the camera
    { await look(spots[0], 10); await page.waitForTimeout(5000); console.log(nm, 'grasshoppers:', JSON.stringify(await g(() => window.__game.hoppers)));
      const p = await g(() => window.__game.hopperXY()); if (p && nm === 'l') { await look(p, 9); await page.waitForTimeout(600); await shot('grass', CL); }
      await g(() => window.__game.setSeason(2.3)); await page.waitForTimeout(6000); console.log(nm, 'grasshoppers in autumn:', JSON.stringify(await g(() => window.__game.hoppers))); }
    // winter: the barrel water freezes
    { await g(() => window.__game.setSeason(3.4)); await page.waitForTimeout(6000); console.log(nm, 'winter barrel:', JSON.stringify(await g(() => window.__game.barrels)), '| hopscotch', JSON.stringify(await g(() => window.__game.hopscotch)), '| snails', JSON.stringify(await g(() => window.__game.snails)));
      if (nm === 'l') { await look(at('rainbarrel'), 9); await page.waitForTimeout(800); await shot('ice', CL); } await g(() => window.__game.setSeason(1.4)); await page.waitForTimeout(800); }
    if (nm === 'l') { for (const ty of ['rainbarrel', 'samovar', 'fishrack']) console.log(nm, 'wish', ty, ':', await g(t => window.__game.wishNow(t), ty)); }
    // the notebook, the building list and the news
    await hide(); await page.click('#taskBtn', { force: true }); await page.waitForTimeout(500); await page.click('#jObsBtn', { force: true }); await page.waitForTimeout(500);
    console.log(nm, 'notebook:', JSON.stringify(await g(() => { const L = document.getElementById('obsList'), c = document.querySelector('#obsSh .card'); return { rows: L.querySelectorAll('.goal').length, seen: L.querySelectorAll('.goal:not(.dim)').length, overflow: c.scrollWidth - c.clientWidth }; })), JSON.stringify((await g(() => window.__game.obs)).seen));
    await hide();
    await page.click('[data-mode="build"]', { force: true }); await page.waitForTimeout(700); await page.click('#placeBtn', { force: true }); await page.waitForTimeout(400); await page.click('.ctab[data-tab="d"]'); await page.waitForTimeout(300);
    console.log(nm, 'catalog items', await g(() => document.querySelectorAll('#catList .item').length), 'new badges', await g(() => [...document.querySelectorAll('#catList .nwb')].map(e => e.parentElement.textContent).join(', ')));
    if (nm === 'l') { await page.waitForTimeout(1500); await g(() => { const e = [...document.querySelectorAll('#catList .item')].find(b => b.textContent.includes('Бочка для дождя')); if (e) e.scrollIntoView({ block: 'center' }); }); await page.waitForTimeout(400); await shot('cat'); }
    await hide(); await page.click('[data-mode="cam"]', { force: true }).catch(() => {});
    await g(() => { document.getElementById('news').hidden = false; }); console.log(nm, 'news first:', (await g(() => document.querySelector('#news .list .goal span').textContent)).slice(0, 60)); await hide();
    console.log(nm, 'chron:', JSON.stringify((await g(() => window.__game.chron)).slice(-9)));
  }); await pg.close(); }
};
