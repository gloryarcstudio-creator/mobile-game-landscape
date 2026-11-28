// v353: the mountain brook of the Far land: from the highland down to water, never uphill; foam; reroutes after an edit
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life353', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const cam = (tx, tz, dist, pitch, yaw) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, [tx, tz, dist, pitch, yaw || 0]);
    const check = b => { let up = 0, off = 0, jump = 0; b.cells.forEach((c, k) => { if (k && c[2] > b.cells[k - 1][2]) up++; if (k < b.cells.length - 1 && c[3] !== 5) off++; if (k && Math.max(Math.abs(c[0] - b.cells[k - 1][0]), Math.abs(c[1] - b.cells[k - 1][1])) > 1) jump++; }); const last = b.cells[b.cells.length - 1]; return { up, off, jump, endWater: last && last[2] <= 1, top: b.cells[0] && b.cells[0][2] }; };
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const A0 = await g(() => JSON.stringify(window.__game.brk353)); console.log('closed land', JSON.parse(A0).vis === false ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(1500);
    const A = JSON.parse(await g(() => JSON.stringify(window.__game.brk353))); const ca = check(A);
    console.log('BROOK', JSON.stringify({ n: A.n, len: A.len, foam: A.foam, top: ca.top, cells: A.cells.map(c => c.slice(0, 3).join(',')).join(' ') }));
    console.log('brook', A.vis && A.n >= 5 && ca.up === 0 && ca.off === 0 && ca.jump === 0 && ca.endWater && ca.top >= 5 && A.foam >= 2 ? 'OK' : 'FAIL', JSON.stringify(ca));
    const f = A.cells[0], m = A.cells[Math.floor(A.n / 2)], e = A.cells[A.n - 1];
    await cam(m[0] + .5, m[1] + .5, 12, .75, .7); await page.waitForTimeout(2500); await hideUI(); await page.screenshot({ path: SP + 'life353-brook.png' });
    await cam(e[0] + .5, e[1] + .5, 9, .5, 1.2); await page.waitForTimeout(2000); await hideUI(); await page.screenshot({ path: SP + 'life353-mouth.png' });
    await cam((f[0] + e[0]) / 2 + .5, (f[1] + e[1]) / 2 + .5, 22, .9, .3); await page.waitForTimeout(2000); await hideUI(); await page.screenshot({ path: SP + 'life353-wide.png' });
    // babble near the brook (counted even without audio)
    await cam(m[0] + .5, m[1] + .5, 9, .75, .7); await page.waitForTimeout(3000); const P = await g(() => window.__game.brk353); console.log('babble', P.plinks > 0 && P.near < 3.5 ? 'OK' : 'FAIL', P.plinks, P.near);
    // raise a cell in the middle of the path: the brook finds another way
    const k = Math.floor(A.n / 2), c = A.cells[k];
    await g(a => window.__game.brkRaise(a[0], a[1], 4), c); await page.waitForTimeout(14000);
    const B = JSON.parse(await g(() => JSON.stringify(window.__game.brk353))); const cb = check(B);
    const avoids = !B.cells.some(x => x[0] === c[0] && x[1] === c[1]);
    console.log('REROUTE', JSON.stringify({ n: B.n, builds: B.builds, raised: c, cells: B.cells.map(c => c.slice(0, 3).join(',')).join(' ') }));
    console.log('reroute', B.builds > A.builds && B.vis && avoids && cb.up === 0 && cb.endWater ? 'OK' : 'FAIL', JSON.stringify(cb));
    await cam(c[0] + .5, c[1] + .5, 12, .75, .7); await page.waitForTimeout(2000); await hideUI(); await page.screenshot({ path: SP + 'life353-reroute.png' });
    console.log('help count', await g(() => document.body.innerHTML.includes('400 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
