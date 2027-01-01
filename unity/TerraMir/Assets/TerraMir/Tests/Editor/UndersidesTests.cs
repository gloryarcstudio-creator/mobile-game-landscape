using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // step U1181: sheets that are seen from behind
    public class UndersidesTests
    {
        const int S = 64;
        // how much of a model is seen from its back at most, from around and from above; clash: where its two sides lie in one place with different colours
        static double Behind(string name, out double clash)
        {
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Herds.Shape(name, p, n, c, t); double[] lo = { 9e9, 9e9, 9e9 }, hi = { -9e9, -9e9, -9e9 }; for (int k = 0; k < p.Count; k++) { lo[k % 3] = Math.Min(lo[k % 3], p[k]); hi[k % 3] = Math.Max(hi[k % 3], p[k]); }
            double big = Math.Sqrt((hi[0] - lo[0]) * (hi[0] - lo[0]) + (hi[1] - lo[1]) * (hi[1] - lo[1]) + (hi[2] - lo[2]) * (hi[2] - lo[2])), worst = 0, zoom = S / big; clash = 0; int m = p.Count / 3; var X = new double[m]; var Y = new double[m]; var Z = new double[m]; var near = new[] { new double[S * S], new double[S * S] }; var hue = new[] { new double[S * S], new double[S * S] };
            for (int side = 0; side < 6; side++)
            {
                double a = side * Math.PI / 3 + .2, up = side % 2 == 0 ? .12 : .55, sy = Math.Sin(a), cy = Math.Cos(a), su = Math.Sin(up), cu = Math.Cos(up); for (int k = 0; k < S * S; k++) near[0][k] = near[1][k] = 1e9;
                for (int k = 0; k < m; k++) { double x = p[k * 3] - (lo[0] + hi[0]) / 2, y = p[k * 3 + 1] - (lo[1] + hi[1]) / 2, q = p[k * 3 + 2] - (lo[2] + hi[2]) / 2, r = x * cy - q * sy, f = x * sy + q * cy; X[k] = S / 2 + r * zoom; Y[k] = S / 2 - (y * cu - f * su) * zoom; Z[k] = -(f * cu + y * su); }
                for (int e = 0; e < t.Count; e += 3)
                {
                    int i = t[e], j = t[e + 1], k = t[e + 2]; double ar = (X[j] - X[i]) * (Y[k] - Y[i]) - (X[k] - X[i]) * (Y[j] - Y[i]); if (Math.Abs(ar) < 1e-9) continue; int w = ar < 0 ? 0 : 1; int x0 = Math.Max(0, (int)Math.Floor(Math.Min(X[i], Math.Min(X[j], X[k])))), x1 = Math.Min(S - 1, (int)Math.Ceiling(Math.Max(X[i], Math.Max(X[j], X[k])))), y0 = Math.Max(0, (int)Math.Floor(Math.Min(Y[i], Math.Min(Y[j], Y[k])))), y1 = Math.Min(S - 1, (int)Math.Ceiling(Math.Max(Y[i], Math.Max(Y[j], Y[k]))));
                    for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { double px = x + .5, py = y + .5, b = ((px - X[i]) * (Y[k] - Y[i]) - (X[k] - X[i]) * (py - Y[i])) / ar, g = ((X[j] - X[i]) * (py - Y[i]) - (px - X[i]) * (Y[j] - Y[i])) / ar, h = 1 - b - g; if (b < 0 || g < 0 || h < 0) continue; double z = Z[i] * h + Z[j] * b + Z[k] * g; int at = y * S + x; if (z < near[w][at]) { near[w][at] = z; hue[w][at] = c[i * 3 + 1] * h + c[j * 3 + 1] * b + c[k * 3 + 1] * g; } }
                }
                int all = 0, behind = 0, fight = 0; for (int k = 0; k < S * S; k++) if (near[0][k] < 1e8 || near[1][k] < 1e8) { all++; if (near[1][k] < near[0][k] - .004 * big) behind++; if (Math.Abs(near[1][k] - near[0][k]) < .00006 * big && Math.Abs(hue[0][k] - hue[1][k]) > .04) fight++; }
                if (all > 0) { worst = Math.Max(worst, behind / (double)all); clash = Math.Max(clash, fight / (double)all); }
            }
            return worst;
        }

        [Test]
        public void WhatIsSeenFromBehindIsDrawnFromBothSides()
        {
            var missing = new List<string>(); int k = 0; foreach (string name in Herds.Names.ToList()) { if (Undersides.Seen(name) || k++ % 3 != 0 && !name.StartsWith("own_toy_")) continue; double share = Behind(name, out _); if (share > .045 && name != "own_crt_hay") missing.Add(name + " " + share.ToString("0.000")); }
            Assert.IsEmpty(missing, "to be named in Core/Undersides");
        }
        [Test]
        public void TheNamesAreModels() { var all = new HashSet<string>(Herds.Names); foreach (string name in Undersides.Names) Assert.IsTrue(all.Contains(name), name); Assert.Greater(Undersides.Names.Count(), 400); Assert.IsFalse(Undersides.Seen(null)); Assert.IsFalse(Undersides.Seen("tree")); }
        // its feathers' other side is really open, and nothing of a knife's handle is (it was turned inside out)
        [TestCase("jy_body", true), TestCase("rooster_wing", true), TestCase("srv_grass", true), TestCase("rs_rzb_knife", false), TestCase("rs_arb_knife", false)]
        public void SomeAreOpen(string name, bool open) { double share = Behind(name, out _); if (open) Assert.Greater(share, .02); else Assert.Less(share, .06); if (open) Assert.IsTrue(Undersides.Seen(name)); }
        // where a lock of hair has two sides they do not lie in one place: drawn from both sides they would flicker
        [TestCase("klb_tail"), TestCase("kdu_tail"), TestCase("lynx"), TestCase("egr_body"), TestCase("own_rdr_body")]
        public void TwoSidesLieApart(string name) { Behind(name, out double clash); Assert.Less(clash, .01); }
        // the golden feathers of a cock lie on its rump: from the side one sees their faces. Before one saw their edges, a comb of needles
        [Test]
        public void TheCocksSaddleLies()
        {
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Herds.Shape("rooster", p, n, c, t); int gold = 0, aside = 0; for (int k = 0; k < p.Count; k += 3) if (p[k + 2] < -.02 && p[k + 2] > -.12 && p[k + 1] < .20 && Math.Abs(p[k]) > .025 && c[k] > 4 * c[k + 2] && c[k + 1] > .30 * c[k] && c[k] > .3) { gold++; if (Math.Abs(n[k]) > .5) aside++; }
            Assert.Greater(gold, 60); Assert.Greater(aside, .3 * gold);
        }
        [Test]
        public void TheShadersCanDrawBothSides()
        {
            string dir = Path.Combine(Application.dataPath, "TerraMir/Resources/TerraMir/Shaders"); foreach (string file in new[] { "Smooth", "SmoothTint", "SmoothPassing", "SmoothTintPassing" })
            {
                string s = File.ReadAllText(Path.Combine(dir, file + ".shader")); StringAssert.Contains("Cull [_Cull]", s, file); StringAssert.IsMatch(@"_Cull \([^\n]*\) = 2", s, file); StringAssert.Contains(": VFACE", s, file); StringAssert.IsMatch(@"o\.Gloss = _Cull > 1 \? 1 : IN\.face", s, file);
            }
        }
    }
}
