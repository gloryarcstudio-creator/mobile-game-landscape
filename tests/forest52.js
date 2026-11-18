// v52: swallows and a heron in summer, the chopping block, squirrels and mushrooms in autumn, a fox with footprints and the bath house in winter, six new notebook entries
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { const pg = await run('forest52-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; });
    const look = (p, d) => g(([p, d]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; G.applyCam(); }, [p, d]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = (n, clip) => page.screenshot(clip ? { path: SP + 'w52-' + nm + '-' + n + '.png', clip } : { path: SP + 'w52-' + nm + '-' + n + '.png' });
    const CL = { x: 247, y: 40, width: 350, height: 280 };
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.5); G.setEve(0); G.weather('clear', 999); G.sim(25); }); await page.waitForTimeout(1500); await hide();
    console.log(nm, 'notebook total:', JSON.stringify((await g(() => window.__game.obs)).total));
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['banya', 'chopblock', 'barrow']) { for (let r = 2; r <= 9; r++) { const q = G.freeInland(10 + L.length * 2, 14 - L.length, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } } return L; });
    console.log(nm, 'placed:', JSON.stringify(spots)); const at = k => spots.find(q => q[2] === k);
    // summer: swallows, the heron, the chopping block, the wheelbarrow
    { let s = null; for (let q = 0; q < 10; q++) { await page.waitForTimeout(1000); s = await g(() => window.__game.swallows); if (s.k > .9) break; } console.log(nm, 'swallows:', JSON.stringify(s)); const p = await g(() => window.__game.swXY()); await look(p, 10); await page.waitForTimeout(1500); if (nm === 'l') await shot('swallows', CL); }
    { let hr = null; for (let q = 0; q < 6; q++) { await g(() => window.__game.heronNow()); await page.waitForTimeout(1200); hr = await g(() => window.__game.heron); if (hr.st !== 'off') break; await look([8 + q * 5, 10], 18); }
      for (let q = 0; q < 10 && hr.st !== 'stand' && hr.st !== 'strike'; q++) { await page.waitForTimeout(1000); hr = await g(() => window.__game.heron); } console.log(nm, 'heron:', JSON.stringify(hr));
      const p = await g(() => window.__game.heronXY()); if (p) { await look(p, 9); await page.waitForTimeout(6000); console.log(nm, 'heron later:', JSON.stringify(await g(() => window.__game.heron))); if (nm === 'l') await shot('heron', CL); } }
    console.log(nm, 'to the block:', await g(() => window.__game.restNow(54, 1)));
    { let c = null; for (let q = 0; q < 10; q++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(400); c = await g(() => window.__game.chops); if (c.chopping) break; } await page.waitForTimeout(3500); console.log(nm, 'chopping:', JSON.stringify(await g(() => window.__game.chops))); }
    if (nm === 'l') { await look(at('chopblock'), 9); await page.waitForTimeout(800); await shot('chop', CL); await look(at('barrow'), 9); await page.waitForTimeout(800); await shot('barrow', CL); console.log(nm, 'wish barrow:', await g(() => window.__game.wishNow('barrow'))); }
    // autumn: squirrels and mushrooms
    await g(() => window.__game.setSeason(2.5)); await page.waitForTimeout(1500);
    { let sq = []; for (let q = 0; q < 8; q++) { await g(() => window.__game.sqNow()); await page.waitForTimeout(1500); sq = await g(() => window.__game.squirrels); if (sq.length >= 2) break; } console.log(nm, 'squirrels:', JSON.stringify(sq));
      const p = await g(() => window.__game.sqXY()); if (p) { await look(p, 9); await page.waitForTimeout(3000); console.log(nm, 'squirrels later:', JSON.stringify(await g(() => window.__game.squirrels))); if (nm === 'l') await shot('squirrel', CL); } }
    console.log(nm, 'mushrooms made:', await g(() => window.__game.mushNow(8))); await page.waitForTimeout(3500);
    { const p = await g(() => window.__game.mushXY()); if (p && nm === 'l') { await look(p, 9); await page.waitForTimeout(800); await shot('mushrooms', CL); } }
    console.log(nm, 'pickers sent:', await g(() => window.__game.mushPick()));
    { let m = null; for (let q = 0; q < 10; q++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(500); m = await g(() => window.__game.mush); if (m.picked >= 1) break; } console.log(nm, 'mushrooms:', JSON.stringify(m)); }
    if (nm === 'l') console.log(nm, 'wish chop:', await g(() => window.__game.wishNow('chop')));
    // winter: the fox and the bath house
    await g(() => window.__game.setSeason(3.5)); await page.waitForTimeout(5000);
    { let f = null; for (let q = 0; q < 8; q++) { await g(() => window.__game.foxNow()); await page.waitForTimeout(1500); f = await g(() => window.__game.fox); if (!f.off) break; await look([6 + q * 5, 6 + (q % 3) * 5], 18); } console.log(nm, 'fox:', JSON.stringify(f));
      const p = await g(() => window.__game.foxXY()); if (p) { await look(p, 10); for (let q = 0; q < 10; q++) { await page.waitForTimeout(1000); const x = await g(() => window.__game.fox); if (x.pounces >= 1 && x.prints >= 8) break; } console.log(nm, 'fox later:', JSON.stringify(await g(() => window.__game.fox))); const p2 = await g(() => window.__game.foxXY()); if (p2) await look(p2, 9); await page.waitForTimeout(700); if (nm === 'l') await shot('fox', CL); } }
    console.log(nm, 'to the bath house:', await g(() => window.__game.restNow(53, 2)));
    { let b = null; for (let q = 0; q < 10; q++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(400); b = await g(() => window.__game.banya); if (b.in >= 1) break; } console.log(nm, 'bath house:', JSON.stringify(b)); await look(at('banya'), 9); await page.waitForTimeout(1500); if (nm === 'l') await shot('banya-smoke', CL);
      console.log(nm, 'rolled:', await g(() => window.__game.banRoll())); await page.waitForTimeout(1500); console.log(nm, 'bath house now:', JSON.stringify(await g(() => window.__game.banya)), '| toast', await toast()); if (nm === 'l') await shot('banya-roll', CL); }
    if (nm === 'l') console.log(nm, 'wish banya:', await g(() => window.__game.wishNow('banya')));
    // the notebook, the building list and the news
    await hide(); await page.click('#taskBtn', { force: true }); await page.waitForTimeout(500); await page.click('#jObsBtn', { force: true }); await page.waitForTimeout(500);
    console.log(nm, 'notebook:', JSON.stringify(await g(() => { const L = document.getElementById('obsList'), c = document.querySelector('#obsSh .card'); return { rows: L.querySelectorAll('.goal').length, seen: L.querySelectorAll('.goal:not(.dim)').length, overflow: c.scrollWidth - c.clientWidth }; })), JSON.stringify((await g(() => window.__game.obs)).seen));
    await hide();
    await page.click('[data-mode="build"]', { force: true }); await page.waitForTimeout(700); await page.click('#placeBtn', { force: true }); await page.waitForTimeout(400); await page.click('.ctab[data-tab="d"]'); await page.waitForTimeout(300);
    console.log(nm, 'catalog items', await g(() => document.querySelectorAll('#catList .item').length), 'new badges', await g(() => [...document.querySelectorAll('#catList .nwb')].map(e => e.parentElement.textContent).join(', ')));
    if (nm === 'l') { await page.waitForTimeout(1500); await g(() => { const e = [...document.querySelectorAll('#catList .item')].find(b => b.textContent.includes('Баня')); if (e) e.scrollIntoView({ block: 'center' }); }); await page.waitForTimeout(400); await shot('cat'); }
    await hide(); await page.click('[data-mode="cam"]', { force: true }).catch(() => {});
    await g(() => { document.getElementById('news').hidden = false; }); console.log(nm, 'news first:', (await g(() => document.querySelector('#news .list .goal span').textContent)).slice(0, 60)); await hide();
    console.log(nm, 'chron:', JSON.stringify((await g(() => window.__game.chron)).slice(-9)));
  }); await pg.close(); }
};
