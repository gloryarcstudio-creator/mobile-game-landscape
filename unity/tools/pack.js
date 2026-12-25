// The models of a file TMB1 (export-world.js), each deflated by itself (step U876): the game holds the packed numbers of the animals and unpacks a model when it is first seen. Sixteen megabytes become less than two.
//   node unity/tools/pack.js FILE.bytes     packs it in its place; export-world.js uses pack() itself
// Little-endian: "TMB2", int count; per model as in TMB1 up to the number of its corners n; then float[6], the lowest and the highest corner of its box where it stands, int length, and the deflated float[3n]
// positions and float[3n] colours. TerraMir.Core.BuildingMesh reads both.
const fs = require('fs'), zlib = require('zlib');
const i32 = v => { const b = Buffer.alloc(4); b.writeInt32LE(v); return b; };
function pack(file) {
  if (file.toString('latin1', 0, 4) !== 'TMB1') throw new Error('not TMB1'); const count = file.readInt32LE(4), out = [Buffer.from('TMB2'), i32(count)];
  for (let q = 0, at = 8; q < count; q++) {
    const from = at; at += 4 + file.readInt32LE(at) + 16; const m = at; at += 64; const n = file.readInt32LE(at); at += 4; out.push(file.subarray(from, at)); const M = k => file.readFloatLE(m + k * 4);
    const least = [Infinity, Infinity, Infinity], most = [-Infinity, -Infinity, -Infinity];
    for (let k = 0; k < n; k++) {
      const p = [0, 4, 8].map(d => file.readFloatLE(at + k * 12 + d)); for (let a = 0; a < 3; a++) { const x = M(a) * p[0] + M(4 + a) * p[1] + M(8 + a) * p[2] + M(12 + a); least[a] = Math.min(least[a], x); most[a] = Math.max(most[a], x); }
    }
    const box = Buffer.alloc(24); if (n) [...least, ...most].forEach((x, k) => box.writeFloatLE(x, k * 4)); const packed = zlib.deflateRawSync(file.subarray(at, at + n * 24), { level: 9 }); at += n * 24; out.push(box, i32(packed.length), packed);
  }
  return Buffer.concat(out);
}
module.exports = { pack };
if (require.main === module) for (const f of process.argv.slice(2)) { const was = fs.readFileSync(f), now = pack(was); fs.writeFileSync(f, now); console.log(f, was.length, '->', now.length); }
