// v352: three deeds for the southern lands, after the landscape projects; old saves keep their done deeds
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life352', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8'), s0 = JSON.parse(save);
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const A = await g(() => JSON.stringify(window.__game.deeds)); console.log('DEEDS', A, 'saved dd', JSON.stringify(s0.dd));
    const a = JSON.parse(A), dd = s0.dd || [];
    const kept = dd.every((v, k) => !v || a[k] === '✓');
    console.log('35 deeds', a.length === 35 ? 'OK' : 'FAIL', '| old done kept', kept ? 'OK' : 'FAIL', '| new ones open', a.slice(-3).every(x => x !== '✓') ? 'OK' : 'FAIL', a.slice(-3).join(' '));
    const B = await g(() => { const G = window.__game; const r0 = G.res || null; G.revealLand(5); G.revealLand(6); G.festEnd(); const d = G.deeds; return JSON.stringify({ d: d.slice(-3) }); });
    console.log('LANDS OPEN', B); const b = JSON.parse(B); console.log('deed: both lands', b.d[0] === '✓' ? 'OK' : 'FAIL');
    const C = await g(() => { const G = window.__game; G.give(500, 500, 500, 300);
      for (const k of [4, 5, 6]) { const s = G.landBridge(k), m = s.match(/at (\d+),(\d+)->(\d+),(\d+)/); if (m) G.bridgeTo(+m[1], +m[2], +m[3], +m[4]); G.sim(.2); }
      G.restore('apiary'); G.finishRuin('apiary'); const mid = G.deeds[34]; G.restore('birdst'); G.finishRuin('birdst'); G.sim(1); G.festEnd(); return JSON.stringify({ mid, d: G.deeds.slice(-3) }); });
    console.log('RESTORED', C); const c = JSON.parse(C); console.log('deed: apiary and station', c.mid === '1/2' && c.d[2] === '✓' && c.d[1] === '0/1' ? 'OK' : 'FAIL');
    console.log('projects panel index', await g(() => window.__game.deeds.length) === 35 ? 'OK' : 'FAIL');
  }); await pg.close();
};
