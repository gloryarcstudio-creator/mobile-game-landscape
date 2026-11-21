// v74: Glory's touch and land changes. An old save (v67-70 map) loads with the graded sea floor and no extra «changed» cells;
// «Земля» toggles; one finger paints, a second finger rolls back the stroke and only pans/zooms (no twist); «↶ Назад» undoes strokes;
// the turquoise grid shows in the earth mode; land rises from the sea inside the zone and is refused outside; stone prices; the sheet
// «Земли за облаками» opens from «?», from «Мир» and from a tap on the clouds; a save keeps depth73 and the terrain; a new world is graded.
// Run with TOUCH=1 (touch-capable page).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  const only = process.env.ONLY ? process.env.ONLY.split(',') : null;
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { if (only && !only.includes(nm)) continue; const pg = await run('world74-' + nm, w, h, async (page) => {
    await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(8000);
    const g = (f, a) => page.evaluate(f, a);
    const cdp = await page.context().newCDPSession(page);
    const TP = (type, pts) => cdp.send('Input.dispatchTouchEvent', { type, touchPoints: pts.map((p, k) => ({ x: p[0], y: p[1], id: p[2] != null ? p[2] : k + 1 })) });
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet', 'ship', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const look = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; if (yaw != null) G.cam.yaw = yaw; if (pitch != null) G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
    const shot = n => page.screenshot({ path: SP + 'v74-' + nm + '-' + n + '.png' });
    const P = (x, z) => g(([x, z]) => window.__game.project(x, z), [x, z]);
    const modeNow = () => g(() => { const b = document.querySelector('#modes [aria-pressed="true"]'); return b ? b.dataset.mode : '?'; });
    const opInfo = () => g(() => { const G = window.__game; return { cost: document.getElementById('cost').textContent, note: document.getElementById('note').textContent, undo: G.undo74, conf: !document.getElementById('confirm').hidden }; });
    const terr = () => g(() => { const G = window.__game, W = 70, H = 62; let changed = 0, neg = 0, deep = 0, minH = 99, maxH = -99; for (let j = 0; j < H; j++) for (let i = 0; i < W; i++) { const h = G.hAt(i, j), b = G.baseAt(i, j); if (h !== b) changed++; if (h < 0) neg++; if (h === -4) deep++; minH = Math.min(minH, h); maxH = Math.max(maxH, h); } return { changed, neg, deep, minH, maxH, d10: G.deeds[9] }; });
    await g(() => { window.__ev = []; const c = document.querySelector('canvas'); for (const t of ['pointerdown', 'pointermove', 'pointerup', 'pointercancel', 'lostpointercapture']) c.addEventListener(t, e => window.__ev.push(t.slice(7, 11) + ':' + e.pointerId + ':' + e.pointerType)); });
    const EV = () => g(() => window.__ev.splice(0).join(' '));
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.give(200, 200, 200, 200); }); await page.waitForTimeout(900);
    console.log(nm, 'version', await g(() => (document.getElementById('verLine') || {}).textContent || ''), 'terrain', JSON.stringify(await terr()));
    // the land sheet from «?»
    await g(() => document.getElementById('helpBtn') ? document.getElementById('helpBtn').click() : null); await page.waitForTimeout(500);
    await g(() => { document.getElementById('help').hidden = false; }); await page.waitForTimeout(200);
    await page.click('#exploreBtn73', { force: true }); await page.waitForTimeout(600);
    console.log(nm, 'explore sheet open:', await g(() => !document.getElementById('explore73').hidden), 'help hidden:', await g(() => document.getElementById('help').hidden), '|', await g(() => [...document.querySelectorAll('#exploreList73 .item')].map(b => b.textContent).join(' / ')));
    await shot('explore');
    await page.click('#exploreClose73', { force: true }); await page.waitForTimeout(300);
    await g(() => { document.getElementById('worldSheet').hidden = false; }); await page.click('#exploreWorld73', { force: true }); await page.waitForTimeout(400);
    console.log(nm, 'from «Мир»:', await g(() => !document.getElementById('explore73').hidden && document.getElementById('worldSheet').hidden)); await hide();
    // a tap on the clouds (Big Island in the far south)
    const hc = await g(() => { const G = window.__game; for (let j = 50; j < 58; j++) for (let i = 25; i < 45; i++) if (G.hiddenAt(j * 70 + i)) return [i, j]; return null; });
    if (hc) { await look(hc[0] + .5, hc[1] + .5, 22, .4, .7); await page.waitForTimeout(1200); const s = await P(hc[0] + .5, hc[1] + .5);
      await page.touchscreen.tap(s[0], s[1]); await page.waitForTimeout(700); console.log(nm, 'cloud tap at', hc, '-> sheet:', await g(() => !document.getElementById('explore73').hidden), 'events', await EV()); await hide(); }
    // earth mode toggles, the grid shows only there
    const cx = 13.5, cz = 13.5; await look(cx, cz, 15, .3, .75); await page.waitForTimeout(800);
    await page.tap('[data-mode="earth"]'); await page.waitForTimeout(1500); console.log(nm, 'after Земля:', await modeNow(), 'shelf', JSON.stringify(await g(() => window.__game.shelf74)), 'hint:', await g(() => document.getElementById('hint').textContent.slice(0, 90)));
    await shot('earth');
    await page.tap('[data-mode="earth"]'); await page.waitForTimeout(800); console.log(nm, 'Земля again:', await modeNow(), 'shelf', JSON.stringify(await g(() => window.__game.shelf74)));
    await page.tap('[data-mode="earth"]'); await page.waitForTimeout(300); await page.tap('[data-tool="raise"]'); await page.waitForTimeout(300);
    // find a free land row near the camera centre for the strokes
    const rows = await g(() => { const G = window.__game, all = []; for (let j = 3; j < 22; j++) for (let i = 3; i < 46; i++) { const h0 = G.hAt(i, j); if (h0 < 2 || h0 > 5) continue; let ok = true; for (let k = 0; k < 3; k++) { if (G.hAt(i + k, j) !== h0 || G.earthWhy(j * 70 + i + k, 1)) { ok = false; break; } } if (ok) all.push([i, j]); }
      const apart = (x, y) => x[1] !== y[1] || Math.abs(x[0] - y[0]) >= 3, close = (x, y) => Math.abs(x[0] - y[0]) <= 12 && Math.abs(x[1] - y[1]) <= 8;
      for (const a of all) { const b = all.find(x => apart(x, a) && close(x, a)); if (!b) continue; const c = all.find(x => apart(x, a) && apart(x, b) && close(x, a)) || a; return [a, b, c]; } return all.length ? 'only ' + all.length : null; });
    const row = Array.isArray(rows) ? rows[0] : null;
    if (row) { const cx = (rows[0][0] + rows[1][0] + rows[2][0]) / 3 + 2, cz = (rows[0][1] + rows[1][1] + rows[2][1]) / 3 + .5; await look(cx, cz, 17, .3, .8); await page.waitForTimeout(900); }
    console.log(nm, 'stroke rows', JSON.stringify(rows));
    const at = pt => g(([x, y]) => { const e = document.elementFromPoint(x, y); return (e ? e.id || e.className || e.tagName : 'none') + ' zoom ' + (window.visualViewport ? visualViewport.scale.toFixed(2) : '?'); }, pt);
    const onC = async pt => /^c /.test(await at(pt));
    const stroke = async (i0, j, n, second) => { let a = await P(i0 + .5, j + .5); if (!(await onC(a)) || !(await onC(await P(i0 + n + .5, j + .5)))) { await look(i0 + n / 2 + .5, j + .5, 17, .3, .8); await page.waitForTimeout(700); a = await P(i0 + .5, j + .5); } if (process.env.DIAG) console.log('  start', i0, j, a.map(Math.round), await at(a), 'end', await at(await P(i0 + n + .5, j + .5))); await TP('touchStart', [a]); await page.waitForTimeout(120);
      for (let k = 1; k <= n; k++) { const b = await P(i0 + k + .5, j + .5); await TP('touchMove', [b]); await page.waitForTimeout(90); }
      if (second) { const b = await P(i0 + n + .5, j + .5); let o = [120, -60]; for (const q of [[120, -60], [-120, -60], [120, 60], [-120, 60], [60, -40], [-60, -40]]) if (await onC([b[0] + q[0] + 84, b[1] + q[1]]) && await onC([b[0] + q[0], b[1] + q[1]])) { o = q; break; } const before = await opInfo(); await TP('touchStart', [[b[0], b[1], 1], [b[0] + o[0], b[1] + o[1], 2]]); await page.waitForTimeout(200); const mid = await opInfo();
        const y0 = await g(() => [window.__game.cam.yaw, window.__game.cam.dist]);
        for (let k = 1; k <= 6; k++) { await TP('touchMove', [[b[0] - 6 * k, b[1] + 10 * k, 1], [b[0] + o[0] + Math.sign(o[0]) * 14 * k, b[1] + o[1] - 4 * k, 2]]); await page.waitForTimeout(80); } // spread and twist
        const y1 = await g(() => [window.__game.cam.yaw, window.__game.cam.dist]); if (process.env.DIAG) console.log('  second at', [b[0] + o[0], b[1] + o[1]].map(Math.round), await at([b[0] + o[0], b[1] + o[1]])); await TP('touchEnd', []); await page.waitForTimeout(300); if (process.env.DIAG) console.log('  after pinch', await at(b));
        return { before, mid, yawDist: [y0, y1] }; }
      await TP('touchEnd', []); await page.waitForTimeout(300); return opInfo(); };
    if (row) {
      await EV(); const s1 = await stroke(row[0], row[1], 2); console.log(nm, 'stroke 1:', JSON.stringify(s1), 'events', await EV());
      const s2 = await stroke(rows[1][0], rows[1][1], 2); console.log(nm, 'stroke 2:', JSON.stringify(s2), 'cells', await g(() => window.__game.opCells || ''));
      await shot('strokes');
      await page.tap('#undoEarthBtn', { force: true }); await page.waitForTimeout(400); console.log(nm, 'after ↶:', JSON.stringify(await opInfo()), 'button', await g(() => document.getElementById('undoEarthBtn').textContent));
      const s3 = await stroke(rows[2][0], rows[2][1], 2, true); console.log(nm, 'stroke 3 + second finger:', JSON.stringify(s3), 'after:', JSON.stringify(await opInfo()));
      await page.tap('#undoEarthBtn', { force: true }); await page.waitForTimeout(400); console.log(nm, 'after ↶ again:', JSON.stringify(await opInfo()));
      { const r = await g(() => { const e = document.getElementById('toolsEarth').getBoundingClientRect(); return [e.left + e.width / 2, e.top + e.height / 2]; }), v = await g(() => [innerWidth / 2, innerHeight * .35]);
        await TP('touchStart', [[r[0], r[1], 1], [v[0], v[1], 2]]); for (let k = 1; k <= 6; k++) { await TP('touchMove', [[r[0], r[1] + 8 * k, 1], [v[0], v[1] - 14 * k, 2]]); await page.waitForTimeout(80); } await TP('touchEnd', []); await page.waitForTimeout(300);
        console.log(nm, 'pinch from the tool row: page zoom', await g(() => window.visualViewport ? visualViewport.scale : 1), 'op', JSON.stringify(await opInfo())); }
      await stroke(row[0], row[1], 2); await page.tap('[data-mode="earth"]'); await page.waitForTimeout(300); console.log(nm, 'leave earth with a change:', await modeNow(), JSON.stringify(await opInfo()), 'toast:', await g(() => document.getElementById('toast').textContent));
      await page.tap('[data-mode="earth"]'); await page.waitForTimeout(300); await page.tap('[data-tool="raise"]'); await page.waitForTimeout(200);
    }
    // islands: a sea cell inside the zone rises, one outside is refused; prices
    const sea = await g(() => { const G = window.__game, T = G.terrain73; let inZ = null, outZ = null; for (let j = 2; j < 60; j++) for (let i = 2; i < 68; i++) { const c = j * 70 + i; if (G.hiddenAt(c)) continue; const h = G.hAt(i, j); if (h > -1) continue;
      if (!inZ && T.dist[c] === 3 && !G.earthWhy(c, 1)) inZ = [i, j, h]; if (!outZ && T.dist[c] > 6) outZ = [i, j, h, G.earthWhy(c, 1)]; } return { inZ, outZ, costs: [T.cost(2, 3), T.cost(3, 4), T.cost(1, 2), T.cost(2, 1), T.cost(1, 0), T.cost(-4, 2), T.cost(2, 14), T.cost(14, 2), T.cost(2, -4)] }; });
    console.log(nm, 'sea', JSON.stringify(sea));
    if (sea.inZ) { const [i, j] = sea.inZ; const st0 = await g(() => window.__game.res ? window.__game.res : null);
      const r = []; for (let k = 0; k < 6; k++) r.push(await g(([i, j]) => window.__game.earth('raise', [j * 70 + i]), [i, j])); console.log(nm, 'raise from the sea:', r.join(' | '), '-> h', await g(([i, j]) => window.__game.hAt(i, j), [i, j]));
      await look(i + .5, j + .5, 12, .5, .7); await page.waitForTimeout(1500); await shot('island'); }
    await page.tap('[data-mode="camera"]'); await page.waitForTimeout(300);
    // the deep sea from above, and a coast
    await look(30, 22, 34, .2, .95); await page.waitForTimeout(1500); await shot('sea');
    // save and reload
    const t0 = await terr();
    await g(() => window.__game.save()); const flag = await g(() => JSON.parse(localStorage.getItem('living-landscape-proto-v4')).depth73);
    await page.reload(); await page.waitForTimeout(8000); console.log(nm, 'saved depth73', flag, 'before', JSON.stringify(t0), 'after reload', JSON.stringify(await terr()));
    // a new world
    await g(() => { localStorage.removeItem('living-landscape-proto-v4'); Storage.prototype.setItem = function () {}; }); await page.reload(); await page.waitForTimeout(8000);
    console.log(nm, 'new world', JSON.stringify(await terr()));
  }); await pg.close(); }
};
