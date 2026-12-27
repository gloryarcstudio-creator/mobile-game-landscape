// A finished building goes to another place (step U847).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class RelocateTests
    {
        Construction town; Folk folk; LandShape land; string said;

        [SetUp]
        public void Town()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
            land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works) { NowSeconds = () => 1000000 }; town.Campaign.Stage = 2;
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin);
            town.IndexBuildings(); folk = town.Folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town }; folk.Spawn(9); var s = town.Stock; s.Wood = s.Stone = s.Planks = 500; s.Furn = s.Cloth = 0; s.Food = 6; s.Coins = 40; said = ""; town.Toast += (m, bad) => said = m;
        }

        Building Build(string kind)
        {
            Assert.IsTrue(town.SuggestSpot(kind, out int i, out int j), kind); var b = town.Place(i, j, kind); Assert.IsNotNull(b, kind + ": " + said); b.Done = true; b.Prog = 1; return b;
        }

        // every place where it may go, looked for from the hall outwards
        (int, int) Other(Building b, int apart = 3)
        {
            var h = town.Hall; for (int r = 3; r < 40; r++) for (int j = h.J - r; j <= h.J + r; j++) for (int i = h.I - r; i <= h.I + r; i++)
                if (System.Math.Max(System.Math.Abs(i - h.I), System.Math.Abs(j - h.J)) == r && System.Math.Max(System.Math.Abs(i - b.I), System.Math.Abs(j - b.J)) >= apart && town.MoveCheck(b, i, j) == "") return (i, j);
            Assert.Fail("no place for " + b.T); return default;
        }

        void Indexed()
        {
            var want = new byte[land.N]; for (int c = 0; c < land.N; c++) if (land.NeighbourAt(c)) want[c] = LandShape.THEIRS;      // step U980
            for (int k = 0; k < town.List.Count; k++) foreach (int c in town.Cells(town.List[k].T, town.List[k].I, town.List[k].J)) want[c] = (byte)(k + 1);
            CollectionAssert.AreEqual(want, land.Bld);
        }

        [Test]
        public void WhatStaysAndWhatGoes()
        {
            Assert.AreNotEqual("", Construction.MoveRefusal(town.Hall)); foreach (var b in town.List.Where(b => Construction.Kinds[b.T].Restore != null)) Assert.AreNotEqual("", Construction.MoveRefusal(b), b.T);
            foreach (string t in new[] { "pier", "shipyard", "boats" }) Assert.AreNotEqual("", Construction.MoveRefusal(new Building { T = t, Done = true }), t);
            foreach (string t in new[] { "house", "lumber", "sawmill", "market", "portbank" }) Assert.AreEqual("", Construction.MoveRefusal(new Building { T = t, Done = true }), t);
            Assert.IsNull(town.Move(town.Hall, 20, 20)); Assert.AreEqual(Construction.MoveRefusal(town.Hall), said);
        }

        [Test]
        public void AHouseTakesItsFolkAlong()
        {
            var b = Build("house"); b.Lvl = 2; town.Settle(); var lived = town.HomeFolk(b).ToArray(); Assert.Greater(lived.Length, 0); int k = town.List.IndexOf(b), all = town.List.Count, wood = town.Stock.Wood, coins = town.Stock.Coins; var cells = town.Cells("house", b.I, b.J); Building was = null, now = null; town.Moved = (o, n) => { was = o; now = n; };
            var (i, j) = Other(b); int version = town.Version; var m = town.Move(b, i, j); Assert.IsNotNull(m, said); Assert.AreSame(b, was); Assert.AreSame(m, now); Assert.AreNotSame(b, m, "for the scenes one house is gone and another has come"); Assert.AreEqual((i, j, 2, true), (m.I, m.J, m.Lvl, m.Done)); Assert.AreEqual(all, town.List.Count); Assert.AreSame(m, town.List[k]);
            Assert.AreEqual((wood, coins), (town.Stock.Wood, town.Stock.Coins), "it is free"); town.Settle(); CollectionAssert.AreEqual(lived, town.HomeFolk(m)); foreach (int c in cells) if (!town.Cells("house", i, j).Contains(c)) Assert.AreEqual(0, land.Bld[c]); Assert.Greater(town.Version, version); Indexed(); StringAssert.Contains("на новом месте", said);
            var back = town.Move(m, b.I, b.J); Assert.IsNotNull(back, "its old place is free again: " + said); town.Settle(); CollectionAssert.AreEqual(lived, town.HomeFolk(back)); Indexed();
        }

        [Test]
        public void ItsOwnPlaceDoesNotStandInTheWay()
        {
            var b = Build("house"); Assert.AreEqual("Здание уже стоит здесь", town.MoveCheck(b, b.I, b.J)); foreach (int c in town.Cells("house", b.I, b.J)) { land.Heights[c + 2] = land.Heights[c]; land.Obj[c + 2] = 0; land.Rock[c + 2] = 0; }
            var before = land.Bld.ToArray(); Assert.AreEqual("", town.MoveCheck(b, b.I + 1, b.J)); CollectionAssert.AreEqual(before, land.Bld, "to ask changes nothing"); Assert.AreEqual("Место занято", town.MoveCheck(b, town.Hall.I, town.Hall.J)); Assert.IsNull(town.Move(b, town.Hall.I, town.Hall.J)); Assert.Contains(b, town.List); CollectionAssert.AreEqual(before, land.Bld);
            Assert.IsNotNull(town.Move(b, b.I + 1, b.J), said); Indexed(); Assert.AreEqual("Этого здания уже нет", town.MoveCheck(b, b.I, b.J));
        }

        [Test]
        public void TheWorkersGoOnWorkingThere()
        {
            var b = Build("lumber"); Assert.IsTrue(folk.AddWorker(b, Construction.MaxW(b))); var who = folk.People.Where(f => f.Role == b).ToArray(); Assert.AreEqual(1, who.Length); b.KeepW = 1; var (i, j) = Other(b); var m = town.Move(b, i, j);
            CollectionAssert.AreEqual(who, folk.People.Where(f => f.Role == m)); Assert.IsFalse(folk.People.Any(f => f.Role == b)); Assert.AreEqual(1, m.KeepW); double t = 0; for (int n = 0; n < 3000; n++) folk.Update(.05, t += .05); Assert.AreSame(m, who[0].Role);
        }

        [Test]
        public void TheOnlyOneOfItsKindAndTheTill()
        {
            var b = Build("songcourt"); b.VenueSince = 12345; var (i, j) = Other(b, 5); var m = town.Move(b, i, j); Assert.IsNotNull(m, said); Assert.AreEqual(12345, m.VenueSince, "the till goes along"); Indexed();
        }

        [Test]
        public void AHouseKeepsItsLook([Values("house", "bayForest", "bayStone", "bayAttic", "bayForest2", "bayStone2", "bayStilt", "bayStilt2")] string kind)
        {
            var d = Construction.Designs[kind]; var b = new Building { T = "house", Style = d.Style, Lvl = d.Level, Done = true }; string k = Construction.KindOf(b); Assert.AreEqual((d.Style, d.Level), (Construction.Designs[k].Style, Construction.Designs[k].Level)); Assert.AreEqual("lumber", Construction.KindOf(new Building { T = "lumber" }));
        }

        [Test]
        public void AWishGoesWithItsBuildingAndAChildWithItsHouse()
        {
            var rig = new Wish { bt = "house", i = 10, j = 12 }; var was = new Building { T = "house", I = 10, J = 12 }; var now = new Building { T = "house", I = 20, J = 22 }; var w = new Wishes(land, town.Lands, town, folk) { Now = rig };
            w.Moved(new Building { T = "house", I = 11, J = 12 }, now); Assert.AreEqual((10, 12), (w.Now.i, w.Now.j), "another house"); w.Moved(was, now); Assert.AreEqual((20, 22), (w.Now.i, w.Now.j));
        }

        [Test]
        public void TheCardOffersIt()
        {
            var b = Build("lumber"); Assert.AreEqual(1, BuildingCard.Of(b, town).Acts.Count(a => a.What == BuildingCard.Do.Move)); Assert.AreEqual(0, BuildingCard.Of(town.Hall, town).Acts.Count(a => a.What == BuildingCard.Do.Move)); Assert.AreEqual(0, BuildingCard.Of(b, town).Acts.Count(a => a.What == BuildingCard.Do.Cancel));
            b.Done = false; b.Prog = .4; var c = BuildingCard.Of(b, town); Assert.AreEqual(1, c.Acts.Count(a => a.What == BuildingCard.Do.Move)); Assert.AreEqual("Отменить", c.Acts.Single(a => a.What == BuildingCard.Do.Cancel).Text); c.Reword(BuildingCard.Do.Cancel, "Точно?"); Assert.AreEqual("Точно?", c.Acts.Single(a => a.What == BuildingCard.Do.Cancel).Text);
        }

        // ---------- step U850 ----------

        Building Site(string kind) { Assert.IsTrue(town.SuggestSpot(kind, out int i, out int j), kind); var b = town.Place(i, j, kind); Assert.IsNotNull(b, kind + ": " + said); return b; }
        (int, int, int) Goods => (town.Stock.Wood, town.Stock.Planks, town.Stock.Stone);

        [Test]
        public void ASiteGoesOnWhereItIsPutDown()
        {
            var b = Site("house"); b.Prog = .4; b.BuildSince = 999980; int left = town.LeftSeconds(b); Assert.Greater(left, 0); var (i, j) = Other(b); var m = town.Move(b, i, j); Assert.IsNotNull(m, said); Assert.AreEqual((false, .4, 999980L), (m.Done, m.Prog, m.BuildSince)); Indexed(); StringAssert.Contains("стройка", said); Assert.AreEqual(left, town.LeftSeconds(m));
        }

        [Test]
        public void EverythingComesBackFromASiteCalledOff([Values("house", "bayForest", "bayForest2", "bayStone2", "lumber", "sawmill", "school")] string kind)
        {
            Assert.IsTrue(town.SuggestSpot(kind, out int i, out int j), kind); if (Construction.Big(kind)) foreach (int c in town.Cells(kind, i, j)) land.Obj[c] = 0; int all = town.List.Count; Construction.Designs.TryGetValue(kind, out var design);
            var b = new Building { T = design != null ? "house" : kind, Style = design?.Style, Lvl = design?.Level ?? 1, NewTier = design != null && design.Level > 1, I = i, J = j, Prog = .7 }; town.List.Add(b); town.IndexBuildings(); folk.Wake(); double t = 0; for (int n = 0; n < 200; n++) folk.Update(.05, t += .05);
            var now = Goods; var back = Construction.CancelBack(b); Assert.IsTrue(Construction.CanCancel(b)); Assert.IsTrue(town.Cancel(b)); Assert.AreEqual((now.Item1 + back[0], now.Item2 + back[1], now.Item3 + back[2]), Goods); var d = Construction.Kinds[kind]; CollectionAssert.AreEqual(new[] { d.Wood, d.Planks, d.Stone }, back); Assert.AreEqual(all, town.List.Count); Indexed(); Assert.IsFalse(folk.People.Any(f => f.JobB == b && f.JobKind == "build")); Assert.IsFalse(town.Cancel(b), "only once");
        }

        [Test]
        public void WhatWasPaidIsWhatComesBack()
        {
            var journal = folk.Journal = new Journal(land, town.Lands, town.Works, town, folk);
            var had = Goods; var b = Site("house"); Assert.AreNotEqual(had, Goods); Assert.IsTrue(town.Cancel(b)); Assert.AreEqual(had, Goods); StringAssert.Contains("отменена", said); string finds = string.Join(",", journal.Finds); for (int n = 0; n < 60; n++) Assert.IsTrue(town.Cancel(Site("house"))); Assert.AreEqual(had, Goods); Assert.AreEqual(finds, string.Join(",", journal.Finds), "to begin and call off brings no finds");
        }

        [Test]
        public void ABuildingBeingMadeLargerIsWhatItWas()
        {
            var b = Build("lumber"); folk.AddWorker(b, 2); var had = Goods; Assert.IsTrue(town.Upgrade(b), said); Assert.AreNotEqual(had, Goods); Assert.IsFalse(folk.People.Any(f => f.Role == b)); Assert.IsTrue(town.Cancel(b)); Assert.AreEqual(had, Goods); Assert.AreEqual((1, true), (b.Lvl, b.Done)); Assert.Contains(b, town.List); Assert.AreEqual(1, folk.People.Count(f => f.Role == b), "the worker comes back"); Assert.IsNotNull(Construction.UpCost(b), "it can be begun again");
            var h = Build("house"); had = Goods; Assert.IsTrue(town.Upgrade(h), said); Assert.IsTrue(town.Cancel(h)); Assert.AreEqual(had, Goods); Assert.AreEqual((1, true), (h.Lvl, h.Done));
        }

        [Test]
        public void WhatCannotBeCalledOff()
        {
            Assert.IsFalse(Construction.CanCancel(town.Hall)); Assert.IsFalse(Construction.CanCancel(Build("house"))); var old = town.List.First(b => Construction.Kinds[b.T].Restore != null); Assert.IsFalse(Construction.CanCancel(old)); old.Ruin = false; old.Done = false; Assert.IsFalse(Construction.CanCancel(old), "an old place being restored"); Assert.IsFalse(town.Cancel(old));
        }

        // step U898
        [Test]
        public void AHouseKeepsItsLookAndIsTheOneInTheMenu()
        {
            var seen = new HashSet<string>(); for (int n = 0; n < 3; n++)
            {
                int look = town.NextLook("house"); var b = Build("house"); Assert.AreEqual(look, b.Look); string name = Construction.MeshName(b.T, b.I, b.J, b.Lvl, b.Style, b.Look); Assert.AreEqual(Construction.HouseMesh("cottage", 1, look - 1), name); Assert.IsTrue(seen.Add(name), "three houses, three looks");
                for (int k = 0; k < 3; k++) { var (i, j) = Other(b); b = town.Move(b, i, j); Assert.IsNotNull(b, said); Assert.AreEqual(name, Construction.MeshName(b.T, b.I, b.J, b.Lvl, b.Style, b.Look)); }
            }
            var old = Build("house"); old.Look = 0; string was = Construction.MeshName(old.T, old.I, old.J, old.Lvl, old.Style, old.Look); Assert.AreEqual(Construction.MeshName("house", old.I, old.J), was, "a house of an old save looks as it did");
            var (x, y) = Other(old); old = town.Move(old, x, y); Assert.AreEqual(was, Construction.MeshName(old.T, old.I, old.J, old.Lvl, old.Style, old.Look)); Assert.AreEqual(0, town.NextLook("sawmill")); Assert.AreEqual(0, Build("lumber").Look);
        }
    }
}
