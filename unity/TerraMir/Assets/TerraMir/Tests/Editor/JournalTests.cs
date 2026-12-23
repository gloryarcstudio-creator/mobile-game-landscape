// Checks the settlement's journal (step U22) against the running prototype: the deeds' values at the start of a new
// game and after the land is dug and raised (landCnt, seaCanal284), the goals in order (a reached goal stays
// reached), a deed's gift and toast once the game runs (checkDeeds), a goal told only after the fishers' first
// basket, the time in the valley, the rows of openJournal(), and the save.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class JournalTests
    {
        LandShape land; Lands lands; Earthworks works; Construction sites; Folk folk; Journal jr; List<string> said, told;

        [SetUp]
        public void SetUp()
        {
            (land, lands, works, sites, folk, jr) = NewGame();
            said = new List<string>(); told = new List<string>();
            jr.Toast += m => said.Add(m); jr.GoalReached += m => told.Add(m);
        }

        static (LandShape, Lands, Earthworks, Construction, Folk, Journal) NewGame()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);
            var land = LandShape.FromWorld(w);
            var lands = Lands.FromWorld(w, land);
            var works = new Earthworks(land, lands, new LandSurface(land));
            var sites = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes))
                if (b.I >= 0) sites.AddStart(b.Type, b.I, b.J, b.Ruin);
            var folk = new Folk(land, lands, sites.Hall.I, sites.Hall.J, 7, works.Stock) { Sites = sites };
            sites.Folk = folk;
            folk.Spawn(5);
            var jr = new Journal(land, lands, works, sites, folk);
            folk.Journal = jr;
            works.Stock.Wood = 40; works.Stock.Food = 0;
            return (land, lands, works, sites, folk, jr);
        }

        Building Finished(string kind)
        {
            Assert.IsTrue(sites.SuggestSpot(kind, out int i, out int j), kind);
            var b = sites.Place(i, j, kind);
            Assert.IsNotNull(b, kind);
            b.Prog = 1; sites.Finish(b);
            return b;
        }

        [Test]
        public void TheDeedsOfANewGame()
        {
            Assert.AreEqual(14, jr.Goals.Length);
            Assert.AreEqual(37, jr.Deeds.Length);
            Assert.AreEqual(22, jr.Deeds[7].N, "one building of each kind: PLACE without the museum and the big ones");
            jr.CheckDeeds();
            var want = new int[37]; want[0] = 5; want[8] = 5;   // checkDeeds() in the prototype's new game
            CollectionAssert.AreEqual(want, jr.DeedVals);
            Assert.AreEqual(0, jr.DeedsDone());
            Assert.AreEqual(0, jr.GoalIdx());
            Assert.AreEqual("Журнал целей: 0 из 14", jr.Title());
            Assert.AreEqual("Расширьте морскую бухту: 8 выкопанных участков, связанных с морем", jr.Deeds[31].T);
            Assert.AreEqual("доски +25", Journal.GiftText(jr.Deeds[36].R, jr.Deeds[36].RN));
        }

        [Test]
        public void TheLandDeedsAreThePrototypes()
        {
            foreach (int c in new[] { 721, 791, 861, 931, 1000, 1070, 1139, 1207, 1208, 1274 }) land.Heights[c] = 1;   // dug by the sea
            foreach (int c in new[] { 573, 574, 575, 577, 578 }) land.Heights[c] = lands.BaseH[c] + 2;                // a hill
            // DEEDS[k].v() as the prototype counts them (checkDeeds keeps at most n of each)
            int[] V() => new[] { jr.Deeds[9].V(), jr.Deeds[10].V(), jr.Deeds[11].V(), jr.Deeds[31].V() };
            Assert.AreEqual(new[] { 15, 10, 5, 10 }, V());
            jr.CheckDeeds();
            Assert.AreEqual(new[] { 15, 6, 5, 8 }, new[] { jr.DeedVals[9], jr.DeedVals[10], jr.DeedVals[11], jr.DeedVals[31] }, "min(n, v)");
            foreach (int c in new[] { 643, 644 }) land.Heights[c] = 1;   // a pit inland
            foreach (int c in new[] { 168, 197 }) land.Heights[c] = 1;   // by the sea, but under the clouds
            Assert.IsTrue(lands.Hidden(168) && lands.Hidden(197));
            Assert.AreEqual(new[] { 19, 14, 5, 10 }, V(), "seaCanal284 counts neither");
        }

        [Test]
        public void TheGoalsComeInOrderAndStayReached()
        {
            jr.Rand = () => .99;   // no lucky finds while building (step U29): the rows below count none
            works.DidEarth = true;
            Assert.AreEqual(1, jr.GoalIdx());
            var h = sites.Place(15, 13, "house"); h.Prog = 1; sites.Finish(h);
            Assert.AreEqual(2, jr.GoalIdx());
            Finished("lumber");
            Finished("gather");
            Assert.AreEqual(4, jr.GoalIdx(), "the path to the island behind the clouds is next");
            works.DidEarth = false;
            Assert.AreEqual(4, jr.GoalIdx(), "a reached goal stays reached");
            Assert.AreEqual("Журнал целей: 4 из 14", jr.Title());

            var rows = jr.Rows(false);
            Assert.AreEqual(14 + 1 + 37 + 1 + 5 + 1, rows.Count, "and the museum's row under the finds (step U88)");
            Assert.IsTrue(rows.Take(4).All(r => r.Mark == "✓" && r.Cls == "done"));
            Assert.AreEqual("→", rows[4].Mark); Assert.AreEqual("cur", rows[4].Cls); Assert.AreEqual(4, rows[4].Show);
            Assert.AreEqual("·", rows[5].Mark); Assert.AreEqual(-1, rows[5].Show);
            Assert.IsTrue(rows[14].Head);
            Assert.AreEqual("Дела поселения: 0 из 37. За каждое жители дарят подарок", rows[14].Text);
            Assert.AreEqual("Соберите 12 жителей · 5 из 12 · подарок: еда +10", rows[15].Text);
            Assert.AreEqual("Коллекции находок: 0 из 20, собрано 0 из 5", rows[52].Text, "shown from the fifth goal on");
            Assert.AreEqual("Старые монеты ○○○○. Их находят, когда копают землю и открывают тайники · подарок: камень +10", rows[53].Text);
            Assert.AreEqual("Кабинет находок: Нужно 4 находки, сейчас 0. Они записаны в журнале", rows[58].Text);
        }

        [Test]
        public void ADeedGivesItsGiftOnce()
        {
            jr.Ready = true;
            jr.Check();
            folk.Spawn(12);
            int food = works.Stock.Food;
            jr.CheckDeeds();
            Assert.IsTrue(jr.DDone[0]);
            Assert.AreEqual(food + 10, works.Stock.Food);
            CollectionAssert.AreEqual(new[] { "Дело сделано: «Соберите 12 жителей». Жители празднуют у ратуши и дарят: еда +10" }, said);
            jr.CheckDeeds();
            Assert.AreEqual(food + 10, works.Stock.Food, "once");
            Assert.AreEqual(1, said.Count);
            Assert.AreEqual("Соберите 12 жителей", jr.Rows(false).First(r => r.Text.StartsWith("Соберите 12")).Text, "a done deed has no count");
        }

        [Test]
        public void WhatIsDoneAtTheStartGivesNothing()
        {
            folk.Spawn(12);
            int food = works.Stock.Food;
            jr.Check();   // unlockReady is false
            Assert.IsTrue(jr.DDone[0]);
            Assert.AreEqual(food, works.Stock.Food);
            Assert.AreEqual(0, said.Count);
        }

        [Test]
        public void AGoalIsToldAfterTheFirstBasket()
        {
            var bay = new Bay(land, sites, works.Stock) { Folk = folk };
            folk.Bay = bay;
            jr.Ready = true;
            jr.Check();
            works.DidEarth = true;
            jr.Check();
            Assert.AreEqual(0, told.Count, "quiet before the fishers' first basket");
            bay.Deliveries = 1;
            var h = sites.Place(15, 13, "house"); h.Prog = 1; sites.Finish(h);
            jr.Check();
            CollectionAssert.AreEqual(new[] { "Цель выполнена: «Постройте жилой дом: Стройка, затем Здания»" }, told);
        }

        // step U646: openFinale()
        [Test]
        public void TheLastGoalCallsTheFinale()
        {
            int called = 0; jr.Finished += () => called++;
            for (int k = 0; k < jr.Goals.Length - 1; k++) jr.GDone[k] = true;
            jr.Ready = true; if (folk.Bay != null) folk.Bay.Deliveries = 1;
            jr.Check(); Assert.AreEqual(0, called); int last = jr.LastGoal; Assert.AreEqual(jr.Goals.Length - 1, last);
            jr.GDone[last] = true; jr.Check(); jr.Check();
            Assert.AreEqual(1, called); Assert.IsEmpty(told, "the finale instead of the toast");
            jr.PlayT = 3600 * 2 + 60 * 5;
            CollectionAssert.AreEqual(new[] { "Жителей: 5", "Зданий: 1", "Украшений: 0", "Изменено клеток земли: 0", "Дел поселения сделано: 1 из 37", "Времени в игре: 2 ч 5 мин" }, jr.FinaleRows(), "the one deed: eighteen minutes in the valley");
            Assert.AreEqual("1 мин", Journal.PlayText(0)); Assert.AreEqual("18 мин", Journal.PlayText(1080));
            StringAssert.StartsWith("Все 14 целей выполнены.", jr.FinaleText());
        }

        [Test]
        public void EighteenMinutesInTheValley()
        {
            jr.Ready = true;
            jr.Check();
            jr.Tick(5);
            Assert.AreEqual(1, jr.PlayT, 1e-9, "a long frame counts as one second");
            jr.PlayT = 1079.5;
            int wood = works.Stock.Wood;
            jr.Tick(.6);
            Assert.IsTrue(jr.DDone[15]);
            Assert.AreEqual(wood + 15, works.Stock.Wood);
        }

        [Test]
        public void TheJournalIsSaved()
        {
            works.DidEarth = true;
            folk.Spawn(12);
            jr.PlayT = 125.4;
            jr.Check();
            var s = SaveGame.Capture(land, lands, works, sites, folk);
            CollectionAssert.AreEqual(new[] { 1 }, s.gd);
            CollectionAssert.AreEqual(new[] { 1 }, s.dd);
            Assert.AreEqual(125, s.pt);
            var json = JsonUtility.ToJson(s);
            var (land2, lands2, works2, sites2, folk2, jr2) = NewGame();
            Assert.IsTrue(SaveGame.Apply(JsonUtility.FromJson<SaveData>(json), land2, lands2, works2, sites2, folk2));
            Assert.IsTrue(jr2.GDone[0]); Assert.IsFalse(jr2.GDone[1]);
            Assert.IsTrue(jr2.DDone[0]); Assert.IsFalse(jr2.DDone[8]);
            Assert.AreEqual(125, jr2.PlayT, 1e-9);
        }
    }
}
