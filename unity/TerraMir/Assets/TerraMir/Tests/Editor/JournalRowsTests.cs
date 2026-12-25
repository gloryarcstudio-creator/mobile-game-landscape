// The journal's cards in the campaign (step U708): goals count when they are reached, whatever their order, and the notebook and the wishes open with the
// second stage; the page's worlds count one goal after another as before.
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class JournalRowsTests
    {
        Construction town; Journal jr; Lands lands;

        void World(string name)
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/" + name).text);
            var land = LandShape.FromWorld(w); lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin);
            town.IndexBuildings(); town.Folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town }; jr = new Journal(land, lands, works, town, town.Folk);
        }
        Building Add(string kind) { var b = new Building { T = kind, I = 10, J = 10, Done = true, Prog = 1, Lvl = 1 }; town.List.Add(b); return b; }

        [Test]
        public void InTheCampaignAGoalCountsWhenItIsReached()
        {
            World("world-u455"); string told = ""; jr.GoalReached += s => told += s; jr.Ready = true; jr.Check(); Assert.AreEqual(1, jr.GoalsDone(), "the path the world begins with"); Assert.IsTrue(jr.GoalDone(5));
            Add("house"); Add("sawmill"); jr.Check(); Assert.AreEqual(3, jr.GoalsDone()); Assert.AreEqual(1, jr.GoalIdx()); StringAssert.Contains("Постройте первый дом", told); StringAssert.Contains("лесопилку", told); told = ""; jr.Check(); Assert.AreEqual("", told, "told once");
            town.List.RemoveAll(b => b.T == "sawmill"); jr.Check(); Assert.AreEqual(3, jr.GoalsDone(), "a reached goal stays reached");
            var order = jr.GoalOrder(); CollectionAssert.AreEquivalent(Enumerable.Range(0, jr.Goals.Length), order); CollectionAssert.AreEqual(new[] { 0, 5, 6 }, order.Skip(order.Count - 3), "the done ones last"); Assert.AreEqual("", jr.Why(order[0]));
        }

        [Test]
        public void TheNotebookAndTheWishesOpenWithTheSecondStage()
        {
            World("world-u455"); Assert.IsFalse(jr.Settled); town.Campaign.Stage = 2; Assert.IsTrue(jr.Settled); Assert.AreEqual(0, jr.GoalIdx());
            World("world"); town.Campaign.Stage = 2; Assert.IsFalse(jr.Settled, "the page waits for its seventh goal"); Add("house"); Add("sawmill"); jr.Check(); Assert.AreEqual(jr.GoalIdx(), jr.GoalsDone());
        }

        [Test]
        public void WhatMustWaitSaysWhy()
        {
            World("world-u455"); StringAssert.StartsWith("сначала", jr.Why(9)); lands.Found = true; Assert.AreEqual("", jr.Why(9)); Assert.AreNotEqual("", jr.Why(12)); Assert.AreEqual("сначала постройте жилой дом", jr.Why(7));
            var h = Add("house"); h.Style = "cottage"; town.Stock.Wood = town.Stock.Planks = town.Stock.Stone = 0; Assert.AreNotEqual("", jr.Why(7)); town.Stock.Wood = town.Stock.Planks = town.Stock.Stone = 50; Assert.AreEqual("", jr.Why(7));
            int a = jr.GoalAfter(0), b = jr.GoalAfter(a); Assert.AreEqual(7, a, "the island is found, the path is there, the sawmill is locked"); Assert.Greater(b, a); for (int n = 0; n < 40; n++) { a = jr.GoalAfter(a); Assert.GreaterOrEqual(a, 4); Assert.AreEqual("", jr.Why(a)); Assert.IsFalse(jr.GoalDone(a)); }
        }

        [Test]
        public void EveryRowHasAPicture()
        {
            World("world-u455"); Assert.AreEqual(jr.Goals.Length, Journal.GOAL_PIC.Length); Assert.AreEqual(jr.Deeds.Length, Journal.DEED_PIC.Length); Assert.AreEqual(Journal.FINDS.Length, Journal.FIND_PIC.Length); string decor = Resources.Load<TextAsset>("TerraMir/decor").text;
            foreach (string p in Journal.GOAL_PIC.Concat(Journal.DEED_PIC).Concat(Journal.FIND_PIC)) Assert.IsTrue(p[0] == '@' ? Glyphs.Names.Contains(p.Substring(1)) : p[0] == '%' ? p[1] - '0' < Journal.FINDS.Length && p[2] - '0' < 4 : Construction.Kinds.ContainsKey(p) || decor.Contains("\"k\":\"" + p + "\""), p);
            jr.Finds[4] = 5; Assert.AreEqual("кварц, ?, янтарь, ?", jr.FindItems(4)); Assert.AreEqual(2, jr.FindCount(4)); var order = jr.DeedOrder(); for (int k = 1; k < order.Count; k++) Assert.IsTrue(jr.DDone[order[k]] || jr.DeedVals[order[k - 1]] / (double)jr.Deeds[order[k - 1]].N >= jr.DeedVals[order[k]] / (double)jr.Deeds[order[k]].N);
        }
    }
}
