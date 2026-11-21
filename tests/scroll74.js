// v74: with html/body touch-action pan-x pan-y, a finger swipe still scrolls a long sheet (the journal) and the tool row
const fs = require('fs');
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  const pg = await run('scroll74', 390, 844, async (page) => {
    await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(7000);
    const g = (f, a) => page.evaluate(f, a); const cdp = await page.context().newCDPSession(page);
    const TP = (type, pts) => cdp.send('Input.dispatchTouchEvent', { type, touchPoints: pts.map(p => ({ x: p[0], y: p[1], id: 1 })) });
    await g(() => { for (const id of ['help', 'news', 'toast']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    await page.tap('#taskBtn'); await page.waitForTimeout(600);
    const sc = () => g(() => { const c = document.querySelector('#journal .card'), l = document.getElementById('jList'); const s = [c, l].find(e => e.scrollHeight > e.clientHeight + 4) || c; return s.scrollTop; });
    const r = await g(() => { const e = document.getElementById('jList').getBoundingClientRect(); return [e.left + e.width / 2, Math.min(innerHeight - 80, e.top + 300)]; });
    const t0 = await sc(); await TP('touchStart', [r]); for (let k = 1; k <= 8; k++) { await TP('touchMove', [[r[0], r[1] - 30 * k]]); await page.waitForTimeout(40); } await TP('touchEnd', []); await page.waitForTimeout(800);
    console.log('journal scrollTop', t0, '->', await sc(), 'page zoom', await g(() => visualViewport.scale));
  }); await pg.close();
};
