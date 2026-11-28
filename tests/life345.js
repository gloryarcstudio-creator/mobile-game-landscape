// v345: the map grows south (70x100): «Дальняя земля» (land 5) and «Птичий остров» (land 6) under clouds, voyages 5 and 6;
// a real v344 save (70x74) loads with the new rows added; the shadow box follows the camera south
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life345', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const cam = (tx, tz, dist, pitch, yaw) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, [tx, tz, dist, pitch, yaw || 0]);
    // 1. a real save of v344 loads: the old town, the open lands, the new rows from the generator
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8'), s0 = JSON.parse(save);
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const A = await g(() => { const G = window.__game; return JSON.stringify({ L: G.lands345, b: G.buildings.map(b => b.t).join(','), h: G.h.length }); });
    console.log('OLD SAVE', A); const a = JSON.parse(A);
    const sameB = a.b === s0.b.map(x => x.t).join(','), ok1 = a.h === 7000 && sameB && a.L.open.join('') === '100100' && a.L.hid5 === 1 && a.L.hid6 === 1 && a.L.cells[0] > 500 && a.L.cells[1] > 100;
    console.log('old save loads', ok1 ? 'OK' : 'FAIL', 'same buildings', sameB);
    const rows = await g(() => { const G = window.__game, h = G.h; let same = 0; return h.length; });
    await cam(32, 84, 62, 1.05); await page.waitForTimeout(2500); await hideUI(); await page.screenshot({ path: SP + 'life345-clouds.png' });
    // 2. voyages: after the four old lands the next voyage goes to the far land, then to the bird island
    const B = await g(() => { const G = window.__game; for (const k of [2, 3]) G.revealLand(k, true); const r = { next: G.lands345.next, yard: G.lands345.yard }; G.revealLand(5); r.after = G.lands345.next; r.yard2 = G.lands345.yard; return JSON.stringify(r); });
    console.log('VOYAGES', B); const b = JSON.parse(B); console.log('voyage order', b.next === 5 && b.after === 6 && /из 6/.test(b.yard) ? 'OK' : 'FAIL');
    await page.waitForTimeout(4000); await hideUI();
    await g(() => { document.getElementById('explore73').hidden = true; window.__game && document.getElementById('exploreBtn73') && document.getElementById('exploreBtn73').click(); });
    await page.waitForTimeout(600); const ex = await g(() => Array.from(document.querySelectorAll('#exploreList73 .item b')).map(e => e.textContent).join(' | ')); console.log('EXPLORE', ex);
    await page.screenshot({ path: SP + 'life345-explore.png' }); await hideUI();
    console.log('bridges to 5', await g(() => window.__game.landBridge(5, true)));
    await g(() => window.__game.revealLand(6)); await page.waitForTimeout(3500);
    console.log('bridges to 6', await g(() => window.__game.landBridge(6, true)));
    const xt = await g(() => window.__game.lands345.xt); console.log('clouds lifting (foundXT)', JSON.stringify(xt), xt[5] > 0 && xt[5] < 99 && xt[6] > 0 ? 'OK' : 'FAIL');
    await g(() => window.__game.lift345()); await page.waitForTimeout(500);
    // 3. views: the whole south, the far land's highland and lake, the bird island; the shadow box follows
    await cam(33, 80, 70, 1.15); await page.waitForTimeout(2500); await hideUI(); await page.screenshot({ path: SP + 'life345-south.png' });
    console.log('sunZ south', await g(() => window.__game.lands345.sunZ));
    await cam(16, 87, 30, .78, .3); await page.waitForTimeout(2500); await hideUI(); await page.screenshot({ path: SP + 'life345-far.png' });
    await cam(61.5, 87, 24, .72, -.4); await page.waitForTimeout(2500); await hideUI(); await page.screenshot({ path: SP + 'life345-bird.png' });
    await cam(18, 20, 40, .9); await page.waitForTimeout(2000); console.log('sunZ north', await g(() => window.__game.lands345.sunZ));
    await hideUI(); await page.screenshot({ path: SP + 'life345-home.png' });
    // 4. the new world saves at the new size and loads again
    const C = await g(() => { const G = window.__game; G.save(); const s = JSON.parse(localStorage.getItem('living-landscape-proto-v4')); return JSON.stringify({ h: s.h.length, fx: s.fx }); });
    await page.reload(); await page.waitForTimeout(9000); const D = await g(() => JSON.stringify(window.__game.lands345.open));
    console.log('NEW SAVE', C, 'reloaded open', D, JSON.parse(C).h === 7000 && D === '[1,1,1,1,1,1]' ? 'OK' : 'FAIL');
  }); await pg.close();
};
