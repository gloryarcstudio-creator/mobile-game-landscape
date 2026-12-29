// What hangs on the washing line (step U1094, Core/Washday) and how the scene hangs it (Core/Laundry).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class WashdayTests
    {
        static readonly double[] AT = { -.27, -.1, .04, .17, .3 };
        static (List<double> p, List<double> c, List<int> t) Shape(string name)
        {
            var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Assert.IsTrue(Herds.Shape(name, p, n, c, t), name); foreach (double v in p.Concat(n)) Assert.IsFalse(double.IsNaN(v), name);
            for (int k = 0; k < n.Count; k += 3) Assert.AreEqual(1, n[k] * n[k] + n[k + 1] * n[k + 1] + n[k + 2] * n[k + 2], .01, name); foreach (double v in c) Assert.IsTrue(v >= 0 && v <= 1, name); return (p, c, t);
        }
        static double Low(List<double> p, int axis) => Enumerable.Range(0, p.Count / 3).Min(k => p[k * 3 + axis]);
        static double High(List<double> p, int axis) => Enumerable.Range(0, p.Count / 3).Max(k => p[k * 3 + axis]);

        [Test]
        public void FivePiecesHangBesideOneAnother()
        {
            double end = -Herds.ROPE_END + .012; var tints = new List<double[]>();
            for (int k = 0; k < 5; k++)
            {
                var (p, c, t) = Shape(Herds.WASHING[k]); Assert.Less(t.Count / 3, 2600, Herds.WASHING[k]); double x0 = AT[k] + Low(p, 0), x1 = AT[k] + High(p, 0); Assert.Greater(x0, end - .004, Herds.WASHING[k] + " beside the one before"); end = x1;
                Assert.Less(High(p, 1), .02, "from the rope"); Assert.Less(Low(p, 1), -.095, "down"); Assert.Greater(Low(p, 1), -.2); Assert.Greater(High(p, 2) - Low(p, 2), .012, "in folds, no board"); tints.Add(Enumerable.Range(0, 3).Select(q => Enumerable.Range(0, c.Count / 3).Average(i => c[i * 3 + q])).ToArray());
            }
            Assert.Less(end, Herds.ROPE_END); for (int a = 0; a < 4; a++) Assert.Greater(Enumerable.Range(0, 3).Sum(q => Math.Abs(tints[a][q] - tints[a + 1][q])), .25, "neighbours differ in colour");
            Assert.IsFalse(tints.Any(q => q[2] > q[0] && q[2] > q[1] * 1.25), "nothing blue between white and red: that was a flag");
        }

        [Test]
        public void TheRopeSagsBetweenItsPoles()
        {
            var (p, c, t) = Shape("rs_ld_line"); Assert.Less(t.Count / 3, 2600); Assert.AreEqual(-Low(p, 0), High(p, 0), .02); Assert.Less(High(p, 0), .52); Assert.Less(High(p, 1), .54); Assert.Less(Low(p, 1), -.015, "the poles stand in the ground");
            Assert.AreEqual(Herds.ROPE_Y, Herds.Rope(Herds.ROPE_END), 1e-9); Assert.AreEqual(Herds.ROPE_Y - Herds.ROPE_SAG, Herds.Rope(0), 1e-9); Assert.IsTrue(Enumerable.Range(0, p.Count / 3).Any(k => Math.Abs(p[k * 3] - .02) < .06 && Math.Abs(p[k * 3 + 1] - Herds.Rope(.02)) < .006), "it goes through the middle");
        }

        [Test]
        public void TheSceneHangsThem()
        {
            var rig = new SceneRig(new[] { 15, 13 }, new[] { 9, 15 }, new[] { 4, 19 }); rig.land.ArtRevision = 455; var s = new Laundry(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(s, 128); int most = 0, dry = 0;
            for (int n = 0; n < 600 && dry < 40; n++)
            {
                rig.Frame(s, 20 + n * .05); int now = s.Wash.Sum(w => w.N); Assert.AreEqual(0, s.Piece.N, "none of the boards"); if (s.St == "hang") most = Math.Max(most, now); if (s.St != "leave" && s.St != "dry") continue; dry++; Assert.AreEqual(5, now);
                for (int k = 0; k < 5; k++) { var m = s.Wash[k].M[0]; Assert.AreEqual(s.Gy + Herds.Rope(AT[k]), m[13], 1e-9, "on the rope"); Assert.Greater(m[5], .55, "and down from it"); }
            }
            Assert.AreEqual(40, dry); Assert.AreEqual(5, most); Assert.IsNull(new Laundry(new SceneRig().land, rig.lands, rig.sites, rig.folk).Wash, "the page's scene is as it was");
        }
    }
}
