// The panel of a touched building in the campaign (step U712).
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class BuildingCardTests
    {
        Construction town; Folk folk; long now;

        [SetUp]
        public void Town()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text);
            var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land); var works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works) { NowSeconds = () => now }; now = 1000000; town.Campaign.Stage = 2;
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin);
            town.IndexBuildings(); folk = town.Folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town }; folk.Spawn(5); var s = town.Stock; s.Wood = 20; s.Stone = s.Planks = s.Furn = s.Cloth = 0; s.Food = 6; s.Coins = 0;
        }
        Building Add(string kind) { var b = new Building { T = kind, I = 10, J = 10, Done = true, Prog = 1 }; town.List.Add(b); return b; }
        BuildingCard Card(Building b) => BuildingCard.Of(b, town);
        static BuildingCard.Act Act(BuildingCard c, BuildingCard.Do what) => c.Acts.Single(a => a.What == what);

        [Test]
        public void AHouseCanBeLookedInto()      // step U1187
        {
            var b = Add("house"); Assert.IsFalse(Card(b).Acts.Exists(a => a.What == BuildingCard.Do.Peek)); var c = BuildingCard.Of(b, town, look: true); Assert.IsTrue(Act(c, BuildingCard.Do.Peek).Can); Assert.AreEqual("Заглянуть", Act(c, BuildingCard.Do.Peek).Text);
            foreach (string type in new[] { "school", "museum", "inn" })      // step U1192
            {
                var open = Add(type); Assert.IsFalse(Card(open).Acts.Exists(a => a.What == BuildingCard.Do.Peek), type);
                var card = BuildingCard.Of(open, town, look: true); Assert.IsTrue(Act(card, BuildingCard.Do.Peek).Can, type); Assert.AreEqual(1, card.Acts.FindAll(a => a.What == BuildingCard.Do.Peek).Count, type);
            }
        }

        [Test]
        public void EveryKindHasSomethingToSay()
        {
            foreach (string kind in Construction.Kinds.Keys.ToArray())
            {
                if (kind != "house" && Construction.Designs.ContainsKey(kind)) continue;   // it stands as a house of its style
                var b = kind == "hall" ? town.Hall : Add(kind); var c = Card(b); Assert.AreNotEqual("", c.Name, kind); Assert.AreNotEqual("", c.Line, kind); Assert.IsFalse(c.Line.StartsWith(" ") || c.Note.StartsWith(" ") || c.Note.StartsWith("·"), kind); Assert.LessOrEqual(c.Part, 1, kind); Assert.LessOrEqual(c.Acts.Count(a => a.First), 1, kind + ": one button in the strong colour");
                TestContext.WriteLine(kind + " | " + c.Name + " | " + c.Line + " | " + c.Note + " | " + (c.Places > 0 ? c.Workers + "/" + c.Places : "") + " | " + string.Join(" ; ", c.Acts.Select(a => a.Text)));
                if (kind == "hall") continue; b.Done = false; b.Prog = .4; c = Card(b); Assert.AreEqual("Стройка ждёт", c.Line, kind); Assert.AreEqual(.4, c.Part, 1e-9); b.BuildSince = now; StringAssert.StartsWith("Строится, осталось ", Card(b).Line, kind); town.List.Remove(b);
            }
        }

        [Test]
        public void APriceIsAlsoSaidWithPictures()   // step U732
        {
            foreach (string kind in new[] { "house", "lumber", "quarry", "store", "sawmill", "songcourt" })
            {
                var b = Add(kind); foreach (var a in Card(b).Acts)
                {
                    if (a.Price == null) { StringAssert.DoesNotContain("Улучшить", a.Text); continue; }
                    Assert.Greater(a.Price.Count, 0, a.Text); StringAssert.StartsWith(a.Word, a.Text); foreach (var q in a.Price) { CollectionAssert.Contains(Glyphs.Names, q.Glyph); StringAssert.Contains(q.Glyph == "seal" ? "марк" : "", a.Text); }
                    if (a.What == BuildingCard.Do.Upgrade) Assert.AreEqual(a.Can, !a.Price.Any(q => q.Lack), a.Text);
                }
                town.List.Remove(b);
            }
            var w = Add("quarry"); town.Stock.Wood = town.Stock.Planks = town.Stock.Stone = 99; var up = Act(Card(w), BuildingCard.Do.Upgrade); Assert.IsTrue(up.Can); CollectionAssert.AreEqual(new[] { "stone" }, up.Price.Select(q => q.Glyph)); Assert.AreEqual("8", up.Price[0].Text); Assert.IsFalse(up.Price[0].Lack);
        }

        [Test]
        public void WhoLivesAndWorksHere()   // step U845
        {
            var b = Add("house"); var c = Card(b); Assert.AreEqual("Пока никто не живёт", c.Line, "the first five live by the hall"); folk.Spawn(9); c = Card(b); CollectionAssert.AreEqual(new[] { 5, 6 }, c.Who); Assert.AreEqual("Все места заняты: 2", c.Line); Assert.AreEqual("", c.Note); Assert.AreEqual(0, c.Children.Count);
            var here = new Kids.Kid { B = b, Ok = true }; c = BuildingCard.Of(b, town, false, "", false, new[] { new Kids.Kid { Ok = true }, here, new Kids.Kid { B = b } }); CollectionAssert.AreEqual(new[] { here }, c.Children, "only those who live here and are there");
            b.Lvl = 2; CollectionAssert.AreEqual(new[] { 5, 6, 7, 8 }, Card(b).Who); folk.People.RemoveAt(8); c = Card(b); Assert.AreEqual("Занято мест: 3 из 4", c.Line); StringAssert.StartsWith("Новосёл стоит ", c.Note);
            var q = Add("quarry"); Assert.AreEqual(0, Card(q).Who.Count); folk.People[2].Role = q; c = Card(q); CollectionAssert.AreEqual(new[] { 2 }, c.Who); Assert.AreEqual(1, c.Workers); q.Done = false; Assert.AreEqual(0, Card(q).Who.Count, "nobody works at a building site for good");
        }

        [Test]
        public void AWorkplaceNamesItsGoodAndItsTrouble()
        {
            var b = Add("quarry"); var c = Card(b); Assert.AreEqual("Камень: 0 из " + town.StoreCap(), c.Line); Assert.AreEqual(0, c.Workers); Assert.AreEqual(2, c.Places); StringAssert.Contains("«+»", c.Note);
            Assert.AreEqual("Улучшить: +1 работник · нужно ещё: камень 8", Act(c, BuildingCard.Do.Upgrade).Text); Assert.IsFalse(Act(c, BuildingCard.Do.Upgrade).Can); town.Stock.Stone = 8; var up = Act(Card(b), BuildingCard.Do.Upgrade); Assert.IsTrue(up.Can && up.First); Assert.AreEqual("Улучшить: +1 работник · Камень 8", up.Text);
            Assert.IsTrue(folk.AddWorker(b, 2)); Assert.AreEqual(1, Card(b).Workers); foreach (var f in folk.People) if (f.Role == null) f.Role = b; b = Add("lumber"); StringAssert.Contains("нужен ещё дом", Card(b).Note);
            town.Stock.Wood = town.StoreCap() + 5; c = Card(b); Assert.AreEqual("Дерево: " + (town.StoreCap() + 5) + ", места на " + town.StoreCap(), c.Line); StringAssert.StartsWith("Запас полон", c.Note); Assert.AreEqual(1, c.Part);
        }

        [Test]
        public void ATillIsEmptiedAndDoubledFromThePanel()
        {
            var v = IslandCampaign.Venue("songcourt"); var b = Add("songcourt"); b.VenueSince = now; var c = Card(b); Assert.AreEqual(0, c.Part, 1e-9); Assert.IsFalse(c.Acts.Any(a => a.What == BuildingCard.Do.Collect)); Assert.IsFalse(Act(c, BuildingCard.Do.Improve).Can, "no coins yet");
            now += v.Minutes * 60 * 3; c = Card(b); Assert.AreEqual(1, c.Part, 1e-9); Assert.AreEqual("Забрать +" + 3 * v.Coins, Act(c, BuildingCard.Do.Collect).Text); StringAssert.StartsWith("Касса полна", c.Note); Assert.AreEqual(3 * v.Coins, town.Campaign.Collect(b));
            town.Stock.Coins = IslandCampaign.FestivalUpgrade; Assert.IsTrue(Act(Card(b), BuildingCard.Do.Improve).Can); Assert.IsTrue(town.Campaign.Improve(b)); c = Card(b); Assert.IsFalse(c.Acts.Any(a => a.What == BuildingCard.Do.Improve)); StringAssert.EndsWith("доход двойной", c.Line);
        }

        [Test]
        public void ThePierOffersTheShipAndTheFishermen()
        {
            var b = Add("pier"); Assert.IsEmpty(Card(b).Acts); var c = BuildingCard.Of(b, town, false, "home", true); Assert.AreEqual(2, c.Acts.Count); Assert.AreEqual(BuildingCard.Do.Ship, c.Acts[0].What); Assert.IsTrue(c.Acts[0].First); Assert.IsFalse(c.Acts[1].First);
            var ruin = town.List.Find(q => q.Ruin && Construction.Kinds.TryGetValue(q.T, out var d) && d.Restore != null); Assert.IsNotNull(ruin); c = Card(ruin); Assert.AreEqual("Руины", c.Line); StringAssert.StartsWith("Восстановить · ", c.Acts.Single().Text);
        }

        // step U921: the card of every old place says what it will give, not only what it costs
        [Test]
        public void RuinsSayWhatTheyWillGive()
        {
            int n = 0; foreach (var k in Construction.Kinds) { string p = Construction.Promise(k.Key); if (k.Value.Restore == null) { Assert.AreEqual("", p, k.Key); continue; } n++; StringAssert.StartsWith("Когда отстроите, ", p, k.Key); Assert.LessOrEqual(p.Length, 95, k.Key); } Assert.AreEqual(13, n);
            foreach (var q in town.List) if (q.Ruin && Construction.Kinds[q.T].Restore != null) Assert.AreEqual(Construction.Promise(q.T), Card(q).Note, q.T);
        }

        // step U858
        [Test]
        public void APlaceNobodyCanWalkToAsksForABridge()
        {
            var isle = town.List.Find(q => q.T == "obs"); var c = Card(isle); Assert.AreEqual("Руины · строителям сюда не дойти", c.Line); Assert.AreEqual((BuildingCard.Do.Bridge, true, true), (c.Acts[0].What, c.Acts[0].Can, c.Acts[0].First)); Assert.AreEqual((BuildingCard.Do.Restore, false, false), (c.Acts[1].What, c.Acts[1].Can, c.Acts[1].First));
            isle.Ruin = false; isle.Done = false; c = Card(isle); if (town.Folk != null && town.Folk.FreeFolk() > 0) { StringAssert.Contains("не дойти", c.Note); Assert.AreEqual(BuildingCard.Do.Bridge, c.Acts[0].What); }
        }

        // step U1236: a full house tells what the smith and the player have brought; the button that leads to the rod, how many fishes are known
        [Test]
        public void WhatMakesAHouseDifferent()
        {
            var b = Add("house"); folk.Spawn(9); Assert.AreEqual("", Card(b).Note); b.Iron = 5; Assert.AreEqual("От кузнеца: подкова на счастье, фонарь", Card(b).Note); var wheel = new Pottery(); wheel.Begin(0, null); b.Pot = wheel.Now.Saved; StringAssert.StartsWith("В доме ваш подарок: ", Card(b).Note); Assert.Less(Card(b).Note.Length, 60);
            var hut = Add("fisher"); var c = BuildingCard.Of(hut, town, look: true); Assert.IsNull(Act(c, BuildingCard.Do.Peek).Price); c.Tally(BuildingCard.Do.Peek, "fish", "5 из 13"); var a = Act(c, BuildingCard.Do.Peek); Assert.AreEqual("Порыбачить", a.Word); Assert.AreEqual("5 из 13", a.Price.Single().Text); Assert.IsFalse(a.Price[0].Lack); c.Tally(BuildingCard.Do.Seals, "fish", "1");
        }
    }
}
