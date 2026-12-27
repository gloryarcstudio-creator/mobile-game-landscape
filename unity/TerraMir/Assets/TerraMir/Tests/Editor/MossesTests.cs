using System;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1008: the beards of moss on the old trees of the jungle (Core/Mosses, Core/WildTrees)
    public class MossesTests
    {
        static byte[] picture; static byte[] Picture => picture ??= Mosses.Picture(); static int There(int i, int j) => Picture[(j * Mosses.WIDE + i) * 4 + 3];
        static MeshData Tree(bool far) { var all = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/groves454").bytes).meshes; string name = far ? "jungle__lod" : "jungle"; return Barks.Wear(all.First(m => m.name == name), far); }
        static MeshData Old(MeshData tree, bool far) => WildTrees.Make(tree, WildTrees.Of(MeshSet.Read(Resources.Load<TextAsset>("TerraMir/groves454").bytes).meshes.First(m => m.name == "jungle"), WildTrees.MOSS), far);

        // thick where it hangs, thin strands of different length at the ends, and nothing beside the card that would be cut straight
        [Test]
        public void ItGrowsThinnerToItsEnds()
        {
            Assert.AreEqual(Mosses.WIDE * Mosses.HIGH * 4, Picture.Length); double Full(int from, int to) { int n = 0, all = 0; for (int j = from; j < to; j++) for (int i = 0; i < Mosses.WIDE; i++) { all++; if (There(i, j) > 128) n++; } return n / (double)all; }
            Assert.Greater(Full(20, 100), .6); Assert.Greater(Full(20, 100), Full(120, 180) + .15); Assert.Greater(Full(120, 180), Full(200, 250) + .1); Assert.Greater(Full(180, 230), .02);
            for (int i = 0; i < Mosses.WIDE; i++) Assert.Less(There(i, Mosses.HIGH - 1), 40, "it ends in the picture"); for (int j = 0; j < Mosses.HIGH; j++) { Assert.Less(There(0, j), 40); Assert.Less(There(Mosses.WIDE - 1, j), 40); }
            var ends = Enumerable.Range(0, Mosses.WIDE).Select(i => Enumerable.Range(0, Mosses.HIGH).LastOrDefault(j => There(i, j) > 128)).Where(j => j > 0).ToArray(); Assert.Greater(ends.Max() - ends.Min(), 70, "strands of different length");
        }

        [Test]
        public void StrandsAreSeenOneBehindAnother()
        {
            var light = Enumerable.Range(0, Mosses.WIDE * Mosses.HIGH).Where(k => Picture[k * 4 + 3] > 200).Select(k => (double)Picture[k * 4]).ToArray(); double mean = light.Average(), spread = Math.Sqrt(light.Average(v => (v - mean) * (v - mean))); Assert.That(mean, Is.InRange(110, 190)); Assert.Greater(spread, 25);
        }

        [TestCase(false)] [TestCase(true)]
        public void EachBeardIsAPairOfCardsUnderTheCrown(bool far)
        {
            var tree = Tree(far); var m = Old(tree, far); var moss = Enumerable.Range(tree.n, m.n - tree.n).Where(v => m.twig[v * 3 + 2] == Mosses.CARD).ToArray(); Assert.That(moss.Length, Is.InRange(12 * 16, 22 * 16)); Assert.AreEqual(0, moss.Length % 16, "two cards of four rows");
            for (int b = 0; b < moss.Length; b += 16)
            {
                double Y(int k) => m.pos[moss[b + k] * 3 + 1]; double U(int k) => m.twig[moss[b + k] * 3]; double V(int k) => m.twig[moss[b + k] * 3 + 1];
                for (int c = 0; c < 2; c++) for (int q = 0; q < 4; q++) { int l = c * 8 + q * 2; Assert.AreEqual(q / 3.0, V(l), 1e-6); Assert.AreEqual(V(l), V(l + 1), 1e-6); Assert.AreEqual(1, U(l) + U(l + 1), 1e-6); Assert.AreEqual(Y(l), Y(l + 1), 1e-5); if (q > 0) Assert.Less(Y(l), Y(l - 2), "it hangs down"); Assert.Greater(Y(l), Lianas.HEADS - .01, "over the heads"); }
                int top = moss[b]; Assert.IsTrue(Lianas.Leaves(tree, (m.pos[top * 3] + m.pos[top * 3 + 3]) / 2, (m.pos[top * 3 + 2] + m.pos[top * 3 + 5]) / 2, out double low, out _)); Assert.Greater(Y(0), low, "it begins in the leaves");
            }
        }

        // the roots like boards wear the bark of the trunk that they come from; a tree with the plain old trunk keeps plain roots
        [Test]
        public void TheRootsWearBark()
        {
            var tree = Tree(false); var m = Old(tree, false); var bark = Enumerable.Range(tree.n, m.n - tree.n).Where(v => m.twig[v * 3 + 2] == Barks.CARD).ToArray(); Assert.Greater(bark.Length, 60); Assert.IsTrue(bark.All(v => m.pos[v * 3 + 1] < .8 && TerraMath.JsHypot(m.pos[v * 3], m.pos[v * 3 + 2]) < .8));
            var plain = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/groves454").bytes).meshes.First(x => x.name == "jungle"); var bare = Old(plain, false); Assert.IsFalse(Enumerable.Range(plain.n, bare.n - plain.n).Any(v => bare.twig[v * 3 + 2] == Barks.CARD));
        }
    }
}
