// Checks building (step U11) against the prototype's new game: where a house may stand (placeCheck on every
// cell of the map), which cells the residents can reach from the hall, the places suggestSpot offers, the
// cost and payment, and that free residents walk to a site and build it.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class ConstructionTests
    {
        [System.Serializable]
        class Golden { public string[] why; public string codes, reach; public int reachCount; public int[] sugHouse, sugLumber, sugGather; }

        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Golden gold;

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
            gold = JsonUtility.FromJson<Golden>(File.ReadAllText(Path.Combine(Application.dataPath, "TerraMir/Tests/Editor/golden-place.json")));
        }

        [Test]
        public void TheHallComesFirst()
        {
            Assert.AreEqual("hall", sites.Hall.T);
            Assert.AreEqual(12, sites.Hall.I); Assert.AreEqual(13, sites.Hall.J);
            Assert.AreEqual(14, sites.List.Count, "the hall and 13 ruins");
            Assert.IsTrue(sites.List.Skip(1).All(b => b.Ruin));
        }

        [Test]
        public void ReachIsThePrototypes()
        {
            var r = sites.Reach();
            int diff = 0, first = -1;
            for (int c = 0; c < land.N; c++) if (r[c] != gold.reach[c] - '0') { diff++; if (first < 0) first = c; }
            Assert.AreEqual(0, diff, "cells that differ from reach(realH), first " + first);
            Assert.AreEqual(gold.reachCount, r.Sum(x => (int)x));
        }

        [Test]
        public void HousePlacesAreThePrototypes()
        {
            var r = sites.Reach();
            int diff = 0; string first = "";
            for (int c = 0; c < land.N; c++)
            {
                string want = gold.why[gold.codes[c] - '0'], got = sites.PlaceCheck(c % land.W, c / land.W, "house", r);
                if (want != got) { if (diff == 0) first = $"({c % land.W},{c / land.W}): prototype «{want}», here «{got}»"; diff++; }
            }
            Assert.AreEqual(0, diff, "placeCheck differs on " + diff + " cells, first " + first);
        }

        [Test]
        public void SuggestedPlacesAreThePrototypes()
        {
            Assert.IsTrue(sites.SuggestSpot("house", out int i, out int j));
            Assert.AreEqual(gold.sugHouse, new[] { i, j }, "house");
            Assert.IsTrue(sites.SuggestSpot("lumber", out i, out j));
            Assert.AreEqual(gold.sugLumber, new[] { i, j }, "lumber, next to trees");
            Assert.IsTrue(sites.SuggestSpot("gather", out i, out j));
            Assert.AreEqual(gold.sugGather, new[] { i, j }, "gather, next to bushes");
        }

        [Test]
        public void CostsAndVariantsAreThePrototypes()
        {
            Assert.AreEqual("4 бревна", Construction.CostText("house"));
            Assert.AreEqual("3 бревна", Construction.CostText("lumber"), "B.lumber.wood = 3 in the running prototype");
            Assert.AreEqual("3 бревна", Construction.CostText("gather"));
            Assert.AreEqual("бревно", Construction.Plur(21, "бревно", "бревна", "брёвен"));
            Assert.AreEqual("брёвен", Construction.Plur(12, "бревно", "бревна", "брёвен"));
            // floor(hash(i+283, j+71) * 3) in the prototype
            Assert.AreEqual(1, Construction.HouseVariant(5, 5));
            Assert.AreEqual(0, Construction.HouseVariant(20, 10));
            Assert.AreEqual(2, Construction.HouseVariant(13, 20));
        }

        [Test]
        public void PlacingPaysAndTakesThePlace()
        {
            folk.Spawn(5);
            var said = new List<string>(); sites.Toast += (m, bad) => said.Add(m);
            var b = sites.Place(15, 13, "house");
            Assert.IsNotNull(b);
            Assert.AreEqual(6, works.Stock.Wood, "10 - 4");
            Assert.AreEqual("Стройка начата: жители уже идут", said.Last());
            Assert.AreEqual(15, sites.List.Count);
            foreach (int c in sites.Cells("house", 15, 13)) Assert.AreEqual(15, land.Bld[c]);
            Assert.AreEqual("Место занято", sites.PlaceCheck(15, 13, "lumber"));
            Assert.IsFalse(b.Done); Assert.AreEqual(0, b.Prog);
            Assert.IsTrue(folk.People.All(f => f.Wait <= .15), "wakeFolk");
        }

        [Test]
        public void ShortOfWoodNothingHappens()
        {
            var said = new List<string>(); sites.Toast += (m, bad) => said.Add(m);
            works.Stock.Wood = 3;
            Assert.IsNull(sites.Place(15, 13, "house"));
            Assert.AreEqual("Не хватает дерева: нужно 4, есть 3", said.Last());
            Assert.AreEqual(3, works.Stock.Wood);
            Assert.AreEqual(14, sites.List.Count);
            Assert.IsNotNull(sites.Place(12, 16, "gather"), "a gatherer's hut costs 3");
            Assert.AreEqual(0, works.Stock.Wood);
        }

        [Test]
        public void ResidentsBuildTheSite()
        {
            folk.Spawn(5);
            var b = sites.Place(15, 13, "house");
            var done = new List<Building>(); sites.Finished += x => done.Add(x);
            double t = 0; int most = 0;
            while (t < 60 && !b.Done)
            {
                folk.Update(.05, t += .05);
                most = System.Math.Max(most, folk.People.Count(f => f.JobKind == "build"));
            }
            Assert.IsTrue(b.Done, "built within a minute");
            Assert.AreEqual(2, most, "two builders at a time (b.nb < 2)");
            Assert.Greater(t, 5 * Construction.BUILD_K / 2, "two builders need at least time × BUILD_K / 2");
            Assert.AreEqual(0, b.Nb);
            CollectionAssert.AreEqual(new[] { b }, done);
            Assert.IsTrue(folk.People.All(f => f.JobKind == null));
        }

        [Test]
        public void ASiteBeforeClearing()
        {
            folk.Spawn(5);
            folk.ToggleMark(984);
            var b = sites.Place(15, 13, "house");
            for (double t = 0; t < 1; t += .05) folk.Update(.05, t);
            Assert.AreEqual(2, folk.People.Count(f => f.JobKind == "build"), "a site gets builders first");
            Assert.AreEqual(1, folk.People.Count(f => f.JobKind == "clear"), "the next free resident clears");
            Assert.IsFalse(b.Done);
        }
    }
}
