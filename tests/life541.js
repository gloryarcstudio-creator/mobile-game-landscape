// v541 merge smoke (Terra Mir v511): a new game on the new map, then an old save with every *Now() scene forced once;
// prints each Now() result so two builds can be compared (NOWOUT=file).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/' + (process.env.SAVE || 'save410.json'), 'utf8');
  if (!process.env.ONLY || process.env.ONLY.includes('n')) { const pg = await run('smk541-new', 844, 390, async (page) => {
    await page.evaluate(() => { localStorage.clear(); });
    await page.reload(); await page.waitForTimeout(12000);
    const g = (f, a) => page.evaluate(f, a);
    console.log('new state', await g(() => { const G = window.__game; return JSON.stringify({ ver: document.title, W: G.W, H: G.H, b: (G.buildings || []).length }); }));
    await page.screenshot({ path: SP + 'smk541-new-a.png' });
    await page.waitForTimeout(15000); await page.screenshot({ path: SP + 'smk541-new-b.png' });
  }); await pg.close(); }
  if (!process.env.ONLY || process.env.ONLY.includes('o')) { const pg = await run('smk541-old', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '540'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(12000);
    const g = (f, a) => page.evaluate(f, a);
    console.log('old state', await g(() => JSON.stringify({ b: (window.__game.buildings || []).map(b => b.t + '@' + b.i + ',' + b.j + (b.done ? '' : '*')).join(' '), wood: window.__game.wood, pop: window.__game.pop })));
    await page.screenshot({ path: SP + 'smk541-old-a.png' });
    const names = await g(() => Object.keys(Object.getOwnPropertyDescriptors(window.__game)).filter(k => /Now$/.test(k) && typeof window.__game[k] === 'function'));
    console.log('Now fns', names.length);
    const res = {}; let i = 0;
    for (const n of names) { const r = await g(n => { try { return String(window.__game[n]()).slice(0, 60); } catch (e) { return 'THROW ' + e.message; } }, n); res[n] = r; if (String(r).startsWith('THROW')) console.log('now', n, r); i++; if (i % 25 === 0) await page.waitForTimeout(1500); }
    if (process.env.NOWOUT) fs.writeFileSync(process.env.NOWOUT, JSON.stringify(res, null, 1));
    await page.waitForTimeout(8000); await page.screenshot({ path: SP + 'smk541-old-b.png' });
  }); await pg.close(); }
};
