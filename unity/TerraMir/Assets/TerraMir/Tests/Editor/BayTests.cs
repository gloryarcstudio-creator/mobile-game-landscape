// Checks the crossing to the fishers (step U20) against the running prototype: bayWaterRoute() from a pier's
// berth to Fishers' cape is the prototype's way for five piers, the boat waits at the berth, sails out at 1.65
// cells a second (bay.phase outbound -> visit), the boardwalk is mended for 4 wood, the fishers bring 3 food
// (inbound -> docked), a free resident carries the basket to the store (deliveries), the boat comes again two
// minutes later, and the voyage is kept in the save.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class BayTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Bay bay; List<string> said;
        double t;

        [SetUp]
        public void SetUp() { (land, lands, works, sites, folk, bay) = NewGame(); said = new List<string>(); bay.Toast += (m, bad) => said.Add(m); t = 0; }

        static (LandShape, Lands, Earthworks, Construction, Folk, Bay) NewGame()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            var land = LandShape.FromWorld(w);
            var lands = Lands.FromWorld(w, land);
            var works = new Earthworks(land, lands, new LandSurface(land));
            var sites = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes))
                if (b.I >= 0) sites.AddStart(b.Type, b.I, b.J, b.Ruin);
            var folk = new Folk(land, lands, sites.Hall.I, sites.Hall.J, 7, works.Stock) { Sites = sites };
            sites.Folk = folk;
            folk.Spawn(5);
            var bay = new Bay(land, sites, works.Stock) { Folk = folk };
            folk.Bay = bay;
            works.Stock.Wood = 40; works.Stock.Food = 0;
            return (land, lands, works, sites, folk, bay);
        }

        bool Run(System.Func<bool> done, double limit)
        {
            double end = t + limit;
            while (t < end && !done()) folk.Update(.05, t += .05);
            return done();
        }

        Building Pier()
        {
            Assert.IsTrue(sites.SuggestSpot("lumber", out int i, out int j));
            var l = sites.Place(i, j, "lumber"); l.Prog = 1; sites.Finish(l);
            var p = sites.Place(12, 17, "pier");
            Assert.IsNotNull(p);
            p.Prog = 1; sites.Finish(p);
            return p;
        }

        static string Join(List<int> r) => r == null ? null : string.Join(" ", r);

        [Test]
        public void TheWaysToTheCapeAreThePrototypes()
        {
            var want = new Dictionary<(int, int), string>
            {
                { (12, 17), "1344 1414 1415 1416 1417 1418 1419 1420 1421 1422 1423 1353 1354 1284 1285 1286 1287" },
                { (16, 16), "1277 1347 1348 1349 1350 1351 1352 1353 1354 1284 1285 1286 1287" },
                { (9, 18), "1411 1412 1413 1414 1415 1416 1417 1418 1419 1420 1421 1422 1423 1353 1354 1284 1285 1286 1287" },
                { (20, 9), "722 723 793 863 933 1003 1073 1143 1144 1214 1215 1285 1286 1287" },
                { (1, 15), "1120 1050 980 910 840 770 700 630 560 490 420 350 280 210 140 70 0 1 2 3 4 5 6 7 8 9 10 11 12 13 14 15 16 17 18 19 20 21 22 23 93 163 233 303 373 443 513 583 653 723 793 863 933 1003 1073 1143 1144 1214 1215 1285 1286 1287" },
            };
            foreach (var kv in want)
                Assert.AreEqual(kv.Value, Join(bay.WaterRoute(new Building { T = "pier", I = kv.Key.Item1, J = kv.Key.Item2, Done = true })), kv.Key.ToString());
        }

        [Test]
        public void WithoutAPierTheCardChoosesOne()
        {
            Assert.AreEqual("pier", bay.Sail());
            Assert.AreEqual("home", bay.Phase);
            bay.Pose(out double x, out double z, out double a);
            Assert.AreEqual(new[] { 27.5, 18.5, 1.11 }, new[] { x, z, a }, "the boat rests at the cape");
        }

        [Test]
        public void ToTheCapeAndBackWithFish()
        {
            var p = Pier();
            works.DidEarth = true;
            bay.Pose(out double x, out double z, out double a);
            Assert.AreEqual(14.5, x); Assert.AreEqual(19.5, z); Assert.AreEqual(0.811406, a, 2e-6, "at the berth, turned like the pier");
            Assert.AreEqual("sail", Guide.Phase(works, sites)[3]);

            Assert.AreEqual("sail", bay.Sail());
            Assert.AreEqual("outbound", bay.Phase);
            Assert.AreEqual(17, bay.Route.Count);
            Assert.AreEqual("Лодка в пути", Guide.Phase(works, sites)[0]);
            Assert.AreEqual("", bay.Sail(), "nothing to do while sailing");
            Assert.IsFalse(Run(() => bay.Phase == "visit", 9.6), "16 legs at 1.65 a second take 9.7 s");
            Assert.IsTrue(Run(() => bay.Phase == "visit", 1));
            Assert.AreEqual("Рыбачий мыс. Почините настил за 4 бревна.", said.Last());
            bay.Pose(out x, out z, out _);
            Assert.AreEqual(new[] { 27.5, 18.5 }, new[] { x, z });
            Assert.AreEqual("Просьба рыбаков", Guide.Phase(works, sites)[0]);
            CollectionAssert.Contains(folk.ChronKeys, "bay-visit");

            works.Stock.Wood = 3;
            Assert.AreEqual("", bay.Sail());
            Assert.AreEqual("Для ремонта нужно 4 бревна", said.Last());
            works.Stock.Wood = 10;
            Assert.AreEqual("sail", bay.Sail());
            Assert.AreEqual(6, works.Stock.Wood);
            Assert.IsTrue(bay.StiltPlan);
            Assert.AreEqual("inbound", bay.Phase);
            Assert.AreEqual(1287, bay.Route[0]); Assert.AreEqual(1344, bay.Route.Last());
            Assert.IsTrue(bay.CratesShown && bay.BoardsShown);

            Assert.IsTrue(Run(() => bay.Phase == "docked", 11));
            Assert.AreEqual("Рыбаки у причала. Житель заберёт корзину рыбы.", said.Last());
            Assert.AreEqual(3, bay.Cargo);
            Assert.AreEqual("Рыбаки у причала", Guide.Phase(works, sites)[0]);
            int food = works.Stock.Food;
            Assert.IsTrue(Run(() => folk.HasJob("bayCargo"), 20), "a free resident goes for the basket");
            Assert.IsTrue(Run(() => bay.Deliveries == 1, 60), "and brings it to the store");
            Assert.AreEqual(food + 3, works.Stock.Food);
            Assert.AreEqual(0, bay.Cargo);
            CollectionAssert.Contains(folk.ChronKeys, "bay-first-delivery");
            Assert.AreEqual("Большая гавань", Guide.Phase(works, sites)[0]);

            Assert.IsFalse(Run(() => bay.Phase == "inbound", 110), "the boat waits two minutes");
            Assert.IsTrue(Run(() => bay.Phase == "inbound", 15));
            Assert.AreEqual(1287, bay.Route[0]);
            Assert.IsTrue(Run(() => bay.Phase == "docked", 11));
            Assert.AreEqual(3, bay.Cargo);
            Assert.IsTrue(bay.StiltPlan);
        }

        [Test]
        public void TheVoyageIsKept()
        {
            Pier();
            Assert.AreEqual("sail", bay.Sail());
            Run(() => false, 3);
            int leg = bay.Leg;
            Assert.That(leg, Is.InRange(4, 5));
            string json = JsonUtility.ToJson(SaveGame.Capture(land, lands, works, sites, folk));
            var (land2, lands2, works2, sites2, folk2, bay2) = NewGame();
            Assert.IsTrue(SaveGame.Apply(JsonUtility.FromJson<SaveData>(json), land2, lands2, works2, sites2, folk2));
            Assert.AreEqual("outbound", bay2.Phase);
            CollectionAssert.AreEqual(bay.Route, bay2.Route);
            Assert.AreEqual(leg, bay2.Leg);
            Assert.AreEqual(bay.LegTime, bay2.LegTime, 1e-9);

            // a save from before step U20 has no bay: the boat is at home
            var old = JsonUtility.FromJson<SaveData>(json.Replace("\"bay\":", "\"oldBay\":"));
            var (land3, lands3, works3, sites3, folk3, bay3) = NewGame();
            bay3.Phase = "visit";
            Assert.IsTrue(SaveGame.Apply(old, land3, lands3, works3, sites3, folk3));
            Assert.AreEqual("home", bay3.Phase);
        }
    }
}
