// v59 close-ups on a fresh world: the taller start hill and the trees and details of every look of the valley
const SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const pg = await run('look59', 844, 390, async (page) => {
    await page.evaluate(() => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v3-seen', '1'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); });
    await page.reload(); await page.waitForTimeout(6000);
    const g = (f, a) => page.evaluate(f, a);
    await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); for (const id of ['help', 'news']) document.getElementById(id).hidden = true; });
    console.log('genV', await g(() => window.__game.genV), 'max height', await g(() => Math.max(...window.__game.heights)));
    for (const k of ['meadow', 'snow', 'rock', 'sand', 'jungle']) {
      await g(k => { const G = window.__game; G.setBiome(k); G.cam.tx = 8.5; G.cam.tz = 10; G.cam.dist = 15; G.cam.yaw = .5; G.applyCam(); }, k); await page.waitForTimeout(2500);
      await page.screenshot({ path: SP + 'l59-hill-' + k + '.png' });
      await g(() => { const G = window.__game; G.cam.tx = 17; G.cam.tz = 12; G.cam.dist = 10; G.applyCam(); }); await page.waitForTimeout(1500);
      await page.screenshot({ path: SP + 'l59-wood-' + k + '.png' });
      console.log(k, JSON.stringify(await g(() => ({ details: window.__game.details, shore: window.__game.shore }))));
    }
    await g(() => window.__game.setBiome('meadow'));
  }); await pg.close();
};
