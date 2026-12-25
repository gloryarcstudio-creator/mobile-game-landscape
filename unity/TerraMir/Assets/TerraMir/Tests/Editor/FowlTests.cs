// Step U766 (Core/Fowl): eyes, wings, feet and tails of feathers for the farm's and the pond's birds.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class FowlTests
    {
        static List<BuildingMesh> Birds() { var r = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes).Where(b => Fowl.Is(b.Type)).ToList(); Assert.GreaterOrEqual(r.Count, 50); return r; }
        static readonly string[] ALONG_X = { "jcn_chick", "qla_body", "kms_body", "ftn_body", "shk_bird", "trk_body", "lvb_body", "lrk_body", "klo_body", "wvr_bird", "srp_tail", "msb_tail", "rks_tail", "srp_body", "msb_body", "rks_body" };
        static float[] World(BuildingMesh b) { var p = new float[b.N * 3]; for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); p[k * 3] = (float)x; p[k * 3 + 1] = (float)y; p[k * 3 + 2] = (float)z; } return p; }

        [Test]
        public void WhatIsAddedFitsTheBird()
        {
            foreach (var b in Birds())
            {
                var p = World(b); var rest = new List<int>(); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Fowl.Dress(b.Type, p, rest, pos, nor, col, tri), b.Type);
                int n = pos.Count / 3; Assert.AreEqual(pos.Count, nor.Count); Assert.AreEqual(pos.Count, col.Count); Assert.IsTrue(pos.Concat(nor).All(x => !double.IsNaN(x) && Math.Abs(x) < 3), b.Type); Assert.IsTrue(col.All(x => x >= 0 && x <= 1), b.Type); Assert.IsTrue(tri.All(k => k >= 0 && k < n), b.Type); Assert.Less(tri.Count / 3, 1700, b.Type);
                if (b.Type == "mcw_fold") p = World(Birds().First(q => q.Type == "mcw_body"));   // the macaw's folded wings are a model of their own and lie on its body
                // nothing floats far beside the model: a wing's tip and a tail go out behind it, nothing before, beside or below it
                for (int g = 0; g < 3; g++) { double lo = Enumerable.Range(0, p.Length / 3).Min(k => p[k * 3 + g]), hi = Enumerable.Range(0, p.Length / 3).Max(k => p[k * 3 + g]), a = Enumerable.Range(0, n).Min(k => pos[k * 3 + g]), c = Enumerable.Range(0, n).Max(k => pos[k * 3 + g]); Assert.Greater(a, lo - (g == 2 && !ALONG_X.Contains(b.Type) ? .10 : .02), b.Type + " " + g); Assert.Less(c, hi + (g == 1 ? .06 : .02), b.Type + " " + g); }
                // alike on both sides
                int side = ALONG_X.Contains(b.Type) ? 2 : 0; Assert.AreEqual(0, pos.Where((_, k) => k % 3 == side).Min() + pos.Where((_, k) => k % 3 == side).Max(), .012, b.Type);
                int off = 0; for (int t = 0; t < tri.Count; t += 3)
                {
                    int i = tri[t] * 3, j = tri[t + 1] * 3, q = tri[t + 2] * 3; double ux = pos[j] - pos[i], uy = pos[j + 1] - pos[i + 1], uz = pos[j + 2] - pos[i + 2], vx = pos[q] - pos[i], vy = pos[q + 1] - pos[i + 1], vz = pos[q + 2] - pos[i + 2], gx = uy * vz - uz * vy, gy = uz * vx - ux * vz, gz = ux * vy - uy * vx, dot = 0; foreach (int k in new[] { i, j, q }) dot += gx * nor[k] + gy * nor[k + 1] + gz * nor[k + 2]; if (dot < -1e-12) off++;
                }
                Assert.Less(off, tri.Count / 3 * .03, b.Type + " seen from outside");
            }
        }

        // step U771: the birds of the wood, and how many corners of theirs give way: boards for a tail, for wings, small boxes and balls for eyes
        static readonly Dictionary<string, int> Wood = new Dictionary<string, int> { ["swallow"] = 72, ["magpie"] = 108, ["jy_body"] = 180, ["crow"] = 108, ["ff_body"] = 108, ["cuckoo"] = 300, ["oriole"] = 216, ["blackbird"] = 36, ["sparrow"] = 72, ["nightingale"] = 36, ["lark"] = 36, ["mob_crow"] = 36, ["kry_crow"] = 36,
            // step U772: the water's edge and the warm lands
            ["wagtail"] = 5 * 36, ["kingfisher"] = 9 * 36, ["hoopoe"] = 72 + 6 * 36, ["trk_body"] = 36, ["lvb_body"] = 36, ["lrk_body"] = 240, ["klo_body"] = 72, ["wvr_bird"] = 36, ["tcn_body"] = 36, ["owl"] = 120, ["hpy_body"] = 480 + 3 * 36, ["woodpecker"] = 36, ["mcw_body"] = 7 * 36, ["mcw_fold"] = 4 * 36, ["hoopoe_crest"] = 10 * 36, ["rs_sl_body"] = 5 * 36, ["rs_pg_rook"] = 6 * 36,
            ["kestrel_tail"] = 72, ["wagtail_tail"] = 108, ["srp_tail"] = 108, ["msb_tail"] = 72, ["rks_tail"] = 108, ["srp_body"] = 72 + 60, ["msb_body"] = 0, ["rks_body"] = 72, ["ftn_body"] = 5 * 36, ["kite"] = 72, ["hk_body"] = 8 * 36, ["rs_egl_body"] = 4 * 36, ["swan_fly"] = 5 * 36, ["pelican"] = 4 * 36 };
        static readonly string[] UPRIGHT = { "tcn_body", "owl", "woodpecker" }, OWN_EYES = { "swan", "coot", "grebe", "blackbird", "sparrow", "nightingale", "owl", "trk_body", "lvb_body", "lrk_body", "klo_body", "wvr_bird", "tcn_body", "hpy_body", "mcw_fold", "hoopoe_crest", "kestrel_tail", "wagtail_tail", "srp_tail", "msb_tail", "rks_tail", "srp_body", "msb_body", "rks_body", "pelican" };

        [Test]
        public void ATailOfFeathersReplacesTheBoards()
        {
            foreach (var b in Birds())
            {
                var p = World(b); var rest = new List<int>(); var pos = new List<double>(); Fowl.Dress(b.Type, p, rest, pos, new List<double>(), new List<double>(), new List<int>()); int gone = b.N - rest.Count; if (Wood.TryGetValue(b.Type, out int boards)) { Assert.AreEqual(boards, gone, b.Type); Assert.AreEqual(rest.Count, rest.Distinct().Count()); int back = UPRIGHT.Contains(b.Type) ? 1 : ALONG_X.Contains(b.Type) ? 0 : 2; Assert.Less(Enumerable.Range(0, pos.Count / 3).Min(k => pos[k * 3 + back]), Enumerable.Range(0, b.N).Min(k => p[k * 3 + back]) + .02, b.Type + " has a tail as long as before"); continue; }
                Assert.AreEqual(b.Type == "hen" || b.Type == "duck" ? 36 : b.Type == "rooster" || b.Type == "ptb_black" || b.Type == "nh_hen" ? 108 : b.Type == "bat" || b.Type == "feeder_bird" ? 72 : b.Type == "goldfinch" ? 144 : b.Type == "tt_male" ? 2 * 36 + 2 * 36 + 120 + 240 : 0, gone, b.Type); Assert.AreEqual(rest.Count, rest.Distinct().Count());
                if (gone > 0 && !new[] { "bat", "feeder_bird", "goldfinch" }.Contains(b.Type)) Assert.Less(Enumerable.Range(0, pos.Count / 3).Min(k => pos[k * 3 + 2]), -.12, b.Type + " has a new tail");
            }
        }

        [Test]
        public void TheEyesLieOnTheHead()
        {
            var b = Birds().First(q => q.Type == "hen"); var pos = new List<double>(); var col = new List<double>(); Fowl.Dress(b.Type, World(b), new List<int>(), pos, new List<double>(), col, new List<int>());
            var eye = Enumerable.Range(0, pos.Count / 3).Where(k => col[k * 3] < .05 && col[k * 3 + 1] < .05).ToList(); Assert.Greater(eye.Count, 20); foreach (int k in eye) { double y = pos[k * 3 + 1] - .185, z = pos[k * 3 + 2] - .085, x = pos[k * 3]; Assert.AreEqual(.042, Math.Sqrt(x * x + y * y + z * z), .011); Assert.Greater(z, 0, "in front"); }
        }

        [Test]
        public void ATurkeysFanIsNineFeathers()
        {
            var b = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes).First(q => q.Type == "turkey_fan"); var p = World(b); var rest = new List<int>(); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>();
            Assert.IsTrue(Leaflets.Shape("turkey_fan", p, b.Col, rest, pos, nor, col, tri)); Assert.AreEqual(0, rest.Count); Assert.AreEqual(9 * 2 * 8 * 5, pos.Count / 3); for (int g = 0; g < 2; g++) { double lo = Enumerable.Range(0, b.N).Min(k => p[k * 3 + g]), a = Enumerable.Range(0, pos.Count / 3).Min(k => pos[k * 3 + g]); Assert.AreEqual(lo, a, .03); }
        }

        // step U771: the swallow's outer feathers are the longest, the magpie's the shortest
        [Test]
        public void ASwallowHasAForkAndAMagpieAWedge()
        {
            foreach (var type in new[] { "swallow", "magpie" })
            {
                var b = Birds().First(q => q.Type == type); var pos = new List<double>(); Fowl.Dress(type, World(b), new List<int>(), pos, new List<double>(), new List<double>(), new List<int>()); double End(double from, double to) => Enumerable.Range(0, pos.Count / 3).Where(k => Math.Abs(pos[k * 3]) >= from && Math.Abs(pos[k * 3]) < to).Min(k => pos[k * 3 + 2]);
                double middle = End(0, .006), beside = End(.022, .06); if (type == "swallow") Assert.Less(beside, middle - .02); else Assert.Greater(beside, middle + .02);
            }
        }

        // step U767: about forty more have eyes, small balls on both sides of the head that look out of it
        [Test]
        public void BeastsAndBirdsHaveEyes()
        {
            foreach (var b in Birds())
            {
                if (OWN_EYES.Contains(b.Type)) continue; var p = World(b); Assert.IsTrue(Fowl.Fits(b.Type, p), b.Type); var pos = new List<double>(); var col = new List<double>(); Fowl.Dress(b.Type, p, new List<int>(), pos, new List<double>(), col, new List<int>()); int side = ALONG_X.Contains(b.Type) ? 2 : 0;
                foreach (int s in new[] { 1, -1 })
                {
                    var glint = Enumerable.Range(0, pos.Count / 3).Where(k => col[k * 3] == .95 && col[k * 3 + 1] == .95 && col[k * 3 + 2] == .95 && s * pos[k * 3 + side] > 0).ToList(); Assert.AreEqual(20, glint.Count, b.Type);
                    // the glint lies outside of every ball and box of the model near it, or nobody would see it
                    double x = glint.Average(k => pos[k * 3]), y = glint.Average(k => pos[k * 3 + 1]), z = glint.Average(k => pos[k * 3 + 2]); Assert.Greater(s * (side == 0 ? x : z), .002, b.Type); double near = Enumerable.Range(0, p.Length / 3).Min(k => Math.Sqrt(Math.Pow(p[k * 3] - x, 2) + Math.Pow(p[k * 3 + 1] - y, 2) + Math.Pow(p[k * 3 + 2] - z, 2))); Assert.Less(near, .06, b.Type + ": on the head");
                }
            }
        }

        [Test]
        public void AThingOfTheSameNameStaysAsItIs()
        {
            foreach (var (file, type) in new[] { ("netmesh", "kite"), ("gorodkimesh", "bat") }) { var b = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/" + file).bytes).First(q => q.Type == type); Assert.IsFalse(Fowl.Fits(type, World(b)), type); }
        }

        [Test]
        public void ABatHasWingsWithFingers()
        {
            var b = Birds().First(q => q.Type == "bat"); var pos = new List<double>(); Fowl.Dress("bat", World(b), new List<int>(), pos, new List<double>(), new List<double>(), new List<int>());
            foreach (int s in new[] { 1, -1 }) { var far = Enumerable.Range(0, pos.Count / 3).Where(k => s * pos[k * 3] > .05).ToList(); Assert.Greater(far.Count, 40); Assert.AreEqual(.18, far.Max(k => s * pos[k * 3]), .01); double back = far.Min(k => pos[k * 3 + 2]); Assert.Less(back, -.03); }
        }
    }
}
