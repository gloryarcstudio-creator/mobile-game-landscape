// Fast-forward bot: plays the opening the way the goals suggest and logs when each milestone lands.
const SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  await run('bal40', 844, 390, async page => {
    if (await page.locator('#helpGo').isVisible()) await page.click('#helpGo'); // since v265 help is hidden at start
    const out = await page.evaluate(() => { const g = window.__game, log = [], seen = {}; const T = () => Math.round(g.time);
      const mark = (k) => { if (!seen[k]) { seen[k] = T(); log.push(T() + 's  ' + k + '  [w' + g.wood + ' p' + g.planks + ' s' + g.stone + ' f' + g.food + ' pop' + g.pop + ' free' + g.free + ']'); } };
      const has = t => g.buildings.some(b => b.t === t), done = t => g.buildings.some(b => b.t === t && b.done && !b.ruin), count = t => g.buildings.filter(b => b.t === t).length;
      const t0 = g.time; g.setEarth(); let waits = {}, lastWant = '';
      const want = (k) => { lastWant = k; waits[k] = (waits[k] || 0) + 5; };
      let gPrev = -1; for (let step = 0; step < 300; step++) { // 50 minutes of game time
        g.sim(5); { const fs = g.finds; if (fs !== seen.fs) { seen.fs = fs; log.push(T() + 's  FINDS ' + fs); } }
        { const gi = g.goalIdx(); if (gi !== gPrev) { log.push(T() + 's  GOAL ' + gi + '  [w' + g.wood + ' p' + g.planks + ' s' + g.stone + ' f' + g.food + ' pop' + g.pop + ' free' + g.free + '] ' + g.comfortInfo); gPrev = gi; } if (gi >= 14) { const dd = g.deeds, st = () => ' [w' + g.wood + ' p' + g.planks + ' s' + g.stone + ' f' + g.food + ' pop' + g.pop + '/' + g.popCap() + ' free' + g.free + ']';
          if (!seen.fin) { seen.fin = T(); log.push(T() + 's  FINALE' + st()); }
          dd.forEach((v, k) => { if (v === '✓' && !seen['d' + k]) { seen['d' + k] = T(); log.push(T() + 's  DEED ' + (k + 1) + ' done' + st()); } });
          if (dd.every(v => v === '✓')) { log.push(T() + 's  ALL DEEDS DONE'); break; }
          if (step % 36 === 0) log.push('   ' + T() + 's deeds ' + dd.join(' ') + st() + ' last want ' + lastWant + ' wish ' + (g.wish ? g.wish.ty : '-') + ' n' + g.wishN);
          const H = g.heights, O = g.obj, free = c => H[c] >= 2 && !g.bld[c] && !O[c] && !g.rock[c] && !g.pathM[c] && !g.hiddenAt(c), cellsNear = (b, r) => { const a = []; for (let y = b.j - r; y <= b.j + 1 + r; y++) for (let x = b.i - r; x <= b.i + 1 + r; x++) if (x > 0 && y > 0 && x < 49 && y < 23) a.push(y * 50 + x); return a; };
          const hall = g.buildings[0], houses = g.buildings.filter(b => b.t === 'house' && b.done);
          for (const k of ['lumber', 'gather', 'fisher', 'quarry', 'sawmill', 'farm', 'carpenter', 'weaver', 'bakery', 'tools']) if (done(k) && g.free >= 1) g.workers(k, 2);
          // wishes: do the simple ones, skip the rest
          if (g.wish) { const w = g.wish; if (w.dk && w.ty !== 'shore') { for (const c of cellsNear(w, w.r)) if (g.decorPut(w.dk, c % 50, (c - c % 50) / 50)) break; } else if (w.ty === 'path') { for (const c of cellsNear(w, 1)) if (g.pathAt(c % 50, (c - c % 50) / 50)) break; } else if (w.ty === 'hill') { g.earth('raise', cellsNear(w, 4).filter(c => free(c) && H[c] < 5).slice(0, 3)); } else if (w.ty === 'pond') { g.earth('lower', cellsNear(w, 4).filter(c => free(c) && H[c] === 2).slice(0, 3)); } else { g.skipWish(); g.wishT = 3; } }
          if (!g.wish && seen.wn !== g.wishN) { seen.wn = g.wishN; g.wishT = 3; }
          // one of every kind
          let acted = false;
          for (const k of ['store', 'fisher', 'pier', 'farm', 'weaver', 'quarry', 'sawmill', 'carpenter', 'market', 'bakery', 'tools', 'explorer']) if (!has(k)) { if (!g.build(k)) { want(k); if (!seen['w' + k] || step % 60 === 0) { seen['w' + k] = 1; log.push(T() + 's  ' + k + ' fails: ' + g.whyNot(k) + st()); } } acted = true; break; }
          if (acted) continue;
          if (!has('museum') && !g.lock('museum')) { if (g.build('museum')) log.push(T() + 's  museum placed' + st()); else want('museum'); }
          for (const k of ['light', 'pavil', 'tower']) if (g.buildings.some(x => x.t === k && x.ruin)) { if (g.restore(k)) log.push(T() + 's  restoring ' + k + st()); else want(k); break; }
          for (const k of ['light', 'pavil', 'tower']) if (done(k)) mark(k + ' restored');
          if (done('tower') && !g.isle.includes('found true')) { g.revealIsle(true); mark('isle revealed ' + g.isle); }
          if (g.isle.includes('found true') && g.buildings.some(x => x.t === 'obs' && x.ruin)) { if (!seen.isleBr) { const r = g.isleBridge(); log.push(T() + 's  isle bridge: ' + r); if (!r.startsWith('none')) seen.isleBr = 1; } if (seen.isleBr) { if (g.restore('obs')) log.push(T() + 's  restoring obs' + st()); else want('obs'); } }
          if (done('obs')) mark('obs restored');
          if (dd[14] !== '✓' && done('pier')) { const sh = g.ship; if (!sh.startsWith('dock')) { const r = g.shipNow(); if (!seen.shipR) { seen.shipR = 1; log.push(T() + 's  ship: ' + r + ' | ' + g.ship); } } else if (sh.startsWith('dock')) { if (g.shipBuy()) log.push(T() + 's  bought from ship: ' + g.rare + st()); else want('ship price'); }
            const stock = JSON.parse(g.rare); for (const k of Object.keys(stock)) if (stock[k] > 0) { let put = false; for (const h of houses) { for (const c of cellsNear(h, 3)) if (g.decorPut(k, c % 50, (c - c % 50) / 50)) { put = true; break; } if (put) break; } if (!put) want('rare spot'); } }
          if (dd[5] !== '✓') { let up = false; for (const k of ['lumber', 'gather', 'fisher', 'quarry', 'sawmill', 'farm', 'store', 'market']) if (g.upgrade(k)) { up = true; break; } if (!up) want('upgrade5'); }
          if (dd[6] !== '✓') { if (!g.upgrade('house')) want('house up3'); }
          if (g.pop >= g.popCap() && g.pop < 20) { if (!g.upgrade('house') && !g.build('house')) want('more room'); }
          if (dd[1] !== '✓') { let put = false; for (const h of houses) { for (const c of cellsNear(h, 3)) if (g.decorPut('flower', c % 50, (c - c % 50) / 50)) { put = true; break; } if (put) break; } if (!put) want('decor12'); }
          if (dd[2] !== '✓') { let n = 0; for (const c of cellsNear(hall, 7)) { if (n >= 8) break; if (free(c) && g.pathAt(c % 50, (c - c % 50) / 50)) n++; } }
          if (dd[3] !== '✓' && g.wood >= 8 && step % 3 === 0) { let ok = false; for (let j = 2; j < 22 && !ok; j++) for (let i = 2; i < 48 && !ok; i++) { if (H[j * 50 + i] < 2 || g.hiddenAt(j * 50 + i)) continue; for (const d of [[1, 0], [0, 1]]) { let n = 1; while (n <= 6 && H[(j + d[1] * n) * 50 + i + d[0] * n] <= 1) n++; if (n < 2 || n > 6) continue; const bi = i + d[0] * n, bj = j + d[1] * n; if (bi > 48 || bj > 22 || H[bj * 50 + bi] < 2) continue; if (g.bridgeTo(i, j, bi, bj) === '') { ok = true; log.push(T() + 's  bridge ' + g.bridgesN + ' at ' + i + ',' + j + ' -> ' + bi + ',' + bj); break; } } } if (!ok) want('bridge3'); }
          if (dd[4] !== '✓') { for (const c of g.secrets) if (!g.hiddenAt(c)) { const r = g.earth('lower', [c]); if (!seen['sec' + c]) { seen['sec' + c] = 1; log.push(T() + 's  cache at ' + c % 50 + ',' + (c - c % 50) / 50 + ' h' + H[c] + ': ' + r + ' | ' + g.earthWhy(c)); } } }
          const quiet = c => free(c) && g.reach[c] && c % 50 > 2 && c % 50 < 47 && c > 150 && c < 1050 && cellsNear({ i: c % 50, j: (c - c % 50) / 50 }, 1).every(q => !g.bld[q]);
          if (!g.finds.startsWith('4') && step % 2 === 0) { seen.dig = seen.dig || {}; const cs = []; for (let c = 0; c < 1200 && cs.length < 2; c++) if (quiet(c) && H[c] >= 3 && H[c] === g.baseH[c] && !seen.dig[c]) cs.push(c); if (cs.length) { const r = g.earth('lower', cs); if (!r.startsWith('ok')) cs.forEach(c => { seen.dig[c] = 1; }); } } // since v59 a change that cuts residents off a cell is refused: skip those cells next time
          if (dd[11] !== '✓' && step % 2 === 0) { const need = 5 - parseInt(dd[11]), a1 = [], a0 = []; for (let c = 0; c < 1200; c++) if (quiet(c) && H[c] < 5 && g.baseH[c] >= 2) { if (H[c] - g.baseH[c] === 1) a1.push(c); else if (H[c] === g.baseH[c] && H[c] <= 3) a0.push(c); } const cs = a1.concat(a0).slice(0, need); seen.hill = (seen.hill || []).concat(cs); const r = g.earth('raise', cs); if (!seen['hr' + r]) { seen['hr' + r] = 1; log.push(T() + 's  hill raise ' + cs.join(',') + ': ' + r + ' | ' + cs.map(c => 'h' + H[c] + ' base' + g.baseH[c] + ' ' + g.earthWhy(c, 1)).join('; ') + ' a1 ' + a1.length + ' a0 ' + a0.length); } }
          if (dd[10] !== '✓' && step % 2 === 1) { const need = 6 - parseInt(dd[10]), cs = []; for (let c = 1199; c >= 0 && cs.length < need; c--) if (quiet(c) && H[c] === 2 && g.baseH[c] === 2 && !(seen.hill || []).includes(c)) cs.push(c); const r = g.earth('lower', cs); if (!seen['pl' + r]) { seen['pl' + r] = 1; log.push(T() + 's  pond lower ' + cs.length + ': ' + r); } }
          if (dd[9] !== '✓' && dd[10] === '✓' && dd[11] === '✓') { seen.tried = seen.tried || {}; let n = 0, okN = 0; const cand = []; for (let c = 0; c < 1200; c++) if (free(c) && H[c] === g.baseH[c] && H[c] < 5 && !seen.tried[c]) cand.push(c); for (const c of cand) { if (n >= 6) break; n++; const r = g.earth('raise', [c]); if (r.startsWith('ok')) okN++; else { seen.tried[c] = 1; if (!seen['rs' + r]) { seen['rs' + r] = 1; log.push(T() + 's  reshape refused at ' + c % 50 + ',' + (c - c % 50) / 50 + ': ' + r); } } } if (step % 12 === 0) log.push(T() + 's  reshape candidates ' + cand.length + ' ok ' + okN + ' free cells ' + Array.from(H).filter((h, c) => free(c)).length + ' unchanged free ' + Array.from(H).filter((h, c) => free(c) && h === g.baseH[c]).length); }
          continue; }
        }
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
        // late game: path, work upgrade, old quarry, furniture, cloth, decorations
        if (!seen.path && done('house')) { const h = g.buildings.find(b => b.t === 'house'); for (let y = -2; y <= 3 && !seen.path; y++) for (let x = -2; x <= 3 && !seen.path; x++) if (g.pathAt(h.i + x, h.j + y)) seen.path = 1; }
        if (!seen.up && done('lumber')) { if (g.upgrade('lumber')) seen.up = 1; else want('work upgrade'); }
        if (g.foundC && g.buildings.some(b => b.t === 'oldq' && b.ruin)) { g.restore('oldq') || want('oldq'); continue; }
        if (!has('store') && !g.lock('store')) { if (!g.build('store')) { want('store'); if (!seen.sw) { seen.sw = 1; log.push(T() + 's  store fails: ' + g.whyNot('store') + ' / carp ' + g.whyNot('carpenter') + ' / weaver ' + g.whyNot('weaver')); } } continue; }
        if (!has('carpenter')) { if (!g.lock('carpenter')) { if (!g.build('carpenter')) { want('carpenter'); if (step % 40 === 0 && log.length < 400) log.push(T() + 's  carpenter fails: ' + g.whyNot('carpenter') + ' [w' + g.wood + ' p' + g.planks + ']'); } } else want('carpenter unlock'); continue; }
        if (!has('weaver')) { if (!g.lock('weaver')) { if (!g.build('weaver')) { want('weaver'); if (step % 40 === 0) log.push(T() + 's  weaver fails: ' + g.whyNot('weaver') + ' [w' + g.wood + ' p' + g.planks + ']'); } } else want('weaver unlock'); continue; }
        if (done('carpenter') && g.free >= 1) g.workers('carpenter', 1); if (done('weaver') && g.free >= 1) g.workers('weaver', 1); if (done('farm') && g.free >= 1) g.workers('farm', 1); if (done('sawmill') && g.free >= 1) g.workers('sawmill', 1);
        if (g.foundC && step % 4 === 0) { const hs = g.buildings.filter(b => b.t === 'house' && b.done); let put = false; for (const h of hs) { for (let y = -2; y <= 3 && !put; y++) for (let x = -2; x <= 3 && !put; x++) if (g.decorPut(step % 8 === 0 ? 'lantern' : 'flower', h.i + x, h.j + y)) put = true; if (put) break; } if (!put) want('decor'); }
        if (step % 24 === 0 && g.goalIdx() === 13) log.push(T() + 's   cozy ' + g.comfortInfo + ' [w' + g.wood + ' p' + g.planks + ' s' + g.stone + ' f' + g.food + ' free' + g.free + ']');
        if (step % 6 === 0 && false) log.push('   ' + T() + 's idle state [w' + g.wood + ' p' + g.planks + ' s' + g.stone + ' f' + g.food + ' pop' + g.pop + ' free' + g.free + '] last want ' + lastWant);
      }
      return log.join('\n') + '\nWAITS (s spent wanting): ' + JSON.stringify(waits) + '\nOLD ' + g.buildings.filter(b => ['light', 'pavil', 'tower', 'museum'].includes(b.t)).map(b => b.t + '@' + b.i + ',' + b.j + ' ruin ' + b.ruin + ' done ' + b.done + ' prog ' + (b.prog || 0).toFixed(2) + ' nb ' + b.nb + ' reach ' + g.reach[b.j * 50 + b.i]).join('; ') + ' | DBG ' + g.shipDbg() + ' | SHIP ' + g.ship + ' rare ' + g.rare + ' placed ' + Array.from(g.obj).filter(v => v >= 17 && v <= 21).length + ' shipNow ' + g.shipNow() + ' then ' + g.ship + ' buy ' + g.shipBuy() + ' ' + g.rare + ' | free folk states ' + JSON.stringify(g.folk.filter(f => f.role < 0).slice(0, 8).map(f => f.state + '/' + (f.job ? f.job.kind : '-') + '/' + (f.rest ? 'rest' : ''))) + '\nEND [w' + g.wood + ' p' + g.planks + ' s' + g.stone + ' f' + g.food + ' pop' + g.pop + '] trees ' + Array.from(g.obj).filter(v => v === 1).length + ' bushes ' + Array.from(g.obj).filter(v => v === 5).length + '/' + Array.from(g.obj).filter(v => v === 6).length; });
    console.log(out); await page.waitForTimeout(2500);
    await page.evaluate(() => { for (const id of ['finale', 'journal']) document.getElementById(id).hidden = true; });
    for (const [t, e, d] of [['museum', 0, 9]]) { await page.evaluate(([t, e, d]) => { const g = window.__game, b = g.buildings.find(x => x.t === t); g.setEve(e ? 1 : 0); g.cam.tx = b.i + 1; g.cam.tz = b.j + 2; g.cam.dist = d; g.applyCam(); }, [t, e, d]); await page.waitForTimeout(3000); await page.screenshot({ path: SP + 's40-bot-' + t + '.png' }); } console.log('FINALE sheet open:', await page.evaluate(() => !document.getElementById('finale').hidden + ' | ' + [...document.querySelectorAll('#finList .goal')].map(e => e.textContent.replace(/^·/, '')).join('; ') + ' | task chip: ' + document.getElementById('taskBtn').textContent));
  });
};
