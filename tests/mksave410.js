// test-only: a save written by v410 (map 70x100) from save344.json, for the v411 pad test
const fs = require('fs'), path = require('path');
module.exports = async (run) => {
  const pg = await run('mksave410', 900, 600, async (page) => { await page.waitForTimeout(3000); });
  const save = fs.readFileSync(path.join(__dirname, 'save344.json'), 'utf8');
  await pg.evaluate(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await pg.reload(); await pg.waitForTimeout(8000);
  const out = await pg.evaluate(() => { window.__game.save(); return localStorage.getItem('living-landscape-proto-v4'); });
  const j = JSON.parse(out); console.log('h', j.h.length, 'fx', j.fx, 'b', j.b.length);
  fs.writeFileSync(path.join(__dirname, 'save410.json'), out); await pg.close();
};
