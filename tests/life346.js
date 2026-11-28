// v346: the seabird colony on the Bird Island: ledges, take-offs, circles over the sea, landings, cries; close-ups
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life346', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const cam = (tx, tz, dist, pitch, yaw) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, [tx, tz, dist, pitch, yaw || 0]);
    await g(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    await g(() => { const G = window.__game; for (const k of [1, 4, 2, 3, 5]) G.revealLand(k, true); });
    console.log('closed island', await g(() => JSON.stringify(window.__game.bcl346)));
    await g(() => { const G = window.__game; G.revealLand(6, true); G.lift345(); });
    await cam(61.4, 87, 30, .9); await page.waitForTimeout(500);
    const a = await g(() => { const G = window.__game; G.bclSim(12); const r1 = G.bcl346; let fs = 0; for (let q = 0; q < 15; q++) { G.bclSim(10); fs += G.bcl346.fly; } const r2 = G.bcl346; r2.flyAvg = +(fs / 15 / r2.n).toFixed(2); return JSON.stringify([r1, r2]); });
    console.log('SIM', a); const [r1, r2] = JSON.parse(a);
    console.log('colony', r1.k > .9 && r1.spots >= 12 && r1.n === r1.spots ? 'OK' : 'FAIL', '| flights', r2.flights >= 8 && r2.landings >= 5 ? 'OK' : 'FAIL', '| clearance', r2.clr > .25 && r2.clr2 > -.02 ? 'OK' : 'FAIL', '| cries', r2.cries > 0 ? 'OK' : 'FAIL', '| share flying', r2.flyAvg, r2.flyAvg > .15 && r2.flyAvg < .55 ? 'OK' : 'FAIL');
    // away from the island the colony fades and hides
    await cam(18, 20, 40, .9); const off = await g(() => { const G = window.__game; G.bclSim(20); return JSON.stringify(G.bcl346); }); console.log('away', off, JSON.parse(off).n === 0 ? 'OK' : 'FAIL');
    await cam(61.4, 87, 30, .9); await g(() => window.__game.bclSim(14));
    await cam(61.6, 87.4, 22, .62, .5); await page.waitForTimeout(2500); await hideUI(); await page.screenshot({ path: SP + 'life346-island.png' });
    const sp = await g(() => { const G = window.__game; return JSON.stringify(G.bcl346); }); console.log('now', sp);
    await cam(62.6, 85.4, 9, .5, 2.6); await page.waitForTimeout(2500); await hideUI(); await page.screenshot({ path: SP + 'life346-ledge.png' });
    await cam(58, 90.5, 10, .45, -.8); await page.waitForTimeout(2500); await hideUI(); await page.screenshot({ path: SP + 'life346-ledge2.png' });
    const st = JSON.parse(sp).sit; if (st.length) { await cam(st[0][0] + .1, st[0][1] + .1, 4.2, .5, .9); await page.waitForTimeout(2500); await hideUI(); await page.screenshot({ path: SP + 'life346-sit.png' }); }
    const nb = await g(() => { const r = window.__game.sightRows ? '' : ''; return document.body.innerHTML.includes('395 записей'); }); console.log('help count', nb ? 'OK' : 'FAIL');
  }); await pg.close();
};
