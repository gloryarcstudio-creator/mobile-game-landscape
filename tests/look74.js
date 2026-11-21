// v74 close-ups (DPR=2): the turquoise grid of the sea in the earth mode, the graded sea floor, an island raised from the sea,
// a high peak with rock and snow, the sheet «Земли за облаками» and the earth tool row (with TOUCH=1 the hints are the touch ones)
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || v[0] === process.env.ONLY)) { const pg = await run('look74-' + nm, w, h, async (page) => {
    await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(8000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet', 'ship', 'explore73', 'toast']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const look = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; if (yaw != null) G.cam.yaw = yaw; if (pitch != null) G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
    const shot = n => page.screenshot({ path: SP + 'v74-look-' + nm + '-' + n + '.png' });
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.give(300, 300, 900, 300); }); await page.waitForTimeout(1200);
    console.log(nm, 'terrain cells drawn (v73 rule vs v74 rule)', JSON.stringify(await g(() => { const G = window.__game, W = 70, H = 62; let a = 0, b = 0; const cl = (v, m) => v < 0 ? 0 : v > m ? m : v;
      for (let j = 0; j < H; j++) for (let i = 0; i < W; i++) { let o = 0, n = 0; for (let y = j - 1; y <= j + 1; y++) for (let x = i - 1; x <= i + 1; x++) { const h = G.hAt(cl(x, W - 1), cl(y, H - 1)); if (h >= 1) o = 1; if (h > -4) n = 1; } a += o; b += n; } return { v73: a, v74: b, tris73: a * 72, tris74: b * 72 }; })));
    // the earth mode and its grid on the home coast
    await look(10, 6, 16, .2, .8); await page.tap('[data-mode="earth"]').catch(() => g(() => document.querySelector('[data-mode="earth"]').click())); await page.waitForTimeout(2200); await shot('grid');
    await page.tap('[data-tool="raise"]').catch(() => {}); await page.waitForTimeout(500); await shot('tools');
    // an island raised from the sea, 3x3, two cells off the zone edge
    const isl = await g(() => { const G = window.__game, T = G.terrain73; for (let j = 3; j < 40; j++) for (let i = 3; i < 66; i++) { let ok = true; for (let y = j; y < j + 3 && ok; y++) for (let x = i; x < i + 3; x++) { const c = y * 70 + x; if (G.hiddenAt(c) || G.hAt(x, y) > -1 || T.dist[c] < 3 || T.dist[c] > 5 || G.earthWhy(c, 1)) { ok = false; break; } } if (ok) return [i, j]; } return null; });
    console.log(nm, 'island at', isl);
    if (isl) { const cells = []; for (let y = isl[1]; y < isl[1] + 3; y++) for (let x = isl[0]; x < isl[0] + 3; x++) cells.push(y * 70 + x);
      const r = []; for (let k = 0; k < 8; k++) { r.push(await g(c => window.__game.earth('raise', c), cells)); if (await g(c => window.__game.hAt(c[0] % 70, Math.floor(c[0] / 70)) >= 3, cells)) break; }
      console.log(nm, 'island raise', r.join(' | ')); await page.tap('[data-mode="earth"]').catch(() => {}); await page.waitForTimeout(300);
      await look(isl[0] + 1.5, isl[1] + 1.5, 11, .7, .55); await page.waitForTimeout(1800); await shot('island'); }
    // the graded sea floor from a low angle
    await look(30, 24, 18, .4, .42); await page.waitForTimeout(1500); await shot('seafloor');
    // a high peak on the Mountain Island: raise a 3x3 block step by step
    const pk = isl;
    console.log(nm, 'peak block at', pk);
    if (pk) { const res = []; for (let k = 0; k < 14; k++) { await g(() => window.__game.give(0, 0, 200, 0)); const cells = []; for (let y = pk[1]; y < pk[1] + 3; y++) for (let x = pk[0]; x < pk[0] + 3; x++) cells.push(y * 70 + x); const r = await g(c => window.__game.earth('raise', c), cells); res.push(r.slice(0, 40)); if (!/^ok/.test(r)) break; }
      console.log(nm, 'peak', res.join(' | '), '-> h', await g(p => window.__game.hAt(p[0] + 1, p[1] + 1), pk)); await g(() => { window.__game.give(0, 0, 400, 0); });
      await look(pk[0] + 1.5, pk[1] + 1.5, 30, 2.4, .3); await page.waitForTimeout(2000); await shot('peak'); await look(pk[0] + 1.5, pk[1] + 1.5, 22, .9, .9); await page.waitForTimeout(1500); await shot('peak2'); }
    // the sheet
    await page.tap('[data-mode="camera"]').catch(() => {}); await g(() => window.__game.openExplore73()); await page.waitForTimeout(900); await shot('sheet'); await hide();
  }); await pg.close(); }
};
