// v344: boot check in hostile hosts (the project files viewer showed «Не удалось загрузить 3D» although three.js had loaded).
// Modes: 'async' (the three.js tag async and slow, so the game script runs first), 'inject' (a viewer that sets body.innerHTML and
// re-creates every script, which makes external scripts async), 'amd' (a define.amd shim on the page), 'cjs' (module/exports globals).
// Each must boot the game (window.__game) and keep the failure card hidden.
const fs = require('fs'), path = require('path'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const local = fs.existsSync(path.join(__dirname, 'landscape.html')) ? 'landscape.html' : '../prototype/landscape.html';
  const body = fs.readFileSync(path.join(__dirname, process.env.LL_HTML || local), 'utf8');
  const three = fs.readFileSync(path.join(__dirname, 'node_modules/three/build/three.min.js'), 'utf8');
  const head = '<!doctype html><html><head><meta charset="utf-8"><meta name="viewport" content="width=device-width, initial-scale=1"><style>body{margin:0;font:14px system-ui}[hidden]{display:none!important}</style>';
  const TAG = '<script src="https://cdn.jsdelivr.net/npm/three@0.160.0/build/three.min.js"></script>';
  const pages = {
    async: head + '</head><body>' + body.replace(TAG, TAG.replace('<script ', '<script async ')) + '</body></html>',
    inject: head + '</head><body><script>fetch("http://host/body").then(r=>r.text()).then(t=>{ document.body.innerHTML=t; for(const o of [...document.body.querySelectorAll("script")]){ const n=document.createElement("script"); for(const a of o.attributes) n.setAttribute(a.name,a.value); n.textContent=o.textContent; o.replaceWith(n); } });</script></body></html>',
    amd: head + '<script>window.define=function(){}; window.define.amd={};</script></head><body>' + body + '</body></html>',
    cjs: head + '<script>var module={exports:{}}; var exports=module.exports;</script></head><body>' + body + '</body></html>' };
  for (const mode of Object.keys(pages)) {
    const pg = await run('life344-' + mode, 844, 390, async (page) => {
      await page.unroute('**/*');
      await page.route('**/*', async r => { const u = r.request().url();
        if (u === 'http://host/body') return r.fulfill({ contentType: 'text/plain', body });
        if (u.startsWith('http://host/')) return r.fulfill({ contentType: 'text/html', body: pages[mode] });
        if (u.includes('three.min.js')) { if (mode === 'async' || mode === 'inject') await new Promise(q => setTimeout(q, 1500)); return r.fulfill({ contentType: 'application/javascript', body: three }); }
        return r.abort(); });
      await page.goto('http://host/'); await page.waitForTimeout(9000);
      const R = await page.evaluate(() => ({ fail: !!(document.getElementById('fail') && !document.getElementById('fail').hidden), game: !!window.__game, three: !!(window.THREE && window.THREE.WebGLRenderer) }));
      console.log(mode, JSON.stringify(R), R.game && !R.fail ? 'BOOT OK' : 'BOOT FAILED');
      await page.screenshot({ path: SP + 'v344-' + mode + '.png' });
    }); await pg.close(); }
};
