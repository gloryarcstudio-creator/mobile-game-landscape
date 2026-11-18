// v41: seasonal pieces at the hall, feasts at a season change, sheep, cats, deer, the photo of the valley
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) await run('fest41-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap']) document.getElementById(id).hidden = true; document.getElementById('panel').hidden = true; });
    await hide();
    const st = await g(() => window.__game.seaDec);
    console.log(nm, 'piece:', JSON.stringify(st));
    if (!st.at) return;
    const look = (d) => g(([p, d]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + 1.2; G.cam.dist = d; G.applyCam(); }, [st.at, d]);
    const names = ['spring', 'summer', 'autumn', 'winter'];
    for (let s = 0; s < 4; s++) {
      if (nm !== 'l' && s !== 0 && s !== 3) continue;
      await g(v => window.__game.setSeason(v), s + .5); await look(nm === 'l' ? 5 : 6); await page.waitForTimeout(2600);
      await page.screenshot({ path: SP + 's41-' + nm + '-' + names[s] + '.png' });
      if (nm === 'l' && (s === 1 || s === 3)) { await g(() => window.__game.setEve(1)); await page.waitForTimeout(3500); await page.screenshot({ path: SP + 's41-l-' + names[s] + '-eve.png' }); }
      if (nm === 'l') { await g(() => window.__game.sim(30)); console.log(nm, names[s], 'visitors:', JSON.stringify((await g(() => window.__game.seaDec)).visitors)); }
      if (nm === 'l' && (s === 0 || s === 1)) { await page.waitForTimeout(800); await page.screenshot({ path: SP + 's41-l-' + names[s] + '-visit.png' }); }
      await g(() => window.__game.setEve(-1));
    }
    // a tap on the piece
    await g(() => window.__game.setSeason(.5)); await look(6); await page.waitForTimeout(1500);
    const pp = await g(p => window.__game.project(p[0] + .5, p[1] + .5), st.at);
    if (pp) { await page.mouse.click(pp[0], pp[1] - 12); await page.waitForTimeout(600); console.log(nm, 'tap:', await g(() => document.getElementById('toast').textContent)); }
    // a natural change of season: toast and feast
    await g(() => { const G = window.__game; G.setSeason(-1); G.playT = 360 * 5 - 3; }); await page.waitForTimeout(4500);
    console.log(nm, 'season change:', await g(() => document.getElementById('toast').textContent + ' | ' + window.__game.festInfo));
    await hide();
    // animals
    await g(() => window.__game.sim(4)); await page.waitForTimeout(3000);
    const an = await g(() => ({ sheep: window.__game.sheep, cats: window.__game.cats, deer: window.__game.deer }));
    console.log(nm, 'animals:', JSON.stringify(an));
    if (nm === 'l') {
      if (an.sheep.length) { const p = an.sheep[0]; await g(p => { const G = window.__game; G.cam.tx = p[0]; G.cam.tz = p[1] + .8; G.cam.dist = 5; G.applyCam(); }, p); await page.waitForTimeout(2000); await page.screenshot({ path: SP + 's41-l-sheep.png' }); }
      if (an.cats.length) { const p = an.cats[0]; await g(p => { const G = window.__game; G.cam.tx = p[0]; G.cam.tz = p[1] + .6; G.cam.dist = 3.5; G.applyCam(); }, p); await page.waitForTimeout(2000); await page.screenshot({ path: SP + 's41-l-cat.png' }); }
      // a deer on open ground next to a wood
      const dp = await g(() => { const G = window.__game; for (let c = 0; c < 50 * 24; c++) { const i = c % 50, j = Math.floor(c / 50); let n = 0; for (let y = j - 2; y <= j + 2; y++) for (let x = i - 2; x <= i + 2; x++) if (x >= 0 && y >= 0 && x < 50 && y < 24 && G.obj[y * 50 + x] === 1) n++; if (n >= 6 && !G.obj[c] && G.deerAt(i + .5, j + .5)) return [i + .5, j + .5]; } return null; });
      console.log(nm, 'deer at', JSON.stringify(dp), await g(() => JSON.stringify(window.__game.deer)));
      if (dp) { await g(p => { const G = window.__game; G.cam.tx = p[0]; G.cam.tz = p[1] + .8; G.cam.dist = 4.5; G.applyCam(); }, dp); await page.waitForTimeout(2500); await page.screenshot({ path: SP + 's41-l-deer.png' }); }
      await g(() => window.__game.setSeason(3.5)); await page.waitForTimeout(2500);
      if (dp) await page.screenshot({ path: SP + 's41-l-deer-winter.png' });
      await g(() => window.__game.setSeason(-1));
    }
    // the photo
    await g(() => { document.getElementById('help').hidden = false; }); await page.waitForTimeout(300);
    await page.click('#snapBtn'); await page.waitForTimeout(800);
    console.log(nm, 'snap:', await g(() => { const i = document.getElementById('snapImg'); return document.getElementById('snap').hidden + ' ' + i.naturalWidth + 'x' + i.naturalHeight + ' len ' + i.src.length + ' | ' + document.getElementById('snapTip').textContent; }));
    await page.screenshot({ path: SP + 's41-' + nm + '-snap.png' });
    if (nm === 'l') {
      const [dl] = await Promise.all([page.waitForEvent('download', { timeout: 5000 }).catch(() => null), page.click('#snapSave')]);
      console.log(nm, 'download:', dl ? dl.suggestedFilename() : 'none');
      if (dl) await dl.saveAs(SP + 's41-photo.jpg');
    }
  });
};
