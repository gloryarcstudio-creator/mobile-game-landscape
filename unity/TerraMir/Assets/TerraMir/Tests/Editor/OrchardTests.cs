using NUnit.Framework;
using System;
using System.Linq;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U937: the old apple trees of the garden house are there while their apples are ripe, too
    public class OrchardTests
    {
        static MeshData Bloom(string name = "blossom") => MeshSet.Read(Resources.Load<TextAsset>("TerraMir/groves454").bytes).meshes.First(m => m.name == name);

        [Test]
        public void AnOldTreeIsDrawnWhateverItCarries()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var old = Enumerable.Range(0, land.N).Where(c => Orchard.Old(land.Obj[c])).ToList(); Assert.AreEqual(4, old.Count);
            foreach (int ripe in new[] { 0, 1, 3, 4 })
            {
                for (int k = 0; k < old.Count; k++) land.Obj[old[k]] = (byte)(k < ripe ? Flora.T_FRUIT : Flora.T_ORCHARD); var all = Flora.Build(land, lands); Assert.AreEqual(ripe, all[Orchard.RIPE].Count); Assert.AreEqual(4 - ripe, all["blossom"].Count);
                CollectionAssert.AreEquivalent(old, all[Orchard.RIPE].Concat(all["blossom"]).Select(p => p.Cell).ToList());
            }
            var there = Flora.Build(land, lands)[Orchard.RIPE][0]; land.Obj[there.Cell] = Flora.T_ORCHARD; var before = Flora.Build(land, lands)["blossom"].First(p => p.Cell == there.Cell); Assert.AreEqual(before.X, there.X); Assert.AreEqual(before.Rot, there.Rot); Assert.AreEqual(before.Scale, there.Scale);
        }

        [Test]
        public void ThePagesOwnWorldIsAsItWas()
        {
            var land = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text)); Assert.IsFalse(Orchard.Bears(land)); Assert.IsFalse(Flora.Build(land, Lands.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text), land)).ContainsKey(Orchard.RIPE));
        }

        [Test]
        public void ApplesHangWhereTheFlowersWere()
        {
            var bloom = Bloom(); var at = Orchard.Places(bloom); Assert.That(at.Count, Is.InRange(18, 45)); foreach (bool far in new[] { false, true })
            {
                var tree = far ? Bloom("blossom__lod") : bloom; var m = Orchard.Ripe(tree, at, far); Assert.AreEqual(m.n * 3, m.pos.Length); Assert.AreEqual(m.n * 3, m.nor.Length); Assert.AreEqual(m.n * 3, m.col.Length); Assert.AreEqual(m.n * 3, m.twig.Length); Assert.IsTrue(m.idx.All(k => k >= 0 && k < m.n)); Assert.IsTrue(m.pos.Concat(m.nor).All(v => !float.IsNaN(v)));
                Assert.IsFalse(Enumerable.Range(0, m.n).Any(v => m.col[v * 3] > .9f && m.col[v * 3 + 1] < .55f), "a flower is left"); int red = Enumerable.Range(0, m.n).Count(v => m.col[v * 3] > .3f && m.col[v * 3 + 1] < .12f); Assert.Greater(red, at.Count * 5); Assert.Less(m.idx.Length / 3, far ? 1400 : 5200);
                double Wide(MeshData d, int q) => Enumerable.Range(0, d.n).Max(v => d.pos[v * 3 + q]) - Enumerable.Range(0, d.n).Min(v => d.pos[v * 3 + q]); for (int q = 0; q < 3; q++) Assert.AreEqual(Wide(bloom, q), Wide(m, q), .16, "the tree keeps its size");
            }
        }

        [Test]
        public void AnAppleIsSeenFromOutside()
        {
            // three.js: a triangle's corners go round against the clock when it is looked at
            var bloom = Bloom(); var at = Orchard.Places(bloom); var bare = Orchard.Ripe(bloom, new System.Collections.Generic.List<double[]>(), false); var m = Orchard.Ripe(bloom, at.Take(1).ToList(), false); int out_ = 0, all = 0;
            for (int t = bare.idx.Length; t < m.idx.Length; t += 3)
            {
                double[] P(int k) => new double[] { m.pos[m.idx[t + k] * 3], m.pos[m.idx[t + k] * 3 + 1], m.pos[m.idx[t + k] * 3 + 2] }; double[] a = P(0), b = P(1), c = P(2); double nx = (b[1] - a[1]) * (c[2] - a[2]) - (b[2] - a[2]) * (c[1] - a[1]), ny = (b[2] - a[2]) * (c[0] - a[0]) - (b[0] - a[0]) * (c[2] - a[2]), nz = (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0]); int v = m.idx[t];
                if (Math.Sqrt(nx * nx + ny * ny + nz * nz) < 1e-9) continue; all++; if (nx * m.nor[v * 3] + ny * m.nor[v * 3 + 1] + nz * m.nor[v * 3 + 2] > 0) out_++;
            }
            Assert.Greater(all, 70); Assert.AreEqual(all, out_);
        }
    }
}
