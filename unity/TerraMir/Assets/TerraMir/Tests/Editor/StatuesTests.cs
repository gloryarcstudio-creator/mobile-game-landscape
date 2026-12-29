// Statues of animals given for the entries of the notebook (step U865).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class StatuesTests
    {
        LandShape land; Lands lands; Earthworks works; Construction town; Folk folk; Decor decor; List<int> free;

        [SetUp]
        public void World()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); land = LandShape.FromWorld(w); lands = Lands.FromWorld(w, land); works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin); town.IndexBuildings(); folk = town.Folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town }; folk.Spawn(5);
            decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, town); decor.Unseat = folk.Unseat; folk.ShoreRot = decor.WaterRot; var s = town.Stock; s.Wood = s.Planks = s.Stone = 500;
            free = Enumerable.Range(0, land.N).Where(c => decor.Spot(c, 10) == "").ToList(); Assert.Greater(free.Count, 40);
        }
        const int ALL = 512;

        [Test]
        public void EveryModelIsWholeAndStaysInItsCell([NUnit.Framework.Range(0, 9)] int k)
        {
            var s = Statues.LIST[k]; var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Statues.Model(k, p, n, c, t);
            Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count); Assert.AreEqual(0, t.Count % 3); Assert.Less(p.Count / 3, 20000, s.Key); Assert.Less(t.Max(), p.Count / 3); Assert.GreaterOrEqual(t.Min(), 0);
            double low = 9, high = -9; for (int i = 0; i < p.Count; i += 3)
            {
                Assert.LessOrEqual(Math.Abs(p[i]), .5, s.Key + " x"); Assert.LessOrEqual(Math.Abs(p[i + 2]), .5, s.Key + " z"); low = Math.Min(low, p[i + 1]); high = Math.Max(high, p[i + 1]);
                Assert.AreEqual(1, Math.Sqrt(n[i] * n[i] + n[i + 1] * n[i + 1] + n[i + 2] * n[i + 2]), 1e-3, s.Key + " normal"); for (int q = 0; q < 3; q++) Assert.IsTrue(c[i + q] >= 0 && c[i + q] <= 1, s.Key + " colour");
            }
            Assert.Less(low, 0, "it stands in the ground, not on it"); int corners = p.Count; p.Clear(); n.Clear(); c.Clear(); t.Clear(); Statues.Model(k, p, n, c, t, Statues.DEEP_IN); Assert.AreEqual(corners, p.Count); double deep = 9; for (int i = 1; i < p.Count; i += 3) deep = Math.Min(deep, p[i]); Assert.AreEqual(-Statues.DEEP_IN, deep, 1e-6, "on a slope its foot goes down into the ground"); Assert.Greater(high, .35, s.Key); Assert.Less(high, 1.3, s.Key);
            // step U1068: what is under the animal is flat where it stands, and no heavier than the animal needs
            Assert.Less(t.Count / 3, 13000, s.Key); double wide = 0; for (int i = 0; i < p.Count; i += 3) if (Math.Abs(p[i + 1] - s.Up) < .001 && Math.Abs(n[i + 1] - 1) < .001) wide = Math.Max(wide, Math.Abs(p[i])); Assert.Greater(wide, s.Wide * .85, s.Key);
            // the animal stands on its foot: something of it is no higher than the top of the foot, nothing hangs far below
            Assert.Greater(high, s.Up + .15, s.Key);
        }

        [Test]
        public void TheyAskForMoreAndMore()
        {
            int last = 0; var keys = new HashSet<string>(); for (int k = 0; k < Statues.LIST.Length; k++)
            {
                var s = Statues.LIST[k]; int asks = Statues.Asks(k, ALL); Assert.Greater(asks, last, s.Key); last = asks; Assert.IsTrue(keys.Add(s.Key)); Assert.AreEqual(k, Statues.Of(s.Key)); Assert.IsTrue(Statues.Is(s.T) && s.T <= byte.MaxValue);
                Assert.IsFalse(decor.Set.kinds.Any(d => d.t == s.T || d.k == s.Key), s.Key); Assert.Less(s.Says.Length, 60); Assert.IsTrue(s.Says.EndsWith(".")); Assert.AreEqual(k, Statues.Next(asks - 1, ALL));
            }
            Assert.AreEqual(ALL, last, "the last one for everything there is"); Assert.AreEqual(-1, Statues.Next(ALL, ALL)); Assert.AreEqual("ещё 1 запись", Statues.Left(0, 9, ALL)); Assert.AreEqual("ещё 22 записи", Statues.Left(1, 3, ALL)); Assert.AreEqual("ещё 5 записей", Statues.Left(2, 45, ALL));
        }

        [Test]
        public void EachIsGivenOnceAndComesBackWhenTakenAway()
        {
            Assert.IsNull(Statues.Give(decor, land, 9, ALL)); Assert.AreEqual(-1, Statues.Waits(decor)); CollectionAssert.AreEqual(new[] { 0 }, Statues.Give(decor, land, 10, ALL)); Assert.AreEqual(1, decor.Rare("st_hedgehog")); Assert.IsNull(Statues.Give(decor, land, 11, ALL)); Assert.AreEqual(0, Statues.Waits(decor));
            int c = free[5]; Assert.IsTrue(decor.Place(c, "st_hedgehog")); Assert.AreEqual(Statues.FIRST, land.Obj[c]); Assert.AreEqual(0, decor.Rare("st_hedgehog")); Assert.IsNull(Statues.Give(decor, land, 12, ALL), "it stands in the valley"); Assert.AreEqual(0, land.DecorTurn(c), "it shows its face");
            StringAssert.Contains("блокнот", decor.Lack("st_hedgehog")); Assert.IsFalse(decor.Place(free[20], "st_hedgehog")); Assert.IsTrue(decor.Turn(c)); Assert.AreEqual(1, land.DecorTurn(c));
            var card = PlaceCard.Of(c, land, folk, decor, town); Assert.AreEqual("Деревянный ёж", card.Name); Assert.AreEqual("st_hedgehog", card.Pic); StringAssert.Contains("в запас", card.Note); Assert.IsFalse(card.Acts.Any(a => a.What == PlaceCard.Do.More));
            Assert.IsTrue(decor.Remove(c)); Assert.AreEqual(0, land.Obj[c]); Assert.AreEqual(1, decor.Rare("st_hedgehog")); Assert.IsNull(Statues.Give(decor, land, 12, ALL)); Assert.AreEqual(1, decor.Rare("st_hedgehog"));
        }

        [Test]
        public void AnOlderWorldGetsThemAllAtOnce()
        {
            var came = Statues.Give(decor, land, 130, ALL); CollectionAssert.AreEqual(new[] { 0, 1, 2, 3, 4 }, came); StringAssert.EndsWith("новые статуи: 5", Statues.Said(came)); StringAssert.Contains("Каменный олень", Statues.Said(Statues.Give(decor, land, 170, ALL))); Assert.AreEqual(4, Statues.Give(decor, land, ALL, ALL).Count);
            foreach (var s in Statues.LIST) { int c = free.First(q => land.Obj[q] == 0 && decor.Why(q, s.Key) == ""); Assert.IsTrue(decor.Place(c, s.Key), s.Key); } Assert.AreEqual(-1, Statues.Waits(decor)); Assert.IsNull(Statues.Give(decor, land, ALL, ALL));
        }

        [Test]
        public void TheyHaveAShelfOfTheirOwnOnceTheNotebookIsOpen()
        {
            Assert.IsFalse(Shelves.Of(decor, 0, false).Any(s => s.Name == Statues.SHELF)); var last = Shelves.Of(decor, 0, false, true).Last(); Assert.AreEqual(Statues.SHELF, last.Name); Assert.AreEqual(10, last.Things.Count); Assert.IsFalse(last.Fresh);
            Statues.Give(decor, land, 10, ALL); Assert.IsTrue(Shelves.Of(decor, 0, false, true).Last().Fresh, "one waits to be put down");
        }

        [Test]
        public void TheWorldsOfThePageKnowNothingOfThem()
        {
            var old = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text)); Assert.Less(old.ArtRevision, 455);
            var theirs = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), old, lands, town); Assert.IsFalse(theirs.Kinds.ContainsKey("st_fox")); Assert.IsNull(Statues.Give(theirs, old, ALL, ALL)); Assert.IsFalse(Shelves.Of(theirs, 0, false, true).Any(s => s.Name == Statues.SHELF));
        }
    }
}
