// Checks the stable's cart of step U95 against the prototype's crt (crtPlan70, crtBack70, gateLead70, crtSteps70,
// crtPivot70, crtFollow70, step70, the cart part of updateStable70 and info70): with the same random numbers it sets off
// through a gate, turns on the spot where the way turns sharply, drives to a building site, unloads, drives back into
// the yard and turns sideways by the barn, again and again, step by step as in the prototype (goldens from the
// prototype, with the paddock horse running alongside, as there); with no sites it takes hay to the market now and
// then; it stays home late in the evening, in heavy rain and when both gates are taken; and the panel says where it is.
using System;
using System.Collections.Generic;
using System.Globalization;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class CartTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk;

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
            folk = new Folk(land, lands, sites.Hall.I, sites.Hall.J, 7, works.Stock) { Sites = sites };
            sites.Folk = folk;
        }

        static readonly double[] SEQ = { .3, .7, .1, .9, .5, .2, .8, .4, .6, .01 };

        Stable Yard(Building other, out Func<int> drawn)
        {
            sites.List.Add(new Building { T = "stable", I = 16, J = 10, Done = true, Prog = 1 });
            if (other != null) sites.List.Add(other);
            sites.IndexBuildings();
            int qi = 0;
            var st = new Stable(land, lands, sites) { Rand = () => SEQ[qi++ % SEQ.Length], NearBy = (x, z, r) => true, CamDist = () => 30, ChronOnce = folk.ChronOnce, Wind = new Wind { A = 1, S = .5 } };
            drawn = () => qi;
            return st;
        }

        static string F(double v) => Math.Round(v, 5).ToString(CultureInfo.InvariantCulture);
        static string B(bool v) => v ? "1" : "0";
        // the probe's snapshot: st, next, kind, x, z, ax, az, a, k, q, pv, rv, hide, load, spin, trips, track, nrv, rvd, wait, think
        static string Snap(Cart c) => string.Join(",", new[] { c.St, c.Next, c.Kind, F(c.X), F(c.Z), F(c.Ax), F(c.Az), F(c.A), F(c.K), c.Q.Count.ToString(), B(c.Pv), B(c.Rv), B(c.Hide), B(c.Load),
                                                               F(c.Spin), c.Trips.ToString(), c.Tr.Count.ToString(), c.Nrv.ToString(), F(c.Rvd), F(c.Wait), F(c.Think) });

        // the words must match, the numbers to within 2e-4
        static void Near(string want, string got, string what)
        {
            var a = want.Split(','); var b = got.Split(',');
            Assert.AreEqual(a.Length, b.Length, what + ": " + got);
            for (int k = 0; k < a.Length; k++)
            {
                if (double.TryParse(a[k], NumberStyles.Float, CultureInfo.InvariantCulture, out double x) && double.TryParse(b[k], NumberStyles.Float, CultureInfo.InvariantCulture, out double y))
                    Assert.AreEqual(x, y, 2e-4, what + " #" + k + ": " + got);
                else Assert.AreEqual(a[k], b[k], what + " #" + k + ": " + got);
            }
        }

        [Test]
        public void ToTheBuildingSiteAndBack()
        {
            var st = Yard(new Building { T = "house", I = 12, J = 16, Lvl = 1 }, out var drawn);   // a building site
            var c = st.Cart;
            var p = Evening.Origin(land, 16, 10);
            CollectionAssert.AreEqual(new[] { land.Idx(17, 13), land.Idx(18, 13) }, c.Gates(sites.List.Find(b => b.T == "stable")));
            var gold = new Dictionary<int, string>
            {
                { 40, "go,site,site,18.21864,11.9666,17.47464,11.9666,1.5708,1,7,0,0,0,1,0,0,0,0,0,0,3" },
                { 41, "go,site,site,18.21446,12.02219,17.47881,11.91101,1.4208,1,7,1,0,0,1,0.27353,0,0,0,0,0,3" },
                { 54, "go,site,site,17.69353,12.30563,17.99974,11.62757,-0.42418,1,7,0,0,0,1,3.63791,0,0,0,0,0,3" },
                { 69, "go,site,site,17.30819,13.5683,17.57654,12.87438,-0.369,1,5,1,0,0,1,10.39824,0,0,0,0,0,3" },
                { 80, "go,site,site,16.5992,13.42762,17.3212,13.24802,-1.327,1,4,0,0,0,1,14.47007,0,5,0,0,0,3" },
                { 100, "go,site,site,15.55076,14.64677,15.89525,13.98733,-0.4814,1,2,0,0,0,1,22.82279,0,25,0,0,0,3" },
                { 115, "site,site,site,14.75,15.5,15.31832,15.01984,-0.86929,1,0,0,0,0,1,28.74394,1,39,0,0,10,3" },
                { 160, "site,site,site,14.75,15.5,15.31832,15.01984,-0.86929,1,0,0,0,0,0,28.74394,1,39,0,0,5.5,3" },
                { 216, "go,home,site,14.75,15.5,15.31832,15.01984,-0.86929,1,8,0,0,0,0,28.74394,1,39,0,0,-0.1,3" },
                { 217, "go,home,site,14.78907,15.53977,15.27925,14.98008,-0.71929,1,8,1,0,0,0,29.01747,1,0,0,0,-0.1,3" },
                { 229, "go,home,site,15.36237,15.43502,14.70595,15.08482,1.08071,1,8,0,0,0,0,32.29982,1,0,0,0,-0.1,3" },
                { 260, "go,home,site,16.60749,13.72556,16.12232,14.2896,2.43122,1,4,0,0,0,0,44.07319,1,21,0,0,-0.1,3" },
                { 292, "home,home,site,17.88105,11.58467,17.65535,12.29361,2.83337,1,0,0,0,0,0,56.69481,1,50,0,0,-0.1,6" },
                { 300, "home,home,site,18.18134,11.81243,17.50279,12.11756,1.99337,1,0,0,0,0,0,58.21821,1,50,0,0,-0.1,6" },
                { 320, "home,home,site,18.21676,11.96594,17.47276,11.96594,1.5708,1,0,0,0,0,0,58.98879,1,50,0,0,-0.1,4.4" },
                { 365, "go,site,site,18.21676,11.96594,17.47276,11.96594,1.5708,1,7,0,0,0,1,58.98879,1,0,0,0,-0.1,3" },
                { 440, "site,site,site,14.75,15.5,15.31832,15.01984,-0.86929,1,0,0,0,0,1,87.72872,2,39,0,0,13.5,3" },
                { 652, "home,home,site,17.88105,11.58467,17.65535,12.29361,2.83337,1,0,0,0,0,0,115.67959,2,50,0,0,-0.1,6" },
                { 1000, "home,home,site,18.18134,11.81243,17.50279,12.11756,1.99337,1,0,0,0,0,0,176.18777,3,50,0,0,-0.1,6" },
                { 1251, "go,home,site,14.75,15.5,15.31832,15.01984,-0.86929,1,8,0,0,0,0,205.69829,4,39,0,0,-0.1,3" },
                { 1327, "home,home,site,17.88105,11.58467,17.65535,12.29361,2.83337,1,0,0,0,0,0,233.64916,4,50,0,0,-0.1,6" },
                { 1400, "go,site,site,18.21676,11.96594,17.47276,11.96594,1.5708,1,7,0,0,0,1,235.94313,4,0,0,0,-0.1,3" },
            };
            // the cart where it is drawn, and the horse in the shafts (x, z)
            var rig = new Dictionary<int, string>
            {
                { 40, "17.49101,1.22,12.21556,18.23501,12.21556" }, { 80, "17.43261,1.2,13.44315,16.71061,13.62274" }, { 120, "15.32087,1.2,15.02555,14.75255,15.5057" },
                { 240, "14.87265,1.2,15.45028,15.267,14.81939" }, { 280, "17.31502,1.2,13.33182,17.733,12.71633" }, { 320, "17.48889,1.22,12.21482,18.23289,12.21482" },
                { 400, "17.94315,1.2,13.29385,17.23297,13.5156" },
            };
            string info = "";
            for (int s = 1; s <= 1400; s++)
            {
                var S = st.Update(.1);
                Assert.IsNotNull(S);
                if (gold.TryGetValue(s, out string g)) Near(g, Snap(c), "step " + s);
                if (rig.TryGetValue(s, out string r))
                {
                    c.Rig(p, sites.List.IndexOf(S) + 1, out double cx, out double cy, out double cz, out double pit, out double hx, out double hy, out double hz, out double sc);
                    Near(r, string.Join(",", F(cx), F(cy), F(cz), F(hx), F(hz)), "the rig at step " + s);
                }
                if (s == 100) info = sites.Info(S);
            }
            Assert.AreEqual(331, drawn(), "the random numbers drawn");
            Assert.IsTrue(folk.ChronKeys.Contains("cart70"));
            Assert.AreEqual(Construction.Kinds["stable"].Ok + ". Телега стоит у конюшни", info, "no CartInfo here: the panel's default");
            sites.CartInfo = c.Info;
            Assert.AreEqual(Construction.Kinds["stable"].Ok + ". Телега везёт брёвна и камень на стройку", sites.Info(sites.List.Find(b => b.T == "stable")));
        }

        [Test]
        public void HayToTheMarket()
        {
            var st = Yard(new Building { T = "market", I = 12, J = 16, Done = true, Prog = 1 }, out var drawn);
            var c = st.Cart;
            var gold = new Dictionary<int, string>
            {
                { 260, "home,,,18.21864,11.9666,17.47464,11.9666,1.5708,1,0,0,0,0,0,0,0,0,0,0,0,2" },
                { 280, "go,site,trip,18.21864,11.9666,17.47464,11.9666,1.5708,1,7,0,0,0,1,0,0,0,0,0,0,3" },
                { 281, "go,site,trip,18.21446,12.02219,17.47881,11.91101,1.4208,1,7,1,0,0,1,0.27353,0,0,0,0,0,3" },
                { 309, "go,site,trip,17.30819,13.5683,17.57654,12.87438,-0.369,1,5,1,0,0,1,10.39824,0,0,0,0,0,3" },
                { 355, "site,site,trip,14.75,15.5,15.31832,15.01984,-0.86929,1,0,0,0,0,1,28.74394,1,39,0,0,7.2,3" },
                { 400, "site,site,trip,14.75,15.5,15.31832,15.01984,-0.86929,1,0,0,0,0,0,28.74394,1,39,0,0,2.7,3" },
                { 428, "go,home,trip,14.75,15.5,15.31832,15.01984,-0.86929,1,8,0,0,0,0,28.74394,1,39,0,0,-0.1,3" },
                { 441, "go,home,trip,15.36237,15.43502,14.70595,15.08482,1.08071,1,8,0,0,0,0,32.29982,1,0,0,0,-0.1,3" },
                { 460, "go,home,trip,16.01668,14.61353,15.38888,15.01278,2.13724,1,6,0,0,0,0,38.95108,1,9,0,0,-0.1,3" },
                { 504, "home,home,trip,17.88105,11.58467,17.65535,12.29361,2.83337,1,0,0,0,0,0,56.69481,1,50,0,0,-0.1,6" },
                { 520, "home,home,trip,18.21676,11.96594,17.47276,11.96594,1.5708,1,0,0,0,0,0,58.98879,1,50,0,0,-0.1,5.6" },
                { 1100, "home,home,trip,18.21676,11.96594,17.47276,11.96594,1.5708,1,0,0,0,0,0,58.98879,1,50,0,0,-0.1,1.7" },
            };
            for (int s = 1; s <= 1100; s++)
            {
                st.Update(.1);
                if (gold.TryGetValue(s, out string g)) Near(g, Snap(c), "step " + s);
                if (s == 300) { Assert.IsTrue(c.Hay); Assert.AreEqual(". Телега везёт сено", c.Info(false)); }
                if (s == 360) Assert.AreEqual(". Телега отвозит сено", c.Info(false));
                if (s == 460) Assert.AreEqual(". Телега возвращается в конюшню", c.Info(false));
            }
            Assert.AreEqual(294, drawn(), "the random numbers drawn");
            Assert.IsFalse(folk.ChronKeys.Contains("cart70"), "only logs and stone to a site count");
            Assert.AreEqual(". Телега стоит у конюшни: выезд перед ней занят", c.Info(true));
        }

        [Test]
        public void HomeInTheEveningInTheRainAndWithTheGatesTaken()
        {
            var st = Yard(new Building { T = "house", I = 12, J = 16, Lvl = 1 }, out var drawn);
            var c = st.Cart;
            double eve = .8; bool rain = false;
            st.Eve = () => eve; st.Rain = () => rain;
            for (int s = 0; s < 300; s++) st.Update(.1);
            Assert.AreEqual("home", c.St, "late in the evening");
            eve = 0; rain = true;
            for (int s = 0; s < 300; s++) st.Update(.1);
            Assert.AreEqual("home", c.St, "in heavy rain");
            rain = false;
            land.Obj[land.Idx(17, 13)] = 10; land.Obj[land.Idx(18, 13)] = 10;
            for (int s = 0; s < 300; s++) st.Update(.1);
            Assert.AreEqual("home", c.St, "both gates taken");
            land.Obj[land.Idx(18, 13)] = 0;
            for (int s = 0; s < 50; s++) st.Update(.1);
            Assert.AreEqual("go", c.St, "off through the free gate");
            Assert.AreEqual(land.Idx(18, 13), c.Gate);
        }

        [Test]
        public void ItLosesItsWayAndComesHome()
        {
            var st = Yard(new Building { T = "house", I = 12, J = 16, Lvl = 1 }, out var drawn);
            var c = st.Cart;
            int s = 0;
            while (c.St != "go" && s++ < 1000) st.Update(.1);
            for (int k = 0; k < 30; k++) st.Update(.1);
            Assert.AreEqual("go", c.St);
            // a house put down right in front of it
            foreach (var q in c.Q) if (q.C >= 0) { sites.List.Add(new Building { T = "house", I = q.C % land.W, J = q.C / land.W, Lvl = 1 }); break; }
            sites.IndexBuildings();
            for (int k = 0; k < 400 && c.St != "lost"; k++) st.Update(.1);
            Assert.AreEqual("lost", c.St);
            int n = 0;
            while (c.St == "lost" && n++ < 20) st.Update(.1);
            Assert.AreEqual("home", c.St);
            Assert.LessOrEqual(n, 7, "it fades out in 2/3 s");
            Assert.AreEqual(8, c.Think, 1e-9);
            Assert.IsFalse(c.Load);
            Assert.IsNull(c.Tgt);
            // no stable: the cart is home and full size again
            sites.List.RemoveAll(b => b.T == "stable");
            sites.IndexBuildings();
            Assert.IsNull(st.Update(.1));
            Assert.AreEqual("home", c.St); Assert.AreEqual(1, c.K); Assert.AreEqual(0, c.Q.Count);
        }
    }
}
