// Plain-browser boot check (since v520; run: npm run rawboot, or node boot.js FILE plain|cjs|amd|noclassic [ms]): serves the RAW page (no publish skeleton, as a browser opening the file would) and maps the CDN
// three.js files to local copies. Env BOOT_ENV picks a host: plain | cjs (lexical module/exports shim before the page) |
// amd (a locked AMD define) | noclassic (the classic three.min.js tag fails). Prints whether the game booted.
const { chromium } = require('playwright');
const fs = require('fs'), path = require('path');
(async () => {
  const file = process.argv[2], env = process.argv[3] || 'plain', wait = +(process.argv[4] || 12000);
  const body = fs.readFileSync(path.resolve(file), 'utf8');
  const shim = env === 'cjs' ? '<script>const module={exports:{}}; const exports=module.exports;</script>' :
    env === 'amd' ? '<script>(function(){ const d=function(){}; d.amd={}; Object.defineProperty(window,"define",{value:d,writable:false,configurable:false}); })();</script>' : '';
  const html = shim + body;
  const min = fs.readFileSync(path.join(__dirname, 'node_modules/three/build/three.min.js'), 'utf8');
  const mod = fs.readFileSync(path.join(__dirname, 'node_modules/three/build/three.module.js'), 'utf8');
  const browser = await chromium.launch({ args: ['--use-gl=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  const page = await browser.newPage({ viewport: { width: 1280, height: 800 } });
  const log = [];
  page.on('console', m => { if (m.type() === 'error' || m.type() === 'warning') log.push(m.type() + ': ' + m.text().slice(0, 160)); });
  page.on('pageerror', e => log.push('PAGEERROR ' + e.message));
  await page.route('**/*', r => {
    const u = r.request().url();
    if (u.startsWith('http://local/')) return r.fulfill({ contentType: 'text/html', body: html });
    if (u.includes('three.min.js')) return env === 'noclassic' ? r.abort() : r.fulfill({ contentType: 'application/javascript', body: min, headers: { 'Access-Control-Allow-Origin': '*' } });
    if (u.includes('three.module.js')) return r.fulfill({ contentType: 'application/javascript', body: mod, headers: { 'Access-Control-Allow-Origin': '*' } });
    return r.abort();
  });
  const t0 = Date.now(); await page.goto('http://local/');
  let ok = false; for (let q = 0; q < wait / 250 && !ok; q++) { await page.waitForTimeout(250); ok = await page.evaluate(() => !!(window.__game && window.__game.cam)); }
  const t = Date.now() - t0;
  const st = await page.evaluate(() => ({ fail: !document.getElementById('fail').hidden, sheets: [...document.querySelectorAll('.sheet')].filter(e => getComputedStyle(e).display !== 'none').map(e => e.id), three: typeof THREE, src: window.__three344 || null, diag: (document.getElementById('fail').innerText || '').slice(0, 200) }));
  await page.screenshot({ path: (process.env.OUT || require('path').join(__dirname, 'shots')) + '/boot-' + path.basename(file, '.html') + '-' + env + '.png' });
  console.log(path.basename(file), env, ok ? 'BOOTED' : 'NOBOOT', t + 'ms', JSON.stringify(st), log.filter(l => !/deprecated/.test(l)).slice(0, 4).join(' | '));
  await browser.close();
})();
