// v74: a 3x3 sea island raised to the top level (+12), looked at from above to see the rock and snow colours
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  const pg = await run('peak74', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(8000);
    const g = (f, a) => page.evaluate(f, a);
    await g(() => { for (const id of ['help', 'news', 'toast']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); });
    const pk = [34, 4], ring = [], core = [];
    for (let y = pk[1] - 1; y < pk[1] + 4; y++) for (let x = pk[0] - 1; x < pk[0] + 4; x++) (x >= pk[0] && x < pk[0] + 3 && y >= pk[1] && y < pk[1] + 3 ? core : ring).push(y * 70 + x);
    const res = [];
    for (let k = 0; k < 20; k++) { await g(() => window.__game.give(0, 0, 300, 0)); res.push(await g(c => window.__game.earth('raise', c), core)); if (k < 12) await g(c => window.__game.earth('raise', c), ring); }
    console.log('core h', await g(() => window.__game.hAt(35, 5)), 'ring h', await g(() => window.__game.hAt(33, 3)), res.slice(-3).join(' | '));
    const look = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
    await look(35.5, 5.5, 30, .9, 1.2); await page.waitForTimeout(1800); await page.screenshot({ path: SP + 'v74-peak-top.png' });
    await look(35.5, 9.5, 40, .2, .55); await page.waitForTimeout(1500); await page.screenshot({ path: SP + 'v74-peak-side.png' });
  }); await pg.close();
};
