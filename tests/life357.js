// v357: the spring at the source of the mountain brook
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life357', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    // aim the camera at a raised point (applyCam always looks at y=1.2)
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const A0 = await g(() => window.__game.rdn357); console.log('closed land', !A0.vis && A0.stones === 0 ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    const A = await g(() => window.__game.rdn357); console.log('SPRING', JSON.stringify(A));
    const d = Math.hypot(A.C[0] - A.src[0], A.C[1] - A.src[2]);
    console.log('spring', A.vis && A.stones === 10 && d < .2 && Math.abs(A.y - A.ground) < .08 ? 'OK' : 'FAIL', d.toFixed(3), (A.y - A.ground).toFixed(3));
    await aim(A.C[0], A.y, A.C[1], 9, .7, .8); await page.waitForTimeout(2500); await hideUI();
    const B = await g(() => window.__game.rdn357); console.log('bubbles and chron', B.bub > 0 && B.chron ? 'OK' : 'FAIL', B.bub, B.chron);
    await page.screenshot({ path: SP + 'life357-spring.png' });
    await aim(A.C[0], A.y, A.C[1], 9, .55, A.yaw + 2.2); await page.waitForTimeout(1500); await hideUI(); await page.screenshot({ path: SP + 'life357-spring2.png' });
    await aim(A.C[0], A.y, A.C[1], 16, .75, A.yaw + .6); await page.waitForTimeout(1500); await hideUI(); await page.screenshot({ path: SP + 'life357-wide.png' });
    // the brook is rebuilt after an edit: the spring stays at its source
    const Bk = await g(() => window.__game.brk353); const c = Bk.cells[Math.floor(Bk.n / 2)];
    await g(a => window.__game.brkRaise(a[0], a[1], 4), c); await page.waitForTimeout(14000);
    const C = await g(() => window.__game.rdn357), B2 = await g(() => window.__game.brk353);
    console.log('after rebuild', C.vis && B2.builds > Bk.builds && Math.hypot(C.C[0] - C.src[0], C.C[1] - C.src[2]) < .2 ? 'OK' : 'FAIL', JSON.stringify(C.C));
    console.log('help count', await g(() => document.body.innerHTML.includes('403 записи')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
