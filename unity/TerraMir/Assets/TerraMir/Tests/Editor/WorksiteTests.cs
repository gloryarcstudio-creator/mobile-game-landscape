// Step U914: a building is built from the ground up and not blown up: its stages, the part of the model that is laid, the timber that hides in the finished walls and the scaffold round them (Core/Worksite).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class WorksiteTests
    {
        // a house 1.2 by .8 with walls .8 high and a ridge at 1.3 that runs from left to right, a floor .1 over the ground and a flower pot; turned: by so much
        static float[] House(double turned = 0)
        {
            var p = new List<double[]>(); void Quad(double[] a, double[] b, double[] c, double[] d) { p.Add(a); p.Add(b); p.Add(c); p.Add(a); p.Add(c); p.Add(d); } double[] P(double x, double y, double z) => new[] { x, y, z };
            const double X = .6, Z = .4, H = .8, R = 1.3; void Box(double x0, double x1, double y0, double y1, double z0, double z1, bool lid)
            {
                Quad(P(x0, y0, z1), P(x1, y0, z1), P(x1, y1, z1), P(x0, y1, z1)); Quad(P(x1, y0, z0), P(x0, y0, z0), P(x0, y1, z0), P(x1, y1, z0)); Quad(P(x1, y0, z1), P(x1, y0, z0), P(x1, y1, z0), P(x1, y1, z1)); Quad(P(x0, y0, z0), P(x0, y0, z1), P(x0, y1, z1), P(x0, y1, z0)); if (lid) Quad(P(x0, y1, z1), P(x1, y1, z1), P(x1, y1, z0), P(x0, y1, z0));
            }
            Box(-X, X, 0, H, -Z, Z, false); Box(-X + .02, X - .02, 0, .1, -Z + .02, Z - .02, true); Box(.45, .55, .1, .2, .7, .8, true);
            Quad(P(-X, H, Z), P(X, H, Z), P(X, R, 0), P(-X, R, 0)); Quad(P(X, H, -Z), P(-X, H, -Z), P(-X, R, 0), P(X, R, 0)); p.Add(P(X, H, Z)); p.Add(P(X, H, -Z)); p.Add(P(X, R, 0)); p.Add(P(-X, H, -Z)); p.Add(P(-X, H, Z)); p.Add(P(-X, R, 0));
            double c = Math.Cos(turned), s = Math.Sin(turned); return p.SelectMany(q => new[] { (float)(q[0] * c - q[2] * s), (float)q[1], (float)(q[2] * c + q[0] * s) }).ToArray();
        }

        [Test]
        public void TheWorkGoesUpAndNothingComesDownAgain()
        {
            var w = new Worksite(House()); Assert.IsTrue(w.Walled); var last = w.At(0, false); Assert.IsTrue(last.Pegs); Assert.AreEqual(0, last.Course); Assert.AreEqual(0, last.Decks); Assert.AreEqual(4, last.Heap); double top = 0; var keys = new HashSet<int> { last.Key };
            for (int k = 1; k <= 1000; k++)
            {
                var s = w.At(k / 1000.0, false); keys.Add(s.Key); if (!s.Whole) { Assert.GreaterOrEqual(s.Course, last.Course); Assert.GreaterOrEqual(s.Posts, last.Posts); Assert.GreaterOrEqual(s.Roof, last.Roof); Assert.GreaterOrEqual(w.Top(s), top - 1e-9); top = w.Top(s); if (s.Roof > 0) Assert.AreEqual(12, s.Posts, "rafters on posts"); }
                Assert.GreaterOrEqual(s.Decks, last.Decks); Assert.LessOrEqual(s.Heap, last.Heap); Assert.IsFalse(s.Old); last = s;
            }
            Assert.IsTrue(last.Whole); Assert.AreEqual(0, last.Heap); Assert.That(keys.Count, Is.InRange(25, 90), "it is made anew now and then, not in each frame");
        }

        [Test]
        public void AHouseMadeLargerStandsUntilTheNewOneTakesOver()
        {
            var w = new Worksite(House()); Assert.IsTrue(w.At(0, true).Old); Assert.IsTrue(w.At(.29, true).Old); var s = w.At(.31, true); Assert.IsFalse(s.Old); Assert.Greater(s.Course * Worksite.COURSE, w.High * .4); Assert.AreEqual(w.High, w.Top(w.At(.1, true)), 1e-9); Assert.IsTrue(w.At(1, true).Whole);
        }

        [Test]
        public void ItsWallsAreFoundHoweverTheHouseIsTurned([Values(0, 12, -21, 40)] int degrees)
        {
            var w = new Worksite(House(degrees * Math.PI / 180)); Assert.IsTrue(w.Walled); Assert.AreEqual(degrees, w.Turned * 180 / Math.PI, .5); Assert.AreEqual(-.6, w.Wx0, .05); Assert.AreEqual(.6, w.Wx1, .05); Assert.AreEqual(-.4, w.Wz0, .05); Assert.AreEqual(.4, w.Wz1, .05); Assert.AreEqual(.1, w.Floor, .02); Assert.That(w.Eaves, Is.InRange(.7, .95));
            // the timber stays inside the walls and under the roof
            var g = w.Make(new Worksite.Stage { Posts = 12, Roof = 12 }); Assert.Greater(g.Col.Count, 300); double c = Math.Cos(w.Turned), s = Math.Sin(w.Turned); foreach (var p in g.Pos)
            {
                double x = p.X * c + p.Z * s, z = p.Z * c - p.X * s; Assert.That(Math.Abs(x), Is.LessThan(.6)); Assert.That(Math.Abs(z), Is.LessThan(.4)); Assert.Less(p.Y, .8 + .5 * (1 - Math.Abs(z) / .4) + .005); Assert.Greater(p.Y, .05);
            }
        }

        [Test]
        public void OnlyWhatIsLaidIsThere()
        {
            var soup = House(); var w = new Worksite(soup); double before = 0; int all = (int)Math.Ceiling(w.High / Worksite.COURSE);
            for (int course = 0; course <= all; course++)
            {
                var laid = new List<Worksite.Corner>(); var within = new List<V3>(); w.Laid(course, laid, within); Assert.AreEqual(0, laid.Count % 3); Assert.AreEqual(0, within.Count % 3); double y = course * Worksite.COURSE, area = 0;
                V3 At(Worksite.Corner k) { int a = k.A * 3, b = k.B * 3; return new V3(soup[a], soup[a + 1], soup[a + 2]).Lerp(new V3(soup[b], soup[b + 1], soup[b + 2]), k.T); }
                for (int t = 0; t < laid.Count; t += 3) { V3 a = At(laid[t]), b = At(laid[t + 1]), c = At(laid[t + 2]); Assert.LessOrEqual(Math.Max(a.Y, Math.Max(b.Y, c.Y)), y + 2e-4); area += Area(a, b, c); }
                Assert.GreaterOrEqual(area, before - 1e-6); before = area; if (course == 0) Assert.AreEqual(0, area, 1e-6);
            }
            double whole = 0; for (int e = 0; e < soup.Length; e += 9) whole += Area(new V3(soup[e], soup[e + 1], soup[e + 2]), new V3(soup[e + 3], soup[e + 4], soup[e + 5]), new V3(soup[e + 6], soup[e + 7], soup[e + 8])); Assert.AreEqual(whole, before, 1e-3);
            var half = new List<Worksite.Corner>(); w.Laid(3, half); Assert.IsFalse(half.Any(k => soup[k.A * 3 + 2] > .69f && soup[k.A * 3 + 1] > .05f), "the pot is not cut"); half.Clear(); w.Laid(4, half); Assert.IsTrue(half.Any(k => soup[k.A * 3 + 2] > .69f), "it is set down whole");
        }
        static double Area(V3 a, V3 b, V3 c) { V3 u = b - a, v = c - a; double x = u.Y * v.Z - u.Z * v.Y, y = u.Z * v.X - u.X * v.Z, z = u.X * v.Y - u.Y * v.X; return Math.Sqrt(x * x + y * y + z * z) / 2; }

        [Test]
        public void TheScaffoldStandsRoundItAndOnTheGround()
        {
            var w = new Worksite(House()); Assert.AreEqual(1, w.Floors); var g = w.Make(new Worksite.Stage { Decks = 1 }, (x, z) => x < 0 ? -.4 : 0); Assert.Greater(g.Col.Count, 100); Assert.AreEqual(g.Pos.Count, g.Col.Count * 3);
            foreach (var p in g.Pos) Assert.IsFalse(p.X > -.6 && p.X < .6 && p.Z > -.4 && p.Z < .4 && p.Y < .8, "nothing of it is in the house"); Assert.Less(g.Pos.Where(p => p.X < -.6).Min(p => p.Y), -.4); Assert.Greater(g.Pos.Where(p => p.X > .1).Min(p => p.Y), -.05);
            Assert.IsFalse(g.Pos.Any(p => p.Z > .55), "the door is free"); var hill = w.Make(new Worksite.Stage { Decks = 1 }, (x, z) => x > .6 ? 1 : 0); Assert.IsFalse(hill.Pos.Any(p => p.X > .9), "none where the hill is"); Assert.IsTrue(hill.Pos.Any(p => p.X < -.8), "the ladder is on the other side");
            // every beam is closed and looks outwards: what they enclose is more than nothing
            double inside = 0; for (int t = 0; t < g.Pos.Count; t += 36) { double v = 0; for (int e = t; e < t + 36; e += 3) { V3 a = g.Pos[e], b = g.Pos[e + 1], c = g.Pos[e + 2]; v += (a.X * (b.Y * c.Z - b.Z * c.Y) + a.Y * (b.Z * c.X - b.X * c.Z) + a.Z * (b.X * c.Y - b.Y * c.X)) / 6; } Assert.Greater(v, 0); inside += v; } Assert.Greater(inside, .001);
            Assert.AreEqual(0, new Worksite(House(), "market").Floors, "an awning needs none");
        }

        [Test]
        public void ATowerHasNoFrameAndEveryHouseOfTheIslandHasOne()
        {
            var tower = new List<float>(); const int N = 24; for (int k = 0; k < N; k++) { double a = 2 * Math.PI * k / N, b = 2 * Math.PI * (k + 1) / N; float ax = (float)Math.Cos(a) * .5f, az = -(float)Math.Sin(a) * .5f, bx = (float)Math.Cos(b) * .5f, bz = -(float)Math.Sin(b) * .5f; tower.AddRange(new[] { ax, 0, az, bx, 0, bz, bx, 2, bz, ax, 0, az, bx, 2, bz, ax, 2, az }); }
            var w = new Worksite(tower.ToArray()); Assert.IsFalse(w.Walled); Assert.Greater(w.Floors, 1); Assert.AreEqual(0, w.At(.5, false).Posts); Assert.Greater(w.At(.5, false).Course, 5);
            int houses = 0; foreach (var m in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/housemesh").bytes)) { if (!m.Type.StartsWith("bld_house")) continue; houses++; var h = new Worksite(m.Pos); Assert.IsTrue(h.Walled, m.Type); Assert.GreaterOrEqual(h.Floors, 1, m.Type); Assert.That(h.Wx1 - h.Wx0, Is.InRange(.8, 1.6), m.Type); Assert.That(h.Eaves, Is.InRange(.5, h.High - .2), m.Type + " " + h.High + " " + h.Floor + " " + h.Wz0 + " " + h.Wz1); } Assert.Greater(houses, 10);
        }

        [Test]
        public void ThePlotIsBareAndEndsInTheGrass()
        {
            var land = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text)); land.ArtRevision = 455; int c = -1; for (int k = land.W * 6; k < land.N - land.W * 6 && c < 0; k++)
            {
                int i = k % land.W, j = k / land.W; if (i < 5 || i > land.W - 6) continue; bool level = true; int high = land.Heights[k]; if (high < 2) continue; for (int di = -1; di <= 2; di++) for (int dj = -1; dj <= 2; dj++) { int q = land.Idx(i + di, j + dj); level &= land.Heights[q] == high && land.Bld[q] == 0 && land.Obj[q] == 0 && land.StairCell[q] == 0; } if (level) c = k;
            }
            Assert.GreaterOrEqual(c, 0); double x = c % land.W + 1, z = c / land.W + 1; var pos = new List<double>(); var there = new List<double>(); var tri = new List<int>(); Trodden.Plot(land, q => false, x + TerraMath.Wdx(x, z), z + TerraMath.Wdz(x, z), -.8, .8, -.7, .7, pos, there, tri); double cx = x + TerraMath.Wdx(x, z), cz = z + TerraMath.Wdz(x, z);
            Assert.AreEqual(there.Count * 3, pos.Count); Assert.IsTrue(tri.All(k => k >= 0 && k < there.Count)); for (int k = 0; k < there.Count; k++) { double dx = Math.Abs(pos[k * 3] - cx), dz = Math.Abs(pos[k * 3 + 2] - cz); Assert.AreEqual(land.Below(pos[k * 3], pos[k * 3 + 2]) + Trodden.OVER, pos[k * 3 + 1], 1e-9); if (dx < .8 && dz < .7) Assert.Greater(there[k], .9); if (dx > 1.13 || dz > 1.03) Assert.Less(there[k], .05); }
        }
    }
}
