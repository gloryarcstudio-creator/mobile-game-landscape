// Checks the stable of step U94 against the prototype's B.stable, lockReason, placeCheck, finishBuilding, the builders'
// step (a quarter faster with the stable), info70 and its paddock horse (pdk in updateStable70, hrlPose, hrlPut and
// updateHrl334): the open South land, a farm and 16 residents first; every 4×4 place in the start world where the
// prototype allows it (golden); a festival and a toast when it opens; the panel line; and the horse grazing, wandering
// and rolling with its dust, step by step as in the prototype with the same random numbers (goldens from the prototype).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class StableTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor;
        readonly List<string> toasts = new List<string>();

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
            decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, sites);
            works.Stock.Wood = 60; works.Stock.Planks = 60; works.Stock.Stone = 60;
            toasts.Clear();
            sites.Toast += (m, bad) => toasts.Add(m);
        }

        // placeCheck(i, j, 'stable') === '' in the prototype's start world: the inn's places but 10,17
        const string PLACES = "3,2 4,2 5,2 6,2 2,3 3,3 4,3 5,3 6,3 2,4 3,4 4,4 5,4 2,5 3,5 4,5 2,6 3,6 16,10 17,10 18,10 19,10 16,11 17,11 18,11 19,11 15,12 16,12 17,12 18,12 15,13 16,13 17,13 18,13 15,14 9,15 2,16 9,16 10,16 11,16 2,17 9,17 2,18 3,18 8,18 2,19 3,19 4,19 5,19 6,19 7,19 8,19 2,20 3,20 4,20 5,20 6,20 7,20 8,20 2,21 3,21 4,21 5,21 6,21 7,21 8,21 2,22 3,22 4,22 5,22 6,22 7,22 8,22 2,23 3,23 4,23 5,23 6,23 7,23 8,23 2,24 3,24 4,24 5,24 6,24 7,24 8,24 9,24 10,24 11,24 12,24 13,24 14,24 15,24 3,25 4,25 5,25 6,25 7,25 8,25 9,25 10,25 11,25 12,25 13,25 14,25 15,25";
        const string GATE = "Перед конюшней нужна свободная ровная земля, чтобы выезжала телега";
        const string LOCK = "Нужны открытая Южная земля, где пасутся лошади, ферма и 16 жителей";

        void Unlock()
        {
            folk.Spawn(16);
            lands.Open[1] = true;
            sites.List.Add(new Building { T = "farm", I = 30, J = 30, Done = true, Prog = 1 });     // out of the way under the clouds
        }

        [Test]
        public void TheLock()
        {
            var d = Construction.Kinds["stable"];
            Assert.AreEqual("Конюшня", d.Name); Assert.AreEqual(20, d.Wood); Assert.AreEqual(12, d.Planks); Assert.AreEqual(6, d.Stone); Assert.AreEqual(12, d.Time);
            Assert.IsTrue(d.One); Assert.IsTrue(Construction.Big("stable")); Assert.AreEqual(0, d.Max);
            Assert.AreEqual(Array.IndexOf(Construction.Menu, "inn") + 1, Array.IndexOf(Construction.Menu, "stable"), "PLACE's order");
            Assert.AreEqual(LOCK, sites.LockReason("stable"));
            folk.Spawn(16);
            var f = new Building { T = "farm", I = 30, J = 30 };
            sites.List.Add(f);
            Assert.AreEqual(LOCK, sites.LockReason("stable"), "the farm still being built, the South land not open");
            f.Done = true; f.Prog = 1;
            Assert.AreEqual(LOCK, sites.LockReason("stable"), "the South land not open");
            lands.Open[1] = true;
            Assert.AreEqual("", sites.LockReason("stable"));
            folk.People.RemoveAt(0);
            Assert.AreEqual(LOCK, sites.LockReason("stable"), "15 residents");
        }

        [Test]
        public void ThePlacesAreThePrototypes()
        {
            var want = new HashSet<int>(PLACES.Split(' ').Select(p => { var v = p.Split(','); return land.Idx(int.Parse(v[0]), int.Parse(v[1])); }));
            var r = sites.Reach();
            int n = 0; string first = "";
            for (int j = 1; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    string why = sites.PlaceCheck(i, j, "stable", r);
                    bool ok = why.Length == 0, should = want.Contains(land.Idx(i, j));
                    if (ok) n++;
                    if (ok != should && first.Length == 0) first = $"({i},{j}): prototype {(should ? "allows it" : "does not")}, here «{why}»";
                }
            Assert.AreEqual("", first);
            Assert.AreEqual(107, n);
            Assert.AreEqual(GATE, sites.PlaceCheck(16, 14, "stable", r), "the prototype's first place without a gate");
            Assert.AreEqual(GATE, sites.PlaceCheck(10, 17, "stable", r), "the inn's place the stable has no gate at");
            Assert.AreEqual("", sites.PlaceCheck(10, 17, "inn", r));
        }

        [Test]
        public void OpeningAndBuildingFaster()
        {
            Unlock();
            var b = sites.Place(16, 10, "stable");
            Assert.IsNotNull(b, string.Join(" / ", toasts));
            var site = new Building { T = "house", I = 2, J = 20, Lvl = 1 };   // a building site
            sites.List.Add(site);
            sites.AddWork(site, .9);
            Assert.AreEqual(.9 / (Construction.Kinds["house"].Time * Construction.BUILD_K), site.Prog, 1e-12, "without the stable");
            toasts.Clear();
            b.Prog = 1; sites.Finish(b);
            Assert.IsTrue(sites.WorksAs("stable"));
            CollectionAssert.Contains(toasts, Construction.STABLE_OPEN);
            Assert.AreEqual(10, folk.FestT, 1e-9, "startFest(10)");
            double p0 = site.Prog;
            sites.AddWork(site, .9);
            Assert.AreEqual(.9 / (Construction.Kinds["house"].Time * Construction.BUILD_K) * 1.25, site.Prog - p0, 1e-12, "a quarter faster");
            Assert.AreEqual("Уже построено", sites.LockReason("stable"));
            // the panel: the cart at home, or its way out shut
            var d = Construction.Kinds["stable"];
            Assert.AreEqual(d.Ok + ". Телега стоит у конюшни", sites.Info(b));
            int g1 = land.Idx(17, 13), g2 = land.Idx(18, 13);
            Assert.AreEqual("Здесь выезд из конюшни: оставьте его свободным", sites.GateLast(new List<int> { g1, g2 }));
            land.Obj[g1] = 10; land.Obj[g2] = 10;
            Assert.AreEqual(d.Ok + ". Телега стоит у конюшни: выезд перед ней занят", sites.Info(b));
            sites.CartInfo = shut => shut ? "!" : "?";
            Assert.AreEqual(d.Ok + "!", sites.Info(b));
        }

        // ---- the paddock horse ----

        Stable Paddock(double[] seq, out Func<int> drawn)
        {
            var b = new Building { T = "stable", I = 16, J = 10, Done = true, Prog = 1 };
            sites.List.Add(b); sites.IndexBuildings();
            int qi = 0;
            var st = new Stable(land, lands, sites)
            {
                Rand = () => seq[qi++ % seq.Length], NearBy = (x, z, r) => true, CamDist = () => 30, ChronOnce = folk.ChronOnce,
                Wind = new Wind { A = 1, S = .5 }
            };
            st.Cart.NoPlan = true;   // the horse's probes stop the cart from planning (crtPlan70 = function(){}); the cart has its own tests
            st.Toast += (m, secs) => toasts.Add(m);
            drawn = () => qi;
            return st;
        }

        static string F(double v) => Math.Round(v, 5).ToString(CultureInfo.InvariantCulture);
        static string Snap(Stable s)
        {
            var h = s.H;
            return string.Join(",", new[] { F(h.X), F(h.Z), F(h.A), F(h.Tx), F(h.Tz), F(h.T), F(h.Hd), h.Gz ? "1" : "0", F(h.Rl), h.Rs.ToString(), F(s.Neigh), s.Puffs.Count.ToString() });
        }

        // compares two lists of numbers written the prototype's way, each to within 2e-4
        static void Near(string want, string got, string what)
        {
            var a = want.Split(',', ';'); var b = got.Split(',', ';');
            Assert.AreEqual(a.Length, b.Length, what + ": " + got);
            for (int k = 0; k < a.Length; k++)
                Assert.AreEqual(double.Parse(a[k], CultureInfo.InvariantCulture), double.Parse(b[k], CultureInfo.InvariantCulture), 2e-4, what + " #" + k + ": " + got);
        }

        string Pos(Stable st)
        {
            var p = Evening.Origin(land, 16, 10);
            st.Frame(p, out double x, out double y, out double z, out double rx, out double rz);
            return F(x) + "," + F(y) + "," + F(z);
        }

        [Test]
        public void TheHorseGrazesAndWanders()
        {
            var p = Evening.Origin(land, 16, 10);
            Near("16.977819,1.2,11.170958", F(p[0]) + "," + F(p[1]) + "," + F(p[2]), "posOf70");
            var st = Paddock(new[] { .3, .7, .1, .9, .5, .2, .8, .4, .6, .01 }, out var drawn);
            var gold = new Dictionary<int, string>
            {
                { 10, "-0.9,0.8,0.6,-0.9,0.8,1,0.98021,1,0,0,13,0" },
                { 160, "-1.08192,0.90974,-3.64626,-1.076,0.9,6.4,0.98609,1,0,0,25.3,0" },
                { 400, "-1.34405,0.51552,-1.34564,-1.3724,0.525,1.2,0.12,0,0,0,1.3,0" },
                { 700, "-1.02553,0.40857,-4.29191,-1,0.4,1.6,0.12,0,0,0,0.9,0" },
                { 1000, "-1.34406,0.51549,-1.34341,-1.3724,0.525,1.8,0.12,0,0,0,0.5,0" },
                { 1500, "-1.02954,0.41198,-4.29304,-1,0.4,2.6,0.12,0,0,0,2.5,0" },
            };
            for (int s = 1; s <= 1500; s++)
            {
                Assert.IsNotNull(st.Update(.1));
                if (gold.TryGetValue(s, out string g)) Near(g, Snap(st), "step " + s);
            }
            Assert.AreEqual(127, drawn(), "the random numbers drawn");
            Near("15.94828,1.212,11.58294", Pos(st), "where it stands");
            Assert.AreEqual(0, st.Rolls);
        }

        [Test]
        public void TheHorseRollsInTheDust()
        {
            // hrlPose at some moments of the roll (goldens)
            var poses = new[] { new[] { .5, 1 }, new[] { 1.5, -1 }, new[] { 2.3, 1 }, new[] { 2.8, -1 }, new[] { 4.0, 1 }, new[] { 5.8, 1 }, new[] { 6.6, -1 }, new[] { 7.5, 1 }, new[] { 8.0, 1 }, new[] { 8.9, -1 } };
            const string POSES = "0.302017,0,0.173867;0.112808,-0.458789,0;0.11,2.25,0;0.11,-3.194534,0;0.11,3.14573,0;0.11,2.25,0;0.164,-1.074074,-0.202254;0.36,0.01462,0;0.36,-0.012022,0;0.36,0,0";
            Near(POSES, string.Join(";", poses.Select(q => string.Join(",", Stable.Pose(q[0], (int)q[1]).Select(F)))), "hrlPose");

            var st = Paddock(new[] { .05, .6, .3 }, out var drawn);
            var gold = new Dictionary<int, string>
            {
                { 20, "-0.9,0.8,0.6,-0.9,0.8,1,1.04251,1,0.001,-1,12,0" },
                { 50, "-0.9,0.8,0.6,-0.9,0.8,1,1.04999,1,3.001,-1,9,4" },
                { 110, "-0.9,0.8,0.6,-0.9,0.8,2,1.05,1,0,-1,3,9" },
                { 200, "-0.9,0.8,0.6,-0.9,0.8,1,0.92518,1,0.901,-1,21.3,0" },
                { 520, "-0.9,0.8,0.6,-0.9,0.8,1.3,1.05,1,0,-1,16.5,0" },
                { 800, "-0.9,0.8,0.6,-0.9,0.8,1,1.05,1,8.401,-1,15.7,20" },
            };
            var at = new Dictionary<int, string>
            {
                { 30, "16.07782,1.00666,11.97096" }, { 45, "16.00423,1.7667,12.02131" }, { 80, "15.72414,1.3987,12.21292" },
                { 215, "15.90599,1.72252,12.08851" }, { 440, "15.77901,1.10832,12.17539" },
            };
            var dust = new Dictionary<int, string>
            {
                { 49, "16.26869,1.3,11.92522,0.4,0.0888;16.26869,1.3,11.92522,0.4,0.0888;16.23745,1.286,11.92724,0.2,0.0888;16.23745,1.286,11.92724,0.2,0.0888" },
                { 98, "16.28431,1.487,11.92422,0.5,0.0744;16.2101,1.397,12.32685,0.5,0.0624;15.94018,1.322,11.76601,0.5,0.0888;16.26869,1.48,11.92522,0.4,0.0744;16.20218,1.39,12.31273,0.4,0.0624;15.94302,1.315,11.77302,0.4,0.0888;16.25307,1.473,11.92623,0.3,0.0744;16.19427,1.383,12.29862,0.3,0.0624;15.94587,1.308,11.78003,0.3,0.0888;16.23745,1.466,11.92724,0.2,0.0744;16.18635,1.376,12.2845,0.2,0.0624;15.94871,1.301,11.78704,0.2,0.0888;16.22183,1.459,11.92824,0.1,0.0744;16.17844,1.369,12.27039,0.1,0.0624;15.95156,1.294,11.79404,0.1,0.0888" },
            };
            for (int s = 1; s <= 800; s++)
            {
                st.Update(.1);
                if (gold.TryGetValue(s, out string g)) Near(g, Snap(st), "step " + s);
                if (at.TryGetValue(s, out string a)) Near(a, Pos(st), "hrlPut at step " + s);
                if (dust.TryGetValue(s, out string u)) Near(u, string.Join(";", st.Puffs.Select(f => string.Join(",", new[] { f.X, f.Y, f.Z, f.T, f.S }.Select(F)))), "dust at step " + s);
            }
            Assert.AreEqual(605, drawn(), "the random numbers drawn");
            Assert.AreEqual(4, st.Rolls, "seen on its back four times");
            Assert.AreEqual(1, toasts.Count(m => m == Stable.ROLL), "told once (chronOnce)");
            Assert.IsTrue(folk.ChronKeys.Contains("hrl1"));
            // the dust settles once it is up; nothing is left to draw 1.3 s later
            st.H.Rl = 0;
            for (int s = 0; s < 14; s++) st.Update(.1);
            Assert.AreEqual(0, st.Puffs.Count);
            Assert.IsFalse(st.Said);
        }

        [Test]
        public void NoStableNoHorse()
        {
            var st = new Stable(land, lands, sites) { Rand = () => .05 };
            for (int s = 0; s < 100; s++) Assert.IsNull(st.Update(.1));
            Assert.AreEqual(-.9, st.H.X); Assert.AreEqual(2, st.H.T, "the paddock stands still");
            var b = new Building { T = "stable", I = 16, J = 10, Prog = .5 };
            sites.List.Add(b);
            Assert.IsNull(st.Update(.1), "not while it is being built");
            b.Done = true; b.Prog = 1;
            Assert.AreSame(b, st.Update(.1));
            b.Ruin = true;
            Assert.IsNull(st.Update(.1), "nor a ruin");
        }
    }
}
