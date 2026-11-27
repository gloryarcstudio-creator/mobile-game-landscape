// v325 merge smoke (Terra Mir v342): a new game on the wider map, then an old save with every *Now() scene forced once.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  if (!process.env.ONLY || process.env.ONLY.includes('n')) { const pg = await run('smk325-new', 844, 390, async (page) => {
    await page.evaluate(() => { localStorage.clear(); });
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    console.log('new state', await g(() => { const G = window.__game; return JSON.stringify({ bs: G.blueStrait, ver: document.title, gfx: G.graphics283 ? G.graphics283() : null, sp: G.seasonPos ? 1 : 0 }); }));
    await page.screenshot({ path: SP + 'smk325-new-a.png' });
    await page.waitForTimeout(20000); await page.screenshot({ path: SP + 'smk325-new-b.png' });
  }); await pg.close(); }
  if (!process.env.ONLY || process.env.ONLY.includes('o')) { const pg = await run('smk325-old', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '324'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    console.log('old state', await g(() => JSON.stringify({ bs: window.__game.blueStrait, b: (window.__game.buildings || []).map(b => b.t + '@' + b.i + ',' + b.j + (b.done ? '' : '*')).join(' '), wood: window.__game.wood, pop: window.__game.pop, gfx: window.__game.graphics283 ? window.__game.graphics283() : null })));
    await page.screenshot({ path: SP + 'smk325-old-a.png' });
    const names = await g(() => Object.keys(Object.getOwnPropertyDescriptors(window.__game)).filter(k => /Now$/.test(k) && typeof window.__game[k] === 'function'));
    console.log('Now fns', names.length);
    let i = 0; for (const n of names) { const r = await g(n => { try { return String(window.__game[n]()).slice(0, 40); } catch (e) { return 'THROW ' + e.message; } }, n); if (String(r).startsWith('THROW')) console.log('now', n, r); i++; if (i % 25 === 0) await page.waitForTimeout(1500); }
    await page.waitForTimeout(8000); await page.screenshot({ path: SP + 'smk325-old-b.png' });
    for (const s of [0.5, 1.5, 2.5, 3.5]) { await g(s => window.__game.setSeason(s), s); await page.waitForTimeout(4000); }
    await page.screenshot({ path: SP + 'smk325-old-c.png' });
  }); await pg.close(); }
};
