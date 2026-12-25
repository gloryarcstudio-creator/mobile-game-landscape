// The old places of the archipelago (step U841): where they stand, how one is restored, what it gives, the saved game, and how the card, the signs, «Пока ждёте», the reminders and the chronicle tell of it.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class MysteriesTests
    {
        long now; int kept; Construction town; LandShape land; Lands lands; Mysteries old; Earthworks works;

        [SetUp]
        public void Town() { New(); old.Settle(); }
        void New(int art = 455)
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); land = LandShape.FromWorld(w); land.ArtRevision = art; kept = land.Protected.Count(v => v == 1); lands = Lands.FromWorld(w, land); lands.Found = true; works = new Earthworks(land, lands, new LandSurface(land)); town = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings448").bytes)) if (b.I >= 0) town.AddStart(b.Type, b.I, b.J, b.Ruin); town.IndexBuildings(); now = 1000000; town.NowSeconds = () => now;
            town.Folk = new Folk(land, lands, town.Hall.I, town.Hall.J, 74, works.Stock) { Sites = town }; town.Folk.Bay = new Bay(land, town, works.Stock) { Folk = town.Folk }; var decor = new Decor(JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text), land, lands, town); old = town.Campaign.Places = new Mysteries(town) { Decor = decor };
        }
        void Rich() { var s = town.Stock; s.Wood = s.Stone = s.Planks = s.Food = 40; s.Coins = 100; }
        void OpenAll() { for (int k = 1; k < lands.Open.Length; k++) lands.Open[k] = true; }

        [Test]
        public void EveryPlaceHasItsOwnGround()
        {
            Assert.AreEqual(Mysteries.LIST.Length, old.Count); Assert.AreEqual(Mysteries.LIST.Length, Pace.Mystery.Length); CollectionAssert.AreEquivalent(new[] { 0, 2, 4, 5, 6, 7, 8 }, Mysteries.LIST.Select(p => p.Land)); int cells = 0;
            for (int k = 0; k < Mysteries.LIST.Length; k++)
            {
                var p = Mysteries.LIST[k]; int c = old.Cell[k], x = c % land.W, z = c / land.W; Assert.AreEqual(p.X + "," + p.Z, x + "," + z, p.Key + " stands on its own spot in a new world"); Assert.AreEqual(p.Land, land.Region[c]); Assert.AreEqual(k == 0, old.Open(k), p.Key);
                for (int j = -1; j <= 1; j++) for (int i = -1; i <= 1; i++) { int a = land.Idx(x + i, z + j); Assert.AreEqual(k, old.At(a)); Assert.AreEqual(1, land.Protected[a]); Assert.AreEqual(Flora.T_ARCH, land.Obj[a]); Assert.AreEqual(land.Heights[c], land.Heights[a]); cells++; }
                Assert.AreEqual(-1, old.At(land.Idx(x + 2, z))); Assert.AreEqual(k, old.On(p.Land)); Assert.IsTrue(land.Small.Contains(land.Idx(x, z + 3)));
            }
            Assert.AreEqual(kept + cells, land.Protected.Count(v => v == 1)); lands.Found = false; Assert.IsFalse(old.Open(0), "the northern island is not found yet"); lands.Found = true; StringAssert.Contains("памятника", town.PlaceCheck(Mysteries.LIST[0].X, Mysteries.LIST[0].Z, "house"));
        }

        [Test]
        public void NoneInTheWorldOfThePage() { New(454); int version = land.ObjVersion; old.Settle(); Assert.AreEqual(0, old.Count); Assert.AreEqual(version, land.ObjVersion); Assert.AreEqual(kept, land.Protected.Count(v => v == 1)); Assert.IsFalse(old.Study(0)); }

        [Test]
        public void ItMakesWayForWhatStandsThere()
        {
            New(); var p = Mysteries.LIST[0]; land.Path[land.Idx(p.X, p.Z)] = 1; old.Settle(); int c = old.Cell[0]; Assert.GreaterOrEqual(c, 0); Assert.AreNotEqual(land.Idx(p.X, p.Z), c); Assert.AreEqual(0, land.Region[c]); Assert.IsTrue(old.At(land.Idx(p.X, p.Z)) < 0);
            old.Settle(); Assert.AreEqual(c, old.Cell[0], "it stays where it was put"); Assert.AreEqual(kept + 9 * old.Count, land.Protected.Count(v => v == 1));
        }

        [Test]
        public void FromTheFirstLookToThePresent()
        {
            var p = Mysteries.LIST[0]; Rich(); int wood = town.Stock.Wood, food = town.Stock.Food, coins = town.Stock.Coins; Assert.IsFalse(old.Work(0), "nobody has looked at it"); Assert.IsTrue(old.Study(0)); Assert.IsFalse(old.Study(0)); Assert.AreEqual(wood, town.Stock.Wood);
            town.Stock.Wood = p.Wood - 1; Assert.IsFalse(old.CanWork(0)); StringAssert.Contains("дерева", old.Lack(0)); town.Stock.Wood = wood; Assert.IsTrue(old.Work(0)); Assert.AreEqual(wood - p.Wood, town.Stock.Wood); Assert.AreEqual(Pace.Mystery[0], old.Left(0)); int told = -1; old.Finished = k => told = k;
            now += Pace.Mystery[0] / 2; old.Update(); Assert.AreEqual(.5, old.Part(0), .01); Assert.AreEqual(Mysteries.WORK, old.Stage[0]); Assert.IsFalse(old.Take(0)); now += Pace.Mystery[0] / 2; old.Update(); Assert.AreEqual(Mysteries.READY, old.Stage[0]); Assert.AreEqual(0, told); Assert.AreEqual(0, old.Restored);
            Assert.AreEqual("еда +10, редкое украшение «Статуя рыбака»", old.GiftText(0)); Assert.IsTrue(old.Take(0)); Assert.IsFalse(old.Take(0)); Assert.AreEqual(food + 10, town.Stock.Food); Assert.AreEqual(1, old.Decor.Rare("statue")); Assert.AreEqual(1, old.Restored); Assert.AreEqual(coins, town.Stock.Coins, "no coins for it");
        }

        [Test]
        public void ItCanBeHurriedAsABuildingSite()
        {
            OpenAll(); Rich(); int k = old.On(7); Assert.IsTrue(old.Study(k)); Assert.IsTrue(old.Work(k)); int cost = old.SkipCost(k); Assert.AreEqual(Pace.Coins(Pace.Mystery[k], Pace.SiteCoin), cost); Assert.IsTrue(old.AdBoost(k)); Assert.AreEqual(Pace.Mystery[k] - Construction.AdSkipSeconds, old.Left(k)); Assert.AreEqual(Construction.AdsPerDay - 1, town.AdsLeft);
            town.Stock.Coins = old.SkipCost(k) - 1; Assert.IsFalse(old.Skip(k)); town.Stock.Coins = 100; cost = old.SkipCost(k); Assert.IsTrue(old.Skip(k)); Assert.AreEqual(100 - cost, town.Stock.Coins); Assert.AreEqual(Mysteries.READY, old.Stage[k]); Assert.IsFalse(old.AdBoost(k));
        }

        [Test]
        public void TheDesignsOfHouses()
        {
            OpenAll(); foreach (var p in Mysteries.LIST.Where(q => q.Plan != "")) { Assert.IsTrue(Construction.Designs.TryGetValue(p.House, out var d) && d.Style == p.Plan && d.Level == 2, p.Key); }
            foreach (var p in Mysteries.LIST.Where(q => q.Rare != "")) CollectionAssert.Contains(TradeShip.RARE, p.Rare); CollectionAssert.AreEquivalent(TradeShip.RARE, Mysteries.LIST.Where(q => q.Rare != "").Select(q => q.Rare), "every rarity once");
            int k = old.On(8); Assert.IsNotEmpty(town.BayLock("bayStilt2")); old.Stage[k] = Mysteries.READY; int planks = town.Stock.Planks; StringAssert.Contains("чертёж «Дом с галереей»", old.GiftText(k)); Assert.IsTrue(old.Take(k)); Assert.AreEqual(planks, town.Stock.Planks); Assert.AreEqual("", town.BayLock("bayStilt2"));
            k = old.On(5); town.Folk.Bay.Licensed.Add("forest"); old.Stage[k] = Mysteries.READY; StringAssert.DoesNotContain("чертёж", old.GiftText(k)); Assert.IsTrue(old.Take(k)); Assert.AreEqual(planks + 10, town.Stock.Planks, "planks where the design is known");
        }

        [Test]
        public void TheSavedGameKeepsThem()
        {
            Rich(); old.Study(0); old.Work(0); long ends = old.Ends[0]; var s = SaveGame.Capture(land, lands, works, town, town.Folk); s = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(s)); int cell = old.Cell[0];
            New(); Assert.IsTrue(SaveGame.Apply(s, land, lands, works, town, town.Folk)); old.Settle(); Assert.AreEqual(cell, old.Cell[0]); Assert.AreEqual(Mysteries.WORK, old.Stage[0]); Assert.AreEqual(ends, old.Ends[0]); Assert.AreEqual(7, old.Count); Assert.AreEqual(kept + 9 * 7, land.Protected.Count(v => v == 1));
            now = ends; Assert.AreEqual(1, Away.Of(town, 0, 3600).Places.Count); old.Update(); Assert.AreEqual(Mysteries.READY, old.Stage[0]); Assert.IsNull(Away.Of(town, 0, 3600));
            // an older game knows of none, a broken one does no harm, a clock set back does not keep the player waiting
            s.ms = null; s.mc = null; s.me = null; New(); Assert.IsTrue(SaveGame.Apply(s, land, lands, works, town, town.Folk)); old.Settle(); Assert.AreEqual(7, old.Count); Assert.AreEqual(0, old.Stage.Sum());
            s.ms = new[] { 9, -3, 2 }; s.mc = new[] { -5, 99999999, 17 }; s.me = new[] { long.MaxValue, 0, long.MaxValue }; New(); Assert.IsTrue(SaveGame.Apply(s, land, lands, works, town, town.Folk)); old.Settle(); Assert.AreEqual(4, old.Stage[0]); Assert.AreEqual(0, old.Stage[1]); Assert.AreEqual(Pace.Mystery[2], old.Left(2)); Assert.AreEqual(7, old.Count); Assert.AreEqual(0, land.Obj[17]);
        }

        [Test]
        public void TheCardLeadsThroughIt()
        {
            PlaceCard Card() => PlaceCard.Of(old.Cell[0] + 1, land, town.Folk, old.Decor, town); var p = Mysteries.LIST[0]; Rich(); var c = Card(); Assert.AreEqual(p.Name, c.Name); Assert.AreEqual(p.Lead, c.Line); Assert.AreEqual(PlaceCard.Do.Study, c.Acts.Single().What);
            old.Study(0); c = Card(); Assert.AreEqual(p.Story, c.Line); Assert.AreEqual("Поднять камни: дерево 8 · 10 мин", c.Acts[0].Text); Assert.IsTrue(c.Acts[0].First); town.Stock.Wood = 0; Assert.IsFalse(Card().Acts[0].First); StringAssert.StartsWith("Не хватает дерева", Card().Note); town.Stock.Wood = 9; old.Work(0);
            c = Card(); StringAssert.Contains("Осталось 10 мин", c.Line); CollectionAssert.AreEqual(new[] { PlaceCard.Do.Skip, PlaceCard.Do.Watch }, c.Acts.Select(a => a.What)); Assert.AreEqual("Закончить сейчас: 1 монета", c.Acts[0].Text); now += 600; old.Update(); Assert.AreEqual(PlaceCard.Do.Take, Card().Acts.Single().What); old.Take(0); Assert.AreEqual(p.After, Card().Line); StringAssert.Contains("1 из 7", Card().Note);
            var said = new List<string>(); town.Folk.Toast += (m, bad) => said.Add(m); town.Folk.ToggleMark(old.Cell[0]); Assert.AreEqual("Древнее место лучше сохранить", said.Single()); Assert.AreEqual(0, town.Folk.Mark[old.Cell[0]]);
        }

        [Test]
        public void SignsAndHintsAndReminders()
        {
            var L = new List<Badge>(); List<Badge> Signs() { Badges.Fill(town, L); return L.Where(b => b.Place >= 0).ToList(); } Rich(); var m = new Meanwhile(town); string Hint() { m.Update(0, "campaign"); return m.Now == Meanwhile.What.Place ? m.Line : ""; }
            Assert.AreEqual(Badge.Of.Sight, Signs().Single().Kind); Assert.AreEqual("eye", L.Last().Pic); Assert.AreEqual("Осмотреть: Круг первых поселенцев", Hint()); old.Study(0); Assert.AreEqual("build", Signs().Single().Pic); Assert.AreEqual("Восстановить: Круг первых поселенцев", Hint()); Assert.AreEqual(0, m.K);
            old.Work(0); Assert.AreEqual(Badge.Of.Work, Signs().Single().Kind); Assert.AreEqual("10 мин", L.Last().Text); Assert.AreEqual("", Hint()); var told = Reminders.Of(town, 0, 0, now, 12 * 3600 - now % 86400); Assert.AreEqual("Восстановлено: Круг первых поселенцев. Там ждёт подарок.", told.Single().Text); Assert.IsFalse(Reminders.Worth(town, 0, 0, now));
            now += 600; old.Update(); Assert.AreEqual(Badge.Of.Gift, Signs().Single().Kind); Assert.AreEqual(0, L.FindIndex(b => b.Place == 0), "the present before what is only told"); Assert.AreEqual("Забрать подарок: Круг первых поселенцев", Hint()); old.Take(0); Assert.AreEqual(0, Signs().Count);
            OpenAll(); Assert.AreEqual(6, Signs().Count); int k = old.On(7); old.Study(k); old.Work(k); Assert.IsTrue(Reminders.Worth(town, 0, 0, now));
        }

        [Test]
        public void TheChronicleTellsOfIt()
        {
            town.Folk.Journal = new Journal(land, lands, works, town, town.Folk); var c = new Chronicle(JsonUtility.FromJson<ChronicleTexts>(Resources.Load<TextAsset>("TerraMir/chronicle").text), land, lands, town, town.Folk); c.Start(); old.Stage[0] = Mysteries.DONE; c.Update(3);
            var e = c.List.Find(q => q.Key == "c:m0"); Assert.AreEqual("Восстановлено древнее место «Круг первых поселенцев»", e.Text); Assert.AreEqual("&0", Chronicle.Picture(e)); Assert.IsTrue(Chronicle.Own(e)); Assert.IsTrue(c.Place(e, out var b, out double x, out double z)); Assert.IsNull(b); Assert.AreEqual(29.5, x); Assert.AreEqual(4.5, z);
        }

        // the parts of each place: whole, on its own ground, looking outwards; what is raised is higher than what lay there, and something shines in the evening
        sealed class Made { public List<double> Pos = new List<double>(), Nor = new List<double>(), Col = new List<double>(); public List<int> Tri = new List<int>(); public double Top => Enumerable.Range(0, Pos.Count / 3).Max(k => Pos[k * 3 + 1]); public int Lit => Enumerable.Range(0, Pos.Count / 3).Count(k => Festivities.Lit(Col[k * 3], Col[k * 3 + 1], Col[k * 3 + 2])); }
        static Made Make(string key, Monuments.Of part) { var m = new Made(); Assert.IsTrue(key == "camp" ? Monuments.Camp(m.Pos, m.Nor, m.Col, m.Tri) : Monuments.Make(key, part, m.Pos, m.Nor, m.Col, m.Tri), key + " " + part); return m; }
        static void Whole(string name, Made m, double far, double high)
        {
            Assert.AreEqual(m.Pos.Count, m.Nor.Count); Assert.AreEqual(m.Pos.Count, m.Col.Count); Assert.IsTrue(m.Pos.Concat(m.Nor).All(v => !double.IsNaN(v) && !double.IsInfinity(v)) && m.Col.All(v => v >= 0 && v <= 1) && m.Tri.All(k => k >= 0 && k < m.Pos.Count / 3), name);
            for (int k = 0; k < m.Pos.Count; k += 3) Assert.IsTrue(Math.Abs(m.Pos[k]) < far && Math.Abs(m.Pos[k + 2]) < far && m.Pos[k + 1] < high && m.Pos[k + 1] > -.4, name + " " + m.Pos[k] + " " + m.Pos[k + 1] + " " + m.Pos[k + 2]);
            int wrong = 0; for (int t = 0; t < m.Tri.Count; t += 3) { double[] P(int k) => new[] { m.Pos[m.Tri[t + k] * 3], m.Pos[m.Tri[t + k] * 3 + 1], m.Pos[m.Tri[t + k] * 3 + 2] }; var a = P(0); var b = P(1); var c = P(2); for (int i = 0; i < 3; i++) { b[i] -= a[i]; c[i] -= a[i]; } var g = new[] { b[1] * c[2] - b[2] * c[1], b[2] * c[0] - b[0] * c[2], b[0] * c[1] - b[1] * c[0] }; double dot = 0; for (int k = 0; k < 3; k++) for (int i = 0; i < 3; i++) dot += g[i] * m.Nor[m.Tri[t + k] * 3 + i]; if (dot < 0) wrong++; }
            Assert.Less(wrong, m.Tri.Count / 3 * .01 + 1, name);
        }
        [Test]
        public void TheirPartsAreWhole([NUnit.Framework.Range(0, 6)] int k)
        {
            string key = Mysteries.LIST[k].Key; int before = 0, after = 0; foreach (Monuments.Of part in Enum.GetValues(typeof(Monuments.Of))) { var m = Make(key, part); Whole(key + " " + part, m, 1.7, 3.0); int n = m.Tri.Count / 3; if (part != Monuments.Of.Raised && part != Monuments.Of.Restored) before += n; if (part != Monuments.Of.Fallen && part != Monuments.Of.Wild) after += n; if (part != Monuments.Of.Restored) Assert.AreEqual(0, m.Lit, key + " " + part); else Assert.Greater(m.Lit, 0, key); }
            Assert.Less(before, 26000, key); Assert.Less(after, 26000, key); Assert.Greater(Math.Max(Make(key, Monuments.Of.Raised).Top, Make(key, Monuments.Of.Restored).Top), Make(key, Monuments.Of.Fallen).Top + .05, key);
        }
        [Test]
        public void TheFireIsAsLargeAsThePages()
        {
            var m = new Made(); Assert.IsTrue(Blaze.Make(m.Pos, m.Nor, m.Col, m.Tri)); Whole("fire", m, .14, Blaze.HIGH + .001); Assert.AreEqual(Blaze.HIGH, m.Top, .001); Assert.Less(m.Tri.Count / 3, 900); Assert.AreEqual(0, m.Lit);
            foreach (var p in Mysteries.LIST) { var fire = new Made(); Assert.AreEqual(p.Key == "circle" || p.Key == "beacon", Monuments.Fire(p.Key, fire.Pos, fire.Nor, fire.Col, fire.Tri), p.Key); if (fire.Tri.Count > 0) Whole(p.Key + " fire", fire, .35, 2.6); }
        }
        [Test]
        public void TheResidentsThingsAreWhole() { var m = Make("camp", Monuments.Of.Stone); Whole("camp", m, 1.62, 1.7); Assert.AreEqual(0, m.Lit); Assert.Less(m.Tri.Count / 3, 6000); }
    }
}
