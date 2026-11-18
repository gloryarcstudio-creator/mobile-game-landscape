// v33: 400 generated wishes on a small and on a grown settlement: no exceptions, sane values, every type appears
module.exports = async (run) => {
  await run('wstress33', 844, 390, async (page) => {
    await page.evaluate(() => { document.getElementById('help').hidden = true; });
    const r = await page.evaluate(() => { const g = window.__game, seen = {}, bad = [];
      const round = (label) => { for (let k = 0; k < 400; k++) { const t = g.wishNow(), w = g.wish; if (!w) { bad.push(label + ' none'); break; } seen[w.ty] = (seen[w.ty] || 0) + 1; const v = g.wishVal(); if (!/^\d+ need \d+$/.test(v) || !(w.gift[1] > 0) || !w.t || w.t.includes('undefined')) bad.push(label + ' ' + t + ' ' + v + ' ' + w.gift); } };
      g.build('house'); g.sim(30); g.setGoals(7); round('small');
      g.wood = 99; g.stone = 99; g.planks = 40; g.food = 99; for (const k of ['lumber', 'gather', 'quarry', 'fisher', 'farm', 'sawmill', 'house', 'store']) { g.build(k); g.sim(25); }
      round('grown'); g.skipWish(); g.wishT = 1; g.sim(3);
      return JSON.stringify(seen) + ' bad ' + JSON.stringify(bad.slice(0, 5)) + ' | built ' + g.buildings.map(b => b.t).join(',') + ' | auto after skip: ' + (g.wish ? g.wish.ty : 'none'); });
    console.log(r);
  });
};
