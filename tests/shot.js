// Local check harness: serves the page inside the publish skeleton, maps the CDN script to the local copy.
const { chromium } = require('playwright');
const fs = require('fs');
const FONTS = process.env.FONTS || require('path').join(__dirname, 'fonts'); // optional local copy of the Google Fonts css and woff2 files (v410)
const path = require('path');
const out = process.argv[2] || process.env.SHOTS || path.join(__dirname, 'shots');
const scenario = process.argv[3] || 'look';
fs.mkdirSync(out, { recursive: true });
(async () => {
  const body = fs.readFileSync(path.join(__dirname, process.env.LL_HTML || '../prototype/landscape.html'), 'utf8');
  const html = '<!doctype html><html><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover"><style>body{margin:0;font:14px system-ui}[hidden]{display:none!important}</style></head><body>' + body + '</body></html>';
  const three = fs.readFileSync(path.join(__dirname, 'node_modules/three/build/three.min.js'), 'utf8');
  const browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  const run = async (name, w, h, fn) => {
    const page = await browser.newPage({ viewport: { width: w, height: h }, deviceScaleFactor: +(process.env.DPR || 1), ...(process.env.TOUCH ? { hasTouch: true, isMobile: true } : {}) });
    const errs = [];
    // since v265 a reloaded tab resumes its own last town from sessionStorage: clear it so a test's save is the one that loads
    const reload0 = page.reload.bind(page); page.reload = async (...a) => { await page.evaluate(() => { try { sessionStorage.clear(); } catch (e) {} window.addEventListener('visibilitychange', e => e.stopImmediatePropagation(), true); }).catch(() => {}); return reload0(...a); }; // and no save on the way out: it would overwrite the save the test just put in
    page.on('console', m => { if (m.type() === 'error') errs.push(m.text()); });
    page.on('pageerror', e => errs.push('PAGEERROR ' + e.message));
    await page.route('**/*', r => {
      const u = r.request().url();
      if (u.startsWith('http://local/')) return r.fulfill({ contentType: 'text/html', body: html });
      if (u.includes('three.min.js')) return r.fulfill({ contentType: 'application/javascript', body: three });
      if (u.startsWith('https://fonts.googleapis.com/')) return r.fulfill({ contentType: 'text/css', body: fs.existsSync(FONTS + '/g.css') ? fs.readFileSync(FONTS + '/g.css', 'utf8') : '' });
      if (u.startsWith('https://fonts.gstatic.com/') && fs.existsSync(FONTS + '/' + u.slice(26).replace(/\//g, '_'))) return r.fulfill({ contentType: 'font/woff2', body: fs.readFileSync(FONTS + '/' + u.slice(26).replace(/\//g, '_')) });
      return r.abort();
    });
    await page.goto('http://local/');
    await page.waitForTimeout(1500);
    if (fn) await fn(page);
    await page.screenshot({ path: path.join(out, name + '.png') });
    console.log(name, errs.length ? errs.slice(0, 5) : 'no errors');
    return page;
  };
  if (scenario === 'look') {
    await run('land-help', 844, 390);
    const p = await run('land', 844, 390, async page => { await page.click('#helpGo'); await page.waitForTimeout(400); });
    console.log(await p.evaluate(() => window.__game.ascii()));
    await run('port', 390, 844, async page => { await page.click('#helpGo'); await page.waitForTimeout(400); });
    await run('desk', 1280, 800, async page => { await page.click('#helpGo'); await page.evaluate(() => { const g = window.__game; g.cam.dist = 50; g.cam.tx = 18; g.cam.tz = 12; g.applyCam(); }); await page.waitForTimeout(400); });
  } else {
    await require('./' + scenario)(run);
  }
  await browser.close();
})();
