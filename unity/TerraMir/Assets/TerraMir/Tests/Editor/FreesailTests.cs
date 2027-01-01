// Step U1258: free sailing with the own boat, and the sea chart. A boat that is steered, or left alone, stays on the water and goes on; by itself it comes to a place that is chosen on the chart; what is seen from it comes on the chart and
// stays there; the neighbours tell of each place once; they stand ashore afterwards; the picture of the chart shows what has been seen and nothing else.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class FreesailTests
    {
        static double Hyp(double x, double z) => Math.Sqrt(x * x + z * z);
        static Freesail Trip(SceneRig rig, int seed = 1258)
        {
            Assert.IsTrue(rig.sites.SuggestSpot("boats", out int i, out int j), "there is a place for the station"); var b = new Building { T = "boats", I = i, J = j, Done = true, Prog = 1, Lvl = 1, Rot = rig.sites.YardRot(i, j) }; rig.sites.List.Add(b); rig.sites.IndexBuildings(); var s = new Freesail(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(s, seed);
            foreach (var f in rig.folk.People) { f.State = "idle"; f.Path = null; f.CarryR = null; f.Wait = 1; } double a = Rowing.Rot0(b); Assert.IsTrue(s.Begin(b, b.I + 1 + 3.2 * Math.Sin(a), b.J + 1 + 3.2 * Math.Cos(a), new Ownboat()), "there is water for it"); return s;
        }
        static void Water(SceneRig rig, Freesail s) { double x = s.Me.Helm.X, z = s.Me.Helm.Z; Assert.IsTrue(rig.sites.Navigable(rig.land.Idx((int)Math.Floor(x), (int)Math.Floor(z))), "ashore at " + x.ToString("0.0") + "," + z.ToString("0.0")); }

        [Test]
        public void TheBoatmanKeepsItOffTheShore()
        {
            var rig = new SceneRig(); var s = Trip(rig); double t = 0, still = 0, worst = 0; int bumps = 0; while (t < 150) { t += .05; double x = s.Me.Helm.X, z = s.Me.Helm.Z; s.Steer(null, null); s.Update(.05, t); Water(rig, s); Assert.Less(Hyp(s.Me.Helm.X - x, s.Me.Helm.Z - z), .14, "no leap"); still = t > 4 && s.Me.Helm.V < .15 ? still + .05 : 0; worst = Math.Max(worst, still); if (s.Me.Helm.Bumped) bumps++; }
            TestContext.WriteLine("sailed {0:0.0}, bumped {1}, chart {2:0.00}, places {3} of {4}", s.Sailed, bumps, s.Share, s.Charted, s.Count); Assert.Less(worst, 4, "it goes on"); Assert.Greater(s.Sailed, 60); Assert.Less(bumps, 300, "it does not scrape along the shore");
        }

        [Test]
        public void ItSailsToAPlaceOfTheChart()
        {
            var rig = new SceneRig(); var s = Trip(rig); var heard = new List<string>(); s.Heard = heard.Add; var all = s.Spots.Where(p => Freesail.Charts(p)).ToList(); Assert.AreEqual(all.Count, all.Select(p => p.Key).Distinct().Count(), "one of every kind"); double x = s.Me.Helm.X, z = s.Me.Helm.Z, far = 0, tx = 0, tz = 0;
            for (int c = 0; c < rig.land.N; c += 7) { double a = c % rig.land.W + .5, b = c / rig.land.W + .5, d = Hyp(a - x, b - z); if (!rig.sites.Navigable(c) || d < far || d > 45) continue; if (s.Sails(a, b) && Hyp(s.Goal[0] - a, s.Goal[1] - b) < 3) { far = d; tx = a; tz = b; } } Assert.Greater(far, 8, "there is somewhere to go"); Assert.IsTrue(s.Sails(tx, tz)); var goal = s.Goal; double t = 0; while (s.Way != null && t < 200) { t += .05; s.Steer(null, null); s.Update(.05, t); Water(rig, s); }
            TestContext.WriteLine("{0:0.0} cells off in {1:0.0} s, sailed {2:0.0}", far, t, s.Sailed); Assert.IsNull(s.Way, "it has come there"); Assert.Less(Hyp(s.Me.Helm.X - goal[0], s.Me.Helm.Z - goal[1]), 1.8); CollectionAssert.Contains(heard, "there"); Assert.IsTrue(s.Halts); for (int k = 0; k < 120; k++) s.Update(.05, t += .05); Assert.Less(s.Me.Helm.V, .05, "it lies still"); s.Steer(s.Me.Bx + 2, s.Me.Bz); Assert.IsFalse(s.Halts, "a finger on the water sets it going again");
        }

        [Test]
        public void WhatIsSeenComesOnTheChart()
        {
            var rig = new SceneRig(); var s = Trip(rig); var heard = new List<string>(); s.Heard = heard.Add; double first = s.Share, last = first, t = 0; Assert.Greater(first, 0); var told = new List<string>(); while (t < 120) { t += .05; var was = s.Now; s.Steer(null, null); s.Update(.05, t); Assert.GreaterOrEqual(s.Share, last - 1e-12); last = s.Share; if (s.Now != null && s.Now != was) { told.Add(s.Now.Key + s.Now.Who); Assert.Less(Hyp(s.Now.X - s.Me.Helm.X, s.Now.Z - s.Me.Helm.Z), s.Now.Far + 1.5, s.Now.Key); Assert.IsFalse(string.IsNullOrEmpty(s.Now.Says)); if (s.Guests.Count > 0) Assert.IsNotNull(s.Teller); } }
            Assert.Greater(last, first); Assert.AreEqual(told.Count, told.Distinct().Count(), "each is told of once"); Assert.AreEqual(heard.Count(h => h == "place"), s.Found); Assert.AreEqual(s.Found, s.Charted); for (int c = 0; c < rig.land.N; c++) if (s.Chart.Has(c)) Assert.IsFalse(rig.lands.Hidden(c), "nothing is seen through the clouds");
            var kept = Seachart.From(s.Chart.Saved, rig.land.W, rig.land.H); Assert.AreEqual(s.Chart.Cells, kept.Cells); CollectionAssert.AreEqual(s.Chart.Places, kept.Places); for (int c = 0; c < rig.land.N; c++) Assert.AreEqual(s.Chart.Has(c), kept.Has(c)); foreach (string bad in new[] { null, "", "x;y;z", "70x170;!!;", rig.land.W + "x" + rig.land.H + ";AAAA;pier" }) Assert.AreEqual(0, Seachart.From(bad, rig.land.W, rig.land.H).Cells, bad); Assert.AreEqual(0, Seachart.From(s.Chart.Saved, rig.land.W + 1, rig.land.H).Cells, "another world");
            var guests = s.Guests.ToList(); Assert.IsNotEmpty(guests); foreach (var f in guests) { Assert.IsTrue(s.Holds(f)); Assert.Less(Hyp(f.X - s.Me.Bx, f.Z - s.Me.Bz), .6, "in the boat"); } s.End(); foreach (var f in guests) { Assert.IsFalse(s.Holds(f)); Assert.IsTrue(rig.folk.Walkable(rig.folk.CellOf(f)), "ashore"); Assert.AreEqual(0, f.SitY); } foreach (var p in s.Parts) Assert.AreEqual(0, p.N, p.Mesh);
        }

        // every water the boat gets to can be charted, and then the chart is full
        [Test]
        public void TheChartCanBeFilled()
        {
            var rig = new SceneRig(); var s = Trip(rig); var sea = new Seaway(rig.land, c => rig.sites.Navigable(c) && !rig.lands.Hidden(c) && rig.land.Obj[c] == 0 && !rig.land.Planked(c)); var cost = sea.From(rig.land.Idx((int)s.Me.Helm.X, (int)s.Me.Helm.Z), null, null); for (int c = 0; c < rig.land.N; c++) if (cost[c] < 1e8 && sea.Near[c] >= 2) { s.Me.Helm.X = c % rig.land.W + .5; s.Me.Helm.Z = c / rig.land.W + .5; s.Chart.Look(s.Me.Helm.X, s.Me.Helm.Z, Freesail.SEEN, rig.lands.Hidden); }
            foreach (var p in s.Spots) if (Freesail.Charts(p)) s.Chart.Enter(p.Key); var q = new Freesail(rig.land, rig.lands, rig.sites, rig.folk) { Chart = s.Chart }; rig.Wire(q, 3); s.End(); var b = rig.sites.List.Find(o => o.T == "boats"); double a = Rowing.Rot0(b); Assert.IsTrue(q.Begin(b, b.I + 1 + 3.2 * Math.Sin(a), b.J + 1 + 3.2 * Math.Cos(a), new Ownboat())); Assert.AreEqual(1, q.Share, 1e-9); Assert.AreEqual(q.Count, q.Charted);
        }

        // the camera stays behind the boat, or where the player has turned it, and not in the ground
        [Test]
        public void OneLooksOverTheStern()
        {
            var rig = new SceneRig(); var s = Trip(rig); var g = new float[8]; double t = 0; while (t < 60) { t += .05; s.Steer(null, null); s.Halts = t > 40; s.Update(.05, t); double about = t > 42 ? 2.5 : 0; s.Eye(.05, g, about); double c = Math.Cos(g[4]), ex = g[0] - g[3] * c * Math.Sin(g[5]), ey = g[1] + g[3] * Math.Sin(g[4]), ez = g[2] - g[3] * c * Math.Cos(g[5]); Assert.Less(Hyp(g[0] - s.Me.Bx, g[2] - s.Me.Bz), 1.4); if (ex > 1 && ez > 1 && ex < rig.land.W - 1 && ez < rig.land.H - 1) Assert.Greater(ey, rig.land.StandY(ex, ez) - .4, "not in the ground"); } Assert.AreEqual(2.5, Math.Abs(Helm.Wrap(g[5] - s.Me.Helm.Yaw)), .3, "turned by the finger");
        }

        [Test]
        public void ThePictureShowsWhatHasBeenSeen()
        {
            var rig = new SceneRig(); int W = rig.land.W, H = rig.land.H; var has = new bool[rig.land.N]; for (int c = 0; c < has.Length; c++) has[c] = c / W < H / 2; var art = new ChartArt().Take(rig.land, rig.lands); var img = art.Inked(has); var bare = new ChartArt().Take(rig.land, rig.lands).Inked(new bool[rig.land.N]); Assert.AreEqual(art.Across * art.Tall * 4, img.Length); int At(double x, double z) { ChartArt.On(W, H, x, z, out float u, out float v); return ((art.Tall - 1 - (int)(v * art.Tall)) * art.Across + (int)(u * art.Across)) * 4; }
            int drawn = 0, clean = 0, seen = 0, blank = 0; for (int j = 2; j < H - 2; j++) for (int i = 2; i < W - 2; i++) { if (Math.Abs(j - H / 2) < 3) continue; int p = At(i + .5, j + .5), d = Math.Abs(img[p] - bare[p]) + Math.Abs(img[p + 1] - bare[p + 1]) + Math.Abs(img[p + 2] - bare[p + 2]); if (j < H / 2) { seen++; if (d > 12) drawn++; } else { blank++; if (d == 0) clean++; } } Assert.Greater(drawn, seen * .85, "the northern half is drawn"); Assert.AreEqual(blank, clean, "the southern half is bare paper");
            ChartArt.On(W, H, 12.25, 40.5, out float a, out float b); ChartArt.Cell(W, H, a, b, out double x, out double z); Assert.AreEqual(12.25, x, .01); Assert.AreEqual(40.5, z, .01); ChartArt.On(W, H, 10, 5, out float a1, out _); ChartArt.On(W, H, 10, 25, out float a2, out _); Assert.Less(a1, a2, "north lies to the left"); Assert.That(art.RoseX, Is.InRange(40, art.Across - 40)); Assert.That(art.RoseY, Is.InRange(40, art.Tall - 40));
        }
    }
}
