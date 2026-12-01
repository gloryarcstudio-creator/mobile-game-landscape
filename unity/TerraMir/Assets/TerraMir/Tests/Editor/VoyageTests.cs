// Checks the shipyard's voyages of step U86 against the prototype's nextLand, vCost, vLack, giftText, voyPath, voyStart,
// updateVoy, landFound and yardInfo: the lands in the order 1, 4, 2, 3, 5, 6, 7, 8; the water routes from a yard at 3,1
// and at 17,14 (golden, from the prototype's start world); paying the supplies, the ship sailing at 1.25 a second, the
// clouds parting over the land with its gift, a feast, the chronicle and the toasts, three seconds by the shore and
// back the same way; a voyage under way when the game was saved setting out again for free after loading, or giving
// back its supplies when it cannot.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class VoyageTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Voyage voy;
        readonly List<string> toasts = new List<string>();
        double flyX, flyZ;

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
            folk.Spawn(14);
            voy = Make();
            toasts.Clear(); flyX = flyZ = -1;
        }

        Voyage Make()
        {
            var v = new Voyage(land, lands, sites, works.Stock, folk) { FlyTo = (x, z) => { flyX = x; flyZ = z; } };
            v.Toast += (m, bad, secs) => toasts.Add(m);
            sites.YardInfo = v.Info;
            return v;
        }

        Building Yard(int i, int j, bool done = true)
        {
            var b = new Building { T = "shipyard", I = i, J = j, Done = done, Prog = done ? 1 : 0 };
            sites.List.Add(b); sites.IndexBuildings();
            return b;
        }

        // voyPath(b, k) in the prototype with a yard at these places
        static readonly Dictionary<string, string> ROUTES = new Dictionary<string, string>
        {
            { "3,1>1", "71 70 140 210 280 350 420 490 560 630 700 770 840 910 980 1050 1120 1190 1260 1330 1400 1470 1540 1610 1680 1750 1820 1890 1891 1961 1962 1963 2033 2103 2173" },
            { "3,1>2", "6 7 8 9 10 11 12 13 14 15 16 17 18 19 20 21 22 23 24 25 26 27 28 29 30 31 32 33 34 35 36 37 38 39 40 41 42 43 44 45 46 47 48 49 50 51 52 53 54 55 56 57 127" },
            { "17,14>1", "1210 1211 1212 1213 1214 1284 1354 1424 1494 1564 1565 1635 1705 1775 1845" },
            { "17,14>4", "1210 1211 1212 1213 1214 1215 1216 1217 1218 1288 1289 1290 1291 1292 1293 1294 1295 1296 1297 1298 1368 1438 1439 1440 1441 1442 1443 1444 1445 1515 1585 1655 1725 1795 1865 1935 2005 2075 2145 2215 2285 2355 2425 2495 2565 2635 2705 2775 2845 2915 2985 3055 3125" },
        };

        [Test]
        public void TheLandsAndTheirSupplies()
        {
            Assert.AreEqual(1, voy.NextLand()); Assert.AreEqual(0, voy.LandsOpen());
            var order = new List<int>();
            for (int k = voy.NextLand(); k != 0; k = voy.NextLand()) { order.Add(k); lands.Open[k] = true; }
            CollectionAssert.AreEqual(new[] { 1, 4, 2, 3, 5, 6, 7, 8 }, order);
            Assert.AreEqual(8, voy.LandsOpen());
            Assert.AreEqual("Все новые земли открыты: Южная, Дальняя и Тёплая земля, Горный, Лесной, Большой и Птичий остров, Коралловый атолл", voy.Info());
            lands.Open[4] = false;
            Assert.AreEqual("Открыто земель 7 из 8. Следующее плавание на дальний юг: Дерево 12 · Доски 16 · Камень 6 · Еда 20", voy.Info());

            Assert.AreEqual("Дерево 10 · Доски 12 · Еда 16", Voyage.CostText(Voyage.VOY_COST[1]));
            Assert.AreEqual("Доски 20 · Камень 12 · Еда 26", Voyage.CostText(Voyage.VOY_COST[8]));
            Assert.AreEqual("дерево +12, еда +12", Voyage.GiftText(Voyage.VOY_GIFT[1]));
            Assert.AreEqual("дерево +16, камень +16, еда +20", Voyage.GiftText(Voyage.VOY_GIFT[7]));
            works.Stock.Wood = 10; works.Stock.Planks = 11; works.Stock.Food = 99;
            Assert.AreEqual("Не хватает досок: нужно 12, есть 11", voy.Lack(Voyage.VOY_COST[1]));
            works.Stock.Planks = 12;
            Assert.AreEqual("", voy.Lack(Voyage.VOY_COST[1]));
            Assert.AreEqual("Коралловый атолл", Voyage.LANDS[8].Name);
        }

        [Test]
        public void TheRoutesAreThePrototypes()
        {
            foreach (var kv in ROUTES)
            {
                var a = kv.Key.Split('>'); var ij = a[0].Split(',');
                var b = Yard(int.Parse(ij[0]), int.Parse(ij[1]));
                var p = voy.Route(b, int.Parse(a[1]));
                Assert.IsNotNull(p, kv.Key);
                Assert.AreEqual(kv.Value, string.Join(" ", p), kv.Key);
                sites.List.Remove(b); sites.IndexBuildings();
            }
        }

        [Test]
        public void SailingToTheSouthernLand()
        {
            Assert.AreEqual("none", voy.Start(1), "no yard");
            var b = Yard(17, 14, false);
            Assert.AreEqual("none", voy.Start(1), "a yard still being built");
            b.Done = true; b.Rot = System.Math.PI / 2;
            Assert.IsFalse(voy.CanSail(sites.Hall)); Assert.IsTrue(voy.CanSail(b));
            Assert.AreEqual("Открыто земель 0 из 8. Следующее плавание на юг: Дерево 10 · Доски 12 · Еда 16", sites.Info(b));
            works.Stock.Wood = 0; works.Stock.Planks = 0; works.Stock.Stone = 0; works.Stock.Food = 0;
            Assert.AreEqual("lack", voy.Start(1));
            CollectionAssert.Contains(toasts, "Не хватает дерева: нужно 10, есть 0");
            works.Stock.Wood = 20; works.Stock.Planks = 20; works.Stock.Stone = 20; works.Stock.Food = 20;
            toasts.Clear();
            Assert.AreEqual("ok", voy.Start(1));
            Assert.AreEqual(10, works.Stock.Wood); Assert.AreEqual(8, works.Stock.Planks); Assert.AreEqual(20, works.Stock.Stone); Assert.AreEqual(4, works.Stock.Food);
            CollectionAssert.Contains(toasts, "Корабль сошёл со стапеля и поплыл на юг. Следите за облаками!");
            Assert.AreEqual("out", voy.St); Assert.AreEqual(1, voy.K); Assert.AreEqual(ROUTES["17,14>1"], string.Join(" ", voy.Path));
            Assert.AreEqual(1210 % land.W + .5, voy.X); Assert.AreEqual(1210 / land.W + .5, voy.Z);
            Assert.AreEqual(System.Math.PI / 2, voy.Rot, 1e-12); Assert.AreEqual(1.2, voy.Wait, 1e-12);
            Assert.AreEqual("none", voy.Start(4), "one voyage at a time");
            Assert.IsFalse(voy.CanSail(b)); Assert.AreEqual(1, voy.SaveK);
            Assert.AreEqual("Корабль в плавании: плывёт на юг", sites.Info(b));

            // waiting 1.2 s on the slipway, then 1.25 a second along the route
            voy.Update(1.1);
            Assert.AreEqual(0, voy.Pi);
            voy.Update(.2);
            Assert.AreEqual(1, voy.Pi, "at the first cell already");
            double x0 = voy.X; voy.Update(.4);
            Assert.AreEqual(x0 + .5, voy.X, 1e-9, "toward the next cell, 1.25 a second");
            int steps = 0;
            while (voy.St == "out") { voy.Update(.05); Assert.That(++steps, Is.LessThan(1000)); }
            Assert.AreEqual(1845 % land.W + .5, voy.X, 1e-9); Assert.AreEqual(1845 / land.W + .5, voy.Z, 1e-9);

            // the clouds part over the land
            Assert.AreEqual("land", voy.St); Assert.IsTrue(lands.LandOpen(1));
            Assert.AreEqual(22, works.Stock.Wood); Assert.AreEqual(16, works.Stock.Food);
            Assert.IsTrue(folk.ChronKeys.Contains("land1")); Assert.That(folk.FestT, Is.GreaterThan(9));
            CollectionAssert.Contains(toasts, "Корабль доплыл до новой земли «Южная земля»: облака расходятся! Проложите туда мост, чтобы жители могли там строить. Корабль привёз: дерево +12, еда +12");
            Assert.AreEqual(22, flyX); Assert.AreEqual(33.6, flyZ);
            if (sites.List.Exists(x => x.T == "manor" && x.Ruin)) Assert.AreEqual("На земле «Южная земля» видны руины: старая усадьба. Когда туда проведут мост, их можно восстановить", voy.RuinNote);
            else Assert.IsNull(voy.RuinNote);
            Assert.AreEqual("Корабль у берега новой земли", sites.Info(b));

            // three seconds by the shore, then back the same way
            voy.Update(2.9); Assert.AreEqual("land", voy.St);
            voy.Update(.2); Assert.AreEqual("back", voy.St); Assert.AreEqual(1845, voy.Path[0]);
            Assert.AreEqual("Корабль возвращается на верфь", sites.Info(b));
            steps = 0;
            while (voy.St == "back") { voy.Update(.05); Assert.That(++steps, Is.LessThan(1000)); }
            Assert.AreEqual("none", voy.St); Assert.AreEqual(1210 % land.W + .5, voy.X, 1e-9); Assert.AreEqual(1210 / land.W + .5, voy.Z, 1e-9);
            Assert.IsNull(voy.RuinNote, "the ruin's toast told by now");
            if (sites.List.Exists(x => x.T == "manor" && x.Ruin)) CollectionAssert.Contains(toasts, "На земле «Южная земля» видны руины: старая усадьба. Когда туда проведут мост, их можно восстановить");
            Assert.AreEqual(4, voy.NextLand()); Assert.IsTrue(voy.CanSail(b));
            Assert.AreEqual("none", voy.Start(1), "an open land");
        }

        [Test]
        public void AfterLoading()
        {
            var b = Yard(17, 14);
            works.Stock.Wood = 0; works.Stock.Planks = 0; works.Stock.Stone = 0; works.Stock.Food = 0;
            voy.Pend = 2;
            Assert.AreEqual(2, voy.SaveK); Assert.IsFalse(voy.CanSail(b));
            voy.Update(2.4);
            Assert.AreEqual("none", voy.St);
            voy.Update(.2);
            Assert.AreEqual("out", voy.St); Assert.AreEqual(2, voy.K); Assert.AreEqual(0, voy.Pend);
            Assert.AreEqual(0, works.Stock.Planks, "free: it was paid before the save");

            // no yard to sail from: the supplies come back
            sites.List.Remove(b); sites.IndexBuildings();
            var v2 = Make(); v2.Pend = 4;
            v2.Update(3);
            Assert.AreEqual("none", v2.St); Assert.AreEqual(0, v2.Pend);
            Assert.AreEqual(12, works.Stock.Wood); Assert.AreEqual(16, works.Stock.Planks); Assert.AreEqual(6, works.Stock.Stone); Assert.AreEqual(20, works.Stock.Food);
            CollectionAssert.Contains(toasts, Voyage.BACK_HOME);

            // a land opened meanwhile: nothing to do
            var v3 = Make(); lands.Open[3] = true; v3.Pend = 3;
            v3.Update(3);
            Assert.AreEqual(0, v3.Pend); Assert.AreEqual(12, works.Stock.Wood);
        }
    }
}
