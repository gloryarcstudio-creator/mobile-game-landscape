using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U959: the lianas on the trees of the jungle
    public class LianasTests
    {
        static MeshData[] grove; static MeshData Tree(bool far = false) { grove ??= MeshSet.Read(Resources.Load<TextAsset>("TerraMir/groves454").bytes).meshes; return grove.First(m => m.name == (far ? Lianas.TREE + "__lod" : Lianas.TREE)); }

        [Test]
        public void LianasHangFromTheCrownAndEndOverPeoplesHeads()
        {
            var tree = Tree(); var lines = Lianas.Lines(tree); Assert.That(lines.Count, Is.InRange(10, Lianas.HANGING + Lianas.SLUNG)); Assert.AreEqual(Lianas.SLUNG, lines.Count(l => l.Slung)); Assert.That(lines.Count(l => l.Blooms), Is.InRange(4, 6));
            foreach (var l in lines)
            {
                Assert.GreaterOrEqual(l.At.Count, 5); for (int k = 0; k < l.At.Count; k++) { Assert.IsFalse(l.At[k].Any(v => double.IsNaN(v))); Assert.GreaterOrEqual(l.At[k][1], Lianas.HEADS - 1e-9, "over a resident's head"); Assert.Less(TerraMath.JsHypot(l.At[k][0], l.At[k][2]), 1.25, "no wider than the crown"); }
                var a = l.At[0]; Assert.IsTrue(Lianas.Leaves(tree, a[0], a[2], out double low, out double high)); Assert.That(a[1], Is.InRange(low, high), "it begins among the leaves"); if (l.Slung) { var b = l.At.Last(); Assert.IsTrue(Lianas.Leaves(tree, b[0], b[2], out low, out high)); Assert.That(b[1], Is.InRange(low, high)); } else Assert.Less(l.At.Last()[1], l.At[0][1] - .05, "it hangs down");
            }
            var again = Lianas.Lines(tree); for (int k = 0; k < lines.Count; k++) Assert.AreEqual(lines[k].At.Last()[1], again[k].At.Last()[1]);
        }

        [Test]
        public void TheTreeItselfStaysAsItWas()
        {
            var lines = Lianas.Lines(Tree()); foreach (bool far in new[] { false, true })
            {
                var tree = Tree(far); var m = Lianas.Hung(tree, lines, far); Assert.AreEqual(tree.name, m.name); Assert.AreEqual(m.n * 3, m.pos.Length); Assert.AreEqual(m.n * 3, m.nor.Length); Assert.AreEqual(m.n * 3, m.col.Length); Assert.AreEqual(m.n * 3, m.twig.Length); Assert.AreEqual(0, m.idx.Length % 3); Assert.IsTrue(m.idx.All(k => k >= 0 && k < m.n)); Assert.IsTrue(m.pos.Concat(m.nor).Concat(m.col).All(v => !float.IsNaN(v) && !float.IsInfinity(v))); Assert.IsTrue(m.col.All(c => c >= 0 && c <= 1.2f));
                for (int k = 0; k < tree.n * 3; k++) { Assert.AreEqual(tree.pos[k], m.pos[k]); Assert.AreEqual(tree.twig[k], m.twig[k]); } for (int k = 0; k < tree.idx.Length; k++) Assert.AreEqual(tree.idx[k], m.idx[k]); for (int k = tree.n; k < m.n; k++) { float card = m.twig[k * 3 + 2]; Assert.IsTrue(card == Corollas.CARD || card == 0 && m.twig[k * 3] == 0 && m.twig[k * 3 + 1] == 0, "a leaf, a blossom or no card, never a painted crown"); }
                Assert.That((m.idx.Length - tree.idx.Length) / 3, far ? Is.InRange(200, 900) : Is.InRange(700, 2600), "triangles more"); Assert.Less(Enumerable.Range(0, m.n).Max(v => TerraMath.JsHypot(m.pos[v * 3], m.pos[v * 3 + 2])), 1.35); Assert.Greater(Enumerable.Range(0, m.n).Min(v => m.pos[v * 3 + 1]), -.1);
            }
        }

        [Test]
        public void TheRootsStayWhereNobodyWalks()
        {
            var tree = Tree(); var bare = Lianas.Hung(tree, new List<Lianas.Line>(), false); int more = 0; for (int v = tree.n; v < bare.n; v++) { more++; Assert.Less(TerraMath.JsHypot(bare.pos[v * 3], bare.pos[v * 3 + 2]), .42, "the cell of a tree is its own"); Assert.Less(bare.pos[v * 3 + 1], .75); } Assert.Greater(more, 100);
        }

        [Test]
        public void EveryFaceLooksTheWayItsLightComesFrom()
        {
            foreach (bool far in new[] { false, true })
            {
                var tree = Tree(far); var m = Lianas.Hung(tree, Lianas.Lines(Tree()), far); int right = 0, all = 0; for (int t = tree.idx.Length; t < m.idx.Length; t += 3)
                {
                    double[] P(int k) => new double[] { m.pos[m.idx[t + k] * 3], m.pos[m.idx[t + k] * 3 + 1], m.pos[m.idx[t + k] * 3 + 2] }; double[] a = P(0), b = P(1), c = P(2), g = { (b[1] - a[1]) * (c[2] - a[2]) - (b[2] - a[2]) * (c[1] - a[1]), (b[2] - a[2]) * (c[0] - a[0]) - (b[0] - a[0]) * (c[2] - a[2]), (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0]) }; double dot = 0; for (int k = 0; k < 3; k++) for (int q = 0; q < 3; q++) dot += g[q] * m.nor[m.idx[t + k] * 3 + q]; if (Math.Abs(dot) < 1e-12) continue; all++; if (dot > 0) right++;
                }
                Assert.Greater(right, all * .97);
            }
        }

        [Test]
        public void OnlyTheLeavesOfTheCrownCount()
        {
            var tree = Tree(); Assert.IsFalse(Lianas.Leaves(tree, 3, 0, out _, out _)); Assert.IsTrue(Lianas.Leaves(tree, .4, .3, out double low, out double high)); Assert.Greater(low, .45); Assert.Greater(high, low + .2);
        }
    }
}
