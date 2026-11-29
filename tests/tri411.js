// test-only: triangles and draw calls per frame at a few views (fresh world, lands closed), for v410 vs v411
module.exports = async (run) => {
  const pg = await run('tri411', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); try { localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); } catch (e) {} }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a);
  for (const [n, a] of [['harbour', [16, 14, 30, .8, 0]], ['north', [20, 16, 24, .8, 0]], ['overview', [35, 50, 84, 1.1, 0]], ['far', [30, 88, 30, .8, 0]]]) {
    await g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a); await pg.waitForTimeout(3000);
    const r = []; for (let q = 0; q < 3; q++) { r.push(await g(() => window.__game.rinfo411)); await pg.waitForTimeout(400); }
    console.log(n, JSON.stringify(r));
  }
  await pg.close();
};
