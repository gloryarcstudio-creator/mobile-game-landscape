// v49: seesaw and tree house for children, the postman and mailboxes, the owl at evening, bats on summer evenings, hedgehogs in autumn
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { const pg = await run('eve49-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; });
    const look = (p, d) => g(([p, d]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; G.applyCam(); }, [p, d]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = (n, clip) => page.screenshot(clip ? { path: SP + 'w49-' + nm + '-' + n + '.png', clip } : { path: SP + 'w49-' + nm + '-' + n + '.png' });
    const CL = { x: 247, y: 40, width: 350, height: 280 };
    await hide();
    await g(() => { const G = window.__game; G.setSeason(1.5); G.setEve(0); G.weather('clear', 999); G.sim(25); });
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['seesaw', 'treehouse', 'mailbox', 'mailbox']) { for (let r = 2; r <= 9; r++) { const q = G.freeInland(10 + L.length * 2, 14 - L.length, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } } return L; });
    console.log(nm, 'placed:', JSON.stringify(spots));
    const at = k => spots.find(q => q[2] === k);
    // children on the seesaw and in the tree house
    await g(() => window.__game.kidSim(4));
    for (const k of [47, 48]) { let n = 0; for (let q = 0; q < 6 && n < 2; q++) { n += await g(k => window.__game.playNow(k), k); await g(() => window.__game.kidSim(6)); } }
    for (let q = 0; q < 4; q++) { await g(() => window.__game.kidSim(5)); await page.waitForTimeout(700); }
    console.log(nm, 'seesaw:', JSON.stringify(await g(() => window.__game.seesaws)), '| tree house kid heights', JSON.stringify(await g(() => window.__game.treehouse)), '| kids', JSON.stringify((await g(() => window.__game.kids)).map(k => k[3])));
    if (nm === 'l') { for (const k of ['seesaw', 'treehouse']) { const p = at(k); await look(p, 9); await page.waitForTimeout(1500); await shot(k, CL); } }
    // the postman
    console.log(nm, 'postman:', await g(() => window.__game.postNow()));
    { const L = []; for (let q = 0; q < 12; q++) { await g(() => window.__game.sim(4)); const m = await g(() => window.__game.mail); L.push(m.at + ':' + m.delivered); if (q === 1) console.log(nm, 'postman status:', m.post); if (!m.post) break; } console.log(nm, 'mail route (sim):', L.join(' '), JSON.stringify(await g(() => window.__game.mail)), '| toast', await toast()); }
    if (nm === 'l') { const p = at('mailbox'); await look(p, 9); await page.waitForTimeout(1200); await shot('mailbox', CL); }
    // summer evening: bats over the hall and the owl on a tree
    await g(() => window.__game.setEve(1)); await page.waitForTimeout(3000);
    const bx = await g(() => window.__game.batsXY()); if (bx) await look(bx, 14);
    { let b = null; for (let q = 0; q < 8; q++) { await page.waitForTimeout(1000); b = await g(() => window.__game.bats); if (b.k > .9) break; } console.log(nm, 'bats:', JSON.stringify(b)); if (nm === 'l') await shot('bats'); }
    { let o = null; for (let q = 0; q < 12; q++) { await g(() => window.__game.owlLand()); await page.waitForTimeout(800); o = await g(() => window.__game.owl); if (o.st === 'sit') break; } await g(() => window.__game.owlHoot()); await page.waitForTimeout(600); o = await g(() => window.__game.owl); console.log(nm, 'owl:', JSON.stringify(o));
      const ox = await g(() => window.__game.owlXY()); if (ox && nm === 'l') { await look(ox, 9); await page.waitForTimeout(1200); await shot('owl', CL); } }
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(2500); console.log(nm, 'owl at day:', JSON.stringify(await g(() => window.__game.owl)), '| bats', JSON.stringify(await g(() => window.__game.bats)));
    // autumn: hedgehogs by the bushes
    await g(() => window.__game.setSeason(2.5)); await page.waitForTimeout(1000);
    { let hg = []; for (let q = 0; q < 6; q++) { await g(() => window.__game.hogNow()); await page.waitForTimeout(1200); hg = await g(() => window.__game.hogs); if (hg.length >= 1 && hg.some(x => x.includes('g1.0'))) break; } console.log(nm, 'hedgehogs:', JSON.stringify(hg));
      const hx = await g(() => window.__game.hogXY()); if (hx) { await look(hx, 9); await page.waitForTimeout(3000); console.log(nm, 'hedgehogs later:', JSON.stringify(await g(() => window.__game.hogs))); if (nm === 'l') await shot('hedgehog', CL); } }
    // the building list and the news
    await hide(); await page.click('[data-mode="build"]', { force: true }); await page.waitForTimeout(200); await page.click('#placeBtn', { force: true }); await page.waitForTimeout(400); await page.click('.ctab[data-tab="d"]'); await page.waitForTimeout(300);
    console.log(nm, 'catalog items', await g(() => document.querySelectorAll('#catList .item').length), 'new badges', await g(() => [...document.querySelectorAll('#catList .nwb')].map(e => e.parentElement.textContent).join(', ')));
    await hide(); await page.click('[data-mode="cam"]', { force: true }).catch(() => {});
    await g(() => { document.getElementById('news').hidden = false; }); console.log(nm, 'news first:', (await g(() => document.querySelector('#news .list .goal span').textContent)).slice(0, 50)); await hide();
    if (nm === 'l') { for (const ty of ['kidplay', 'mail']) { console.log(nm, 'wish', ty, ':', await g(t => window.__game.wishNow(t), ty)); } }
    console.log(nm, 'chron:', JSON.stringify((await g(() => window.__game.chron)).slice(-7)));
  }); await pg.close(); }
};
