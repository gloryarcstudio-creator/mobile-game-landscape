// Checks the people's hall of step U96 against the prototype's B.nhall, lockReason, placeCheck, finishBuilding, comfort
// and updateLife72: an open new land and 20 residents first; every 4×4 place where the prototype allows it with the
// South land open (golden), only on the new lands; a festival, the deed's toast first and its own 5.4 s later, and
// +2 comfort when it opens; and its flag and accordion player through an evening, a gale, a calm, the rain and the
// morning, step by step as in the prototype (goldens from the prototype), with the flag cloth as exported.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class NHallTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk;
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
            works.Stock.Wood = 60; works.Stock.Planks = 60; works.Stock.Stone = 60;
            toasts.Clear();
            sites.Toast += (m, bad) => toasts.Add(m);
        }

        // placeCheck(i, j, 'nhall') === '' in the prototype's start world with the South land open (foundX |= 2)
        const string PLACES = "3,34 27,36 24,37 25,37 26,37 27,37 19,38 20,38 25,38 26,38 27,38 19,39 20,39 21,39";
        const string LOCK = "Нужны открытая новая земля и 20 жителей";
        const string OLD = "Народный дом строят только на новых землях: на Южной, Дальней или Тёплой земле, на островах или на атолле";

        [Test]
        public void TheLock()
        {
            var d = Construction.Kinds["nhall"];
            Assert.AreEqual("Народный дом", d.Name); Assert.AreEqual(22, d.Wood); Assert.AreEqual(24, d.Planks); Assert.AreEqual(12, d.Stone); Assert.AreEqual(12, d.Time);
            Assert.IsTrue(d.One); Assert.IsTrue(Construction.Big("nhall")); Assert.AreEqual(0, d.Max);
            Assert.AreEqual(Array.IndexOf(Construction.Menu, "stable") + 1, Array.IndexOf(Construction.Menu, "nhall"), "PLACE's order");
            Assert.AreEqual(LOCK, sites.LockReason("nhall"));
            folk.Spawn(20);
            Assert.AreEqual(LOCK, sites.LockReason("nhall"), "no new land open");
            lands.Open[4] = true;   // any new land will do
            Assert.AreEqual("", sites.LockReason("nhall"));
            folk.People.RemoveAt(0);
            Assert.AreEqual(LOCK, sites.LockReason("nhall"), "19 residents");
        }

        [Test]
        public void ThePlacesAreThePrototypes()
        {
            lands.Open[1] = true;
            var want = new HashSet<int>(PLACES.Split(' ').Select(p => { var v = p.Split(','); return land.Idx(int.Parse(v[0]), int.Parse(v[1])); }));
            var r = sites.Reach();
            int n = 0; string first = "";
            for (int j = 1; j < land.H - 1; j++)
                for (int i = 1; i < land.W - 1; i++)
                {
                    string why = sites.PlaceCheck(i, j, "nhall", r);
                    bool ok = why.Length == 0, should = want.Contains(land.Idx(i, j));
                    if (ok) n++;
                    if (ok != should && first.Length == 0) first = $"({i},{j}): prototype {(should ? "allows it" : "does not")}, here «{why}»";
                }
            Assert.AreEqual("", first);
            Assert.AreEqual(14, n);
            Assert.AreEqual(OLD, sites.PlaceCheck(16, 10, "nhall", r), "the old land: where the inn and the stable may stand");
            Assert.AreEqual("", sites.PlaceCheck(16, 10, "stable", r));
        }

        [Test]
        public void OpeningTheDeedFirstAndComfort()
        {
            folk.Spawn(20);
            lands.Open[1] = true;
            var jr = new Journal(land, lands, works, sites, folk);
            folk.Journal = jr;
            var later = new List<string>(); double at = 0;
            jr.Later += (m, secs, delay, queued) => { later.Add(m); at = delay; };
            sites.List.Add(new Building { T = "house", I = 2, J = 20, Done = true, Prog = 1, Lvl = 1 });
            int c0 = sites.Comfort();
            var b = sites.Place(24, 37, "nhall");
            Assert.IsNotNull(b, string.Join(" / ", toasts));
            toasts.Clear();
            b.Prog = 1; sites.Finish(b);
            Assert.AreEqual(14, folk.FestT, 1e-9, "startFest(14)");
            CollectionAssert.DoesNotContain(toasts, Construction.NHALL_OPEN, "the deed is not done yet: its toast goes first");
            CollectionAssert.AreEqual(new[] { Construction.NHALL_OPEN }, later);
            Assert.AreEqual(5.4, at, 1e-9);
            Assert.AreEqual(c0 + 2, sites.Comfort(), "comfort + 2");
            Assert.AreEqual(Construction.Kinds["nhall"].Ok, sites.Info(b));
            // once the deed is done, the hall's own toast comes at once (a hall built again after a demolition)
            jr.CheckDeeds();
            int k72 = Array.FindIndex(jr.Deeds, x => x.T.Contains("Народный дом"));
            Assert.IsTrue(jr.DDone[k72]);
            b.Done = false; later.Clear(); toasts.Clear();
            sites.Finish(b);
            CollectionAssert.Contains(toasts, Construction.NHALL_OPEN);
            Assert.AreEqual(0, later.Count);
        }

        static string F(double v) => Math.Round(v, 5).ToString(CultureInfo.InvariantCulture);
        static void Near(string want, string got, string what)
        {
            var a = want.Split(','); var b = got.Split(',');
            Assert.AreEqual(a.Length, b.Length, what + ": " + got);
            for (int k = 0; k < a.Length; k++)
                Assert.AreEqual(double.Parse(a[k], CultureInfo.InvariantCulture), double.Parse(b[k], CultureInfo.InvariantCulture), 2e-4, what + " #" + k + ": " + got);
        }

        [Test]
        public void TheFlagAndTheAccordionPlayer()
        {
            lands.Open[1] = true;
            sites.List.Add(new Building { T = "nhall", I = 24, J = 37, Done = true, Prog = 1 });
            sites.IndexBuildings();
            Near("24.893598,1.2,38.029193", string.Join(",", Evening.Origin(land, 24, 37).Select(F)), "posOf70");
            var seq = new[] { .3, .7, .1, .9, .5, .2, .8, .4, .6, .01 };
            int qi = 0; double eve = 0; bool rain = false;
            var h = new NHall(land, lands, sites) { Rand = () => seq[qi++ % seq.Length], Eve = () => eve, Rain = () => rain, NearBy = (x, z, r) => true, ChronOnce = folk.ChronOnce, Wind = new Wind { A = 1, S = .5 } };
            // K, on, t, tunes, phase, droop after each stretch
            var gold = new[] { "0,0,3,0,20.25,0.2625", "0.6,0,3,0,23.625,0.2625", "1,1,2.8,0,27,0.2625", "1,1,8.5,3,41.00444,0.2625", "1,1,3.1,4,50.34073,0.2625",
                               "1,1,11.7,5,19.50888,0", "1,1,7.7,5,34.50888,0.8925", "0.4,0,3,5,36.38388,0.8925", "0,0,3,5,40.13388,0.8925", "1,1,1.8,5,47.63388,0.8925", "0,0,1.8,5,51.38388,0.8925" };
            int g = 0;
            void Run(int n)
            {
                for (int s = 0; s < n; s++) Assert.IsNotNull(h.Update(.1));
                Near(gold[g], string.Join(",", F(h.K), h.On ? "1" : "0", F(h.T), h.Tunes.ToString(), F(h.Fp), F(h.Droop)), "stretch " + g);
                g++;
            }
            Run(30); eve = .5; Run(5); Run(5); Run(300); Run(200);
            h.Wind.S = 1; Run(40); h.Wind.S = .1; Run(40);
            rain = true; Run(5); Run(10); rain = false; Run(20);
            eve = .1; Run(10);
            Assert.AreEqual(5, qi, "the random numbers drawn");
            Assert.IsTrue(folk.ChronKeys.Contains("acc72"));
            // the flag cloth now: points 0, 1, 10, 11, 20, 30, 50 and 59 as exported, and bent as in the prototype
            var fd = JsonUtility.FromJson<MeshSet>(Resources.Load<TextAsset>("TerraMir/meshes").text).meshes.First(m => m.name == "nh_flag");
            Assert.AreEqual(180, fd.n);
            int[] at = { 0, 1, 10, 11, 20, 30, 50, 59 };
            const string BASE = "0,0.135,0;0,0.045,0;0.112,0.045,0;0.112,0.135,0;0.224,0.135,0;0.28,0.135,0;0.504,0.135,0;0.56,0.135,0";
            const string BENT = "0,0.135,0;0,0.045,0;0.07028,-0.04221,-0.0005;0.07028,0.04779,-0.0005;0.14055,-0.03942,-0.00852;0.17569,-0.08302,-0.0101;0.31624,-0.25744,0.01885;0.35138,-0.30104,0.02067";
            var bs = BASE.Split(';'); var bt = BENT.Split(';');
            for (int q = 0; q < at.Length; q++)
            {
                int v = at[q];
                Near(bs[q], F(fd.pos[v * 3]) + "," + F(fd.pos[v * 3 + 1]) + "," + F(fd.pos[v * 3 + 2]), "NH_FLAG point " + v);
                h.Bend(fd.pos[v * 3], fd.pos[v * 3 + 1], out double x, out double y, out double z);
                Near(bt[q], F(x) + "," + F(y) + "," + F(z), "the bent flag at point " + v);
            }
            // no hall: nothing to draw, and the player is gone
            sites.List.RemoveAll(b => b.T == "nhall");
            Assert.IsNull(h.Update(.1));
            Assert.AreEqual(0, h.K); Assert.IsFalse(h.On);
        }
    }
}
