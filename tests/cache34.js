// v34: a building placed over a buried cache finds it; digging still works
module.exports = async (run) => {
  await run('cache34', 844, 390, async (page) => {
    await page.evaluate(() => { document.getElementById('help').hidden = true; });
    const r = await page.evaluate(() => { const g = window.__game, out = []; g.wood = 60; g.stone = 30;
      const secs = g.secrets; out.push('caches at ' + secs.map(c => c % 50 + ',' + (c - c % 50) / 50 + (g.hiddenAt(c) ? ' hidden' : '')).join(' | ') + ' deed ' + g.deeds[4]);
      let built = ''; for (const c of secs) { if (g.hiddenAt(c)) continue; const i = c % 50, j = (c - i) / 50; for (const [a, b] of [[i, j], [i - 1, j], [i, j - 1], [i - 1, j - 1]]) { const before = { w: g.wood, s: g.stone, f: g.food, p: g.planks }; if (g.buildAt('house', a, b)) { built = 'house at ' + a + ',' + b + ' over cache ' + i + ',' + j + ' gain: planks ' + (g.planks - before.p) + ' stone ' + (g.stone - before.s) + ' food ' + (g.food - before.f) + ' (house costs wood ' + (before.w - g.wood) + ')'; break; } } if (built) break; }
      out.push(built || 'no cache cell could take a house'); out.push('caches left ' + g.secrets.length + ' deed ' + g.deeds[4]);
      const c2 = g.secrets.find(c => !g.hiddenAt(c)); if (c2 !== undefined) { out.push('dig at ' + c2 % 50 + ',' + (c2 - c2 % 50) / 50 + ': ' + (g.earthWhy(c2) || g.earth('lower', [c2])) + ' -> left ' + g.secrets.length + ' deed ' + g.deeds[4]); }
      return out.join('\n'); });
    console.log(r); await page.waitForTimeout(1600);
    console.log('toast:', await page.evaluate(() => document.getElementById('toast').textContent));
  });
};
