using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1082: the buildings are made by several threads at once (Runtime/Hands), beside the game: each has to come out as if it had been made alone
    public class SideBySideTests
    {
        // all that comes of one model in one number, what has been noted while it was made (leaves, planks, straw) with it
        static long Sum(Action<List<double>, List<double>, List<double>, List<int>, List<int>> make)
        {
            var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); var rest = new List<int>(); Leafage.Listen(); Planks.Listen(); Hamlets.Listen(); make(pos, nor, col, tri, rest);
            long sum = 17; void Add(long v) { unchecked { sum = (sum ^ v) * 1099511628211L; sum ^= sum >> 29; } } void All(List<double> l) { Add(l.Count); foreach (double v in l) Add(BitConverter.DoubleToInt64Bits(v)); }
            All(pos); All(nor); All(col); Add(tri.Count); foreach (int k in tri) Add(k); foreach (int k in rest) Add(k); foreach (var (k, u, v) in Hamlets.Laid(pos)) { Add(k); Add(BitConverter.DoubleToInt64Bits(u)); Add(BitConverter.DoubleToInt64Bits(v)); }
            var wood = Planks.Grain(pos, 1); if (wood != null) foreach (int k in wood.At) Add(k); var leaves = Leafage.Refine(pos, nor, col, tri); if (leaves != null) foreach (int k in leaves.At) Add(k); All(pos); return sum;
        }

        static List<(string name, Func<long> make)> Works()
        {
            var all = new List<(string, Func<long>)>(); var pages = new Dictionary<string, (float[] p, float[] c)>(); foreach (var m in MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes) if (m.name.StartsWith("bld_") || m.name.StartsWith("wm_")) pages[m.name] = (m.pos, m.col); foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/restored").bytes)) pages[b.Type] = (b.Pos, b.Col);
            foreach (var q in pages) all.Add((q.Key, () => Sum((p, n, c, t, r) => Fittings.Strip(q.Key, q.Value.p, q.Value.c, r, p, n, c, t))));
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (Tumbledown.Has(b)) all.Add((b.Type + ", a ruin", () => Sum((p, n, c, t, r) => Tumbledown.Strip(b, r, p, n, c, t))));
            foreach (string key in Mysteries.LIST.Select(m => m.Key)) foreach (Monuments.Of part in Enum.GetValues(typeof(Monuments.Of))) all.Add((key + part, () => Sum((p, n, c, t, r) => Monuments.Make(key, part, p, n, c, t))));
            foreach (string own in new[] { Reaping.MADE, Larder.MADE, Reindeer.MADE, Ptarmigans.MADE, DogTeam.MADE, CamelTrain.MADE, Flamingos.MADE, Jerboas.MADE, Ibexes.MADE, Marmots.MADE, Climbers.MADE, Morphos.MADE, Frigatebirds.MADE }.SelectMany(q => q)) all.Add((own, () => Sum((p, n, c, t, r) => Herds.Shape(own, p, n, c, t))));      // step U1083
            using (var rd = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("TerraMir/village455").bytes)))      // the island's own houses
            {
                bool indexed = Encoding.ASCII.GetString(rd.ReadBytes(4)) == "V451"; int models = rd.ReadInt32(); for (int k = 0; k < models; k++)
                {
                    string key = Encoding.UTF8.GetString(rd.ReadBytes(rd.ReadInt32())); int n = rd.ReadInt32(), m = indexed ? rd.ReadInt32() : n; var v = new float[n * 11]; for (int j = 0; j < v.Length; j++) v[j] = rd.ReadSingle(); var p = new float[m * 3]; var c = new float[m * 3];
                    for (int j = 0; j < m; j++) { int at = indexed ? rd.ReadUInt16() : j; for (int i = 0; i < 3; i++) { p[j * 3 + i] = v[at * 11 + i]; c[j * 3 + i] = (float)Evening.ToLinear(v[at * 11 + 8 + i]); } } if (Cottages.Is(key)) all.Add((key, () => Sum((o, u, l, t, r) => Cottages.Make(key, p, c, r, o, u, l, t))));
                }
            }
            return all;
        }

        // step U1083: the pictures the game paints itself, while the models are made (Runtime/Paints)
        [Test]
        public void PicturesPaintedAtOnce()
        {
            var paint = new Func<byte[]>[] { Pelts.Grain, Corollas.Picture, Fronds.Picture, Barks.Picture, Needles.Picture, Mosses.Picture, Pinnate.Leaf, Pinnate.Wood, Downs.Picture }; var got = new byte[paint.Length][]; string fault = null;
            var threads = Enumerable.Range(0, paint.Length).Select(k => new Thread(() => { try { got[k] = paint[k](); } catch (Exception e) { fault = e.ToString(); } }, 1 << 24)).ToList(); foreach (var t in threads) t.Start(); foreach (var t in threads) t.Join(); Assert.IsNull(fault);
            for (int k = 0; k < paint.Length; k++) CollectionAssert.AreEqual(paint[k](), got[k], "picture " + k);
        }

        [Test]
        public void ModelsMadeAtOnceAreThoseMadeOneByOne()
        {
            var works = Works(); Assert.Greater(works.Count, 100); var beside = new long[2][]; for (int round = 0; round < 2; round++)      // first at once, so that nothing has been made before it is asked for by several; the second time each has other neighbours
            {
                var got = beside[round] = new long[works.Count]; int next = -1, step = round == 0 ? 1 : new[] { 7, 11, 13, 17 }.First(q => works.Count % q != 0); string fault = null;
                var threads = Enumerable.Range(0, 4).Select(i => new Thread(() => { try { while (true) { int k = Interlocked.Increment(ref next); if (k >= works.Count) return; int at = (int)((long)k * step % works.Count); got[at] = works[at].make(); } } catch (Exception e) { fault = e.ToString(); } }, 1 << 24)).ToList();
                foreach (var t in threads) t.Start(); foreach (var t in threads) t.Join(); Assert.IsNull(fault);
            }
            for (int k = 0; k < works.Count; k++) { long alone = works[k].make(); Assert.AreEqual(alone, beside[0][k], works[k].name); Assert.AreEqual(alone, beside[1][k], works[k].name + ", the second time"); } Assert.Greater(beside[0].Distinct().Count(), works.Count * .7);
        }
    }
}
