// The models of meshes.json and groves454.json as numbers (step U863): the text took the game eight readings of 14 megabytes at every start.
//   node unity/tools/models.js FILE.json     writes FILE.bytes beside it; export-world.js uses pack() itself
// Little-endian: "TMM1", int version, int count; per model: int name length, UTF-8 name, int n, int count, then seven lists, each an int length and its numbers: pos, nor, col, twig, own, first
// (floats) and idx (ints). TerraMir.Core.MeshSet.Read reads them.
const fs = require('fs');
function pack(set) {
  const out = []; const int = v => { const b = Buffer.alloc(4); b.writeInt32LE(v); out.push(b); };
  const list = (a, floats) => { a = a || []; int(a.length); const t = floats ? Float32Array.from(a) : Int32Array.from(a); out.push(Buffer.from(t.buffer, t.byteOffset, t.byteLength)); };
  out.push(Buffer.from('TMM1')); int(set.version || 0); int(set.meshes.length);
  for (const m of set.meshes) {
    const name = Buffer.from(m.name, 'utf8'); int(name.length); out.push(name); int(m.n); int(m.count || 0);
    for (const k of ['pos', 'nor', 'col', 'twig', 'own', 'first']) list(m[k], true); list(m.idx, false);
  }
  return Buffer.concat(out);
}
module.exports = { pack };
if (require.main === module) for (const f of process.argv.slice(2)) fs.writeFileSync(f.replace(/\.json$/, '') + '.bytes', pack(JSON.parse(fs.readFileSync(f, 'utf8'))));
