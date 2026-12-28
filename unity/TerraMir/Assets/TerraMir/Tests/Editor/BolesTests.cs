// Checks the trunks as they are drawn (step U1009, Core/Boles): what is measured of a trunk is where its bark is, a place at the page's trunk goes over to the drawn one, what is far away stays, a coat of paint lies
// on the wood and not in it, and a world without them is left as it was.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class BolesTests
    {
        static readonly string[] GROVES = { "meadow", "birch", "jungle", "blossom" }, FIRS = { "fir", "rock", "snow" };
        static MeshData[] grove; LandShape land; Boles boles;

        // corners and triangles of a tree of this kind
        static (float[] pos, int[] tri) Tree(string kind)
        {
            if (FIRS.Contains(kind)) { var p = new List<double>(); var t = new List<int>(); Firs.Make(kind, false, p, new List<double>(), new List<double>(), t, new List<float>()); return (p.Select(v => (float)v).ToArray(), t.ToArray()); }
            grove ??= MeshSet.Read(Resources.Load<TextAsset>("TerraMir/groves454").bytes).meshes; var m = Barks.Wear(grove.First(x => x.name == kind), false); return (m.pos.ToArray(), m.idx.Select(k => (int)k).ToArray());
        }

        // a straight round trunk that leans: a corner every tenth of a way round, its middle x = lean * y
        static (float[] pos, int[] tri) Pole(double r, double lean)
        {
            const int N = 48; var p = new List<float>(); var t = new List<int>(); for (int q = 0; q < 2; q++) for (int w = 0; w < N; w++) { double a = 2 * Math.PI * w / N, y = q * 1.2 - .1; p.Add((float)(lean * y + Math.Sin(a) * r)); p.Add((float)y); p.Add((float)(Math.Cos(a) * r)); }
            for (int w = 0; w < N; w++) { int b = (w + 1) % N; t.AddRange(new[] { w, b, w + N, b, b + N, w + N }); } return (p.ToArray(), t.ToArray());
        }

        [SetUp]
        public void SetUp()
        {
            land = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text)); land.ArtRevision = 455; boles = new Boles(land);
        }

        int Cell(string kind) => Enumerable.Range(0, land.N).First(c => Boles.Kind(land, c) == kind);

        [Test]
        public void WhoeverHoldsOnToATrunkIsSeenFromItsSide()
        {
            var t = Pole(.10, .2); boles.Add("jungle", t.pos, t.tri); int c = Enumerable.Range(land.W * 3, land.N - land.W * 6).First(q => q % land.W > 3 && q % land.W < land.W - 3 && Boles.Kind(land, q) == "jungle" && Enumerable.Range(0, 25).Count(n => Boles.Kind(land, q + n % 5 - 2 + (n / 5 - 2) * land.W) == "jungle") == 1); var p = Flora.Place(land, c, 1); double h = .35;
            for (int k = 0; k < 8; k++)
            {
                double a = k * Math.PI / 4 - 3; Assert.IsTrue(boles.Middle(c, p.Scale, h, out double mx, out double mz)); double r = .10 * p.Scale + .03, x = p.X + mx + Math.Sin(a) * r, z = p.Z + mz + Math.Cos(a) * r;
                Assert.IsTrue(boles.Holds(x, p.Y + h, z, out double turn), "side " + k); Assert.Less(Math.Abs(Stroll.Wrap(turn - a)), .12, "side " + k); Assert.IsFalse(boles.Holds(x, p.Y + .02, z, out _), "on the ground"); r += .35; Assert.IsTrue(boles.Holds(p.X + mx + Math.Sin(a) * r, p.Y + h, p.Z + mz + Math.Cos(a) * r, out turn), "on a bough"); Assert.Less(Math.Abs(Stroll.Wrap(turn - a)), .12); r += .35; Assert.IsFalse(boles.Holds(p.X + mx + Math.Sin(a) * r, p.Y + h, p.Z + mz + Math.Cos(a) * r, out _), "beside it");
            }
        }

        [Test]
        public void ATrunkIsMeasuredWhereItIs()
        {
            var (pos, tri) = Pole(.09, .08); boles.Add("meadow", pos, tri); int c = Cell("meadow"); double rot = Flora.Place(land, c, 1).Rot; Assert.IsTrue(boles.Knows("meadow")); Assert.IsFalse(boles.Knows("birch"));
            foreach (double size in new[] { .8, 1.3 })
                foreach (double h in new[] { .05, .33, .71 })
                {
                    Assert.IsTrue(boles.Middle(c, size, h * size, out double dx, out double dz)); double off = .08 * h * size; Assert.AreEqual(off * Math.Cos(rot), dx, .002, "it leans the way the tree is turned"); Assert.AreEqual(-off * Math.Sin(rot), dz, .002);
                    for (int w = 0; w < 7; w++) Assert.AreEqual(.09 * size, boles.Bark(c, size, h * size, Math.Sin(w), Math.Cos(w)), .003);
                }
        }

        [TestCaseSource(nameof(GROVES))] [TestCaseSource(nameof(FIRS))]
        public void EveryKindOfTreeHasOne(string kind)
        {
            var (pos, tri) = Tree(kind); boles.Add(kind, pos, tri); int c = Cell(kind); Assert.IsTrue(boles.Knows(kind)); double s = Flora.Place(land, c, 1).Scale;
            for (double h = .05; h < .9; h += .1) { boles.Middle(c, s, h * s, out double dx, out double dz); Assert.Less(TerraMath.JsHypot(dx, dz) / s, .09, kind + " " + h); for (int w = 0; w < 12; w++) Assert.That(boles.Bark(c, s, h * s, Math.Sin(w), Math.Cos(w)) / s, Is.InRange(.02, .26), kind + " " + h); }
        }

        [Test]
        public void WhatWasAtThePagesTrunkIsAtTheDrawnOne()
        {
            var (pos, tri) = Tree("meadow"); boles.Add("meadow", pos, tri); int c = Cell("meadow"); const double S = 1.1, H = .4, R = .08; const double FX = 10, FZ = 20; boles.Middle(c, S, H, out double mx, out double mz);
            for (int w = 0; w < 16; w++)
            {
                double dx = Math.Sin(w * .4), dz = Math.Cos(w * .4), last = 0, bark = boles.Bark(c, S, H, dx, dz);
                foreach (double d in new[] { 0, .03, .1, .2, .3, .4, .5, .59, .61, 1.5 })      // so far from the bark
                {
                    double x = FX + dx * (R + d), z = FZ + dz * (R + d), x0 = x, z0 = z; boles.Cling(c, S, H, R, FX, FZ, ref x, ref z); double way = (x - FX) * dx + (z - FZ) * dz;
                    if (d <= .1) { Assert.AreEqual(FX + mx + dx * (bark + d), x, 1e-6, "on the bark, or as far from it as it was"); Assert.AreEqual(FZ + mz + dz * (bark + d), z, 1e-6); }
                    if (d > .6) { Assert.AreEqual(x0, x); Assert.AreEqual(z0, z); } if (d > 0) Assert.Greater(way, last, "who comes nearer does come nearer"); last = way;
                }
            }
        }

        [Test]
        public void WithoutThemAllStaysAsItWas()
        {
            Assert.IsNull(new SceneRig().land.Boles); int c = Cell("birch"); double x = 1.1, z = 2; boles.Cling(c, 1, .3, .1, 1, 2, ref x, ref z); Assert.AreEqual(1.1, x); Assert.AreEqual(2, z); Assert.IsFalse(boles.Middle(c, 1, .3, out _, out _)); Assert.AreEqual(0, boles.Bark(c, 1, .3, 1, 0));
            var m = new Sculpt(new List<double>(), new List<double>(), new List<double>(), new List<int>()); Assert.IsFalse(boles.Band("birch", .2, m, Whitewash.LIME)); Assert.AreEqual(0, m.Count);
        }

        [TestCase("meadow")] [TestCase("blossom")]
        public void TheLimeLiesOnTheWood(string kind)
        {
            var (pos, tri) = Tree(kind); boles.Add(kind, pos, tri); const int N = 24;
            for (int q = 0; q < Whitewash.STAGES; q++)
            {
                double high = Whitewash.HIGH * (q + 1) / Whitewash.STAGES; var p = new List<double>(); var t = new List<int>(); Assert.IsTrue(boles.Band(kind, high, new Sculpt(p, new List<double>(), new List<double>(), t), Whitewash.LIME)); int rows = p.Count / 3 / N; Assert.Greater(rows, 1); Assert.AreEqual(high, p.Where((v, k) => k % 3 == 1).Max(), .012); double[] At(int k) => new[] { p[k * 3], p[k * 3 + 1], p[k * 3 + 2] };
                double Mid(int row, int axis) => Enumerable.Range(0, N).Average(w => p[(row * N + w) * 3 + axis]);
                for (int k = 0; k < t.Count; k += 3) { var a = At(t[k]); var b = At(t[k + 1]); var d = At(t[k + 2]); double nx = (b[1] - a[1]) * (d[2] - a[2]) - (b[2] - a[2]) * (d[1] - a[1]), nz = (b[0] - a[0]) * (d[1] - a[1]) - (b[1] - a[1]) * (d[0] - a[0]); int row = t[k] / N; Assert.Greater(nx * (a[0] - Mid(row, 0)) + nz * (a[2] - Mid(row, 2)), 0, "it is seen from outside"); }
                int seen = 0, under = 0; double worst = 0; for (int k = 0; k + 2 < tri.Length; k += 3) for (int g = 0; g < 15; g++)      // fifteen places on every face of the tree
                {
                    double u = g % 5 / 4.0, v = g / 5 / 2.0 * (1 - u); double Of(int axis) => pos[tri[k] * 3 + axis] * (1 - u - v) + pos[tri[k + 1] * 3 + axis] * u + pos[tri[k + 2] * 3 + axis] * v; double x = Of(0), y = Of(1), z = Of(2); if (y < .01 || y > high - .03) continue;
                    int row = Enumerable.Range(0, rows - 1).Last(r => p[r * N * 3 + 1] <= y); double f = (y - p[row * N * 3 + 1]) / (p[(row + 1) * N * 3 + 1] - p[row * N * 3 + 1]); double X(int w, int axis) => p[(row * N + w % N) * 3 + axis] * (1 - f) + p[((row + 1) * N + w % N) * 3 + axis] * f;
                    double cx = Mid(row, 0) * (1 - f) + Mid(row + 1, 0) * f, cz = Mid(row, 2) * (1 - f) + Mid(row + 1, 2) * f, dx = x - cx, dz = z - cz; if (TerraMath.JsHypot(dx, dz) > .3) continue; seen++;
                    double least = -9; for (int w = 0; w < N; w++) { double ax = X(w, 0) - cx, az = X(w, 2) - cz, ex = X(w + 1, 0) - cx - ax, ez = X(w + 1, 2) - cz - az, over = dx * ez - dz * ex; if (Math.Abs(over) < 1e-12) continue; double far = (ax * ez - az * ex) / over, along = (ax * dz - az * dx) / over; if (far > 0 && along >= -1e-6 && along <= 1 + 1e-6) least = Math.Max(least, (far - 1) * TerraMath.JsHypot(dx, dz)); }
                    if (least < -.003) { under++; worst = Math.Max(worst, -least); }
                }
                if (q > 0) Assert.Greater(seen, 100); Assert.LessOrEqual(under, seen / 25, $"the wood does not come through: {under} of {seen}, {worst:0.000}");
            }
        }

        [Test]
        public void ThePaintedTreesWearIt()
        {
            var rig = new SceneRig(); int parts = new Whitewash(rig.land, rig.lands, rig.sites, rig.folk).Parts.Count; rig.land.ArtRevision = 455; int c = Enumerable.Range(0, rig.land.N).First(k => Boles.Kind(rig.land, k) == "meadow" && !rig.lands.Hidden(k)); var s = new Whitewash(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(s, 124);
            Assert.AreEqual(parts + Whitewash.TREES.Length * Whitewash.STAGES, s.Parts.Count, "a world of the page has none of the new parts"); s.Cool = 99; s.Bands.Add(new Whitewash.Band { C = c, K = 1 }); int Drawn(string name) => s.Parts.Where(q => q.Mesh.StartsWith(name)).Sum(q => q.N);
            s.Update(.05, 0); Assert.AreEqual(1, s.White.N); Assert.AreEqual(0, Drawn("own_lime_")); rig.land.Boles = new Boles(rig.land); s.Update(.05, 0); Assert.AreEqual(1, s.White.N, "its trunk is not known");
            var (pos, tri) = Tree("meadow"); rig.land.Boles.Add("meadow", pos, tri); s.Update(.05, 0); Assert.AreEqual(0, s.White.N); Assert.AreEqual(1, Drawn(Whitewash.Coat("meadow", Whitewash.STAGES - 1)));
            s.Bands[0].K = .5; s.Update(.05, 0); Assert.AreEqual(1, Drawn(Whitewash.Coat("meadow", 2))); Assert.AreEqual(1, Drawn("own_lime_"));
        }
    }
}
