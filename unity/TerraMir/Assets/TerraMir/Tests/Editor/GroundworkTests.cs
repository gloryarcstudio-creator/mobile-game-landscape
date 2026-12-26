// Step U885: a place made ready for a building: what has to be done there is found, the residents fell the trees, the ground is made level for
// stone and the building is begun; the land that was only looked at stays as it was.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class GroundworkTests
    {
        LandShape land; Construction town; Folk folk; Earthworks works; Groundwork ground; double t; readonly List<string> told = new List<string>();

        [SetUp]
        public void Town()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
            land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin);
            town.IndexBuildings(); t = 0; told.Clear();
            folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town, Zones = true, Shifts = true }; town.Folk = folk; folk.Spawn(3); town.Stock.Wood = town.Stock.Stone = town.Stock.Planks = 60;
            ground = new Groundwork(town, land, works) { Toast = (m, bad) => told.Add(m) };
        }
        void Run(double seconds) { for (double s = 0; s < seconds; s += .1) { t += .1; folk.Update(.1, t); ground.Update(.1); } }
        // every free level place near the hall is taken by a flower bed
        void Crowd() { for (int k = 0; k < 400 && town.SuggestSpot("house", out int i, out int j); k++) land.Obj[land.Idx(i, j)] = 11; Assert.IsFalse(town.SuggestSpot("house", out _, out _)); }

        [Test]
        public void WhereNothingIsFreeThePlaceWithTheLeastWorkIsOffered()
        {
            Assert.IsTrue(town.SuggestSpot("house", out int fi, out int fj)); Assert.IsNull(ground.Of("house", fi, fj), "nothing to be done there"); Crowd();
            var heights = (int[])land.Heights.Clone(); var things = (byte[])land.Obj.Clone(); var p = ground.Suggest("house"); Assert.IsNotNull(p); Assert.AreNotEqual("", town.PlaceCheck(p.I, p.J, "house"));
            CollectionAssert.AreEqual(heights, land.Heights); CollectionAssert.AreEqual(things, land.Obj);
            Assert.LessOrEqual(p.Stone, 60); foreach (int c in p.Clear) Assert.IsTrue(Construction.NatObj(land.Obj[c])); StringAssert.EndsWith("начнут стройку", ground.Words(p)); StringAssert.DoesNotContain("  ", ground.Words(p));
        }

        [Test]
        public void TheResidentsClearItAndTheBuildingIsBegun([Values(false, true)] bool allAtWork)
        {
            Assert.IsTrue(town.SuggestSpot("house", out int i, out int j)); land.Obj[land.Idx(i, j)] = (byte)Flora.T_TREE; land.Obj[land.Idx(i + 1, j + 1)] = (byte)Flora.T_BOULDER; int c = land.Idx(i + 1, j); land.Heights[c]++; land.SetTarget(c, land.Heights[c]);
            if (allAtWork) { var hut = new Building { T = "lumber", I = 2, J = 5, Done = true, Lvl = 1 }; town.List.Add(hut); foreach (var f in folk.People) f.Role = hut; }
            var p = ground.Of("house", i, j); Assert.IsNotNull(p); Assert.AreEqual(2, p.Clear.Count); Assert.AreEqual(1, p.Levels.Count); int stone = town.Stock.Stone; Building begun = null; ground.Begun = b => begun = b;
            Assert.IsTrue(ground.Order(p)); Assert.AreEqual(1, ground.Orders.Count); Run(120); Assert.AreEqual(0, ground.Orders.Count); Assert.AreEqual(0, folk.Called.Count);
            Assert.IsNotNull(begun); Assert.AreEqual((i, j), (begun.I, begun.J)); foreach (int q in town.Cells("house", i, j)) Assert.AreEqual(land.Heights[land.Idx(i, j)], land.Heights[q]); Assert.LessOrEqual(town.Stock.Stone, stone - p.Stone + 3 * Folk.GAIN_ROCK);
        }

        [Test]
        public void AMarkTakenAwayCallsItOff()
        {
            Assert.IsTrue(town.SuggestSpot("house", out int i, out int j)); int c = land.Idx(i, j); land.Obj[c] = (byte)Flora.T_TREE; var p = ground.Of("house", i, j); int n = town.List.Count; Assert.IsTrue(ground.Order(p)); folk.Mark[c] = 0; Run(20);
            Assert.AreEqual(0, ground.Orders.Count); Assert.AreEqual(0, folk.Called.Count); Assert.AreEqual(n, town.List.Count); Assert.AreEqual(Flora.T_TREE, land.Obj[c]);
        }

        [Test]
        public void NeitherADecorationNorAHouseIsClearedAway()
        {
            Assert.IsTrue(town.SuggestSpot("house", out int i, out int j)); land.Obj[land.Idx(i, j)] = 11; Assert.IsNull(ground.Of("house", i, j)); Assert.IsNull(ground.Of("house", town.Hall.I, town.Hall.J)); land.Obj[land.Idx(i, j)] = (byte)Flora.T_TREE; Assert.IsNotNull(ground.Of("house", i, j));
            town.Stock.Wood = 0; Assert.IsFalse(ground.Order(ground.Of("house", i, j))); Assert.AreEqual(1, told.Count); Assert.AreEqual(0, folk.Called.Count);
        }

        // step U898: a building that is moved
        Building House() { Assert.IsTrue(town.SuggestSpot("house", out int i, out int j)); var b = town.Place(i, j, "house"); b.Done = true; b.Prog = 1; town.Settle(); return b; }

        [Test]
        public void AMovedBuildingWaitsForItsPlace([Values(false, true)] bool level)
        {
            var b = House(); Assert.IsTrue(town.SuggestMove(b, out int i, out int j)); Assert.IsNull(ground.Of("house", i, j, b), "nothing to be done there"); int c = land.Idx(i, j), d = land.Idx(i + 1, j + 1); land.Obj[c] = (byte)Flora.T_TREE; if (level) { land.Heights[d]++; land.SetTarget(d, land.Heights[d]); }
            var p = ground.Of("house", i, j, b); Assert.IsNotNull(p); Assert.AreSame(b, p.Move); StringAssert.EndsWith("и перенесут здание", ground.Words(p)); Assert.AreEqual(level, p.Stone > 0); int wood = town.Stock.Wood, planks = town.Stock.Planks, n = town.List.Count; Building now = null; town.Moved = (x, y) => now = y;
            Assert.IsTrue(ground.Order(p)); Assert.IsNull(now); Assert.IsTrue(town.List.Contains(b), "it stands where it stood until then"); Run(120); Assert.IsNotNull(now); Assert.AreEqual((i, j), (now.I, now.J)); Assert.IsTrue(now.Done); Assert.AreEqual(n, town.List.Count);
            Assert.AreEqual(planks, town.Stock.Planks, "nothing but the ground is paid for"); Assert.GreaterOrEqual(town.Stock.Wood, wood); Assert.AreEqual(0, ground.Orders.Count); Assert.AreEqual(0, folk.Called.Count);
        }

        [Test]
        public void ASecondPlaceOrTheEndOfTheBuildingCallsItOff([Values(0, 1, 2)] int how)
        {
            var b = House(); Assert.IsTrue(town.SuggestMove(b, out int i, out int j)); int c = land.Idx(i, j); land.Obj[c] = (byte)Flora.T_TREE; Assert.IsTrue(ground.Order(ground.Of("house", i, j, b))); Assert.AreEqual(1, folk.Mark[c]); Building now = null; town.Moved = (x, y) => now = y;
            if (how == 0) { Assert.IsTrue(town.SuggestMove(b, out int k, out int l)); Assert.IsNotNull(town.Move(b, k, l)); }      // by hand
            else if (how == 1) { town.List.Remove(b); town.IndexBuildings(); }
            else { Assert.IsTrue(town.SuggestMove(b, out int k, out int l)); int e = land.Idx(k, l); land.Obj[e] = (byte)Flora.T_BOULDER; Assert.IsTrue(ground.Order(ground.Of("house", k, l, b))); Assert.AreEqual(1, ground.Orders.Count); Assert.AreEqual(e, ground.Orders[0].Clear.Single()); Assert.AreEqual(0, folk.Mark[c]); return; }
            ground.Update(1); Assert.AreEqual(0, ground.Orders.Count); Assert.AreEqual(0, folk.Called.Count); Assert.AreEqual(0, folk.Mark[c], "the tree stays"); Assert.AreEqual(Flora.T_TREE, land.Obj[c]);
        }

        [Test]
        public void WithNoFreePlaceTheNearestOneIsMadeReady()
        {
            var b = House(); Crowd(); for (int k = 0; k < 900 && town.SuggestMove(b, out int x, out int y); k++) land.Obj[land.Idx(x, y)] = 11; Assert.IsFalse(town.SuggestMove(b, out _, out _));
            var p = ground.Suggest("house", b); Assert.IsNotNull(p); Assert.AreSame(b, p.Move); Assert.AreNotEqual((b.I, b.J), (p.I, p.J)); Assert.AreEqual("", ground.Lack(p)); town.Stock.Planks = town.Stock.Wood = 0; Assert.AreEqual("", ground.Lack(p), "it is no new building");
            Assert.IsNull(ground.Of("house", b.I, b.J, b)); Assert.IsNull(ground.Suggest("hall", town.Hall));
        }

        [Test]
        public void WhatNobodyMakesYetIsSaidWithItsWorkplace()
        {
            town.Stock.Planks = town.Stock.Stone = 0; StringAssert.EndsWith("на лесопилке", town.Lack(0, 4, 0)); StringAssert.EndsWith("в каменоломне", town.Lack(0, 0, 2)); StringAssert.EndsWith("есть 0", town.Lack(0, 0, 0) + town.Lack(999, 0, 0).Replace("есть " + town.Stock.Wood, "есть 0"));
            town.List.Add(new Building { T = "sawmill", I = 2, J = 5, Done = true, Lvl = 1 }); StringAssert.EndsWith("есть 0", town.Lack(0, 4, 0));
        }
    }
}
