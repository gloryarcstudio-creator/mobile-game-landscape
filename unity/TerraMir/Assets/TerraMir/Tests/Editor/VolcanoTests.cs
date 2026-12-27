using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U972: the volcano of the Warm land
    public class VolcanoTests
    {
        LandShape land; Lands lands; Construction town; Folk folk; double eve, cx, cz, dist; bool breath;

        [SetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); land = LandShape.FromWorld(w); land.ArtRevision = 455; lands = Lands.FromWorld(w, land); lands.Open[7] = true; var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works);
            foreach (var q in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (q.I >= 0) town.AddStart(q.Type, q.I, q.J, q.Ruin); town.IndexBuildings(); folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town };
            eve = 0; cx = Volcano.X0; cz = Volcano.Z0; dist = 30; breath = false;
        }
        Volcano Hill(IReadOnlyList<double[]> way = null) => new Volcano(land, lands, town, folk) { Eve = () => eve, CamX = () => cx, CamZ = () => cz, CamDist = () => dist, WindS = () => 1, Breathes = () => breath, Brook = () => way };
        FieryBrook Brook() { var b = new FieryBrook(land, lands) { Front = true, CamX = () => cx, CamZ = () => cz, CamDist = () => dist }; b.Path(); return b; }
        static double Far(double x, double z) => TerraMath.JsHypot(x - Volcano.X0, z - Volcano.Z0);

        [Test]
        public void ItIsInTheCampaignOnly()
        {
            Assert.IsTrue(Volcano.On(land)); Assert.AreEqual(1, Volcano.Ash(land, Volcano.X0, Volcano.Z0)); Assert.AreEqual(0, Volcano.Ash(land, Volcano.X0 + Volcano.FOOT, Volcano.Z0)); double was = 1; for (double r = 0; r < 10; r += .2) { double a = Volcano.Ash(land, Volcano.X0, Volcano.Z0 + r); Assert.LessOrEqual(a, was); was = a; }
            var page = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text)); Assert.IsFalse(Volcano.On(page)); Assert.AreEqual(0, Volcano.Ash(page, Volcano.X0, Volcano.Z0));
        }

        [Test]
        public void TheLakeLiesInTheCrater()
        {
            double y = Volcano.Level(land); Assert.Greater(y, land.SampleY(Volcano.X0, Volcano.Z0) + .3); for (int k = 0; k < 32; k++) { double a = k * Math.PI / 16; Assert.Greater(land.SampleY(Volcano.X0 + Math.Cos(a) * Volcano.LAKE, Volcano.Z0 + Math.Sin(a) * Volcano.LAKE), y, "the walls stand round it"); }
            for (int c = 0; c < land.N; c++) if (Far(c % land.W + .5, c / land.W + .5) < 5) land.CurY[c] = (float)LandShape.LevelY(land.Heights[c] = Far(c % land.W + .5, c / land.W + .5) < 1 ? 7 : 5); Assert.IsNaN(Volcano.Level(land), "nothing holds it on a hill"); var hill = Hill(); for (int k = 0; k < 40; k++) hill.Update(.1, k * .1); Assert.IsNaN(hill.Top); Assert.IsEmpty(hill.Drops); Assert.IsEmpty(hill.Embers);
        }

        [Test]
        public void WhatItThrowsFallsBackIntoTheCrater()
        {
            var hill = Hill(); double top = 0, most = 0, far = 0; for (int k = 0; k < 2400; k++)
            {
                breath = k % 600 >= 580; hill.Update(.05, k * .05); Assert.LessOrEqual(hill.Drops.Count, Volcano.DROPS); Assert.LessOrEqual(hill.Embers.Count, Volcano.EMBERS); Assert.AreEqual(hill.Drops.Count, hill.Globs.N); most = Math.Max(most, hill.Drops.Count);
                foreach (var d in hill.Drops) { top = Math.Max(top, d.Y - hill.Top); far = Math.Max(far, TerraMath.JsHypot(d.X, d.Z)); }
            }
            Assert.AreEqual(4, hill.Sheaves); Assert.Greater(hill.Spurts, 5); Assert.Greater(most, 15); Assert.That(top, Is.InRange(.9, 1.6)); Assert.Less(far, 2.4, "nothing flies over the rim"); Assert.AreEqual(1, hill.Fade);
            hill.Reduced = true; hill.Update(.05, 200); int n = hill.Embers.Count; for (int k = 0; k < 100; k++) hill.Update(.05, 200 + k * .05); Assert.IsEmpty(hill.Drops); Assert.LessOrEqual(hill.Embers.Count, n);
        }

        [Test]
        public void ItLightsTheSlopesInTheEvening()
        {
            var way = Brook().Pts; var hill = Hill(way); for (int k = 0; k < 40; k++) hill.Update(.1, k * .1); Assert.IsFalse(hill.Lights.Any(l => l.On), "not by day"); eve = 1; hill.Update(.1, 5); Assert.AreEqual(5, hill.Lights.Count(l => l.On)); Assert.IsTrue(hill.Lights.All(l => l.Far > 0 && l.Power > .3 && !l.Walks));
            cx = 10; cz = 10; for (int k = 0; k < 40; k++) hill.Update(.1, 6 + k * .1); Assert.AreEqual(0, hill.Fade); Assert.IsFalse(hill.Lights.Any(l => l.On)); Assert.AreEqual(0, hill.Globs.N); lands.Open[7] = false; cx = Volcano.X0; cz = Volcano.Z0; hill.Update(.1, 11); Assert.AreEqual(0, hill.Fade, "under the clouds");
        }

        [Test]
        public void TheBrookRunsOnTheSideThePlayerSees()
        {
            var b = Brook(); Assert.Greater(b.Pts.Count, 20); double[] first = b.Pts[0], last = b.Pts[b.Pts.Count - 1]; Assert.Less(Far(first[0], first[1]), 3, "it comes over the rim"); Assert.Greater(last[1], Volcano.Z0 + 2, "to the south"); Assert.Greater(Far(last[0], last[1]), 6); Assert.Less(land.SampleY(last[0], last[1]), land.SampleY(first[0], first[1]) - 2);
            Assert.IsNotNull(land.Lava); Assert.IsTrue(land.Lava.Wet(Volcano.X0, Volcano.Z0)); foreach (var q in b.Pts) { Assert.IsTrue(land.Lava.Wet(q[0], q[1])); int c = land.Idx((int)q[0], (int)q[1]); Assert.IsTrue(land.Burns(c) && land.Thorny(c), "nobody goes there"); } Assert.AreEqual(1, land.Lava.Deep(first[0], first[1]), 1e-9); Assert.AreEqual(0, land.Lava.Deep(10, 10));
            // a house in its way stops it, and when the house is gone it runs on
            var mid = b.Pts[b.Pts.Count / 2]; int at = land.Idx((int)mid[0], (int)mid[1]), was = b.Pts.Count, paths = b.Paths; land.Bld[at] = 7; b.Update(5, 0); Assert.AreEqual(paths + 1, b.Paths); Assert.IsFalse(b.Pts.Any(q => land.Idx((int)q[0], (int)q[1]) == at)); land.Bld[at] = 0; b.Update(5, 5); b.Update(5, 10); Assert.AreEqual(was, b.Pts.Count);
        }

        [Test]
        public void NothingGrowsInTheLavaNorRoundTheCrater()
        {
            land.Turf = new Turf(land).Green; land.Under = new Undergrowth(land); Brook(); var lawn = new Lawn(land, land.Turf, c => false) { Bare = new Strewn(land, land.Turf, c => false), Under = land.Under }; var one = new List<Lawn.Sprig>(); int stones = 0, plants = 0; for (int k = 0; k < lawn.Wide * lawn.Deep; k++)
            {
                lawn.Fill(k, one); foreach (var s in one)
                {
                    TerraMath.Unwarp(s.X, s.Z, out double x, out double z); double far = Far(x, z); if (s.Ash > 0) { Assert.AreEqual(Strewn.PEBBLES, s.Kind); Assert.Less(far, Volcano.FOOT + 1); stones++; } if (far > 8) continue; Assert.IsFalse(land.Lava.Wet(x, z)); if (s.Kind == Strewn.PEBBLES) continue;
                    plants++; Assert.Greater(far, Volcano.BLEAK - .8);
                }
            }
            Assert.Greater(stones, 8); Assert.Greater(plants, 8);
        }

        [Test]
        public void ItIsDarkOnTheMapWithFireInTheMiddle()
        {
            for (int k = 0; k < lands.Open.Length; k++) lands.Open[k] = true; Brook(); var img = ArchipelagoMap.Paint(land, lands); (int r, int g, int b) At(double x, double z) { int q = ((land.H * ArchipelagoMap.S - 1 - (int)(z * ArchipelagoMap.S)) * land.W * ArchipelagoMap.S + (int)(x * ArchipelagoMap.S)) * 4; return (img[q], img[q + 1], img[q + 2]); }
            var fire = At(Volcano.X0, Volcano.Z0); Assert.Greater(fire.r, 200); Assert.Less(fire.b, 110); var ash = At(Volcano.X0 + 1, Volcano.Z0 - 3.2); Assert.Less(ash.r, 150); Assert.Less(ash.r - ash.b, 40, "grey, not sand"); var sand = At(33.5, 115.5); Assert.Greater(sand.r, 190);
        }

        [Test]
        public void TheSmokeRisesFromTheLakeAndGlows()
        {
            double lake = Volcano.Level(land); SmokingHill Hill2(bool lava) { var h = new SmokingHill(land, lands) { Eve = () => eve, CamX = () => cx, CamZ = () => cz, CamDist = () => dist }; if (lava) h.Lake = () => lake; for (int k = 0; k < 100; k++) h.Update(.1, k * .1); return h; }
            eve = 1; var with = Hill2(true); var without = Hill2(false); Assert.AreEqual(lake + .22, with.Foot, 1e-9); Assert.Less(without.Foot, with.Foot); Assert.AreEqual(with.NPuff, without.NPuff); int young = 0; for (int k = 1; k < with.NPuff; k++) if (with.Part[k] < with.Part[young]) young = k;
            Assert.Greater(with.Col[young][0] - with.Col[young][2], .3, "lit from below"); Assert.Less(without.Col[young][0] - without.Col[young][2], .05); eve = 0; var day = Hill2(true); Assert.Less(day.Col[0][0] - day.Col[0][2], .05);
        }

        [Test]
        public void TheLakesDiscAndTheGlobAreSound()
        {
            var pos = new List<double>(); var uv = new List<double>(); var tri = new List<int>(); LavaBed.Pool(1, 2, 3, Volcano.LAKE, pos, uv, tri); int n = pos.Count / 3; Assert.AreEqual(n * 2, uv.Count); double area = 0; for (int k = 0; k < tri.Count; k += 3)
            {
                int a = tri[k] * 3, b = tri[k + 1] * 3, c = tri[k + 2] * 3; double up = (pos[b + 2] - pos[a + 2]) * (pos[c] - pos[a]) - (pos[b] - pos[a]) * (pos[c + 2] - pos[a + 2]); Assert.Greater(up, 0, "it looks up"); area += up / 2;
            }
            Assert.AreEqual(Math.PI * Volcano.LAKE * Volcano.LAKE, area, .1); for (int k = 0; k < n; k++) { Assert.AreEqual(2, pos[k * 3 + 1]); Assert.AreEqual(pos[k * 3] - 1, uv[k * 2], 1e-9); }
            var p = new List<double>(); var m = new List<double>(); var col = new List<double>(); var t = new List<int>(); Assert.IsTrue(Herds.Shape("own_vlk_drop", p, m, col, t)); for (int k = 0; k < p.Count; k += 3) Assert.AreEqual(.5, Math.Sqrt(p[k] * p[k] + p[k + 1] * p[k + 1] + p[k + 2] * p[k + 2]), 1e-6);
            for (int k = 0; k < t.Count; k += 3) { double[] V(int q) => new[] { p[q * 3], p[q * 3 + 1], p[q * 3 + 2] }; double[] a = V(t[k]), b = V(t[k + 1]), c = V(t[k + 2]); double nx = (b[1] - a[1]) * (c[2] - a[2]) - (b[2] - a[2]) * (c[1] - a[1]), ny = (b[2] - a[2]) * (c[0] - a[0]) - (b[0] - a[0]) * (c[2] - a[2]), nz = (b[0] - a[0]) * (c[1] - a[1]) - (b[1] - a[1]) * (c[0] - a[0]); Assert.Greater(nx * a[0] + ny * a[1] + nz * a[2], 0, "its faces look out"); }
        }
    }
}
