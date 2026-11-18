const { chromium } = require('playwright'); const fs = require('fs'), path = require('path');
const SP = require('path').join(__dirname, 'shots') + '/';
(async () => {
  const body = fs.readFileSync(path.join(__dirname, '../prototype/landscape.html'), 'utf8');
  const html = '<!doctype html><html><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover"><style>body{margin:0;font:14px system-ui}[hidden]{display:none!important}</style></head><body>' + body + '</body></html>';
  const three = fs.readFileSync(path.join(__dirname, 'node_modules/three/build/three.min.js'), 'utf8');
  const browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  const ctx = await browser.newContext({ viewport: { width: 844, height: 390 }, deviceScaleFactor: 1, hasTouch: true, isMobile: true });
  const page = await ctx.newPage(); const errs = [];
  page.on('console', m => { if (m.type() === 'error') errs.push(m.text()); }); page.on('pageerror', e => errs.push('PAGEERROR ' + e.message));
  await page.route('**/*', r => { const u = r.request().url(); if (u.startsWith('http://local/')) return r.fulfill({ contentType: 'text/html', body: html }); if (u.includes('three.min.js')) return r.fulfill({ contentType: 'application/javascript', body: three }); return r.abort(); });
  await page.goto('http://local/'); await page.waitForTimeout(1500);
  await page.tap('#helpGo');
  await page.evaluate(() => { const k = 'living-landscape-proto-v4', s = JSON.parse(localStorage.getItem(k)); s.wood = 20; s.stone = 20; s.didEarth = true; s.o.push(14 * 50 + 16, 10, 16 * 50 + 13, 12); localStorage.setItem(k, JSON.stringify(s)); });
  await page.reload(); await page.waitForTimeout(1500);
  console.log('coarse', await page.evaluate(() => matchMedia('(pointer:coarse)').matches));
  await page.evaluate(() => { const g = window.__game; g.cam.tx = 13; g.cam.tz = 15; g.cam.dist = 17; g.applyCam(); }); await page.waitForTimeout(500);
  const P = (x, z) => page.evaluate(([x, z]) => window.__game.project(x, z), [x, z]);
  const st = () => page.evaluate(() => { const g = window.__game; return 'decor ' + JSON.stringify(g.decor()) + ' drag ' + (g.dragD ? (g.dragD.cur % 50) + ',' + Math.floor(g.dragD.cur / 50) + '/' + (g.dragD.why || 'ok') : '-') + ' cam ' + g.cam.tx.toFixed(1) + ',' + g.cam.tz.toFixed(1) + ' | toast: ' + document.getElementById('toast').textContent; });
  await page.tap('[data-mode="build"]'); await page.tap('[data-tool="move"]'); await page.waitForTimeout(200);
  const cdp = await ctx.newCDPSession(page);
  const T = (type, x, y) => cdp.send('Input.dispatchTouchEvent', { type, touchPoints: type === 'touchEnd' ? [] : [{ x, y, id: 1 }] });
  const a = await P(16.5, 14.5), b = await P(15.5, 15.5);
  console.log('before', await st());
  await T('touchStart', a[0], a[1]); await page.waitForTimeout(100); console.log('down', await st());
  for (let k = 1; k <= 10; k++) { await T('touchMove', a[0] + (b[0] - a[0]) * k / 10, a[1] + (b[1] - a[1]) * k / 10 + 30 * Math.min(1, k / 5)); await page.waitForTimeout(60); }
  await page.waitForTimeout(250); console.log('mid (finger 30px below target cell)', await st()); await page.screenshot({ path: SP + 'v12-touch.png' });
  await T('touchEnd'); await page.waitForTimeout(300); console.log('dropped', await st());
  // edge scroll: drag the bench to the right screen edge and hold
  const c = await P(13.5, 16.5); await T('touchStart', c[0], c[1]); await page.waitForTimeout(100);
  for (let k = 1; k <= 10; k++) { await T('touchMove', c[0] + (830 - c[0]) * k / 10, c[1]); await page.waitForTimeout(60); }
  console.log('at edge', await st()); await page.waitForTimeout(2500); console.log('held 2.5s', await st());
  await T('touchMove', 600, 200); await page.waitForTimeout(300); console.log('back inside', await st());
  await T('touchEnd'); await page.waitForTimeout(300); console.log('dropped', await st());
  // two-finger gesture cancels a drag
  const d0 = (await page.evaluate(() => window.__game.decor()))[0]; const e = await P(d0[0] + .5, d0[1] + .5);
  await T('touchStart', e[0], e[1]); await T('touchMove', e[0] + 60, e[1] + 40); await page.waitForTimeout(150); console.log('drag2', await st());
  await cdp.send('Input.dispatchTouchEvent', { type: 'touchStart', touchPoints: [{ x: e[0] + 60, y: e[1] + 40, id: 1 }, { x: 300, y: 150, id: 2 }] }); await page.waitForTimeout(150); console.log('second finger', await st());
  await T('touchEnd'); await page.waitForTimeout(300); console.log('released', await st());
  console.log(errs.length ? errs.slice(0, 5) : 'no errors'); await browser.close();
})();
