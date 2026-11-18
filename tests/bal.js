// Fast-forward bot: plays the opening the way the goals suggest and logs when each milestone lands.
module.exports = async (run) => {
  await run('bal', 844, 390, async page => {
    await page.click('#helpGo');
    const out = await page.evaluate(() => { const g = window.__game, log = [], seen = {}; const T = () => Math.round(g.time);
      const mark = (k) => { if (!seen[k]) { seen[k] = T(); log.push(T() + 's  ' + k + '  [w' + g.wood + ' p' + g.planks + ' s' + g.stone + ' f' + g.food + ' pop' + g.pop + ' free' + g.free + ']'); } };
      const has = t => g.buildings.some(b => b.t === t), done = t => g.buildings.some(b => b.t === t && b.done && !b.ruin), count = t => g.buildings.filter(b => b.t === t).length;
      const t0 = g.time; g.setEarth(); let waits = {}, lastWant = '';
      const want = (k) => { lastWant = k; waits[k] = (waits[k] || 0) + 5; };
      for (let step = 0; step < 240; step++) { // 20 minutes of game time
        g.sim(5);
        if (done('house')) mark('house done'); if (done('lumber')) mark('lumber done'); if (done('gather')) mark('gather done'); if (g.found) mark('island found');
        if (done('sawmill')) mark('sawmill done'); if (g.planks > 0) mark('first planks'); if (g.buildings.some(b => b.t === 'house' && b.lvl >= 2 && b.done)) mark('house lvl2');
        if (done('mill')) mark('mill restored'); if (done('garden')) mark('garden restored'); if (done('fisher')) mark('fisher done'); if (done('quarry')) mark('quarry done'); if (done('farm')) mark('farm done');
        if (done('explorer')) mark('explorer done'); if (g.foundC) mark('highland found'); if (g.pop >= 7) mark('pop 7'); if (g.pop >= 10) mark('pop 10'); if (g.pop >= 14) mark('pop 14');
        // policy: follow the goals, one purchase per step
        if (!has('house')) { g.build('house') || want('house'); continue; }
        if (!has('lumber')) { g.build('lumber') || want('lumber'); continue; }
        if (!has('gather')) { g.build('gather') || want('gather'); continue; }
        if (done('lumber') && g.free >= 3) g.workers('lumber', 2);
        if (done('gather') && g.free >= 3) g.workers('gather', 2);
        if (!g.found) { if (g.wood >= 6) { const r = g.bridgeTo(21, 10, 25, 10); if (r) log.push('bridge fail ' + r); } else want('bridge'); continue; }
        if (!has('fisher') && !g.lock('fisher')) { g.build('fisher') || want('fisher'); continue; }
        if (done('fisher') && g.free >= 3) g.workers('fisher', 2);
        if (g.pop >= 5 + 2 * count('house') && count('house') < 4) { g.build('house') || want('house+'); continue; }
        if (!has('quarry') && !g.lock('quarry')) { g.build('quarry') || want('quarry'); continue; }
        if (!has('sawmill')) { if (!g.lock('sawmill')) g.build('sawmill') || want('sawmill'); else want('sawmill unlock'); continue; }
        if (!has('farm') && !g.lock('farm')) { g.build('farm') || want('farm'); continue; }
        if (g.buildings.some(b => b.t === 'house' && b.lvl < 2 && b.done) && !seen['house lvl2']) { g.upgrade('house') || want('house up'); continue; }
        if (g.buildings.some(b => b.t === 'mill' && b.ruin)) { g.restore('mill') || want('mill'); continue; }
        if (g.buildings.some(b => b.t === 'garden' && b.ruin)) { g.restore('garden') || want('garden'); continue; }
        if (!has('explorer')) { if (!g.lock('explorer')) g.build('explorer') || want('explorer'); else want('explorer unlock'); continue; }
        if (!g.foundC && done('explorer') && !seen.bridgeC) { if (g.wood >= 6) { const r = g.bridgeTo(33, 10, 37, 10); if (!r) seen.bridgeC = T(); else log.push('bridgeC fail ' + r); } else want('bridgeC'); continue; }
        if (step % 6 === 0) log.push('   ' + T() + 's idle state [w' + g.wood + ' p' + g.planks + ' s' + g.stone + ' f' + g.food + ' pop' + g.pop + ' free' + g.free + '] last want ' + lastWant);
      }
      return log.join('\n') + '\nWAITS (s spent wanting): ' + JSON.stringify(waits) + '\nEND [w' + g.wood + ' p' + g.planks + ' s' + g.stone + ' f' + g.food + ' pop' + g.pop + '] trees ' + Array.from(g.obj).filter(v => v === 1).length + ' bushes ' + Array.from(g.obj).filter(v => v === 5).length + '/' + Array.from(g.obj).filter(v => v === 6).length; });
    console.log(out);
  });
};
