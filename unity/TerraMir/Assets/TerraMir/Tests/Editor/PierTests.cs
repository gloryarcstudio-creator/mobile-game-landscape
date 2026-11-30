// Checks the pier (step U18) against the running prototype (v540, a new game with the first woodcutters' lodge
// at 9, 14): it is locked until the lodge is finished, there is only one, it needs the open water of the strait
// beside it (openWater: not a closed pond), the places near the hall that take it and the open-water cell each
// one faces (pierLayout: c and angle) are the prototype's, the residents build it, and the guide moves on to the
// crossing to the fishers.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class PierTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; List<string> said;
        double t;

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
            folk.Spawn(5);
            said = new List<string>(); sites.Toast += (m, bad) => said.Add(m);
            works.Stock.Wood = 40; works.Stock.Food = 0;
            t = 0;
        }

        bool Run(System.Func<bool> done, double limit)
        {
            double end = t + limit;
            while (t < end && !done()) folk.Update(.05, t += .05);
            return done();
        }

        Building Finished(string kind, int i = -1, int j = -1)
        {
            if (i < 0) Assert.IsTrue(sites.SuggestSpot(kind, out i, out j), kind);
            var b = sites.Place(i, j, kind);
            Assert.IsNotNull(b, kind);
            b.Prog = 1; sites.Finish(b);
            return b;
        }

        [Test]
        public void ThePierWaitsForTheLodge()
        {
            CollectionAssert.Contains(Construction.Menu, "pier");
            Assert.AreEqual("Сначала постройте дом лесорубов", sites.LockReason("pier"));
            Assert.IsNull(sites.Place(12, 17, "pier"));
            Assert.AreEqual("Сначала постройте дом лесорубов", said.Last());
            var l = Finished("lumber");
            Assert.AreEqual((9, 14), (l.I, l.J));
            Assert.AreEqual("", sites.LockReason("pier"));
            Assert.IsTrue(sites.SuggestSpot("pier", out int i, out int j));
            Assert.AreEqual((12, 17), (i, j));
            Assert.AreEqual("Причалу нужна открытая вода Синего пролива", sites.PlaceCheck(15, 13, "pier"));
            Assert.AreEqual("8 брёвен", Construction.CostText("pier"));
        }

        [Test]
        public void ThePlacesAndTheirBerthsAreThePrototypes()
        {
            Finished("lumber");
            var ok = new List<string>();
            for (int j = 0; j < land.H - 1; j++)
                for (int i = 0; i < land.W - 1; i++)
                {
                    if (System.Math.Sqrt((i - 12.0) * (i - 12.0) + (j - 13.0) * (j - 13.0)) > 14) continue;
                    if (sites.PlaceCheck(i, j, "pier") == "") ok.Add(i + "," + j);
                }
            CollectionAssert.AreEqual(("5,1 6,1 9,1 10,1 16,1 17,1 10,2 14,3 14,4 1,5 14,5 1,6 20,6 1,7 20,7 20,8 20,9 20,10 20,11 19,12 20,12 19,13 1,14 2,14 " +
                "18,14 19,14 1,15 17,15 18,15 1,16 16,16 17,16 1,17 12,17 1,18 9,18 10,18 11,18 12,18 1,19 9,19 1,20 9,20 9,21 9,22 9,23 10,23 11,23 12,23 15,23 16,23 17,25 18,25 19,25").Split(' '), ok);

            // pierLayout: [place, c, angle] for the first forty places
            var lays = new (int i, int j, int c, double a)[]
            {
                (5,1,6,2.899697),(6,1,7,2.958328),(9,1,10,2.903386),(10,1,82,1.97977),(16,1,227,0.400507),(17,1,228,0.3198),(10,2,82,2.397164),
                (14,3,296,1.242574),(14,4,296,1.986341),(1,5,420,-1.277353),(14,5,296,2.410892),(1,6,490,-1.296134),(20,6,512,1.376539),
                (1,7,560,-1.296445),(20,7,582,1.34912),(20,8,652,1.314769),(20,9,722,1.262248),(20,10,792,1.183555),(20,11,862,1.110377),
                (19,12,1001,0.618743),(20,12,932,1.120467),(19,13,1001,1.104857),(1,14,911,-2.736477),(2,14,911,-2.323757),(18,14,1140,0.744892),
                (19,14,1071,1.167004),(1,15,1120,-1.352038),(17,15,1209,0.791909),(18,15,1140,1.144682),(1,16,1190,-1.386257),(16,16,1277,0.482986),
                (17,16,1278,0.418271),(1,17,1260,-1.392515),(12,17,1344,0.811406),(1,18,1260,-2.063131),(9,18,1411,0.765179),(10,18,1411,0.323943),
                (11,18,1412,0.38528),(12,18,1413,0.454636),(1,19,1330,-1.97295),
            };
            foreach (var l in lays)
            {
                Assert.AreEqual(l.c, sites.PierBerth(l.i, l.j, out double a), l.i + "," + l.j);
                Assert.AreEqual(l.a, a, 2e-6, l.i + "," + l.j + " angle");
            }
        }

        [Test]
        public void AClosedPondIsNotTheStrait()
        {
            int c = land.Idx(15, 13);
            Assert.That(land.Heights[c], Is.GreaterThanOrEqualTo(2));
            land.Heights[c] = 1;
            Assert.IsTrue(sites.WaterAt(c));
            Assert.IsFalse(sites.OpenWater(c), "a dug pond");
            Assert.IsTrue(sites.WaterAt(land.Idx(14, 19)));
            Assert.IsTrue(sites.OpenWater(land.Idx(14, 19)), "the bay below the hall, where the pier at 12, 17 looks");
            Assert.IsTrue(sites.OpenWater(land.Idx(1, 1)), "near the map's edge");
        }

        [Test]
        public void TheResidentsBuildIt()
        {
            works.DidEarth = true;
            Finished("house", 15, 13); Finished("lumber");
            Assert.AreEqual("gather", Guide.Phase(works, sites)[3]);
            int wood = works.Stock.Wood;
            var p = sites.Place(12, 17, "pier");
            Assert.IsNotNull(p);
            Assert.AreEqual(wood - 8, works.Stock.Wood, "8 wood paid");
            Finished("gather");
            Assert.AreEqual("Гавань в проливе", Guide.Phase(works, sites)[0]);
            Assert.AreSame(p, Guide.Waiting(sites, "pier"));
            Guide.Card(works, sites, out string label, out string line);
            Assert.AreEqual("ИДЁТ СТРОЙКА | Причал · 0%", label + " | " + line);
            Assert.AreEqual("Уже построено", sites.LockReason("pier"));
            Assert.AreEqual("Такое здание уже есть", sites.PlaceCheck(18, 17, "pier"));
            Assert.IsTrue(Run(() => p.Done, 90), "built");
            Assert.AreEqual("Причал готов. Нажмите на него, чтобы отправиться через Синий пролив", said.Last());
            Assert.AreEqual("Причал", Construction.DisplayName(p));
            Assert.AreEqual("Работает: рыбаки приносят на 1 еды больше", sites.Info(p));
            Assert.AreEqual("bld_pier", Construction.MeshName(p.T, p.I, p.J, p.Lvl));
            Assert.IsNull(Construction.UpCost(p));
            Assert.AreEqual(new[] { "Плыть к рыбакам", "С причала видны три рыбацких дома. Ваша лодка готова к первому переходу.", "Пересечь пролив", "sail" }, Guide.Phase(works, sites));
            Guide.Card(works, sites, out label, out line);
            Assert.AreEqual("СЛЕДУЮЩИЙ ШАГ | Плыть к рыбакам", label + " | " + line);
            Assert.AreEqual(1344, sites.PierBerth(p.I, p.J, out double a));
            Assert.AreEqual(0.811406, a, 2e-6);
        }
    }
}
