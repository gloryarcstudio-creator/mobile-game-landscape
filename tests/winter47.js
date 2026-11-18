// v47: fireworks over the fir, snowball fights, birds at the feeder, storks, frogs on lily pads, the decorated little fir, the shorter news sheet
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { const pg = await run('winter47-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; });
    const look = (p, d, yaw) => g(([p, d, yaw]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; if (yaw !== undefined) G.cam.yaw = yaw; G.applyCam(); }, [p, d, yaw]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = (n, clip) => page.screenshot(clip ? { path: SP + 'w47-' + nm + '-' + n + '.png', clip } : { path: SP + 'w47-' + nm + '-' + n + '.png' });
    const CL = { x: 247, y: 40, width: 350, height: 280 };
    await hide();
    await g(() => { const G = window.__game; G.setSeason(3.5); G.setEve(0); G.weather('clear', 999); G.sim(25); });
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['feeder', 'storknest', 'fir']) { for (let r = 2; r <= 8; r++) { const q = G.freeInland(9, 14, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } } return L; });
    console.log(nm, 'placed:', JSON.stringify(spots));
    // winter: snowball fights
    await g(() => { const G = window.__game; G.kidSim(8); });
    let sb = null; for (let q = 0; q < 8; q++) { await g(() => { const G = window.__game; G.snowNow(); G.kidSim(8); }); sb = await g(() => window.__game.sball); if (sb.kids.filter(k => k === 'играет в снежки').length >= 2) break; }
    await page.waitForTimeout(6000); sb = await g(() => window.__game.sball);
    console.log(nm, 'snowballs:', JSON.stringify(sb), 'kids:', JSON.stringify((await g(() => window.__game.kids)).map(k => k[2] + '/' + k[3])));
    const sa = await g(() => window.__game.sballAt());
    if (sa) { await look(sa, 9); await page.waitForTimeout(1200); await shot('snowball', nm === 'l' ? CL : null); }
    // the feeder and the little fir
    console.log(nm, 'feeder birds (winter):', await g(() => window.__game.feeders), '| fir balls', await g(() => window.__game.firs));
    if (nm === 'l') for (const k of ['feeder', 'fir']) { const p = spots.find(q => q[2] === k); if (!p) continue; await look(p, 9); await page.waitForTimeout(1500); await shot(k, CL); }
    // winter evening: fireworks, then a tap on the fir by the hall
    await g(() => window.__game.setEve(1)); await page.waitForTimeout(1500);
    const da = await g(() => window.__game.decAt());
    if (da) { await look(da, nm === 'p' ? 16 : 13); await g(() => window.__game.fwNow(4)); let best = 0; for (let q = 0; q < 8; q++) { await page.waitForTimeout(700); const f = await g(() => window.__game.fw); if (f.live > best) { best = f.live; await shot('fireworks'); } }
      console.log(nm, 'fireworks:', JSON.stringify(await g(() => window.__game.fw)), 'most sparks seen', best);
      await page.waitForTimeout(4000); const ds = await g(() => window.__game.decScreen()); console.log(nm, 'fir on screen at', JSON.stringify(ds && ds.map(Math.round))); if (ds) { await page.mouse.click(ds[0], ds[1]); await page.waitForTimeout(400); console.log(nm, 'tap fir:', await toast(), JSON.stringify(await g(() => window.__game.fw))); } }
    const fp = spots.find(q => q[2] === 'fir'); if (fp && nm === 'l') { await look(fp, 9); await page.waitForTimeout(1200); await shot('fir-evening', CL); }
    await g(() => window.__game.setEve(0));
    // spring: storks on the nest
    await g(() => window.__game.setSeason(0.5)); await page.waitForTimeout(3000);
    console.log(nm, 'storks:', await g(() => window.__game.storks), '| feeder birds (spring)', await g(() => window.__game.feeders), '| toast', await toast());
    { const L = []; for (let q = 0; q < 6; q++) { await g(() => window.__game.kidSim(6)); await page.waitForTimeout(2500); L.push((await g(() => window.__game.storks)) + ' t' + Math.round(await g(() => window.__game.time))); } console.log(nm, 'storks over time:', L.join(' | ')); }
    const sp = spots.find(q => q[2] === 'storknest'); if (sp) { await look(sp, nm === 'p' ? 14 : 12); for (let q = 0; q < 8; q++) { await page.waitForTimeout(1500); if ((await g(() => window.__game.storks)).includes('1 fly')) break; await g(() => window.__game.kidSim(4)); } await shot('storks', nm === 'l' ? CL : null); }
    // summer evening: frogs on the lily pads of a pond dug for the test
    await g(() => { const G = window.__game; G.setSeason(1.5); G.digTestPond(); }); await page.waitForTimeout(2500); await g(() => window.__game.setEve(1));
    let fr = null; for (let q = 0; q < 10; q++) { await page.waitForTimeout(1500); if (q === 3) await g(() => window.__game.frogCroak()); fr = await g(() => window.__game.frogs); if (fr.n && fr.croaks) break; }
    console.log(nm, 'frogs:', JSON.stringify(fr));
    console.log(nm, 'storks in summer:', await g(() => window.__game.storks));
    const fa = await g(() => window.__game.frogAt()); if (fa && nm === 'l') { await g(() => window.__game.setEve(.3)); await look(fa, 9, 2.2); await page.waitForTimeout(1500); await shot('frogs', CL); }
    await g(() => window.__game.setEve(0));
    // the news sheet shows the newest three entries first
    await hide(); await g(() => { document.getElementById('news').hidden = false; });
    const nv = () => g(() => [...document.querySelectorAll('#news .list .goal')].filter(e => !e.hidden).length);
    console.log(nm, 'news visible', await nv(), 'button', await g(() => { const b = document.getElementById('newsMore'); return b ? b.textContent : null; }));
    await shot('news'); await page.click('#newsMore'); await page.waitForTimeout(200); console.log(nm, 'news after the button', await nv());
    await hide();
    if (nm === 'l') { for (const [ty, sn] of [['feeder', 3.5], ['fir', 3.5], ['stork', 0.5]]) { await g(s => window.__game.setSeason(s), sn); await page.waitForTimeout(800); console.log(nm, 'wish', ty, ':', await g(t => window.__game.wishNow(t), ty)); } }
    console.log(nm, 'snowballs at the end:', JSON.stringify(await g(() => window.__game.sball)));
    console.log(nm, 'chron:', JSON.stringify((await g(() => window.__game.chron)).slice(-7)));
  }); await pg.close(); }
};
