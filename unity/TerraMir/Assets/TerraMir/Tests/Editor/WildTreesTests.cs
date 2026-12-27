using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1002: the four looks of the tree of the jungle
    public class WildTreesTests
    {
        static MeshData[] grove; static MeshData Tree(bool far) { grove ??= MeshSet.Read(Resources.Load<TextAsset>("TerraMir/groves454").bytes).meshes; return grove.First(m => m.name == (far ? Lianas.TREE + "__lod" : Lianas.TREE)); }
        static readonly Dictionary<(int, bool), MeshData> made = new Dictionary<(int, bool), MeshData>(); static MeshData Of(int look, bool far) { if (!made.TryGetValue((look, far), out var m)) made[(look, far)] = m = WildTrees.Make(Tree(far), WildTrees.Of(Tree(false), look), far); return m; }

        // birds, monkeys and nests sit on the crown as it is measured: it is the same under every look
        [Test]
        public void TheCrownIsTheSameUnderEveryLook()
        {
            for (int look = 0; look < WildTrees.LOOKS; look++) foreach (bool far in new[] { false, true })
            {
                var tree = Tree(far); var m = Of(look, far); string what = look + (far ? " far" : ""); Assert.AreEqual(m.n * 3, m.pos.Length); Assert.AreEqual(m.n * 3, m.nor.Length); Assert.AreEqual(m.n * 3, m.col.Length); Assert.AreEqual(m.n * 3, m.twig.Length); Assert.IsTrue(m.idx.All(k => k >= 0 && k < m.n), what);
                for (int k = 0; k < tree.n * 3; k++) Assert.AreEqual(tree.pos[k], m.pos[k], what); for (int k = 0; k < tree.idx.Length; k++) Assert.AreEqual(tree.idx[k], m.idx[k], what); Assert.IsTrue(m.pos.Concat(m.nor).Concat(m.col).All(v => !float.IsNaN(v) && !float.IsInfinity(v)), what); Assert.IsTrue(m.col.All(c => c >= 0 && c <= 1.35f), what);
                Assert.That((m.idx.Length - tree.idx.Length) / 3, far ? Is.InRange(200, 1100) : Is.InRange(700, 4200), what + ": triangles more"); double High(MeshData d) => Enumerable.Range(0, d.n).Max(v => d.pos[v * 3 + 1]); double Wide(MeshData d) => Enumerable.Range(0, d.n).Max(v => TerraMath.JsHypot(d.pos[v * 3], d.pos[v * 3 + 2])); Assert.Less(High(m) - High(tree), .22, what); Assert.Less(Wide(m), 1.4, what);
            }
        }

        // what hangs down ends over the heads of the people; only the roots are lower
        [Test]
        public void NothingHangsIntoAFace()
        {
            for (int look = 0; look < WildTrees.LOOKS; look++) foreach (bool far in new[] { false, true }) { var tree = Tree(far); var m = Of(look, far); for (int v = tree.n; v < m.n; v++) if (TerraMath.JsHypot(m.pos[v * 3], m.pos[v * 3 + 2]) > .45) Assert.Greater(m.pos[v * 3 + 1], Lianas.HEADS - .13, "look " + look); }
        }

        [Test]
        public void BlossomsLieAllOverTheCrown()
        {
            foreach (int look in new[] { WildTrees.CORAL, WildTrees.LILAC })
            {
                var dress = WildTrees.Of(Tree(false), look); Assert.That(dress.Spots.Count, Is.InRange(WildTrees.BUNCHES * 3 / 4, WildTrees.BUNCHES)); for (int side = 0; side < 4; side++) { double a = Math.PI / 2 * side; Assert.Greater(dress.Spots.Count(p => p.At[0] * Math.Cos(a) + p.At[2] * Math.Sin(a) > .25), 5); }
                foreach (var (at, o) in dress.Spots) { Assert.AreEqual(1, Math.Sqrt(o.Sum(x => x * x)), 1e-6); if (o[1] < .7) continue; Assert.IsTrue(Lianas.Leaves(Tree(false), at[0], at[2], out _, out double high)); Assert.AreEqual(high, at[1], .12, "on the leaves"); } Assert.IsFalse(dress.Lines.Any(l => l.Blooms), "one kind of flower on a tree");
            }
            Assert.AreEqual(0, WildTrees.Of(Tree(false), WildTrees.LIANAS).Spots.Count); Assert.GreaterOrEqual(WildTrees.Of(Tree(false), WildTrees.MOSS).Spots.Count, 4);
        }

        [Test]
        public void TheLooksAreMixedInEveryWood()
        {
            var land = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text)); land.ArtRevision = 455; var all = new int[WildTrees.LOOKS]; int n = 0, alike = 0, pairs = 0; bool Wild(int c) => land.Obj[c] == Flora.T_TREE && Flora.TreeZone(c, land.W, 455) == Lianas.TREE;
            for (int c = 0; c < land.N; c++) { if (!Wild(c)) continue; int i = c % land.W, j = c / land.W, look = WildTrees.Look(i, j); Assert.AreEqual(look, WildTrees.Look(i, j)); Assert.AreEqual(WildTrees.LIANAS, WildTrees.Look(i, j, true), "a golden tree has blossoms of its own"); all[look]++; n++; if (i + 1 < land.W && Wild(c + 1)) { pairs++; if (WildTrees.Look(i + 1, j) == look) alike++; } }
            Assert.Greater(n, 100); Assert.That(all[WildTrees.LIANAS] / (double)n, Is.InRange(.32, .52)); for (int k = 1; k < WildTrees.LOOKS; k++) Assert.That(all[k] / (double)n, Is.InRange(.09, .34), "look " + k); if (pairs > 20) Assert.Less(alike, pairs * .5, "neighbours differ"); Assert.AreEqual(WildTrees.LOOKS, Enumerable.Range(0, WildTrees.LOOKS).Select(WildTrees.Key).Distinct().Count()); Assert.AreEqual(Lianas.TREE, WildTrees.Key(WildTrees.LIANAS));
        }

        [Test]
        public void EveryFaceLooksTheWayItsLightComesFrom()
        {
            for (int look = 1; look < WildTrees.LOOKS; look++)
            {
                var tree = Tree(false); var m = Of(look, false); int right = 0, all = 0; for (int t = tree.idx.Length; t < m.idx.Length; t += 3)
                {
                    double[] P(int k) => new double[] { m.pos[m.idx[t + k] * 3], m.pos[m.idx[t + k] * 3 + 1], m.pos[m.idx[t + k] * 3 + 2] }; double[] a = P(0), b = P(1), c = P(2), g = { (b[1] - a[1]) * (c[2] - a[2]) - (b[2] - a[2]) * (c[1] - a[1]), (b[2] - a[2]) * (c[0] - a[0]) - (b[0] - a[0]) * (c[2] - a[2]), (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0]) }; double dot = 0; for (int k = 0; k < 3; k++) for (int q = 0; q < 3; q++) dot += g[q] * m.nor[m.idx[t + k] * 3 + q]; if (Math.Abs(dot) < 1e-12) continue; all++; if (dot > 0) right++;
                }
                Assert.Greater(right, all * .97, "look " + look);
            }
        }
    }
}
