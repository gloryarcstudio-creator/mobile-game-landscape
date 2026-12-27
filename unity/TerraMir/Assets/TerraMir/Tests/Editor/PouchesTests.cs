using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U997: the frigatebirds at their display (Core/Pouches)
    public class PouchesTests
    {
        static List<double[]> Points(string type, out List<double> col) { var p = new List<double>(); col = new List<double>(); Assert.IsTrue(Herds.Shape(type, p, new List<double>(), col, new List<int>()), type); return Enumerable.Range(0, p.Count / 3).Select(k => new[] { p[k * 3], p[k * 3 + 1], p[k * 3 + 2] }).ToList(); }
        // turned about x as the page turns: a less than nothing lifts what is in front
        static double[] Lift(double[] p, double a, double[] at) => new[] { p[0] + at[0], p[1] * Math.Cos(a) - p[2] * Math.Sin(a) + at[1], p[1] * Math.Sin(a) + p[2] * Math.Cos(a) + at[2] };

        // a heart: two halves with a fold between them above, one point below, red all over
        [Test]
        public void ThePouchIsAHeart()
        {
            var p = Points("own_frg_pouch", out var c); double top = p.Max(q => q[1]), low = p.Min(q => q[1]), high = top - low; double Wide(double t) => p.Where(q => Math.Abs(q[1] - (top - t * high)) < .07 * high).Max(q => q[0]); double fold = p.Where(q => Math.Abs(q[0]) < .006).Max(q => q[1]);
            Assert.Greater(top - fold, .08 * high, "a fold between its halves"); Assert.Greater(Wide(.35), 1.5 * Wide(.90), "it ends in a point"); Assert.AreEqual(p.Max(q => q[0]), -p.Min(q => q[0]), 1e-9); for (int k = 0; k < c.Count; k += 3) Assert.Greater(c[k], 4 * c[k + 1] + .05, "red");
        }

        // at the display the bill points to the sky, over the pouch and not into it; at rest it points ahead and the pouch is small
        [Test]
        public void ItThrowsBackItsHead()
        {
            var o = new double[5]; var head = Points("own_frg_head", out _); var bill = head.OrderByDescending(q => q[2]).First(); var pouch = Points("own_frg_pouch", out _); foreach (double t in new[] { 0, .7, 1.9, 4.4 })
            {
                Frigatebirds.Hold(1, 1.25, t, .4, o); double size = o[4]; Assert.That(size, Is.InRange(1.2, 1.5)); double[] tip = Lift(Lift(bill, o[0], Frigatebirds.NECK), -.5, new double[3]), root = Lift(Lift(new[] { 0, .046, .07 }, o[0], Frigatebirds.NECK), -.5, new double[3]), d = Sculpt.Unit(Sculpt.Less(tip, root)); Assert.Greater(d[1], .88, "its bill"); 
                var red = pouch.Select(q => Lift(q.Select(v => v * size).ToArray(), 0, Frigatebirds.THROAT)).Select(q => Lift(q, -.5, new double[3])).ToList(); Assert.Greater(tip[1], red.Max(q => q[1]) + .03); Assert.Greater(red.Average(q => q[2]), root[2]); Assert.Greater(red.Min(q => q[1]), 0, "off the ground");
                Frigatebirds.Hold(0, .72, t, .4, o); Assert.Less(o[4], .62); tip = Lift(Lift(bill, o[0], Frigatebirds.NECK), -.3, new double[3]); root = Lift(Lift(new[] { 0, .046, .07 }, o[0], Frigatebirds.NECK), -.3, new double[3]); Assert.Less(Math.Abs(Sculpt.Unit(Sculpt.Less(tip, root))[1]), .25);
            }
        }

        // the notebook knows them by the models that are drawn
        [Test]
        public void TheNotebookKnowsThem() { var set = JsonUtility.FromJson<SightSet>(Resources.Load<TextAsset>("TerraMir/sights").text); var note = new Notebook(set); var by = note.Of("own_frg_pouch"); Assert.IsNotNull(by); Assert.AreEqual("frg391", note.List[by.Single()].k); CollectionAssert.Contains(Frigatebirds.MADE, "own_frg_pouch"); }

        [Test]
        public void ItsWingsAreAlike()
        {
            var r = Points("own_frg_right", out _); var l = Points("own_frg_left", out _); Assert.AreEqual(r.Count, l.Count); for (int i = 0; i < 3; i++) { Assert.AreEqual(i == 0 ? -l.Min(q => q[0]) : r.Max(q => q[i]), i == 0 ? r.Max(q => q[0]) : l.Max(q => q[i]), .003); }
            Assert.That(r.Max(q => q[0]), Is.InRange(.40, .56)); Assert.Greater(r.Max(q => q[1]) - r.Min(q => q[1]), .25, "they stand upright"); Assert.Less(r.Max(q => q[2]) - r.Min(q => q[2]), .12); double flying = Points("own_frg_fly", out _).Min(q => q[1]), standing = Points("own_frg_she", out _).Min(q => q[1]); Assert.Less(standing, .012); Assert.Greater(flying, .08, "its feet are drawn up");
        }

        // on Glory's island they stand on level ground, away from one another and from whoever was there before
        [Test]
        public void TheyStandOnLevelGround()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); int found = 0, full = 0; foreach (var at in new[] { (60.5, 92.5), (62.5, 88.0), (58.0, 85.0), (65.0, 94.0) }) for (int seed = 1; seed <= 3; seed++)
            {
                var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); for (int k = 0; k < lands.Open.Length; k++) lands.Open[k] = true; for (int k = 0; k < 2; k++) { land.Around.Tell(this, at.Item1, 1, at.Item2, 0, 1, .1, .2); land.Around.Next(); }
                double x = at.Item1, z = at.Item2; var ig = new Iguanas(land, lands) { CamX = () => x, CamZ = () => z, CamDist = () => 12 }; var fb = new Frigatebirds(land, lands, ig, null, seed) { CamX = () => x, CamZ = () => z, CamDist = () => 12 }; if (!fb.Site()) continue; found++; full += fb.M.Count == 3 ? 1 : 0; Assert.Greater(fb.M.Count, 0);
                foreach (var m in fb.M)
                {
                    double y = land.StandY(m.X, m.Z); for (int k = 0; k < 8; k++) Assert.AreEqual(y, land.StandY(m.X + .2 * Math.Cos(k * .785), m.Z + .2 * Math.Sin(k * .785)), .09, $"level at {m.X:F2}, {m.Z:F2}"); foreach (var q in fb.M) if (q != m) Assert.Greater(TerraMath.JsHypot(q.X - m.X, q.Z - m.Z), .8);
                    Assert.Greater(TerraMath.JsHypot(m.X + TerraMath.Wdx(m.X, m.Z) - x, m.Z + TerraMath.Wdz(m.X, m.Z) - z), .4);
                }
            }
            Assert.GreaterOrEqual(found, 8); Assert.GreaterOrEqual(full, found * .7, $"all three: {full} of {found}");
        }
    }
}
