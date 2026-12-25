// Draws what Shot.cs wrote with the game's own shaders (shaders.py) in headless Chromium, then the interface over it.
// node shot.js DIR SHADERS.json OUT.png [scale=1] [nogui] [near=x,y;x,y: names what is drawn there]
const fs = require('fs'), http = require('http'), path = require('path'), { chromium } = require('playwright');
const [dir, shaders, out, ...rest] = process.argv.slice(2), opt = k => (rest.find(a => a.startsWith(k + '=')) || '').split('=')[1];
(async () => {
  const J = JSON.parse(fs.readFileSync(dir + '/shot.json')), files = J.texs.map(t => t.file);
  const srv = http.createServer((q, r) => { const u = q.url.slice(1); const f = u === 'page' ? path.join(__dirname, 'shot.html') : u === 'draw.js' ? path.join(__dirname, 'draw.js') : u === 'json' ? dir + '/shot.json' : u === 'bin' ? dir + '/shot.bin' : u === 'sh' ? shaders : u.startsWith('font/') ? J.fonts[u.slice(5)] : u.startsWith('tex') ? files[+u.slice(3)] : null; if (!f || !fs.existsSync(f)) { r.writeHead(404); return r.end(); } r.writeHead(200, { 'content-type': u === 'page' ? 'text/html' : u === 'draw.js' ? 'text/javascript' : 'application/octet-stream' }); fs.createReadStream(f).pipe(r); }).listen(0, '127.0.0.1');
  await new Promise(r => srv.on('listening', r)); const b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist'] });
  const p = await b.newPage({ viewport: { width: 800, height: 400 } }); p.on('console', m => console.log(m.text())); p.on('pageerror', e => console.log('page: ' + e.message));
  await p.goto('http://127.0.0.1:' + srv.address().port + '/page'); const d = await p.evaluate(([s, g, n]) => window.draw(s, g, n), [+(opt('scale') || 1), !rest.includes('nogui'), (opt('near') || '').split(';').filter(x => x).map(x => x.split(',').map(Number))]);
  fs.writeFileSync(out, Buffer.from(d.split(',')[1], 'base64')); await b.close(); srv.close();
})().catch(e => { console.error(e); process.exit(1); });
