using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1040: the workshops with timbers in their walls and roofs laid tile by tile (Core/Workshops)
    public class WorkshopsTests
    {
        static readonly MeshData[] ALL = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes;
        sealed class Shape
        {
            public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public float[] Pos, Col;
            public double[] At(int k) => new[] { P[k * 3], P[k * 3 + 1], P[k * 3 + 2] }; public int Count => P.Count / 3;
            // what the page's model keeps, as Core/Joinery sees it afterwards
            public (float[] p, float[] c) Left() { var p = new float[Rest.Count * 3]; var c = new float[Rest.Count * 3]; for (int k = 0; k < Rest.Count; k++) for (int i = 0; i < 3; i++) { p[k * 3 + i] = Pos[Rest[k] * 3 + i]; c[k * 3 + i] = Col[Rest[k] * 3 + i]; } return (p, c); }
        }
        // the gardener's cottage stands on the island from the start and cannot be painted: Core/Workshops names no colour for it
        static int Tiles(string type) => type == "garden" ? 0x6F9A62 : Workshops.Roof(type);
        static Shape Of(string type)
        {
            var old = type.StartsWith("bld_") ? null : BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/restored").bytes).First(q => q.Type == type); var m = ALL.FirstOrDefault(q => q.name == type); var s = new Shape { Pos = (float[])(old?.Pos ?? m.pos).Clone(), Col = old?.Col ?? m.col }; Hips.Straighten(type, s.Pos); Leafage.Listen(); Planks.Listen(); Assert.IsTrue(Fittings.Strip(type, s.Pos, s.Col, s.Rest, s.P, s.N, s.C, s.T), type); Planks.Grain(s.P, 1); Leafage.Refine(s.P, s.N, s.C, s.T); s.Rest.Sort(); return s;
        }
        // whether a corner has the roof's colour, in whatever shade
        static bool Laid(Shape s, int k, int rgb) { double r = Evening.ToSrgb(s.C[k * 3]) * 255 / (rgb >> 16 & 255), g = Evening.ToSrgb(s.C[k * 3 + 1]) * 255 / (rgb >> 8 & 255), b = Evening.ToSrgb(s.C[k * 3 + 2]) * 255 / (rgb & 255); return Math.Abs(r - g) < .004 && Math.Abs(b - g) < .004 && r > .46; }
        static Sculpt.Part Tent(Shape s) => Sculpt.Split(s.Pos, s.Col).Where(q => q.Faces == 12 && q.Hi[1] > .9 && q.Half(0) > .5).OrderByDescending(q => q.Hi[1]).First();

        [TestCase("bld_weaver", 15000)] [TestCase("bld_bakery", 16500)] [TestCase("bld_carpenter", 14000)] [TestCase("bld_sawmill", 14000)] [TestCase("bld_sawmill2", 18500)] [TestCase("bld_tools", 17500)] [TestCase("bld_museum", 17500)] [TestCase("garden", 14500)]
        public void Shapes(string type, int most)
        {
            var s = Of(type); int n = s.Count; Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); Assert.IsTrue(s.T.All(k => k >= 0 && k < n)); Assert.That(s.T.Count / 3, Is.InRange(5000, most)); Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(v => double.IsNaN(v) || double.IsInfinity(v)));
            for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02);
        }

        [TestCase("bld_weaver")] [TestCase("bld_bakery")] [TestCase("bld_carpenter")] [TestCase("bld_sawmill")] [TestCase("bld_tools")] [TestCase("bld_museum")] [TestCase("garden")]
        public void TheRoofIsWhereThePageHadIt(string type)
        {
            var s = Of(type); var tent = Tent(s); Assert.IsFalse(tent.At.Any(s.Rest.Contains), "the tent of four sides is gone"); int rgb = Tiles(type); if (type != "garden") Assert.AreEqual(rgb, Workshops.Roof("Building " + type)); for (int i = 0; i < 3; i++) Assert.AreEqual(rgb >> 16 - 8 * i & 255, Evening.ToSrgb(tent.Col[i]) * 255, 1.01, "its colour stays");
            var tiles = Enumerable.Range(0, s.Count).Where(k => Laid(s, k, rgb)).Select(s.At).ToList(); Assert.Greater(tiles.Count, 3000); Assert.AreEqual(tent.Hi[1], tiles.Max(p => p[1]), .035, "the ridge");
            foreach (int i in new[] { 0, 2 }) { Assert.AreEqual(tent.Lo[i], tiles.Min(p => p[i]), .06, "how far it reaches"); Assert.AreEqual(tent.Hi[i], tiles.Max(p => p[i]), .06, "how far it reaches"); }
        }

        // every tile, in whatever shade it lies there, is known by the brush and takes the new colour; the timbers keep theirs
        [TestCase("bld_weaver")] [TestCase("bld_bakery")] [TestCase("bld_carpenter")] [TestCase("bld_sawmill")] [TestCase("bld_tools")] [TestCase("bld_museum")]
        public void TheTilesCanBePainted(string type)
        {
            var s = Of(type); var tent = Tent(s); int rgb = Workshops.Roof(type), n = s.Count; var paint = new float[n * 3]; for (int k = 0; k < paint.Length; k++) paint[k] = (float)Evening.ToSrgb(s.C[k]); var stuff = new Paintwork.Stuff[s.T.Count / 3]; var area = new double[stuff.Length]; for (int t = 0; t < stuff.Length; t++) { stuff[t] = Paintwork.Stuff.Plain; area[t] = 1; }
            Assert.Less(Paintwork.Of(paint, s.T, stuff, area, true).Roof, 0, "without a word nobody knows which of it is the roof"); var plan = Paintwork.Of(paint, s.T, stuff, area, true, rgb); Assert.AreEqual(rgb, plan.Roof); int roof = 0, other = 0;
            for (int k = 0; k < n; k++)
            {
                double r = paint[k * 3] * 255 / (rgb >> 16 & 255); if (!Laid(s, k, rgb)) { if (!Paintwork.New(plan, k, 0, 7, out _, out _, out _)) other++; continue; }
                roof++; Assert.IsTrue(Paintwork.New(plan, k, 0, 7, out float x, out float y, out float z), "corner " + k); Assert.AreEqual((Paintwork.ROOFS[6] >> 8 & 255) / 255.0 * r, y, .02, "its shade stays");
            }
            Assert.Greater(roof, 3000); Assert.Greater(other, 3000);
        }

        // step U1141: a log in its place marked all that stood before it as bark, the stones of the sawmill's footing too
        static Barks.Coat Fibre(string type)
        {
            var old = ALL.FirstOrDefault(q => q.name == type); var s = new Shape(); var pos = (float[])old.pos.Clone(); Hips.Straighten(type, pos); Planks.Listen(); Assert.IsTrue(Fittings.Strip(type, pos, old.col, s.Rest, s.P, s.N, s.C, s.T), type); return Planks.Grain(s.P, 1);
        }
        [TestCase("bld_sawmill")] [TestCase("bld_bakery")] [TestCase("bld_weaver")]
        public void EveryCornerHasOneGrain(string type) { var coat = Fibre(type); Assert.Greater(coat.At.Count, 1000); Assert.AreEqual(coat.At.Count, coat.At.Distinct().Count()); }
        // step U1142: tiles of clay have no fibres, split boards have
        [TestCase("bld_sawmill", false)] [TestCase("bld_bakery", true)]
        public void TilesAreOfClayOrWood(string type, bool clay) { var coat = Fibre(type); int fired = coat.U.Count(u => u == Planks.CLAY); if (clay) Assert.Greater(fired, 3000); else Assert.AreEqual(0, fired); Assert.Greater(coat.At.Count - fired, 1000); }

        // doors and windows are found on the walls as before, and no timber lies across them
        [TestCase("bld_weaver", 3)] [TestCase("bld_bakery", 1)] [TestCase("bld_carpenter", 3)] [TestCase("bld_sawmill", 2)] [TestCase("bld_tools", 2)] [TestCase("bld_museum", 2)] [TestCase("garden", 4)]
        public void NoTimberCrossesADoorOrAWindow(string type, int windows)
        {
            var s = Of(type); var (p, c) = s.Left(); var all = Joinery.Find(p, c, type); Assert.AreEqual(1, all.Count(q => q.Door)); Assert.AreEqual(windows, all.Count(q => !q.Door));
            foreach (var w in all)
            {
                int a = w.Thin, b = 2 - a; double front = w.Out > 0 ? w.Of.Hi[a] : w.Of.Lo[a]; for (int t = 0; t < s.T.Count; t += 3)
                {
                    double u0 = 9, u1 = -9, y0 = 9, y1 = -9, n0 = 9, n1 = -9; for (int k = 0; k < 3; k++) { var q = s.At(s.T[t + k]); double n = (q[a] - front) * w.Out; u0 = Math.Min(u0, q[b]); u1 = Math.Max(u1, q[b]); y0 = Math.Min(y0, q[1]); y1 = Math.Max(y1, q[1]); n0 = Math.Min(n0, n); n1 = Math.Max(n1, n); }
                    if (n1 < -.04 || n0 > .06) continue; double lap = Math.Min(u1, w.Of.Hi[b]) - Math.Max(u0, w.Of.Lo[b]), up = Math.Min(y1, w.Of.Hi[1]) - Math.Max(y0, w.Of.Lo[1]); Assert.IsFalse(lap > .012 && up > .06, $"{type}: a timber before the {(w.Door ? "door" : "window")} at {u0:F2}..{u1:F2}, {y0:F2}..{y1:F2}");
                }
            }
        }

        [TestCase("bld_weaver")] [TestCase("bld_bakery")] [TestCase("bld_carpenter")] [TestCase("bld_sawmill")] [TestCase("bld_tools")] [TestCase("bld_museum")] [TestCase("garden")]
        public void TilesLieOverOneAnotherAndLookUp(string type)
        {
            var s = Of(type); int rgb = Tiles(type), up = 0, down = 0; for (int t = 0; t < s.T.Count; t += 3)
            {
                int k = s.T[t]; if (!Laid(s, k, rgb) || s.N[k * 3 + 1] < .3) continue; double[] p = s.At(k), q = s.At(s.T[t + 1]), z = s.At(s.T[t + 2]); double ny = (q[2] - p[2]) * (z[0] - p[0]) - (q[0] - p[0]) * (z[2] - p[2]); if (ny > 0) up++; else down++;
            }
            Assert.Greater(up, 900); Assert.AreEqual(0, down);
        }

        // no timber, board or brick of the house comes up through its tiles, but for the chimneys and the finials
        [TestCase("bld_weaver")] [TestCase("bld_bakery")] [TestCase("bld_carpenter")] [TestCase("bld_sawmill")] [TestCase("bld_tools")] [TestCase("bld_museum")] [TestCase("garden")]
        public void NothingComesUpThroughTheTiles(string type)
        {
            var s = Of(type); int rgb = Tiles(type); const double CELL = .04; var top = new Dictionary<(int, int), double>(); (int, int) At(double[] p) => ((int)Math.Floor(p[0] / CELL), (int)Math.Floor(p[2] / CELL)); double low = 9, high = -9;
            for (int k = 0; k < s.Count; k++) if (Laid(s, k, rgb) && s.N[k * 3 + 1] > .3) { var p = s.At(k); var c = At(p); top[c] = Math.Max(top.TryGetValue(c, out double y) ? y : -9, p[1]); low = Math.Min(low, p[1]); high = Math.Max(high, p[1]); }
            foreach (var g in Enumerable.Range(0, s.Count).Where(k => !Laid(s, k, rgb)).Select(s.At).Where(p => p[1] > low && p[1] < high)) { var c = At(g); if (type == "bld_museum" && Math.Abs(g[0]) < .27 && Math.Abs(g[2] + .22) < .27 || type == "bld_bakery" && g[0] > .55 || type == "bld_tools" && g[0] > -.60 && g[0] < -.40 && g[2] > 0) continue; if (top.TryGetValue(c, out double y) && new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }.All(d => top.ContainsKey((c.Item1 + d.Item1, c.Item2 + d.Item2)))) Assert.Less(g[1], y + .030, $"{type} at {g[0]:F2}, {g[1]:F2}, {g[2]:F2}"); }
        }

        // the logs hide the wall that Core/Paintwork knows, so they have its colour, in many shades
        [Test]
        public void TheLogsArePaintedWithTheWall()
        {
            var s = Of("bld_sawmill"); var wall = Sculpt.Split(s.Pos, s.Col)[0]; int logs = 0; for (int k = 0; k < s.Count; k++) { double r = Evening.ToSrgb(s.C[k * 3]) / Evening.ToSrgb(wall.Col[0]), g = Evening.ToSrgb(s.C[k * 3 + 1]) / Evening.ToSrgb(wall.Col[1]), b = Evening.ToSrgb(s.C[k * 3 + 2]) / Evening.ToSrgb(wall.Col[2]); if (Math.Abs(r - g) < .006 && Math.Abs(b - g) < .006 && r > .6 && r < 1.12) logs++; } Assert.Greater(logs, 1500);
        }

        // step U1042: the four columns bear the beam, stand on the platform and leave the way to the door free; the dome is the highest thing of the museum
        [Test]
        public void TheMuseumStandsOnItsColumns()
        {
            var s = Of("bld_museum"); var dome = Sculpt.Split(s.Pos, s.Col).First(q => q.Faces == 132); Assert.IsFalse(dome.At.Any(s.Rest.Contains)); var all = Enumerable.Range(0, s.Count).Select(s.At).ToList();
            foreach (double x in new[] { -.56, -.20, .20, .56 })
            {
                var column = all.Where(p => Math.Abs(p[0] - x) < .080 && Math.Abs(p[2] - .38) < .080 && p[1] > .115 && p[1] < .838).ToList(); Assert.Greater(column.Count, 300, "column " + x); Assert.AreEqual(.120, column.Min(p => p[1]), .006); Assert.AreEqual(x, column.Average(p => p[0]), .004);
            }
            Assert.IsFalse(all.Any(p => Math.Abs(p[0]) < .13 && p[2] > .25 && p[1] > .22 && p[1] < .66), "the way to the door"); Assert.IsTrue(all.Any(p => Math.Abs(p[0]) < .02 && Math.Abs(p[2] + .22) < .02 && p[1] > 1.64)); Assert.AreEqual(-.22, dome.Mid(2), .01);
        }

        // the pumpkins of the cottage hang on their trellis, and one lies on the ground beneath
        [Test]
        public void PumpkinsOnTheTrellis()
        {
            var s = Of("garden"); var ripe = Enumerable.Range(0, s.Count).Where(k => s.C[k * 3] > .45 && s.C[k * 3 + 1] < s.C[k * 3] * .55 && s.C[k * 3 + 2] < .1).Select(s.At).Where(p => p[0] > .5).ToList(); Assert.Greater(ripe.Count, 200); Assert.IsTrue(ripe.All(p => p[2] > .49 && p[0] < .96), "before the lattice"); Assert.AreEqual(0, ripe.Min(p => p[1]), .02); Assert.Greater(ripe.Max(p => p[1]), .40);
            Assert.Greater(Enumerable.Range(0, s.Count).Count(k => s.C[k * 3 + 1] > s.C[k * 3] * 1.6 && s.P[k * 3] < -.64 && s.P[k * 3 + 1] < .95 && s.N[k * 3] < -.2), 150, "ivy on the wall");
        }

        [Test]
        public void OnlyTheseHaveSuchARoof()
        {
            Assert.AreEqual(0x7D6AA8, Workshops.Roof("Building bld_weaver")); Assert.AreEqual(0xA8553A, Workshops.Roof("bld_bakery")); Assert.AreEqual(Workshops.Roof("bld_sawmill"), Workshops.Roof("bld_sawmill2"), "grown larger"); Assert.AreEqual(-1, Workshops.Roof("Building bld_house_v0")); Assert.AreEqual(-1, Workshops.Roof("weaver")); Assert.AreEqual(-1, Workshops.Roof("garden"));
        }
    }
}
