// Checks the travellers at the inn of step U93 against the running prototype's updateInn70 with an inn at 16,10, a pier
// at 12,17 and a fixed Math.random, frame by frame (dt .1, golden): one comes out of the door after 3 s and sits at the
// table, a second one later; the ship docks (pierCell70 13,19): the two walk back to the pier along the side lanes, out
// of the gate and round, and two new ones come off the ship to the table (their routes golden); in the late evening
// they go indoors, and come out again after it; in the evening the one at the first seat plays the fiddle. Also: no inn,
// no travellers; indoors in the late evening and in heavy rain; nothing under the clouds.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class TravellerTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor; TradeShip ship;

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
            ship = new TradeShip(land, lands, sites, works.Stock, decor, folk);
        }

        static string F(double v) => v.ToString("0.####", CultureInfo.InvariantCulture);
        static string N(double v) => v.ToString(CultureInfo.InvariantCulture);
        static string Snap(Inn inn) => string.Join(" ; ", inn.List.Select(g => string.Join(",", F(g.X), F(g.Z), g.St, g.Next, g.Seat, F(g.K), F(g.A), F(g.Sy), g.Q.Count, g.Lv ? 1 : 0, g.Arr ? 1 : 0, F(g.Delay)))) + " | T=" + F(inn.T);
        string Route(Inn.Guest g) => string.Join(" ", g.Q.Select(s => s.L ? "l" + N(s.LX) + "," + N(s.LZ) : "c" + s.C % land.W + "," + s.C / land.W));

        static string[] Tok(string s) => s.Split(new[] { ' ', ',', ';', '|', '=' }, StringSplitOptions.RemoveEmptyEntries);
        // the same words, and the same numbers to the prototype's four decimals
        static void Near(string want, string got, string what)
        {
            var a = Tok(want); var b = Tok(got);
            Assert.AreEqual(a.Length, b.Length, what + ": " + got);
            for (int q = 0; q < a.Length; q++)
            {
                if (double.TryParse(a[q], NumberStyles.Float, CultureInfo.InvariantCulture, out double x) && double.TryParse(b[q], NumberStyles.Float, CultureInfo.InvariantCulture, out double y))
                    Assert.AreEqual(x, y, 2e-4, what + ", field " + q + ": " + got);
                else Assert.AreEqual(a[q], b[q], what + ", field " + q + ": " + got);
            }
        }

        // updateInn70(.1) in the prototype, at these frames: x, z, st, next, seat, k, a, sy, queue, lv, arr, delay of each
        // traveller, and gstT
        static readonly Dictionary<int, string> GOLD = new Dictionary<int, string>
        {
            { 30, "16.9686,10.7188,go,sit,0,0.2,3.1416,0,3,0,0,0 | T=31" },
            { 45, "16.5945,11.6747,sit,sit,0,1,-0.0708,0.7,0,0,0,0 | T=29.5" },
            { 340, "16.5945,11.6747,sit,sit,0,1,0,1,0,0,0,0 ; 16.9686,10.7188,go,sit,1,0.2,3.1416,0,3,0,0,0 | T=27" },
            { 355, "16.5945,11.6747,sit,sit,0,1,0,1,0,0,0,0 ; 17.3979,11.5691,sit,sit,1,1,0.089,0.7,0,0,0,0 | T=27" },
            { 401, "16.5914,11.5797,go,out,0,1,-1.8657,0.3,18,1,0,0 ; 17.4003,11.4742,go,out,1,1,1.8698,0.3,18,1,0,0 ; 13.435,19.5,go,sit,0,0.2,2.1991,0,19,0,1,0 ; 13.66,19.5,go,sit,1,0.2,3.1416,0,19,0,1,1.3 | T=40" },
            { 450, "15.025,13.5,go,out,0,1,-1.5708,0,12,1,0,0 ; 16.025,13.5,go,out,1,1,-1.5547,0,13,1,0,0 ; 11.5,17.12,go,sit,0,1,3.1416,0,14,0,1,0 ; 11.5,18.405,go,sit,1,1,3.1416,0,15,0,1,0 | T=40" },
            { 500, "12.5,15.5,go,out,0,1,-1.5708,0,7,1,0,0 ; 13.5,15.5,go,out,1,1,-1.5707,0,8,1,0,0 ; 14.5,15.55,go,sit,0,1,3.1414,0,10,0,1,0 ; 14.165,16.5,go,sit,1,1,1.5708,0,11,0,1,0 | T=40" },
            { 550, "11.5,19.07,go,out,0,1,0,0,3,1,0,0 ; 11.5,18.07,go,out,1,1,0,0,4,1,0,0 ; 16.5003,13.025,go,sit,0,1,3.1249,0,5,0,1,0 ; 15.69,13.5,go,sit,1,1,1.8221,0,6,0,1,0 | T=40" },
            { 577, "13.5,19.5,out,out,0,0.78,1.5708,0,0,1,0,0 ; 12.5,19.5,go,out,1,1,1.5707,0,1,1,0,0 ; 16.5908,11.5599,go,sit,0,1,0.7203,0,1,0,1,0 ; 17.338,12.5503,go,sit,1,1,1.7736,0,4,0,1,0 | T=40" },
            { 581, "12.88,19.5,go,out,1,1,1.5708,0,1,1,0,0 ; 16.5945,11.6747,sit,sit,0,1,0.0197,0.973,0,0,0,0 ; 17.7102,12.4738,go,sit,1,1,1.7733,0,4,0,1,0 | T=40" },
            { 588, "13.5,19.5,out,out,1,0.78,1.5708,0,0,1,0,0 ; 16.5945,11.6747,sit,sit,0,1,0,1,0,0,0,0 ; 17.9125,11.9681,go,sit,1,1,3.0376,0,3,0,1,0 | T=40" },
            { 604, "16.5945,11.6747,sit,sit,0,1,0,1,0,0,0,0 ; 17.3979,11.5691,sit,sit,1,1,6.1769,0.7,0,0,0,0 | T=40" },
            { 902, "16.5945,11.6747,go,in,0,1,0.0192,0.3,3,0,0,0 ; 17.3979,11.5691,go,in,1,1,6.2678,0.3,3,0,0,0 | T=40" },
            { 917, "16.9686,10.7188,in,in,0,0.78,-3.0627,0,0,0,0,0 ; 16.9686,10.7188,in,in,1,0.78,9.5079,0,0,0,0,0 | T=40" },
            { 963, "16.9686,10.7188,in,in,0,0,-3.0605,0,0,0,0,0 ; 16.9686,10.7188,go,sit,1,0.2,9.5055,0,4,0,0,0 | T=40" },
            { 973, "16.9686,10.7188,go,sit,0,0.2,-3.0605,0,4,0,0,0 ; 17.209,11.346,go,sit,1,1,7.5886,0,2,0,0,0 | T=40" },
            { 989, "16.5945,11.6747,sit,sit,0,1,-6.3538,0.7,0,0,0,0 ; 17.3979,11.5691,sit,sit,1,1,6.283,1,0,0,0,0 | T=40" },
            { 1000, "16.5945,11.6747,sit,sit,0,1,-6.283,1,0,0,0,0 ; 17.3979,11.5691,sit,sit,1,1,6.283,1,0,0,0,0 | T=40" },
        };

        [Test]
        public void TheTravellersAreThePrototypes()
        {
            sites.List.Add(new Building { T = "pier", I = 12, J = 17, Done = true, Prog = 1 });
            var inn = new Building { T = "inn", I = 16, J = 10, Done = true, Prog = 1 };
            sites.List.Add(inn); sites.IndexBuildings();
            Assert.AreEqual(16, sites.List.IndexOf(inn) + 1, "the inn's number in bld");
            Assert.AreEqual(16, land.Bld[land.Idx(16, 12)]); Assert.AreEqual(0, land.Bld[land.Idx(16, 13)]);
            double eve = 0; int qi = 0;
            var R = new[] { .3, .7, .1, .9, .5, .2, .8, .4, .6, .01 };
            var life = new Inn(land, lands, sites, folk, ship) { Rand = () => R[qi++ % R.Length], Eve = () => eve, Rain = () => false, NearBy = (x, z, r) => true };
            sites.InnGuests = life.Guests;
            var got = new Dictionary<int, string>();
            int step = 0;
            void Run(int n) { for (int s = 0; s < n; s++) { Assert.AreSame(inn, life.Update(.1)); step++; got[step] = Snap(life); } }

            Run(400);
            ship.St = "dock"; ship.X = 16.5; ship.Z = 19.5;
            Assert.AreEqual(land.Idx(13, 19), life.PierCell(), "pierCell70: 13,19");
            Run(1);
            Assert.AreEqual("l-0.45,0.42 l-1,0.42 l-1,1.5 l-0.5,1.7 c16,13 c15,13 c14,13 c14,14 c14,15 c13,15 c12,15 c11,15 c11,16 c11,17 c11,18 c11,19 c12,19 c13,19", Route(life.List[0]), "back to the pier");
            Assert.AreEqual("l0.4,0.42 l1,0.42 l1,1.5 l-0.5,1.7 c16,13 c15,13 c14,13 c14,14 c14,15 c13,15 c12,15 c11,15 c11,16 c11,17 c11,18 c11,19 c12,19 c13,19", Route(life.List[1]));
            Assert.AreEqual("c13,19 c12,19 c11,19 c11,18 c11,17 c11,16 c12,16 c13,16 c14,16 c14,15 c14,14 c15,14 c15,13 c16,13 l-0.5,1.7 l-1,1.5 l-1,0.42 l-0.45,0.42 l-0.45,0.64", Route(life.List[2]), "off the ship to the table");
            Assert.AreEqual("c13,19 c12,19 c11,19 c11,18 c11,17 c11,16 c12,16 c13,16 c14,16 c14,15 c14,14 c15,14 c15,13 c16,13 l-0.5,1.7 l1,1.5 l1,0.42 l0.4,0.42 l0.4,0.64", Route(life.List[3]));
            Run(500);
            Assert.AreEqual(2, life.Arrived);
            Assert.IsTrue(folk.ChronKeys.Contains("inn70"));
            eve = .8; Run(60);
            eve = 0; Run(300);
            eve = .5; Run(300);
            foreach (var kv in GOLD) Near(kv.Value, got[kv.Key], "frame " + kv.Key);
            Assert.IsTrue(life.Play, "the fiddle");
            Assert.AreEqual(3, life.Tunes);
            Assert.AreEqual(8.9, life.TuneT, 1e-6);
            Assert.AreEqual(23, qi, "Math.random calls");
            Assert.IsTrue(folk.ChronKeys.Contains("fiddle70"));
            Assert.AreEqual(2, life.Guests());
            Assert.AreEqual(Construction.Kinds["inn"].Ok + ". Сейчас здесь путников: 2", sites.Info(inn));
            Assert.IsTrue(life.Seen(out double sx, out double sy, out double sz));
            Assert.AreEqual(Evening.Origin(land, 16, 10)[1] + .5, sy, 1e-12);
        }

        [Test]
        public void NoInnNoTravellers()
        {
            var life = new Inn(land, lands, sites, folk, ship);
            Assert.IsNull(life.Update(5));
            Assert.AreEqual(0, life.List.Count); Assert.AreEqual(3, life.T, 1e-12);
            var inn = new Building { T = "inn", I = 16, J = 10, Done = false };
            sites.List.Add(inn); sites.IndexBuildings();
            Assert.IsNull(life.Update(5), "not while it is being built");
            inn.Done = true; inn.Prog = 1;
            Assert.AreSame(inn, life.Update(2));
            Assert.AreSame(inn, life.Update(2));
            Assert.AreEqual(1, life.List.Count, "one out of the door after 3 s");
            inn.Ruin = true;
            Assert.IsNull(life.Update(.1));
            Assert.AreEqual(0, life.List.Count, "gone with the inn"); Assert.AreEqual(3, life.T, 1e-12);
            // under the clouds
            int k = -1;
            for (int q = 0; q < land.N && k < 0; q++) if (land.Region[q] != 0 && !lands.LandOpen(land.Region[q])) k = q;
            Assert.GreaterOrEqual(k, 0);
            inn.Ruin = false; inn.I = k % land.W; inn.J = k / land.W;
            Assert.IsNull(life.B());
        }

        [Test]
        public void IndoorsInTheLateEveningAndInHeavyRain()
        {
            double eve = 0; bool rain = false;
            var life = new Inn(land, lands, sites, folk, ship) { Eve = () => eve, Rain = () => rain };
            Assert.IsFalse(life.Want());
            eve = .72; Assert.IsFalse(life.Want());
            eve = .73; Assert.IsTrue(life.Want());
            eve = 0; rain = true; Assert.IsTrue(life.Want());
            // one who comes out of the door while it rains goes straight in
            var inn = new Building { T = "inn", I = 16, J = 10, Done = true, Prog = 1 };
            sites.List.Add(inn); sites.IndexBuildings();
            life.T = .05;
            life.Update(.1);
            Assert.AreEqual(1, life.List.Count);
            Assert.AreEqual("in", life.List[0].St);
            Assert.IsFalse(life.Play);
        }
    }
}
