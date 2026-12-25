// The buttons beside the journal's deeds (step U838): each leads to something that can be done now, or is not there.
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class DeedWaysTests
    {
        Construction town; Journal jr; Lands lands; LandShape land;

        [SetUp]
        public void World()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
            land = LandShape.FromWorld(w); lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin);
            town.IndexBuildings(); town.Folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town }; jr = new Journal(land, lands, works, town, town.Folk);
        }
        Building Add(string kind, int lvl = 1, bool done = true) { var b = new Building { T = kind, I = 10, J = 10, Done = done, Prog = done ? 1 : .5, Lvl = lvl }; town.List.Add(b); return b; }
        DeedWays.Way Way(int k, bool wish = false, bool docked = false) => DeedWays.Of(k, town, lands, land, wish, docked);
        int Deed(string begins) { int k = System.Array.FindIndex(jr.Deeds, d => d.T.StartsWith(begins)); Assert.GreaterOrEqual(k, 0, begins); return k; }

        [Test]
        public void EveryWayHasWhatItNeeds()
        {
            for (int round = 0; round < 2; round++)
            {
                for (int k = 0; k < jr.Deeds.Length; k++)
                {
                    var way = Way(k, round > 0, round > 0); string of = jr.Deeds[k].T;
                    if (way.What == DeedWays.Do.Place) { Assert.IsTrue(Construction.Kinds.ContainsKey(way.Kind), of); Assert.AreEqual("", town.LockReason(way.Kind), of); }
                    if (way.What == DeedWays.Do.Restore) Assert.IsTrue(way.At.Ruin, of);
                    if (way.What == DeedWays.Do.Improve) Assert.IsNotNull(Construction.UpCost(way.At), of);
                    if (way.What == DeedWays.Do.Chart) { Assert.Greater(way.Land, 0, of); Assert.Less(way.Land, 9, of); } else Assert.AreEqual(-1, way.Land, of);
                    if (way.What != DeedWays.Do.None) Assert.IsNull(way.Why, of); else if (k != 15 && round == 0) Assert.AreNotEqual("", way.Why, of + ": says what is lacking");
                    if (way.Cell >= 0) Assert.IsFalse(lands.Hidden(way.Cell), of);
                }
                for (int n = 1; n < 9; n++) lands.Open[n] = true; Add("house"); Add("lumber");
            }
        }

        [Test]
        public void TheWordsOfADeedAndItsWayBelongTogether()
        {
            void Leads(string begins, DeedWays.Do what, int region = -1) { var way = Way(Deed(begins), true, true); Assert.AreEqual(what, way.What, begins); Assert.AreEqual(region, way.Land, begins); }
            Leads("Проложите 40", DeedWays.Do.Path); Leads("Постройте три моста", DeedWays.Do.Bridge); Leads("Измените форму", DeedWays.Do.Extend); Leads("Выкопайте пруд", DeedWays.Do.Lower); Leads("Насыпьте холм", DeedWays.Do.Raise);
            Leads("Поставьте 12", DeedWays.Do.Decorate); Leads("Выполните пять", DeedWays.Do.Wish); Leads("Поставьте три диковины", DeedWays.Do.Ship); Leads("Соберите две", DeedWays.Do.Finds); Leads("Соберите все пять", DeedWays.Do.Finds);
            Leads("Откройте плаваниями три", DeedWays.Do.Chart, 1); Leads("Заселите Южную", DeedWays.Do.Chart, 1); Leads("Откройте плаванием Большой", DeedWays.Do.Chart, 4); Leads("Заселите Большой", DeedWays.Do.Chart, 4);
            Leads("Откройте плаваниями Дальнюю", DeedWays.Do.Chart, 5); Leads("Заселите Дальнюю", DeedWays.Do.Chart, 5); Leads("Откройте плаваниями Тёплую", DeedWays.Do.Chart, 7); Leads("Заселите Тёплую", DeedWays.Do.Chart, 7);
            Leads("Разбейте террасный", DeedWays.Do.Decorate); Leads("Расширьте морскую", DeedWays.Do.Lower); Leads("Проведите в долине", DeedWays.Do.None);
            foreach (string begins in new[] { "Выполните пять", "Поставьте три диковины" }) Assert.AreEqual(DeedWays.Do.None, Way(Deed(begins)).What, "nobody asks, no ship");
        }

        [Test]
        public void ABuildingIsPlacedThenWatchedThenDone()
        {
            int k = Deed("Постройте лодочную"); Assert.AreEqual(DeedWays.Do.None, Way(k).What, "locked"); Assert.AreEqual(town.LockReason("boats"), Way(k).Why); StringAssert.StartsWith("Школа: нужны", Way(Deed("Постройте школу")).Why);
            var site = Add("boats", 1, false); Assert.AreEqual(DeedWays.Do.Watch, Way(k).What); Assert.AreSame(site, Way(k).At); site.Done = true; Assert.AreEqual(DeedWays.Do.None, Way(k).What);
            Assert.AreEqual(DeedWays.Do.Place, Way(Deed("Соберите 12")).What); Assert.AreEqual("house", Way(Deed("Соберите 12")).Kind);
        }

        [Test]
        public void WhatCanBeImprovedIsShown()
        {
            int k = Deed("Улучшите три жилых"); Assert.AreEqual(DeedWays.Do.None, Way(k).What, "no house yet");
            Add("house", 2); var plain = Add("house"); Assert.AreSame(plain, Way(k).At, "the other has its last level"); plain.Lvl = 2; Assert.AreEqual(DeedWays.Do.None, Way(k).What);
            int five = Deed("Улучшите пять"); Assert.AreEqual(DeedWays.Do.None, Way(five).What); var hut = Add("lumber"); Assert.AreSame(hut, Way(five).At); hut.Lvl = 2; Assert.AreEqual(DeedWays.Do.None, Way(five).What);
        }

        // houses have two levels: a deed that asked for a third one, and one that looked for designs by their own name, could never be done
        [Test]
        public void TheDeedsOfHousesCanBeDone()
        {
            int three = Deed("Улучшите три жилых"), each = Deed("Постройте по одному"); StringAssert.Contains("до второго уровня", jr.Deeds[three].T);
            foreach (string style in new[] { null, "forest", "stone" }) Add("house").Style = style; Assert.AreEqual(0, jr.Deeds[three].V()); Assert.AreEqual(3, jr.Deeds[each].V(), "a cottage, a forest house, a stone house");
            foreach (var b in town.List) if (b.T == "house") b.Lvl = 2; Assert.AreEqual(3, jr.Deeds[three].V()); Assert.AreEqual(6, jr.Deeds[each].V(), "and their second designs");
            Add("house", 2).Style = "stilt"; foreach (string kind in Journal.EachKind) if (!Construction.Designs.ContainsKey(kind)) Add(kind); Assert.AreEqual(jr.Deeds[each].N, jr.Deeds[each].V()); jr.CheckDeeds(); Assert.IsTrue(jr.DDone[each]);
        }

        [Test]
        public void ForOneOfEachKindTheHouseOfAStyleIsMadeBetter()
        {
            int k = Deed("Постройте по одному"); foreach (string kind in Journal.EachKind) if (!Construction.Designs.ContainsKey(kind)) Add(kind);
            foreach (string style in new[] { "cottage", "forest", "stone", "stilt" }) Add("house", 2).Style = style; var forest = town.List.Find(b => b.Style == "forest"); Assert.AreEqual(DeedWays.Do.None, Way(k).What);
            forest.Lvl = 1; var way = Way(k); if (way.What == DeedWays.Do.Improve) Assert.AreSame(forest, way.At); else Assert.AreEqual("bayForest2", way.Kind, "or the better design at once, when it is open");
        }

        [Test]
        public void AHoardIsShownWhereItLies()
        {
            int k = Deed("Найдите три"); for (int c = 0; c < land.N; c++) land.Secret[c] = 0; Assert.AreEqual(DeedWays.Do.None, Way(k).What);
            int seen = -1, unseen = -1; for (int c = 0; c < land.N; c++) if (lands.Hidden(c)) unseen = c; else seen = c;
            land.Secret[unseen] = 1; Assert.AreEqual(DeedWays.Do.None, Way(k).What, "under the clouds"); land.Secret[seen] = 1; Assert.AreEqual(seen, Way(k).Cell);
        }
    }
}
