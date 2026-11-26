const { chromium } = require('playwright'); const fs = require('fs'), path = require('path');
(async () => {
  const wrap = f => '<!doctype html><html><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover"><style>body{margin:0;font:14px system-ui}[hidden]{display:none!important}</style></head><body>' + fs.readFileSync(path.join(__dirname, f), 'utf8') + '</body></html>';
  const three = fs.readFileSync(path.join(__dirname, 'node_modules/three/build/three.min.js'), 'utf8');
  const browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  for (const v of [7, 9, 11, 13, 16, 19, 22]) {
    const ctx = await browser.newContext({ viewport: { width: 844, height: 390 } }); const page = await ctx.newPage(); let html = wrap('old-versions/landscape-v' + v + '.html'); const errs = [];
    page.on('console', m => { if (m.type() === 'error' && !/Failed to load resource/.test(m.text())) errs.push(m.text()); }); page.on('pageerror', e => errs.push('PAGEERROR ' + e.message));
    await page.route('**/*', r => { const u = r.request().url(); if (u.startsWith('http://local/')) return r.fulfill({ contentType: 'text/html', body: html }); if (u.includes('three.min.js')) return r.fulfill({ contentType: 'application/javascript', body: three }); return r.abort(); });
    await page.goto('http://local/'); await page.waitForTimeout(1500);
    if (await page.locator('#helpGo').isVisible()) await page.click('#helpGo');
    // play a little in the old version: fast-forward if it can, and use its own helpers when they exist
    const played = await page.evaluate(() => { const g = window.__game; let s = ''; try { if (g.setEarth) g.setEarth(); if (g.build) { ['house', 'lumber', 'gather'].forEach(k => { s += k + ':' + g.build(k) + ' '; }); } if (g.sim) { g.sim(60); s += 'sim60 '; } } catch (e) { s += 'ERR ' + e.message; } return s; });
    await page.waitForTimeout(v < 10 ? 9000 : 4000);
    const old = await page.evaluate(() => { const s = JSON.parse(localStorage.getItem('living-landscape-proto-v4') || 'null'); return s ? 'keys ' + Object.keys(s).join(',') + ' b' + s.b.length + ' pop' + s.pop : 'NO SAVE'; });
    html = wrap('../prototype/landscape.html'); await page.reload(); await page.waitForTimeout(2000);
    const now = await page.evaluate(() => { const g = window.__game; g.sim(20); return 'pop ' + g.pop + ' free ' + g.free + ' b ' + g.buildings.map(b => b.t + (b.done ? '' : '*')).join(',') + ' goal ' + g.goalIdx() + ' deeds ' + g.deeds.join(' ') + ' chip: ' + document.getElementById('taskBtn').textContent + ' help ' + document.getElementById('help').hidden; });
    const news = await page.evaluate(() => { const n = document.getElementById('news'), was = !n.hidden; n.hidden = true; return was; });
    await page.click('#chipFolk'); await page.waitForTimeout(200); const rows = await page.locator('.wrow').count(); await page.click('#wX'); await page.click('#taskBtn'); await page.waitForTimeout(200); if (await page.locator('#jClose').isVisible()) await page.click('#jClose'); // since v265 the task button is «Следующий шаг»
    console.log('v' + v + ' -> now | played: ' + played + '| old save: ' + old + '\n   now: ' + now + ' | work rows ' + rows + ' | news shown ' + news + ' | errors: ' + (errs.length ? errs.slice(0, 3).join(' ; ') : 'none'));
    await ctx.close();
  }
  await browser.close();
})();
