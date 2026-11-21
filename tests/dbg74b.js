// v74: a stroke with one finger, then a second finger: the stroke is rolled back, the pinch zooms and does not turn the camera
const fs = require('fs');
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  const pg = await run('dbg74b', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(7000);
    const g = (f, a) => page.evaluate(f, a);
    const cdp = await page.context().newCDPSession(page);
    const TP = (type, pts) => cdp.send('Input.dispatchTouchEvent', { type, touchPoints: pts.map(p => ({ x: p[0], y: p[1], id: p[2] })) });
    const P = (x, z) => g(([x, z]) => window.__game.project(x, z), [x, z]);
    const st = () => g(() => { const G = window.__game; return { op: G.op74, undo: G.undo74, yaw: +G.cam.yaw.toFixed(3), dist: +G.cam.dist.toFixed(2) }; });
    await g(() => { const G = window.__game; G.cam.tx = 12; G.cam.tz = 11.5; G.cam.dist = 17; G.cam.yaw = .3; G.cam.pitch = .8; G.applyCam(); }); await page.waitForTimeout(800);
    await page.tap('[data-mode="earth"]'); await page.waitForTimeout(300); await page.tap('[data-tool="raise"]'); await page.waitForTimeout(300);
    // stroke A (kept)
    let a = await P(10.5, 11.5); await TP('touchStart', [[a[0], a[1], 1]]); await page.waitForTimeout(150);
    for (let k = 1; k <= 2; k++) { const b = await P(10.5 + k, 11.5); await TP('touchMove', [[b[0], b[1], 1]]); await page.waitForTimeout(120); }
    await TP('touchEnd', []); await page.waitForTimeout(300); console.log('after stroke A', JSON.stringify(await st()));
    // stroke B, then a second finger
    a = await P(11.5, 4.5); await TP('touchStart', [[a[0], a[1], 1]]); await page.waitForTimeout(150); let last = a;
    for (let k = 1; k <= 2; k++) { last = await P(11.5 + k, 4.5); await TP('touchMove', [[last[0], last[1], 1]]); await page.waitForTimeout(120); }
    console.log('stroke B painted', JSON.stringify(await st()));
    await TP('touchStart', [[last[0], last[1], 1], [last[0] + 150, last[1] + 40, 2]]); await page.waitForTimeout(250); console.log('second finger down', JSON.stringify(await st()));
    for (let k = 1; k <= 6; k++) { await TP('touchMove', [[last[0] - 8 * k, last[1] - 6 * k, 1], [last[0] + 150 + 10 * k, last[1] + 40 + 14 * k, 2]]); await page.waitForTimeout(100); }
    console.log('after pinch (spread + twist)', JSON.stringify(await st()));
    await TP('touchEnd', []); await page.waitForTimeout(300); console.log('released', JSON.stringify(await st()));
    // one finger again paints
    await g(() => { const G = window.__game; G.cam.tx = 12; G.cam.tz = 11.5; G.cam.dist = 17; G.applyCam(); }); await page.waitForTimeout(500);
    a = await P(13.5, 11.5); await TP('touchStart', [[a[0], a[1], 1]]); await page.waitForTimeout(150); const b = await P(14.5, 11.5); await TP('touchMove', [[b[0], b[1], 1]]); await page.waitForTimeout(150); await TP('touchEnd', []); await page.waitForTimeout(300);
    console.log('stroke C', JSON.stringify(await st()));
    await page.tap('#undoEarthBtn'); await page.waitForTimeout(300); console.log('undo', JSON.stringify(await st()));
    await page.tap('#undoEarthBtn', { force: true }); await page.waitForTimeout(300); console.log('undo', JSON.stringify(await st()), 'button disabled', await g(() => document.getElementById('undoEarthBtn').disabled));
  }); await pg.close();
};
