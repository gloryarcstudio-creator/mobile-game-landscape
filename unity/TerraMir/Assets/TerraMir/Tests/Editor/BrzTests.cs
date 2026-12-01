// Checks «Брызгалки» of step U138 against the running prototype (summer at .45, the camera near but 40 away, so the
// prototype's giggle does not draw Math.random for its pitch; its Math.random a Lehmer generator from 5; frames of .05):
// kidBrz's refusals (the evening, rain, early and late in the summer), eight children going to splash: two to a cell, the
// second to the one splashing alone, four in all; brzSpot's places, in the water; then brzPose and updateSplash225 frame by
// frame: the first alone (flinging toward the water), the second coming at frame 60 (both turning to each other), the
// drops, the rings, the chronicle, the second going home at 400, the first too small to fling from 500 to 560.
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class BrzTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor; Kids kids; Building house;
        double eve, rainK, sp; long seed; int toasts;
        readonly List<double[]> rips = new List<double[]>();
        const double WL = 0.9328609163690599;   // water.position.y while the prototype was probed

        [SetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            land = LandShape.FromWorld(w);
            lands = Lands.FromWorld(w, land);
            works = new Earthworks(land, lands, new LandSurface(land));
            sites = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes))
                if (b.I >= 0) sites.AddStart(b.Type, b.I, b.J, b.Ruin);
            house = new Building { T = "house", I = 15, J = 13, Done = true, Prog = 1, Lvl = 2, Style = "cottage" };
            sites.List.Add(house); sites.IndexBuildings();
            folk = new Folk(land, lands, sites.Hall.I, sites.Hall.J, 7, works.Stock) { Sites = sites };
            sites.Folk = folk;
            decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, sites) { Unseat = folk.Unseat };
            folk.ShoreRot = decor.WaterRot; folk.LowShore = decor.LowShore;
            eve = 0; rainK = 0; sp = .45; seed = 5; toasts = 0; rips.Clear();
            kids = new Kids(folk, land, lands, sites) { Eve = () => eve, RainNow = () => false, Rain = over => rainK > over, PlayBrz = true, NearCam = c => true, SummerSp = () => sp, WaterY = t => WL, Ripple = (x, z) => rips.Add(new[] { x, z }), Rnd = Lehmer };
            kids.Toast += (msg, secs) => { if (msg == Kids.BRZ_TOAST) toasts++; };
        }

        double Lehmer() { seed = seed * 16807 % 2147483647; return (seed - 1) / 2147483646.0; }

        static readonly double[][] FROM = { new[] { 15.5, 15.2 }, new[] { 16.3, 15.6 }, new[] { 14.7, 15.4 }, new[] { 17.1, 15.3 }, new[] { 16.0, 14.8 }, new[] { 14.2, 14.9 }, new[] { 15.2, 16.1 }, new[] { 15.8, 16.4 } };

        Kids.Kid At(int k)
        {
            var h = kids.List[k]; h.B = house; h.Ok = true; h.X = FROM[k][0]; h.Z = FROM[k][1]; h.St = "home"; h.Grow = 1; h.Play = -1; h.Pk = 0; h.Path = null;
            return h;
        }

        [Test]
        public void SummerPhase()
        {
            var wt = new Weather();
            Assert.AreEqual(0, wt.SummerPhase(0), 1e-12, "summer begins");
            Assert.AreEqual(0.12499999999999996, wt.SummerPhase(100), 1e-12);
            Assert.AreEqual(0.45, wt.SummerPhase(360), 1e-12);
            Assert.AreEqual(0.875, wt.SummerPhase(700), 1e-12);
            Assert.AreEqual(.9, wt.SummerPhase(720), 1e-12, "its height");
            Assert.AreEqual(0.45, wt.SummerPhase(1440 + 360), 1e-9, "the next year");
            wt.On = false; Assert.AreEqual(0, wt.SummerPhase(360), "the weather off");
        }

        [Test]
        public void StartAndJoin()
        {
            var h0 = At(0);
            eve = .6; Assert.IsFalse(kids.Brz(h0), "too late in the day"); eve = .59;
            rainK = .21; Assert.IsFalse(kids.Brz(h0), "in the rain"); rainK = 0; eve = 0;
            sp = 0.12499999999999996; Assert.IsFalse(kids.Brz(h0), "early in the summer");
            sp = .875; Assert.IsFalse(kids.Brz(h0), "late in the summer"); sp = .45;
            for (int k = 0; k < 8; k++) At(k);
            kids.Now = 50;
            int[][] go = { new[] { 17, 17, 4 }, new[] { 17, 17, 3 }, new[] { 19, 16, 6 }, new[] { 19, 16, 3 } };
            for (int k = 0; k < 8; k++)
            {
                var h = kids.List[k]; string who = "child " + k;
                if (k >= 4) { Assert.IsFalse(kids.Brz(h), who + ": four at most"); Assert.AreEqual("home", h.St, who); Assert.AreEqual(-1, h.Play, who); Assert.AreEqual(0, h.Pk, who); continue; }
                Assert.IsTrue(kids.Brz(h), who);
                Assert.AreEqual("walk", h.St, who); Assert.AreEqual("play", h.Next, who); Assert.AreEqual(land.Idx(go[k][0], go[k][1]), h.Play, who);
                Assert.AreEqual(go[k][2], h.Path.Count, who); Assert.AreEqual(Kids.PK_BRZ, h.Pk, who); Assert.AreEqual(-1, h.Lc, who);
            }
            Assert.AreEqual(5L, seed, "no draws");
            int c = land.Idx(17, 17);
            double[][] spot = { new[] { 17.33, 18.14, 0.0, -1.0 }, new[] { 17.67, 18.14, 0.0, 1.0 } };
            for (int s = 0; s < 2; s++)
            {
                kids.BrzSpot(c, s, out double x, out double z, out double a, out double sd);
                Assert.AreEqual(spot[s][0], x, 1e-9, "x " + s); Assert.AreEqual(spot[s][1], z, 1e-9, "z " + s);
                Assert.AreEqual(spot[s][2], a, 1e-12, "to the water " + s); Assert.AreEqual(spot[s][3], sd, "side " + s);
                Assert.IsTrue(sites.WaterAt(land.Idx((int)x, (int)z)), "in the water " + s);
            }
        }

        // the prototype: children 0 and 1 (slots 0, 1, from 50 and 50.35) on 17,17, frames of .05, child 1 coming at frame 60,
        // going home at 400; child 0 at .4 of its size from 500 to 560; every twentieth, the 16th and the 71st: the frame, t,
        // flings, drops, rings, the chronicle, the generator's state, the drops' x, y, z and speeds summed; each child's x, z,
        // rot, tilt, lift (-1 none, -2 not posed), hop, the round flung last
        static readonly double[][] TRACE =
        {
            new[] { 15.0, 50.8, 1.0, 14.0, 1.0, 1.0, 1960118772.0, 240.2329845133095, 15.941158421808684, 254.41654155036156, 13.754855183127516, 17.33, 18.14, 0.0, -0.1, 0.8928609163690598, 0.0, 0.0, 16.3, 15.6, 0.0, 0.0, -2.0, -2.0, -1.0 },
            new[] { 19.0, 51.0, 1.0, 14.0, 1.0, 1.0, 1960118772.0, 240.2061991370985, 15.418042895922161, 256.4574134890845, 3.674855183127514, 17.33, 18.14, 0.0, -0.025925925925951235, 0.8928609163690598, 0.03464101615138946, 0.0, 16.3, 15.6, 0.0, 0.0, -2.0, -2.0, -1.0 },
            new[] { 39.0, 52.0, 1.0, 0.0, 4.0, 1.0, 1787857450.0, 0.0, 0.0, 0.0, 0.0, 17.33, 18.14, 0.0, 0.0, 0.8928609163690598, 0.0, 0.0, 16.3, 15.6, 0.0, 0.0, -2.0, -2.0, -1.0 },
            new[] { 59.0, 53.0, 2.0, 14.0, 5.0, 1.0, 445717097.0, 240.26328488747347, 14.484139466723008, 252.3558211644676, 24.225496579323742, 17.33, 18.14, 0.0, 0.37037037037074916, 0.8928609163690598, 0.0, 1.0, 16.3, 15.6, 0.0, 0.0, -2.0, -2.0, -1.0 },
            new[] { 70.0, 53.55, 2.0, 11.0, 6.0, 1.0, 1474290211.0, 188.46463056320025, 11.527088829408681, 202.56134067763568, -2.4458138813396024, 17.33, 18.14, 1.5707963267948966, 0.0, 0.8928609163690598, 0.01999999999992681, 1.0, 17.67, 18.14, -1.0853861301703782, -0.12135254915612961, 0.8928609163690598, 0.04854101966245185, -1.0 },
            new[] { 79.0, 54.0, 2.0, 0.0, 8.0, 1.0, 1592280214.0, 0.0, 0.0, 0.0, 0.0, 17.33, 18.14, 1.5707963267948966, 0.0, 0.8928609163690598, 0.0, 1.0, 17.67, 18.14, -1.5707963267948966, 0.013999999999876642, 0.8928609163690598, 0.0, -1.0 },
            new[] { 99.0, 55.0, 3.0, 14.0, 9.0, 1.0, 2144876595.0, 236.4974179579839, 15.455134645459282, 250.84831188394406, -23.1222124046212, 17.33, 18.14, 1.5707963267948966, 0.17599999999959098, 0.8928609163690598, 0.0, 1.0, 17.67, 18.14, -1.5707963267948966, -0.007407407407486666, 0.8928609163690598, 0.02000000000010352, 2.0 },
            new[] { 119.0, 56.0, 4.0, 6.0, 19.0, 1.0, 1143915944.0, 107.16283049041901, 6.00722650141862, 107.48225898282172, -0.570044010215071, 17.33, 18.14, 1.5707963267948966, 0.0, 0.8928609163690598, 0.034641016151306145, 2.0, 17.67, 18.14, -1.000162417018203, -0.14265847744417334, 0.8928609163690598, 0.05706339097766934, 2.0 },
            new[] { 139.0, 57.0, 5.0, 14.0, 21.0, 1.0, 317525174.0, 242.66383615981005, 15.01682532236095, 250.85040132384276, -2.869078836842071, 17.33, 18.14, 1.0853861301690466, -0.12135254915646247, 0.8928609163690598, 0.04854101966258499, 2.0, 17.67, 18.14, -1.5707963267948966, 0.23437500000122163, 0.8928609163690598, 0.0, 3.0 },
            new[] { 159.0, 58.0, 6.0, 14.0, 25.0, 1.0, 1684011391.0, 244.81990032589925, 15.853156351477667, 250.76251409189467, 17.134400318294595, 17.33, 18.14, 1.5707963267948966, -0.1, 0.8928609163690598, 0.0, 3.0, 17.67, 18.14, -1.5707963267948966, 0.0, 0.8928609163690598, 0.0, 3.0 },
            new[] { 179.0, 59.0, 6.0, 0.0, 27.0, 1.0, 2016822353.0, 0.0, 0.0, 0.0, 0.0, 17.33, 18.14, 1.5707963267948966, 0.0, 0.8928609163690598, 0.0, 3.0, 17.67, 18.14, -1.5707963267948966, 0.24999999999922995, 0.8928609163690598, 0.0, 3.0 },
            new[] { 199.0, 60.0, 7.0, 3.0, 29.0, 1.0, 1751069500.0, 50.41285040240205, 2.9095917739344634, 53.47295408836858, -6.6671800370634955, 17.33, 18.14, 1.5707963267948966, 0.4479999999994546, 0.8928609163690598, 0.0, 3.0, 17.67, 18.14, -1.5707963267948966, 0.0, 0.8928609163690598, 0.04, 4.0 },
            new[] { 219.0, 61.0, 8.0, 0.0, 33.0, 1.0, 2021595975.0, 0.0, 0.0, 0.0, 0.0, 17.33, 18.14, 1.5707963267948966, 0.0, 0.8928609163690598, 2.618092681652021e-13, 4.0, 17.67, 18.14, -1.2181251754175, -0.08816778784434916, 0.8928609163690598, 0.03526711513773966, 4.0 },
            new[] { 239.0, 62.0, 9.0, 14.0, 34.0, 1.0, 1815848359.0, 239.81611870656417, 16.143202068166445, 250.9023622446794, -12.40095890095977, 17.33, 18.14, 1.5707963267948966, 0.0, 0.8928609163690598, 0.0, 4.0, 17.67, 18.14, -1.5707963267948966, -0.09259259259278256, 0.8928609163690598, 0.019999999999751928, 5.0 },
            new[] { 259.0, 63.0, 10.0, 14.0, 41.0, 1.0, 1366095488.0, 247.67320087845584, 15.294694782394776, 250.8416125401861, 7.5145278029751985, 17.33, 18.14, 1.5707963267948966, -0.02592592592625419, 0.8928609163690598, 0.03464101615153223, 5.0, 17.67, 18.14, -1.5707963267948966, 0.0, 0.8928609163690598, 0.0, 5.0 },
            new[] { 279.0, 64.0, 10.0, 0.0, 45.0, 1.0, 434226308.0, 0.0, 0.0, 0.0, 0.0, 17.33, 18.14, 1.0853861301716907, -0.12135254915580145, 0.8928609163690598, 0.04854101966232058, 5.0, 17.67, 18.14, -1.5707963267948966, 0.4859999999995694, 0.8928609163690598, 0.0, 5.0 },
            new[] { 299.0, 65.0, 12.0, 14.0, 49.0, 1.0, 240572270.0, 241.94994604687366, 14.441951791115441, 250.8799615923808, 27.59777481343924, 17.33, 18.14, 1.5707963267948966, 0.370370370372264, 0.8928609163690598, 0.0, 6.0, 17.67, 18.14, -1.5707963267948966, 0.0, 0.8928609163690598, 0.0, 6.0 },
            new[] { 319.0, 66.0, 12.0, 0.0, 51.0, 1.0, 232534463.0, 0.0, 0.0, 0.0, 0.0, 17.33, 18.14, 1.5707963267948966, 0.0, 0.8928609163690598, 0.0, 6.0, 17.67, 18.14, -1.5707963267948966, 0.013999999999508059, 0.8928609163690598, 0.0, 6.0 },
            new[] { 339.0, 67.0, 13.0, 14.0, 52.0, 1.0, 376448595.0, 236.85863598194172, 15.384041693757707, 250.8591241702616, -22.520337687473948, 17.33, 18.14, 1.5707963267948966, 0.17599999999860935, 0.8928609163690598, 0.0, 6.0, 17.67, 18.14, -1.5707963267948966, -0.00740740740767627, 0.8928609163690598, 0.020000000000351115, 7.0 },
            new[] { 359.0, 68.0, 14.0, 7.0, 57.0, 1.0, 693739207.0, 125.13810718716825, 6.957022826814535, 125.39630380053953, -0.5670023543487162, 17.33, 18.14, 1.5707963267948966, 0.0, 0.8928609163690598, 0.03464101615116336, 7.0, 17.67, 18.14, -1.0001624170189984, -0.14265847744397456, 0.8928609163690598, 0.05706339097758983, 7.0 },
            new[] { 379.0, 69.0, 15.0, 14.0, 59.0, 1.0, 180349546.0, 242.573085149971, 14.949962820063224, 250.91038208325622, -3.8454063640749454, 17.33, 18.14, 1.085386130167536, -0.12135254915684011, 0.8928609163690598, 0.048541019662736044, 7.0, 17.67, 18.14, -1.5707963267948966, 0.234375000003312, 0.8928609163690598, 0.0, 8.0 },
            new[] { 399.0, 70.0, 16.0, 14.0, 62.0, 1.0, 1424334.0, 245.03187386165044, 16.014174966546786, 250.85991215378323, 19.015961169130104, 17.33, 18.14, 1.5707963267948966, -0.1, 0.8928609163690598, 0.0, 8.0, 17.67, 18.14, -1.5707963267948966, 0.0, 0.8928609163690598, 0.0, 8.0 },
            new[] { 419.0, 71.0, 16.0, 0.0, 69.0, 1.0, 499238454.0, 0.0, 0.0, 0.0, 0.0, 17.33, 18.14, 0.0, 0.0, 0.8928609163690598, 0.0, 8.0, 17.67, 18.14, -1.5707963267948966, 0.0, -2.0, -2.0, 8.0 },
            new[] { 439.0, 72.0, 16.0, 0.0, 69.0, 1.0, 499238454.0, 0.0, 0.0, 0.0, 0.0, 17.33, 18.14, 0.0, 0.44799999999880025, 0.8928609163690598, 0.0, 8.0, 17.67, 18.14, -1.5707963267948966, 0.0, -2.0, -2.0, 8.0 },
            new[] { 459.0, 73.0, 17.0, 0.0, 74.0, 1.0, 677087801.0, 0.0, 0.0, 0.0, 0.0, 17.33, 18.14, 0.0, 0.0, 0.8928609163690598, 5.473408665303984e-13, 9.0, 17.67, 18.14, -1.5707963267948966, 0.0, -2.0, -2.0, 8.0 },
            new[] { 479.0, 74.0, 17.0, 0.0, 74.0, 1.0, 677087801.0, 0.0, 0.0, 0.0, 0.0, 17.33, 18.14, 0.0, 0.0, 0.8928609163690598, 0.0, 9.0, 17.67, 18.14, -1.5707963267948966, 0.0, -2.0, -2.0, 8.0 },
            new[] { 499.0, 75.0, 18.0, 14.0, 75.0, 1.0, 1427306908.0, 240.2845238440208, 15.515841245470103, 256.47989765879674, 4.116204574643723, 17.33, 18.14, 0.0, -0.02592592592655716, 0.8928609163690598, 0.034641016151675, 10.0, 17.67, 18.14, -1.5707963267948966, 0.0, -2.0, -2.0, 8.0 },
            new[] { 519.0, 76.0, 18.0, 0.0, 79.0, 1.0, 386515372.0, 0.0, 0.0, 0.0, 0.0, 17.33, 18.14, 0.0, 0.0, 0.8928609163690598, 0.0, 10.0, 17.67, 18.14, -1.5707963267948966, 0.0, -2.0, -2.0, 8.0 },
            new[] { 539.0, 77.0, 18.0, 0.0, 79.0, 1.0, 386515372.0, 0.0, 0.0, 0.0, 0.0, 17.33, 18.14, 0.0, 0.37037037037377885, 0.8928609163690598, 0.0, 10.0, 17.67, 18.14, -1.5707963267948966, 0.0, -2.0, -2.0, 8.0 },
            new[] { 559.0, 78.0, 18.0, 0.0, 79.0, 1.0, 386515372.0, 0.0, 0.0, 0.0, 0.0, 17.33, 18.14, 0.0, 0.0, 0.8928609163690598, 0.0, 10.0, 17.67, 18.14, -1.5707963267948966, 0.0, -2.0, -2.0, 8.0 },
            new[] { 579.0, 79.0, 18.0, 0.0, 79.0, 1.0, 386515372.0, 0.0, 0.0, 0.0, 0.0, 17.33, 18.14, 0.0, 0.17599999999762775, 0.8928609163690598, 0.0, 10.0, 17.67, 18.14, -1.5707963267948966, 0.0, -2.0, -2.0, 8.0 },
            new[] { 599.0, 80.0, 19.0, 5.0, 83.0, 1.0, 444250314.0, 86.00047210334841, 5.195433480015032, 92.15118766209027, -1.2901701112238364, 17.33, 18.14, 0.0, 0.0, 0.8928609163690598, 0.034641016151020596, 12.0, 17.67, 18.14, -1.5707963267948966, 0.0, -2.0, -2.0, 8.0 },
        };

        // the first rings: where the first fling went in and where its first drops fell back
        static readonly double[][] RIPS = { new[] { 17.33, 18.22 }, new[] { 17.31222683510206, 18.52235470029592 }, new[] { 17.337212918477277, 18.529108796378445 }, new[] { 17.009744641047718, 18.590205005267798 } };

        [Test]
        public void TheRounds()
        {
            kids.Now = 50;
            int c = land.Idx(17, 17);
            var G = new List<Kids.Kid>();
            for (int k = 0; k < 2; k++)
            {
                var o = At(k); o.Play = c; o.Pk = Kids.PK_BRZ; o.Slot = k; o.St = k < 1 ? "play" : "walk"; o.Next = "play"; o.T0 = 50 + k * .35; o.Tilt = 0; o.Rot = 0; o.Path = new List<int>(); o.Pt = 10; o.Ph = k * 1.7 + .3; o.Lc = -1; o.Grow = 1;
                G.Add(o);
            }
            double t = 50; int e = 0;
            var lift = new double[2]; var hop = new double[2];
            for (int q = 0; q < 600; q++)
            {
                t += .05;
                if (q == 60) G[1].St = "play";
                if (q == 400) G[1].St = "home";
                if (q == 500) G[0].Grow = .4;
                if (q == 560) G[0].Grow = 1;
                for (int k = 0; k < 2; k++)
                {
                    if (G[k].St != "play") { lift[k] = -2; hop[k] = -2; continue; }
                    G[k].Tilt = 0; kids.Pose(G[k], t, out lift[k], out hop[k]);
                    if (double.IsNaN(lift[k])) lift[k] = -1;
                }
                kids.UpdateBrz(.05, t);
                if (q % 20 != 19 && q != 15 && q != 70) continue;
                var p = TRACE[e++]; string at = " at " + p[1];
                Assert.AreEqual((int)p[0], q);
                Assert.AreEqual((int)p[2], kids.BrzN, "flings" + at);
                Assert.AreEqual((int)p[3], kids.BrzDr.Count, "drops" + at);
                Assert.AreEqual((int)p[4], rips.Count, "rings" + at);
                Assert.AreEqual(p[5] == 1, folk.ChronKeys.Contains(Kids.BRZ_CHRON), "chronicle" + at);
                Assert.AreEqual((long)p[6], seed, "generator" + at);
                double sx = 0, sy = 0, sz = 0, sv = 0;
                foreach (var d in kids.BrzDr) { sx += d.X; sy += d.Y; sz += d.Z; sv += d.Vx + d.Vy + d.Vz; }
                Assert.AreEqual(p[7], sx, 1e-9, "drops x" + at); Assert.AreEqual(p[8], sy, 1e-9, "drops y" + at);
                Assert.AreEqual(p[9], sz, 1e-9, "drops z" + at); Assert.AreEqual(p[10], sv, 1e-9, "drops' speed" + at);
                for (int k = 0; k < 2; k++)
                {
                    int b = 11 + k * 7; string who = "child " + k + at; var h = G[k];
                    Assert.AreEqual(p[b], h.X, 1e-9, "x " + who); Assert.AreEqual(p[b + 1], h.Z, 1e-9, "z " + who);
                    Assert.AreEqual(p[b + 2], h.Rot, 1e-9, "rot " + who); Assert.AreEqual(p[b + 3], h.Tilt, 1e-9, "tilt " + who);
                    Assert.AreEqual(p[b + 4], lift[k], 1e-9, "lift " + who); Assert.AreEqual(p[b + 5], hop[k], 1e-9, "hop " + who);
                    Assert.AreEqual(p[b + 6], h.Lc, "round " + who);
                }
            }
            Assert.AreEqual(TRACE.Length, e); Assert.AreEqual(1, toasts);
            for (int k = 0; k < RIPS.Length; k++) { Assert.AreEqual(RIPS[k][0], rips[k][0], 1e-9, "ring x " + k); Assert.AreEqual(RIPS[k][1], rips[k][1], 1e-9, "ring z " + k); }
        }
    }
}
