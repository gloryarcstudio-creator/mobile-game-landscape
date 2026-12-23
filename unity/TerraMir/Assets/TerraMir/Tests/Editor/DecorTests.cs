// Checks the decorations (step U42) against the running prototype: DECOR, DECOR_GROUPS and NEW_DEC as exported, decorAt's
// answers on cells of a new game (free, short of stone, water, the hall, a tree, the island, the jetty away from the
// shore), lowShore and waterRot on the map, decRot's quarter turns, what the catalogue lists before the first delivery,
// paying and clearAt's refund (wood and stone, not planks), comfort from decorations near a house, the fence's rails,
// the save, and the meshes in decormesh.bytes. Step U43: moving one for free (dragStart, dragMove's decorWhy, dragEnd).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class DecorTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Decor decor; List<string> said;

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
            folk.Bay = new Bay(land, sites, works.Stock) { Folk = folk };
            folk.Spawn(5);
            decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, sites);
            said = new List<string>();
            decor.Toast += (m, bad) => said.Add(m);
        }

        int C(int i, int j) => land.Idx(i, j);

        [Test]
        public void TheTable()
        {
            Assert.AreEqual(85, decor.Set.kinds.Length);
            Assert.AreEqual(5, decor.Set.kinds.Count(d => d.rare));
            CollectionAssert.AreEqual(new[] { "Уют у дома", "Отдых", "Для детей", "Двор и огород", "Птицы", "У воды" }, decor.Set.groups.Select(g => g.name).ToArray());
            CollectionAssert.AreEqual(new[] { 16, 17, 15, 23, 4, 5 }, decor.Set.groups.Select(g => g.keys.Length).ToArray());
            var f = decor.Kinds["flower"];
            Assert.AreEqual("Клумба", f.name); Assert.AreEqual(10, f.t); Assert.AreEqual(1, f.wood); Assert.AreEqual("Цветы у дома.", f.desc);
            Assert.AreEqual("fence", decor.ByT[14].k);
            Assert.AreEqual("Дерево 1 · Камень 1", Decor.CostText(decor.Kinds["lantern"]));
            Assert.IsTrue(decor.IsNew("ringtoss")); Assert.IsFalse(decor.IsNew("flower"));
        }

        [Test]
        public void WhereOneMayStand()
        {
            Assert.AreEqual(new[] { 12, 13 }, new[] { sites.Hall.I, sites.Hall.J });
            Assert.AreEqual("", decor.Why(C(15, 13), "flower"));
            Assert.AreEqual("Не хватает камня: нужно 1, есть 0", decor.Why(C(15, 13), "lantern"));
            Assert.AreEqual("На воде украшения не ставят", decor.Why(C(22, 11), "flower"));
            Assert.AreEqual("Место занято", decor.Why(C(12, 13), "flower"));
            Assert.AreEqual(1, land.Obj[C(8, 6)]);
            Assert.AreEqual("Здесь уже что-то есть", decor.Why(C(8, 6), "flower"));
            Assert.AreEqual("Эта земля ещё скрыта облаками", decor.Why(C(25, 12), "flower"));
            Assert.AreEqual(Decor.SHORE_WHY, decor.Why(C(15, 13), "jetty"));

            var low = Enumerable.Range(0, land.N).Where(decor.LowShore).ToList();
            Assert.AreEqual(141, low.Count, "lowShore in a new game");
            CollectionAssert.AreEqual(new[] { 72, 73, 74, 75, 76 }, low.Take(5).ToArray());
            Assert.AreEqual("Не хватает досок: нужно 1, есть 0", decor.Why(low[0], "jetty"));
            Assert.AreEqual("", decor.Why(low[0], "boat"));
            Assert.AreEqual(Math.PI, decor.WaterRot(low[0]), 1e-12);
            Assert.AreEqual(76.96902001294997, low.Take(40).Sum(c => decor.WaterRot(c)), 1e-9);
            double turns = 0;
            for (int c = 0; c < 2000; c++) turns += decor.Rot(c);
            Assert.AreEqual(3973 * Math.PI / 2, turns, 1e-6, "decRot's quarter turns");
        }

        [Test]
        public void TheCatalogueBeforeTheFirstDelivery()
        {
            var plain = decor.Set.kinds.Where(d => !d.rare).ToList();
            Assert.AreEqual(42, plain.Count(d => Decor.Listed(d, 0, false)));
            Assert.AreEqual(46, plain.Count(d => Decor.Listed(d, 0, true)), "stone ones once stone is known");
            Assert.AreEqual(80, plain.Count(d => Decor.Listed(d, 1, false)));
            Assert.IsFalse(Decor.Listed(decor.Kinds["statue"], 5, true), "a rare one comes with the ship");
            Assert.IsFalse(folk.Bay.Stones);
            var q = new Building { T = "quarry", I = 15, J = 12 };
            sites.List.Add(q); sites.IndexBuildings(); sites.Finish(q);
            Assert.IsTrue(folk.Bay.Stones, "a finished quarry makes stone known");
        }

        [Test]
        public void PayAndTakeAway()
        {
            var st = works.Stock;
            int c = C(15, 13), ver = land.ObjVersion;
            Assert.IsTrue(decor.Place(c, "flower"));
            Assert.AreEqual(10, land.Obj[c]); Assert.AreEqual(9, st.Wood); Assert.Greater(land.ObjVersion, ver);
            Assert.IsFalse(decor.Place(c, "bench"));
            Assert.AreEqual("Здесь уже что-то есть", said.Last());
            Assert.IsTrue(decor.Remove(c));
            Assert.AreEqual(0, land.Obj[c]); Assert.AreEqual(10, st.Wood);
            Assert.AreEqual("Убрано, ресурсы вернулись", said.Last());
            Assert.IsFalse(decor.Remove(C(8, 6)), "a tree is not a decoration");

            st.Wood = 5; st.Planks = 2;
            Assert.IsTrue(decor.Place(c, "arch"));   // 1 wood, 2 planks
            CollectionAssert.AreEqual(new[] { 4, 0 }, new[] { st.Wood, st.Planks });
            Assert.IsTrue(decor.Remove(c));
            CollectionAssert.AreEqual(new[] { 5, 0 }, new[] { st.Wood, st.Planks }, "planks do not come back");
        }

        [Test]
        public void DecorationsNearAHouseAreCozy()
        {
            land.Obj[C(15, 13)] = 10;
            Assert.AreEqual(0, sites.Comfort(), "no house yet");
            sites.List.Add(new Building { T = "house", I = 12, J = 10, Done = true, Prog = 1, Style = "cottage" });
            Assert.AreEqual(1, sites.Comfort(), "15,13 is within 12-3..12+4, 10-3..10+4");
            land.Obj[C(17, 13)] = 12;
            Assert.AreEqual(1, sites.Comfort(), "17 is past 12+4");
            land.Obj[C(9, 7)] = 15;
            Assert.AreEqual(2, sites.Comfort());
            land.Obj[C(8, 7)] = 15;
            Assert.AreEqual(2, sites.Comfort(), "8 is past 12-3");
            sites.List.Add(new Building { T = "house", I = 13, J = 11, Done = true, Prog = 1, Style = "cottage" });
            Assert.AreEqual(3, sites.Comfort(), "one decoration counts once, even near two houses: 17,13 now counts");
        }

        [Test]
        public void TheFenceJoinsItsNeighbours()
        {
            int a = C(15, 13), b = C(16, 13);
            Assert.AreEqual(land.Heights[a], land.Heights[b]);
            land.Obj[a] = 14;
            var lone = decor.Rails(a);
            Assert.AreEqual(2, lone.Count, "a lone post: rails both ways along x");
            land.Obj[b] = 14;
            Assert.AreEqual(1, decor.Rails(a).Count);
            Assert.AreEqual(1, decor.Rails(b).Count);
            var r = decor.Rails(a)[0];
            Assert.AreEqual(0, r[0], .2, "toward +x");
            Assert.AreEqual(1.02, r[1], .2, "half a cell long, as 0.5 scaled to 1");
        }

        [Test]
        public void DecorationsAreSaved()
        {
            Assert.IsTrue(decor.Place(C(15, 13), "flower"));
            folk.Bay.Stones = true;
            var s = SaveGame.Capture(land, lands, works, sites, folk);
            string json = JsonUtility.ToJson(s);
            StringAssert.Contains("\"stones\":true", json);
            land.Obj[C(15, 13)] = 0; folk.Bay.Stones = false;
            Assert.IsTrue(SaveGame.Apply(JsonUtility.FromJson<SaveData>(json), land, lands, works, sites, folk));
            Assert.AreEqual(10, land.Obj[C(15, 13)]);
            Assert.IsTrue(folk.Bay.Stones);
        }

        [Test]
        public void TheMeshes()
        {
            var list = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/decormesh").bytes);
            Assert.AreEqual(81, list.Count(m => m.Type.StartsWith("dec_")), "80 decorations and the fence's rail");
            var by = list.ToDictionary(m => m.Type, m => m.N);
            Assert.AreEqual(492, by["dec_10"]);
            Assert.AreEqual(72, by["dec_14"], "the fence post");
            Assert.AreEqual(72, by["dec_rail"]);
            Assert.AreEqual(4572, by["dec_56"], "the apple tree, its moving parts at rest");
            foreach (var d in decor.Set.kinds.Where(kd => !kd.rare)) Assert.IsTrue(by.ContainsKey("dec_" + d.t), d.k);
            foreach (var m in list) Assert.AreEqual(0, m.N % 3, m.Type);
            // step U60: bare looks of the kinds whose moving parts have their own views, as refreshObjects places them
            int[] bareT = { 54, 56, 57, 58, 59, 60, 62, 64, 67, 69, 73, 74, 76, 77, 78, 79, 80, 84, 85, 86, 88, 89, 91 };
            int[] bareN = { 588, 732, 432, 1752, 696, 798, 1596, 240, 276, 1380, 552, 840, 1800, 492, 1194, 1404, 1428, 1392, 1389, 948, 1140, 1416, 504 };
            CollectionAssert.AreEquivalent(bareT.Select(t => "bare_" + t), list.Where(m => m.Type.StartsWith("bare_")).Select(m => m.Type));
            for (int q = 0; q < bareT.Length; q++)
            {
                Assert.AreEqual(bareN[q], by["bare_" + bareT[q]], "bare_" + bareT[q]);
                Assert.Less(by["bare_" + bareT[q]], by["dec_" + bareT[q]], "without its moving parts");
            }
        }

        [Test]
        public void MoveOneForFree()
        {
            Assert.AreEqual(". Нажмите на свободную клетку. Переставить можно бесплатно, а если убрать, ресурсы вернутся.", Decor.HINT_TAIL);
            Assert.IsFalse(decor.AnyPlaced());
            int a = C(15, 13), b = C(16, 14);
            Assert.IsTrue(decor.Place(a, "flower"));
            Assert.IsTrue(decor.AnyPlaced());
            int n = 0; decor.Points((c, x, y, z) => n++);
            Assert.AreEqual(1, n);
            Assert.IsFalse(decor.Lift(C(8, 6)), "a tree stays");
            Assert.IsTrue(decor.Lift(a));
            CollectionAssert.AreEqual(new[] { a, 10, a }, new[] { decor.Lifted, decor.LiftedT, decor.Over });
            Assert.AreEqual("", decor.Spot(a, 10, a), "decorWhy(c, from): its own cell is fine");
            decor.Hover(C(12, 13)); Assert.AreEqual("Место занято", decor.OverWhy);
            decor.Hover(C(22, 11)); Assert.AreEqual("На воде украшения не ставят", decor.OverWhy);
            decor.Hover(C(8, 6)); Assert.AreEqual("Здесь уже что-то есть", decor.OverWhy);
            decor.Hover(b); Assert.AreEqual("", decor.OverWhy);
            Assert.IsTrue(decor.Drop(true));
            CollectionAssert.AreEqual(new[] { 0, 10, -1, 9 }, new[] { land.Obj[a], land.Obj[b], decor.Lifted, works.Stock.Wood }, "moved, and free");

            Assert.IsTrue(decor.Lift(b));
            decor.Hover(C(12, 13));
            Assert.IsFalse(decor.Drop(true));
            Assert.AreEqual("Место занято. Украшение вернулось на место", said.Last());
            Assert.AreEqual(10, land.Obj[b]);
            Assert.IsTrue(decor.Lift(b));
            decor.Hover(a);
            Assert.IsFalse(decor.Drop(false), "two fingers or a lost pointer put it back");
            Assert.AreEqual(10, land.Obj[b]); Assert.AreEqual(0, land.Obj[a]);
        }

        [Test]
        public void TheShoreOnesStayOnTheShore()
        {
            int src = 72, dst = 74;
            Assert.IsTrue(decor.LowShore(src) && decor.LowShore(dst));
            Assert.AreEqual(1, land.Obj[73], "73 has something on it in a new game");
            Assert.IsTrue(decor.Place(src, "boat"));
            Assert.IsTrue(decor.Lift(src));
            Assert.AreEqual(33, decor.LiftedT);
            decor.Hover(C(15, 13)); Assert.AreEqual(Decor.SHORE_WHY, decor.OverWhy);
            decor.Hover(73); Assert.AreEqual("Здесь уже что-то есть", decor.OverWhy);
            decor.Hover(dst); Assert.AreEqual("", decor.OverWhy);
            Assert.AreEqual(Math.PI, decor.HoverRot(dst), 1e-12, "facing the water");
            Assert.IsTrue(decor.Drop(true));
            Assert.AreEqual(33, land.Obj[dst]); Assert.AreEqual(Math.PI, decor.Rot(dst), 1e-12);
        }

        [Test]
        public void ALiftedFenceLetsGo()
        {
            int a = C(15, 13), b = C(16, 13);
            land.Obj[a] = land.Obj[b] = 14;
            Assert.AreEqual(1, decor.Rails(b).Count);
            Assert.IsTrue(decor.Lift(a));
            Assert.AreEqual(2, decor.Rails(b).Count, "its neighbour stands alone while it is carried");
            decor.Drop(false);
            Assert.AreEqual(1, decor.Rails(b).Count);
        }

        // step U697: whatever can be put down can be seen: the trade ship's rarities had no mesh and stood on the map unseen
        [Test]
        public void EveryDecorationHasItsMesh()
        {
            var has = new HashSet<string>(); foreach (string file in new[] { "decormesh", "raremesh" }) foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/" + file).bytes)) { Assert.IsTrue(has.Add(b.Type), b.Type + " twice"); Assert.Greater(b.N, 30); }
            foreach (var d in decor.Kinds.Values) Assert.IsTrue(has.Contains("dec_" + d.t), d.k); foreach (string k in TradeShip.RARE) Assert.IsTrue(decor.Kinds[k].rare, k);
        }
    }
}
