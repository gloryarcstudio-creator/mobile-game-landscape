using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U782: the small boats and their oars made anew (Core/Skiffs)
    public class SkiffsTests
    {
        static Dictionary<string, float[]> all;
        static float[] Old(string type)
        {
            if (all == null)
            {
                all = new Dictionary<string, float[]>(); foreach (string file in new[] { "decormesh", "critters" }) foreach (var b in BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/" + file).bytes)) if (Skiffs.Is(b.Type)) all[b.Type] = b.Pos;
                foreach (var m in MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes) if (Skiffs.Is(m.name)) all[m.name] = m.pos;
            }
            return all[type];
        }
        static (List<double> pos, List<double> nor, List<double> col, List<int> tri) Make(string type) { var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Skiffs.Shape(type, pos, nor, col, tri), type); return (pos, nor, col, tri); }

        // step U1145: the fibres run along the strakes, and no face stretches them
        [Test]
        public void TheStrakesHaveFibres()
        {
            Planks.Listen(); var (pos, _, _, tri) = Make("dec_33"); var coat = Planks.Grain(pos, 1); Assert.IsNotNull(coat); int n = pos.Count / 3; Assert.Greater(coat.At.Count, n / 3); Assert.AreEqual(coat.At.Count, coat.At.Distinct().Count(), "one grain a corner");
            var u = Enumerable.Repeat(double.NaN, n).ToArray(); var v = u.ToArray(); for (int k = 0; k < coat.At.Count; k++) { u[coat.At[k]] = coat.U[k]; v[coat.At[k]] = coat.V[k]; }
            double size = Cladding.STUFF[Cladding.BOARDS].Size; for (int t = 0; t < tri.Count; t += 3) for (int k = 0; k < 3; k++)
            {
                int a = tri[t + k], b = tri[t + (k + 1) % 3]; Assert.AreEqual(double.IsNaN(u[a]), double.IsNaN(u[b]), "a face is of one stuff"); if (double.IsNaN(u[a])) continue;
                double x = pos[a * 3] - pos[b * 3], y = pos[a * 3 + 1] - pos[b * 3 + 1], z = pos[a * 3 + 2] - pos[b * 3 + 2]; Assert.LessOrEqual(Math.Abs(u[a] - u[b]) * size, Math.Sqrt(x * x + y * y + z * z) * 1.5 + .004, "the grain is drawn together");
            }
        }

        // how many triangles at most, how far beyond the old model's box
        [TestCase("dec_33", 2600, .06)]
        [TestCase("rw_hull0", 1900, .06)]
        [TestCase("rw_hull1", 1900, .06)]
        [TestCase("rw_hull2", 1900, .06)]
        [TestCase("rw_oar", 160, .02)]
        [TestCase("rgt_boat", 1700, .06)]
        [TestCase("rgt_oar", 160, .02)]
        [TestCase("sb_hull", 9400, .08)]          // with a whole person at the tiller (step U823)
        [TestCase("sb_sail", 400, .05)]
        public void EachLiesWhereTheOldOneLay(string type, int most, double beyond)
        {
            var p = Old(type); var (pos, nor, col, tri) = Make(type); Assert.Greater(tri.Count, 0); Assert.AreEqual(0, tri.Count % 3); Assert.LessOrEqual(tri.Count / 3, most, type);
            Assert.AreEqual(pos.Count, nor.Count); Assert.AreEqual(pos.Count, col.Count); foreach (int k in tri) Assert.IsTrue(k >= 0 && k < pos.Count / 3); foreach (var l in new[] { pos, nor, col }) foreach (double x in l) Assert.IsFalse(double.IsNaN(x) || double.IsInfinity(x), type); foreach (double x in col) Assert.IsTrue(x >= 0 && x <= 1);
            for (int d = 0; d < 3; d++)
            {
                double lo = double.MaxValue, hi = double.MinValue, lo2 = lo, hi2 = hi; for (int k = d; k < p.Length; k += 3) { lo = Math.Min(lo, p[k]); hi = Math.Max(hi, p[k]); } for (int k = d; k < pos.Count; k += 3) { lo2 = Math.Min(lo2, pos[k]); hi2 = Math.Max(hi2, pos[k]); }
                Assert.IsTrue(lo2 > lo - beyond && hi2 < hi + beyond, type + " " + d + ": " + lo2 + ".." + hi2 + " out of " + lo + ".." + hi);
            }
        }

        [Test]
        public void TheBowIsNarrowAndTheSternIsFlat()
        {
            foreach (string type in new[] { "dec_33", "rw_hull0", "rgt_boat", "sb_hull" })
            {
                var pos = Make(type).pos; double lo = double.MaxValue, hi = double.MinValue; for (int k = 2; k < pos.Count; k += 3) { lo = Math.Min(lo, pos[k]); hi = Math.Max(hi, pos[k]); }
                double Wide(double a, double b) { double w = 0; for (int k = 0; k < pos.Count; k += 3) { double t = (pos[k + 2] - lo) / (hi - lo); if (t >= a && t <= b) w = Math.Max(w, Math.Abs(pos[k])); } return w; }
                Assert.Less(Wide(.96, 1), .35 * Wide(.3, .7), type + ": the bow"); Assert.Greater(Wide(0, .10), .40 * Wide(.3, .7), type + ": the stern");
            }
        }

        [Test]
        public void TheRowersSitOnTheirBench()
        {
            // RowingView puts the rower .1775 up, at z = -.02; there is a board under them and nothing above it
            var pos = Make("rw_hull1").pos; double top = double.MinValue; for (int k = 0; k < pos.Count; k += 3) if (Math.Abs(pos[k]) < .1512 && Math.Abs(pos[k + 2] + .02) < .032) top = Math.Max(top, pos[k + 1]);
            Assert.AreEqual(.1655, top, .002);
        }

        [Test]
        public void TheRacersSitOnTheirBenchBeforeTheirOars()
        {
            // step U823: a board under the rower, .075 up; the handles reach the chest at the end of a stroke and never lie behind the back
            var (pos, nor, _, _) = Make("rgt_boat"); double top = double.MinValue; for (int k = 0; k < pos.Count; k += 3) if (Math.Abs(pos[k]) < .1155 && Math.Abs(pos[k + 2] - BoatRace.BENCH) < .046 && nor[k + 1] > .9) top = Math.Max(top, pos[k + 1]);
            Assert.AreEqual(.0795, top, .002); Assert.Greater(BoatRace.BENCH - .04, .055 + .11 * Math.Sin(.45) - .03);
        }

        [Test]
        public void TheStripeOfTheRacersLiesOnTheHull()
        {
            var hull = Make("rgt_boat").pos; var stripe = Make("rgt_stripe").pos; double Wide(List<double> l, double z) { double w = 0; for (int k = 0; k < l.Count; k += 3) if (Math.Abs(l[k + 2] - z) < .035 && l[k + 1] < .075) w = Math.Max(w, Math.Abs(l[k])); return w; }
            for (double z = -.2; z < .3; z += .1) { Assert.Greater(Wide(stripe, z), Wide(hull, z) - .008, "at " + z); Assert.Less(Wide(stripe, z), Wide(hull, z) + .010, "at " + z); }
            foreach (double c in Make("rgt_stripe").col) Assert.Greater(c, .7, "the view paints it");
        }

        [Test]
        public void OtherThingsAreNoBoats()
        {
            var none = new List<double>(); foreach (string type in new[] { "dec_12", "ship", "boat", "rs_ws_paddle" }) { Assert.IsFalse(Skiffs.Is(type)); Assert.IsFalse(Skiffs.Shape(type, none, none, none, new List<int>())); } Assert.IsEmpty(none);
            foreach (string type in new[] { "dec_33", "sb_hull" }) Assert.IsFalse(Ornaments.Is(type) || Trinkets.Is(type) || Fittings.Is(type), "in one list only: " + type);
        }
    }
}
