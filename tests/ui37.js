// v37: survey of sheets on a developed settlement (latesave.json) at three sizes
const fs = require('fs'), SP = require('path').join(__dirname, 'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  for (const [nm, w, h] of [['s', 667, 375], ['l', 844, 390], ['p', 390, 844]]) { const pg = await run('ui37-' + nm, w, h, async (page) => {
    const O = { force: true, timeout: 15000 };
    await page.evaluate(s => { localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); window.__noSave = 1; }, save);
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); document.addEventListener('visibilitychange', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(3500);
    await page.evaluate(() => { for (const id of ['help', 'news', 'finale']) document.getElementById(id).hidden = true; });
    const info = await page.evaluate(() => { const g = window.__game; return 'pop ' + g.pop + ' buildings ' + g.buildings.length + ' goal ' + g.goalIdx() + ' deeds ' + g.deeds.join(' ') + ' wish ' + (g.wish ? g.wish.ty : '-') + ' chip: ' + document.getElementById('taskBtn').textContent; });
    console.log(nm, info);
    const shot = n => page.screenshot({ path: SP + 'u37-' + nm + '-' + n + '.png' });
    await shot('hud');
    await page.click('#taskBtn', O); await page.waitForTimeout(500); if (!(await page.locator('#journal').isVisible())) { /* since v265 the task button is «Следующий шаг»; the journal opens from the harbour sheet */ await page.evaluate(() => { for (const e of document.querySelectorAll('.sheet')) e.hidden = true; window.__game.openJ(); }); await page.waitForTimeout(500); } await shot('journal');
    const jm = await page.evaluate(() => { const c = document.querySelector('#journal .card'), l = document.getElementById('jList'); const sc = [c, l].find(e => e.scrollHeight > e.clientHeight + 4) || c; return { rows: l.children.length, scrollH: sc.scrollHeight, clientH: sc.clientHeight }; });
    console.log(nm, 'journal rows', jm.rows, 'scroll', jm.scrollH, 'of', jm.clientH, '=', (jm.scrollH / jm.clientH).toFixed(1), 'screens');
    await page.evaluate(() => { const c = document.querySelector('#journal .card'), l = document.getElementById('jList'); const sc = [c, l].find(e => e.scrollHeight > e.clientHeight + 4) || c; sc.scrollTop = sc.scrollHeight; });
    await page.waitForTimeout(300); await shot('journal-end'); await page.click('#jGoals', O).catch(e => console.log('no jGoals button')); await page.waitForTimeout(300); console.log(nm, 'after unfold rows', await page.evaluate(() => document.getElementById('jList').children.length + ' button ' + (document.getElementById('jGoals') || {}).textContent)); await page.click('#jGoals', O).catch(() => {}); await page.click('#jClose', O);
    await page.click('#helpBtn', O); await page.waitForTimeout(400); await shot('help');
    console.log(nm, 'help', await page.evaluate(() => { const c = document.querySelector('#help .card'); return (c.scrollHeight / c.clientHeight).toFixed(1) + ' screens'; })); await page.click('#helpGo', O);
    await page.click('#chipFolk', O).catch(() => {}); await page.waitForTimeout(500); await shot('work');
    console.log(nm, 'work open', await page.evaluate(() => !document.getElementById('work').hidden + ' rows ' + document.getElementById('wList').children.length));
    await page.evaluate(() => { document.getElementById('work').hidden = true; });
    await page.click('[data-mode="build"]', O); await page.waitForTimeout(200); await page.click('#placeBtn', O); await page.waitForTimeout(500); await shot('catalog');
    console.log(nm, 'catalog items', await page.evaluate(() => document.querySelectorAll('#catList .item').length));
  }); await pg.close(); }
};
