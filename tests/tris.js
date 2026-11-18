const bal = require('./bal.js');
module.exports = async (run) => {
  await bal(async (name, w, h, fn) => run('tris', w, h, async page => {
    const origLog = console.log; console.log = () => {}; await fn(page); console.log = origLog;
    const dump = async label => { await page.waitForTimeout(1500); const r = await page.evaluate(() => { const { scene, renderer } = window.__dbg; const rows = []; let tot = 0, n = 0;
      scene.traverse(o => { if (!o.isMesh && !o.isPoints && !o.isLine) return; let vis = true; for (let p = o; p; p = p.parent) if (!p.visible) vis = false; if (!vis) return; const g = o.geometry; let t = (g.index ? g.index.count : g.attributes.position.count) / 3; if (g.drawRange && isFinite(g.drawRange.count)) t = Math.min(t, g.drawRange.count / 3); const c = o.isInstancedMesh ? o.count : 1; if (!c) return; n++; tot += t * c;
        rows.push([Math.round(t * c), (o.isInstancedMesh ? 'inst x' + c + ' of ' + Math.round(t) : 'mesh') + ' sh' + (o.castShadow ? 1 : 0) + ' mat ' + o.material.type + (o.material.transparent ? ' transp' : '') + ' col ' + (o.material.color ? o.material.color.getHexString() : '') + (o.parent && o.parent !== scene ? ' (in group of ' + o.parent.children.length + ')' : '')]); });
      rows.sort((a, b) => b[0] - a[0]); return { tot: Math.round(tot), n, info: renderer.info.render.calls + ' calls ' + renderer.info.render.triangles + ' tris; shadow ' + renderer.shadowMap.enabled + ' auto ' + renderer.shadowMap.autoUpdate + ' pr ' + renderer.getPixelRatio(), rows: rows.slice(0, 22).map(r => r[0] + '  ' + r[1]) }; });
      console.log('== ' + label + ': visible meshes ' + r.n + ', scene tris ' + r.tot + ' | ' + r.info); console.log('   ' + r.rows.join('\n   ')); };
    await dump('high gfx');
    await page.click('#helpBtn', { force: true }); await page.click('#gfxBtn', { force: true }); await page.waitForTimeout(500); console.log(await page.evaluate(() => document.getElementById('gfxBtn').textContent)); await dump('after gfx toggle');
  }));
};
