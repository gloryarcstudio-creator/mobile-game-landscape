using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1080: the planks, piles and stones of the fishers' quay (Core/Quayboards), and the way to a house on stilts (DockMesh.StiltAccess)
    public class QuayboardsTests
    {
        static readonly BuildingMesh[] ALL = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/harbour").bytes).ToArray();
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public int Count => P.Count / 3; public double[] At(int k) => new[] { P[k * 3], P[k * 3 + 1], P[k * 3 + 2] }; public IEnumerable<double[]> All => Enumerable.Range(0, Count).Select(At); }
        static BuildingMesh Page(string type) => ALL.Single(b => b.Type == type);
        static readonly Dictionary<string, Shape> made = new Dictionary<string, Shape>();
        static Shape Made(string type) { if (made.TryGetValue(type, out var s)) return s; made[type] = s = new Shape(); var b = Page(type); Assert.IsTrue(Quayboards.Has(type, b.N)); Assert.IsTrue(Quayboards.Strip(b, s.Rest, s.P, s.N, s.C, s.T)); return s; }

        [TestCase("harbour3", 30000, 62000)]
        [TestCase("harbour6", 2000, 6000)]
        public void Shapes(string type, int least, int most)
        {
            var s = Made(type); Assert.That(s.T.Count / 3, Is.InRange(least, most)); Assert.IsTrue(s.T.All(k => k >= 0 && k < s.Count)); Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(double.IsNaN)); Assert.IsTrue(s.C.All(v => v >= 0 && v <= 1.2)); for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02);
            foreach (var other in new[] { "harbour0", "harbour1", "harbour7", "hall" }) Assert.IsFalse(Quayboards.Has(other, 18081)); Assert.IsFalse(Quayboards.Has(type, 36));
        }

        // step U1174: the land under the quay is on no list of the map; fish soup was cooked there and a boat stood through the boards
        [Test]
        public void NoSceneLaysItsThingsUnderTheBoards()
        {
            var rig = new SceneRig(); var land = rig.land; var over = new Dictionary<int, double>(); foreach (var b in ALL.Where(q => q.Type == "harbour3" || q.Type == "harbour0" || q.Type == "harbour1" || q.Type == "harbour2")) for (int k = 0; k + 2 < b.N; k += 3)
            {
                b.World(k, out double ax, out double ay, out double az); b.World(k + 1, out double bx, out double by, out double bz); b.World(k + 2, out double cx, out double cy, out double cz); double flat = Math.Abs((bx - ax) * (cz - az) - (bz - az) * (cx - ax)) / 2, y = (ay + by + cy) / 3; if (Math.Max(ay, Math.Max(by, cy)) - Math.Min(ay, Math.Min(by, cy)) > .05 || y < 1.0 || y > 1.5) continue;
                int c = land.Idx((int)Math.Floor((ax + bx + cx) / 3), (int)Math.Floor((az + bz + cz) / 3)); over[c] = (over.TryGetValue(c, out double v) ? v : 0) + flat;
            }
            var under = over.Where(p => p.Value > .7 && land.Heights[p.Key] >= 2 && land.Bld[p.Key] == 0).Select(p => p.Key).ToList(); Assert.GreaterOrEqual(under.Count, 5); foreach (int c in under) { Assert.IsTrue(rig.sites.Works.VillageCell(c), c % land.W + ", " + c / land.W); Assert.IsFalse(land.Planked(c)); }
            land.Planks = rig.sites.Works.VillageCell; foreach (int c in under) { Assert.IsTrue(land.Planked(c)); Assert.IsTrue(land.Drowned(c)); } Assert.IsFalse(land.Planked(land.Idx(17, 17)));
        }

        // nothing of the page is left but the rings on the water, and nothing sticks out where the page had nothing
        [TestCase("harbour3")]
        [TestCase("harbour6")]
        public void OnlyTheRingsStay(string type)
        {
            var b = Page(type); var s = Made(type); foreach (int k in s.Rest) Assert.AreEqual(LandShape.WATER, b.Pos[k * 3 + 1], .03); Assert.AreEqual(Sculpt.Split(b.Pos, b.Col).Count(q => q.Faces == 28) * 84, s.Rest.Count); for (int i = 0; i < 3; i++) { Assert.AreEqual(Enumerable.Range(0, b.N).Min(k => b.Pos[k * 3 + i]), s.All.Min(p => p[i]), .06); Assert.AreEqual(Enumerable.Range(0, b.N).Max(k => b.Pos[k * 3 + i]), s.All.Max(p => p[i]), i == 1 ? .11 : .06, "the lighthouse is a little lower"); }
        }

        // each board of the page has one in its place, whose top is where people stand; each cap of a pile a pile that reaches as deep as before
        [TestCase("harbour3")]
        [TestCase("harbour6")]
        public void EveryBoardAndPileHasItsPlace(string type)
        {
            var b = Page(type); var s = Made(type); var all = s.All.ToList(); int boards = 0, piles = 0; var parts = Sculpt.Split(b.Pos, b.Col);
            foreach (var q in parts)
            {
                if (q.Faces == 12 && Quayboards.Found(b, q.At, 0) is Quayboards.Box x && !x.Stone && x.High > .08 && x.High < .10 && x.Wide < 1) { boards++; var top = Enumerable.Range(0, 3).Select(i => x.Mid[i] + x.Up[i] * x.High / 2).ToArray(); double wide = 0, off = 9; foreach (var p in all) { double[] d = { p[0] - top[0], p[1] - top[1], p[2] - top[2] }; double u = d[0] * x.Up[0] + d[1] * x.Up[1] + d[2] * x.Up[2], v = Math.Abs(d[0] * x.Along[0] + d[1] * x.Along[1] + d[2] * x.Along[2]), w = Math.Abs(d[0] * x.Across[0] + d[1] * x.Across[1] + d[2] * x.Across[2]); if (Math.Abs(u) < .0005 && v < x.Deep / 2 && w < x.Wide / 2 + .001) { wide = Math.Max(wide, w); off = Math.Min(off, x.Deep / 2 - v); } } Assert.Greater(wide, x.Wide / 2 - .02, "a board"); Assert.Less(off, .02, "a board"); }
                if (q.Faces != 32 || q.Half(1) > .025) continue; piles++; var under = parts.Where(p => p.Faces >= 32 && Math.Abs(p.Mid(0) - q.Mid(0)) < .004 && Math.Abs(p.Mid(2) - q.Mid(2)) < .004 && p.Half(0) < .08).ToList(); Assert.Greater(under.Count, 1); var own = all.Where(p => Math.Abs(p[0] - q.Mid(0)) < q.Half(0) * 1.05 && Math.Abs(p[2] - q.Mid(2)) < q.Half(0) * 1.05 && p[1] < q.Hi[1] + .05).ToList(); Assert.LessOrEqual(own.Min(p => p[1]), under.Min(p => p.Lo[1]) + .01); Assert.AreEqual(q.Hi[1] + .024, own.Max(p => p[1]), .03);
            }
            Assert.AreEqual(type == "harbour3" ? 34 : 4, piles); Assert.AreEqual(type == "harbour3" ? 55 : 5, boards, 14);
        }

        // a box is found however it lies
        [Test]
        public void ABoxIsFound()
        {
            double[] up = Sculpt.Unit(new[] { .3, .9, -.2 }), along = Sculpt.Unit(new[] { up[1], -up[0], 0.0 }), across = { up[1] * along[2] - up[2] * along[1], up[2] * along[0] - up[0] * along[2], up[0] * along[1] - up[1] * along[0] }; var pos = new List<float>(); var col = new List<float>(); double[][] axis = { across, up, along }; double[] half = { .4, .05, .09 };
            for (int i = 0; i < 3; i++) foreach (int e in new[] { -1, 1 }) foreach (var (u, v) in new[] { (-1, -1), (1, -1), (1, 1), (-1, -1), (1, 1), (-1, 1) }) { int j = (i + 1) % 3, k = (i + 2) % 3; for (int c = 0; c < 3; c++) { pos.Add((float)(new[] { 3.0, 1, 2 }[c] + axis[i][c] * e * half[i] + axis[j][c] * u * half[j] + axis[k][c] * v * half[k])); col.Add(new[] { .5f, .3f, .1f }[c]); } }
            var b = new BuildingMesh { Pos = pos.ToArray(), Col = col.ToArray() }; var at = Enumerable.Range(0, 36).ToList(); var x = Quayboards.Found(b, at, 0); Assert.IsNotNull(x); Assert.AreEqual(.8, x.Wide, .001); Assert.AreEqual(.1, x.High, .001); Assert.AreEqual(.18, x.Deep, .001); for (int c = 0; c < 3; c++) { Assert.AreEqual(new[] { 3.0, 1, 2 }[c], x.Mid[c], .001); Assert.AreEqual(up[c], x.Up[c], .001); } Assert.IsFalse(x.Stone); b.Pos[0] += .02f; Assert.IsNull(Quayboards.Found(b, at, 0));
        }
    }
}
