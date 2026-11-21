// v74: a two-finger pinch whose first finger is on the earth tool row (and one on the confirm bar) must not zoom the page
module.exports = async (run) => {
  const pg = await run('zoom74', 667, 375, async (page) => {
    await page.evaluate(() => { localStorage.setItem('living-landscape-proto-v3-seen', '1'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); }); await page.reload(); await page.waitForTimeout(5000);
    const g = (f, a) => page.evaluate(f, a); const cdp = await page.context().newCDPSession(page);
    const TP = (type, pts) => cdp.send('Input.dispatchTouchEvent', { type, touchPoints: pts.map(p => ({ x: p[0], y: p[1], id: p[2] })) });
    await g(() => { for (const id of ['help', 'news']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    await page.tap('[data-mode="earth"]'); await page.waitForTimeout(500);
    const mid = s => g(s => { const e = document.querySelector(s).getBoundingClientRect(); return [e.left + e.width / 2, e.top + e.height / 2]; }, s);
    for (const [sel, sel2] of [['#toolsEarth', null], ['#modes', null], ['.top', null], ['#toolsEarth', '.top'], ['#modes', '#hint']]) {
      if (await g(() => visualViewport.scale > 1.01)) { console.log('  zoomed, reloading'); await page.reload(); await page.waitForTimeout(5000); await g(() => { for (const id of ['help', 'news']) { const e = document.getElementById(id); if (e) e.hidden = true; } }); await page.tap('[data-mode="earth"]'); await page.waitForTimeout(500); }
      const r = await mid(sel), v = sel2 ? await mid(sel2) : await g(() => [innerWidth / 2, innerHeight * .45]);
      await TP('touchStart', [[r[0], r[1], 1], [v[0], v[1], 2]]); for (let k = 1; k <= 6; k++) { await TP('touchMove', [[r[0] - 5 * k, r[1] + 6 * k, 1], [v[0] + 8 * k, v[1] - 12 * k, 2]]); await page.waitForTimeout(80); } await TP('touchEnd', []); await page.waitForTimeout(400);
      console.log(process.env.LL_HTML || 'landscape.html', 'pinch from', sel, 'and', sel2 || 'the map', 'page zoom', await g(() => visualViewport.scale.toFixed(2)));
    }
    // the case seen in world74: a stroke shows the confirm bar, one finger lands on its note, moves, then a second finger joins on the bar
    await page.tap('[data-tool="raise"]').catch(() => {}); const c0 = await g(() => [innerWidth / 2, innerHeight * .4]);
    await TP('touchStart', [[c0[0], c0[1], 1]]); for (let k = 1; k <= 3; k++) { await TP('touchMove', [[c0[0] + 25 * k, c0[1], 1]]); await page.waitForTimeout(90); } await TP('touchEnd', []); await page.waitForTimeout(400);
    console.log('  confirm bar shown', await g(() => !document.getElementById('confirm').hidden), await g(() => document.getElementById('note').textContent));
    const n = await mid('#note'), cb = await g(() => { const e = document.getElementById('confirm').getBoundingClientRect(); return [e.right - 30, e.top + 10]; });
    await TP('touchStart', [[n[0], n[1], 1]]); await TP('touchMove', [[n[0] + 4, n[1] + 3, 1]]); await page.waitForTimeout(90);
    await TP('touchStart', [[n[0] + 4, n[1] + 3, 1], [cb[0], cb[1], 2]]); await page.waitForTimeout(200);
    for (let k = 1; k <= 6; k++) { await TP('touchMove', [[n[0] - 6 * k, n[1] + 10 * k, 1], [cb[0] + 14 * k, cb[1] - 4 * k, 2]]); await page.waitForTimeout(80); } await TP('touchEnd', []); await page.waitForTimeout(400);
    console.log(process.env.LL_HTML || 'landscape.html', 'pinch on the confirm bar page zoom', await g(() => visualViewport.scale.toFixed(2)));
  }); await pg.close();
};
