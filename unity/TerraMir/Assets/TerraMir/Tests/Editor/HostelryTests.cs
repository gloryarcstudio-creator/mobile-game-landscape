using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1052: the inn and the great windmill (Core/Hostelry)
    public class HostelryTests
    {
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public float[] Page, Paint; public double[] At(int k) => new[] { P[k * 3], P[k * 3 + 1], P[k * 3 + 2] }; public int Count => P.Count / 3; public IEnumerable<double[]> All => Enumerable.Range(0, Count).Select(At); }
        static readonly Dictionary<string, Shape> MADE = new Dictionary<string, Shape>();
        static Shape Of(string type) { if (MADE.TryGetValue(type, out var s)) return s; var b = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes.First(q => q.name == type); s = new Shape { Page = (float[])b.pos.Clone(), Paint = b.col }; Hips.Straighten(type, s.Page); Assert.IsTrue(Fittings.Strip(type, s.Page, b.col, s.Rest, s.P, s.N, s.C, s.T), type); return MADE[type] = s; }
        static string Told(double[] p) => string.Join(" ", p.Select(v => v.ToString("0.000")));
        static bool Shade(Shape s, int k, int rgb) { double r = Evening.ToSrgb(s.C[k * 3]) * 255 / (rgb >> 16 & 255), g = Evening.ToSrgb(s.C[k * 3 + 1]) * 255 / (rgb >> 8 & 255), b = Evening.ToSrgb(s.C[k * 3 + 2]) * 255 / (rgb & 255); return Math.Abs(r - g) < .004 && Math.Abs(b - g) < .004 && r > .45 && r < 1.12; }

        [TestCase("bld_inn", 9000, 36000)]        // step U1112: with a kerb
        [TestCase("bld_windmill", 9000, 17500)]
        [TestCase("wm_cap", 2500, 9000)]
        public void Shapes(string type, int least, int most)
        {
            var s = Of(type); Assert.That(s.T.Count / 3, Is.InRange(least, most)); Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(double.IsNaN)); Assert.IsTrue(s.C.All(v => v >= 0 && v <= 1)); for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02);
            if (type != "wm_cap") foreach (var p in s.All) if (Math.Abs(p[0]) > (p[1] < .20 ? 2.06 : 2) || Math.Abs(p[2]) > (p[1] < .20 ? 2.10 : 2) || p[1] < (type == "bld_inn" && (Math.Abs(p[0]) > 1.6 || p[2] > 1.7) ? -.17 : -.05)) Assert.Fail(Told(p));
        }

        // no wedge of the page is left under the tiles, and a player's brush finds the colour of the roof in them
        [TestCase("bld_inn", 2.065, 1.29, -1.1, -1.66, 1.66, .842)]
        [TestCase("bld_windmill", .900, .566, .95, .58, 1.72, .472)]
        public void TheRoofIsLaidWhereItWas(string type, double top, double eave, double mid, double x0, double x1, double reach)
        {
            var s = Of(type); int laid = Workshops.Roof(type); Assert.GreaterOrEqual(laid, 0); Assert.IsFalse(s.Rest.Any(k => s.Page[k * 3] > x0 && s.Page[k * 3] < x1 && s.Page[k * 3 + 1] > eave + .15 && Math.Abs(s.Page[k * 3 + 2] - mid) < .2), "a wedge of the page");
            var tiles = Enumerable.Range(0, s.Count).Where(k => Shade(s, k, laid)).Select(s.At).Where(p => p[0] > x0 && p[0] < x1 && p[1] > eave - .08 && Math.Abs(p[2] - mid) < reach + .1).ToList(); Assert.Greater(tiles.Count, 1200); Assert.AreEqual(top, tiles.Max(p => p[1]), .04); Assert.AreEqual(mid - tiles.Min(p => p[2]), tiles.Max(p => p[2]) - mid, .03, "both slopes reach as far");
        }

        // the paint of the walls: every weatherboard is a shade of the page's tower, whose colour the plan takes
        [Test]
        public void ABrushFindsTheWeatherboards()
        {
            var s = Of("bld_windmill"); int own = -1; for (int k = 0; k < s.Page.Length / 3 && own < 0; k++) if (Math.Abs(s.Page[k * 3 + 1] - 2.04) < .002) own = (int)Math.Round(Evening.ToSrgb(s.Paint[k * 3]) * 255) << 16 | (int)Math.Round(Evening.ToSrgb(s.Paint[k * 3 + 1]) * 255) << 8 | (int)Math.Round(Evening.ToSrgb(s.Paint[k * 3 + 2]) * 255); Assert.Greater(own, 0);
            var boards = Enumerable.Range(0, s.Count).Where(k => Shade(s, k, own)).Select(s.At).Where(p => p[1] > .14 && p[1] < 2.06 && TerraMath.JsHypot(p[0] + .3, p[2] + .4) < .9).ToList(); Assert.Greater(boards.Count, 1500); for (int d = 0; d < 8; d++) { double a = d * Math.PI / 4; Assert.Greater(boards.Count(p => Math.Cos(Math.Atan2(p[0] + .3, p[2] + .4) - a) > .92), 150, "side " + d); }
        }

        // the travellers of Core/Inn go to the door and to their bench, and what they sit on is as high as it was
        [Test]
        public void TheTravellersFindTheirWay()
        {
            var s = Of("bld_inn"); foreach (var p in s.All) if (Math.Abs(p[0]) < .20 && p[2] > -.38 && p[2] < .60 && p[1] > .20 && p[1] < .60) Assert.Fail("in the way: " + Told(p)); foreach (var p in s.All) if (Math.Abs(p[0]) < .60 && p[2] > .34 && p[2] < .58 && p[1] < .60) Assert.Fail("between the steps and the bench: " + Told(p));
            Assert.AreEqual(.17, s.All.Where(p => Math.Abs(p[2] - .67) < .09 && p[1] < .25).Max(p => p[1]), .006); Assert.AreEqual(.33, s.All.Where(p => Math.Abs(p[0]) > .84 && Math.Abs(p[0]) < .88 && Math.Abs(p[2] - 1) < .23).Max(p => p[1]), .006);
        }

        // the sign shows its mug on both sides
        [Test]
        public void TheSignIsReadFromBothSides()
        {
            var s = Of("bld_inn"); foreach (int side in new[] { -1, 1 }) Assert.Greater(Enumerable.Range(0, s.Count).Count(k => s.C[k * 3] > .45 && s.C[k * 3] < .62 && s.C[k * 3] > s.C[k * 3 + 2] * 5 && Math.Abs(s.P[k * 3] - 1.52) < .07 && Math.Abs(s.P[k * 3 + 1] - .785) < .11 && (s.P[k * 3 + 2] - .3) * side > .009 && s.N[k * 3 + 2] * side > .8), 15, "the staves on side " + side);
        }

        // the light of Fittings.Slits stands between the glass of the window over the door and its bars
        [Test]
        public void TheMillersWindowIsLit()
        {
            var s = Of("bld_windmill"); var pane = Fittings.Slits("windmill").Single(); var front = Enumerable.Range(0, s.Count).Where(k => Math.Abs(s.P[k * 3] - pane[0]) < .12 && Math.Abs(s.P[k * 3 + 1] - pane[1]) < .15 && s.N[k * 3 + 2] > .9).ToList(); bool Glass(int k) => s.C[k * 3 + 2] > s.C[k * 3] * 2; Assert.Greater(front.Count(Glass), 3); Assert.Less(front.Where(Glass).Max(k => s.P[k * 3 + 2]), pane[2]); Assert.Greater(front.Where(k => !Glass(k) && s.C[k * 3] > .6).Max(k => s.P[k * 3 + 2]), pane[2] + .003); Assert.Less(s.All.Where(p => Math.Abs(p[0] - pane[0]) < .06 && Math.Abs(p[1] - pane[1]) < .07 && p[2] > 0).Min(p => p[2]), pane[2]);
            Assert.AreEqual(Herds.GLOWS, Quayside.Lamp("bld_windmill"));
        }

        // the cap turns over the tower: it reaches past its walls, its pole ends over the ground, and the hub of the sails stands free before the house of its shaft
        [Test]
        public void TheCapCoversTheTower()
        {
            var s = Of("wm_cap"); var eave = s.All.Where(p => Math.Abs(p[1]) < .06 && Math.Abs(p[2]) < .75).ToList(); for (int d = 0; d < 8; d++) { double a = d * Math.PI / 4; Assert.Greater(eave.Max(p => p[0] * Math.Sin(a) + p[2] * Math.Cos(a)), .58, "side " + d); }
            Assert.That(s.All.Min(p => p[1]), Is.InRange(-2.06, -1.85)); Assert.Less(s.All.Where(p => p[1] > .05).Max(p => p[2]), Windmill.SAIL_OUT + .03); Assert.IsFalse(s.All.Any(p => p[1] < -.1 && TerraMath.JsHypot(p[0], p[2]) < .7370 - .1167 * (2.1 + p[1]) + .02), "the pole keeps clear of the walls"); Assert.IsEmpty(s.Rest);
        }
    }
}
