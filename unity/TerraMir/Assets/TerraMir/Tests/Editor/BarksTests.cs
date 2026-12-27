using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1006: the trunks of the trees and their bark (Core/Barks)
    public class BarksTests
    {
        static readonly string[] TREES = { "meadow", "birch", "jungle", "blossom" }; static MeshData[] grove; static MeshData Tree(string name) { grove ??= MeshSet.Read(Resources.Load<TextAsset>("TerraMir/groves454").bytes).meshes; return grove.First(m => m.name == name); }
        static bool Bark(MeshData m, int t) => m.twig[m.idx[t] * 3 + 2] == Barks.CARD; static double At(MeshData m, int k, int i) => m.pos[k * 3 + i];

        [Test]
        public void OnlyTheWoodIsNew()
        {
            foreach (string name in TREES) foreach (bool far in new[] { false, true })
            {
                var old = Tree(far ? name + "__lod" : name); var m = Barks.Wear(old, far); string what = name + (far ? " far" : ""); Assert.AreNotSame(old, m, what); Assert.AreEqual(m.n * 3, m.pos.Length); Assert.AreEqual(m.n * 3, m.nor.Length); Assert.AreEqual(m.n * 3, m.col.Length); Assert.AreEqual(m.n * 3, m.twig.Length); Assert.IsTrue(m.idx.All(k => k >= 0 && k < m.n), what); Assert.IsTrue(m.pos.Concat(m.nor).Concat(m.col).Concat(m.twig).All(v => !float.IsNaN(v) && !float.IsInfinity(v)), what); Assert.IsTrue(m.col.All(c => c >= 0 && c <= 1), what);
                // every triangle of the crown is there, in its order, and none of the old wood
                int s = 0; for (int t = 0; t < old.idx.Length; t += 3)
                {
                    bool wood = Enumerable.Range(0, 3).All(i => { int k = old.idx[t + i]; return old.twig[k * 3 + 2] < .5f && Barks.Wood(old.col[k * 3], old.col[k * 3 + 1], old.col[k * 3 + 2]); }); if (wood) continue; Assert.IsFalse(Bark(m, s), what);
                    for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) { Assert.AreEqual(old.pos[old.idx[t + i] * 3 + j], m.pos[m.idx[s + i] * 3 + j], what); Assert.AreEqual(old.twig[old.idx[t + i] * 3 + j], m.twig[m.idx[s + i] * 3 + j], what); } s += 3;
                }
                int bark = (m.idx.Length - s) / 3; for (; s < m.idx.Length; s += 3) Assert.IsTrue(Bark(m, s), what); Assert.That(bark, far ? Is.InRange(80, 140) : Is.InRange(400, 700), what + ": triangles of bark");
            }
        }

        // birds sit on it and hang their nests there, people walk past it: it stands where it stood and is as thick, but for its roots
        [Test]
        public void TheTrunkStandsWhereItStood()
        {
            foreach (string name in TREES)
            {
                var m = Barks.Wear(Tree(name), false); var wood = Enumerable.Range(0, m.n).Where(k => m.twig[k * 3 + 2] == Barks.CARD).ToList(); Assert.Less(wood.Min(k => At(m, k, 1)), -.04, "it ends in the ground"); double slim = name == "birch" ? .058 : .083;
                foreach (double y in new[] { .20, .28 }) { var ring = wood.Where(k => Math.Abs(At(m, k, 1) - y) < .045).ToList(); Assert.Greater(ring.Count, 8, name); double x = ring.Average(k => At(m, k, 0)), z = ring.Average(k => At(m, k, 2)); Assert.AreEqual(.03, x, .03, name); Assert.AreEqual(.014, z, .03, name); foreach (int k in ring) Assert.That(TerraMath.JsHypot(At(m, k, 0) - x, At(m, k, 2) - z), Is.InRange(slim * .75, slim * 1.75), name + " at " + y); }
                Assert.Less(wood.Where(k => At(m, k, 1) < .1).Max(k => TerraMath.JsHypot(At(m, k, 0), At(m, k, 2))), .27, "roots"); Assert.Greater(wood.Where(k => At(m, k, 1) < 0).Max(k => TerraMath.JsHypot(At(m, k, 0), At(m, k, 2))), slim * 1.5, "roots");
                var crown = Enumerable.Range(0, m.n).Where(k => m.twig[k * 3 + 2] != Barks.CARD).ToList(); Assert.Less(wood.Max(k => At(m, k, 1)), crown.Max(k => At(m, k, 1)), "the boughs end in the crown"); Assert.AreEqual(wood.Max(k => At(m, k, 1)), Tubes(Tree(name)), .06, name);
            }
        }
        static double Tubes(MeshData d) => Enumerable.Range(0, d.n).Where(k => d.twig[k * 3 + 2] < .5f && Barks.Wood(d.col[k * 3], d.col[k * 3 + 1], d.col[k * 3 + 2])).Max(k => At(d, k, 1));

        [Test]
        public void ItsFacesLookOutAndThePictureGoesRoundWithoutASeam()
        {
            foreach (string name in TREES) foreach (bool far in new[] { false, true })
            {
                var m = Barks.Wear(Tree(far ? name + "__lod" : name), far); int right = 0, all = 0; var places = new Dictionary<(int, int, int), List<int>>(); for (int t = 0; t < m.idx.Length; t += 3)
                {
                    if (!Bark(m, t)) continue; double[] P(int i) => new[] { At(m, m.idx[t + i], 0), At(m, m.idx[t + i], 1), At(m, m.idx[t + i], 2) }; double[] a = P(0), b = P(1), c = P(2), u = { b[0] - a[0], b[1] - a[1], b[2] - a[2] }, v = { c[0] - a[0], c[1] - a[1], c[2] - a[2] }, f = { u[1] * v[2] - u[2] * v[1], u[2] * v[0] - u[0] * v[2], u[0] * v[1] - u[1] * v[0] }; int k = m.idx[t];
                    all++; if (f[0] * m.nor[k * 3] + f[1] * m.nor[k * 3 + 1] + f[2] * m.nor[k * 3 + 2] > 0) right++; Assert.Less(Enumerable.Range(0, 3).Max(i => m.twig[m.idx[t + i] * 3]) - Enumerable.Range(0, 3).Min(i => m.twig[m.idx[t + i] * 3]), 1.01, "nowhere pressed together");
                }
                Assert.Greater(right, all * .97, name); double cx = .017, cz = .01; int outward = 0, low = 0; for (int k = 0; k < m.n; k++) { if (m.twig[k * 3 + 2] != Barks.CARD) continue; Assert.AreEqual(1, Math.Sqrt(m.nor[k * 3] * m.nor[k * 3] + m.nor[k * 3 + 1] * m.nor[k * 3 + 1] + m.nor[k * 3 + 2] * m.nor[k * 3 + 2]), 1e-4); if (At(m, k, 1) < .3) { low++; if ((At(m, k, 0) - cx) * m.nor[k * 3] + (At(m, k, 2) - cz) * m.nor[k * 3 + 2] > 0) outward++; } var q = ((int)Math.Round(At(m, k, 0) * 1e5), (int)Math.Round(At(m, k, 1) * 1e5), (int)Math.Round(At(m, k, 2) * 1e5)); if (!places.TryGetValue(q, out var l)) places[q] = l = new List<int>(); l.Add(k); }
                Assert.Greater(outward, low * .97, name); int seams = 0; foreach (var l in places.Values) for (int i = 1; i < l.Count; i++) { double step = Math.Abs(m.twig[l[i] * 3] - m.twig[l[0] * 3]); Assert.AreEqual(Math.Round(step), step, 1e-4, "whole pictures round the trunk"); Assert.AreEqual(m.twig[l[0] * 3 + 1], m.twig[l[i] * 3 + 1], 1e-5); for (int j = 0; j < 3; j++) Assert.AreEqual(m.nor[l[0] * 3 + j], m.nor[l[i] * 3 + j], 1e-5, "one light on both sides of the seam"); seams++; } Assert.Greater(seams, far ? 8 : 25);
            }
        }

        [Test]
        public void ThePictureIsAsLightAsPlainWoodAndGoesOnOverItsEdges()
        {
            var p = Barks.Picture(); Assert.AreEqual(Barks.WIDE * Barks.HIGH * 4, p.Length); double sum = 0; int dark = 0, light = 0; int L(int x, int y) => p[((y + Barks.HIGH) % Barks.HIGH * Barks.WIDE + (x + Barks.WIDE) % Barks.WIDE) * 4]; double inside = 0, over = 0; for (int y = 0; y < Barks.HIGH; y++) for (int x = 0; x < Barks.WIDE; x++) { int v = L(x, y); sum += v / 255.0; if (v < 70) dark++; if (v > 140) light++; }
            sum /= Barks.WIDE * Barks.HIGH; Assert.AreEqual(.5, sum, .01); Assert.Greater(dark, Barks.WIDE * Barks.HIGH * .04, "furrows"); Assert.Greater(light, Barks.WIDE * Barks.HIGH * .15, "plates");
            for (int y = 0; y < Barks.HIGH; y++) { inside += Math.Abs(L(64, y) - L(63, y)); over += Math.Abs(L(0, y) - L(-1, y)); } Assert.Less(over, inside * 2.2 + 400, "left and right"); inside = over = 0; for (int x = 0; x < Barks.WIDE; x++) { inside += Math.Abs(L(x, 128) - L(x, 127)); over += Math.Abs(L(x, 0) - L(x, -1)); } Assert.Less(over, inside * 2.2 + 400, "below and above");
        }

        [Test]
        public void WhatHasNoSuchTrunkStaysAsItIs()
        {
            foreach (string name in new[] { "bush", "bushEmpty", "winterBush" }) Assert.AreSame(Tree(name), Barks.Wear(Tree(name), false), name); Assert.IsTrue(Barks.Wood(.32, .17, .07)); Assert.IsFalse(Barks.Wood(.15, .43, .05), "a leaf"); Assert.IsFalse(Barks.Wood(.7, .15, .05), "a berry"); Assert.IsFalse(Barks.Wood(1, .45, .35), "a blossom");
        }
    }
}
