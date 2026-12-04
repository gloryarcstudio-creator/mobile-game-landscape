// Copies the standalone prototype page (prototype/index.html, made by tools/make-standalone.py) into www/ for Capacitor.
// three.js comes with the app (node_modules/three, the same 0.160.0 the page loads from jsdelivr), so the game starts
// without the network; the page's own fallbacks to jsdelivr stay as they are.
const fs = require('fs');
const path = require('path');

const root = path.join(__dirname, '..');
const www = path.join(__dirname, 'www');
const CDN = '<script src="https://cdn.jsdelivr.net/npm/three@0.160.0/build/three.min.js"></script>';

fs.rmSync(www, { recursive: true, force: true });
fs.mkdirSync(www, { recursive: true });
let page = fs.readFileSync(path.join(root, 'prototype', 'index.html'), 'utf8');
const at = page.indexOf(CDN);
if (at < 0) { console.error('prepare: the three.js script tag was not found in prototype/index.html'); process.exit(1); }
page = page.slice(0, at) + '<script src="three.min.js"></script>' + page.slice(at + CDN.length);
fs.writeFileSync(path.join(www, 'index.html'), page);
fs.copyFileSync(path.join(__dirname, 'node_modules', 'three', 'build', 'three.min.js'), path.join(www, 'three.min.js'));
const kb = f => Math.round(fs.statSync(path.join(www, f)).size / 1024);
console.log(`prepare: www/index.html ${kb('index.html')} KB, www/three.min.js ${kb('three.min.js')} KB`);
