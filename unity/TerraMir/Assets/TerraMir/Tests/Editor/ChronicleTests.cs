// The chronicle and the settlement's name (step U643).
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class ChronicleTests
    {
        static ChronicleTexts Texts() => JsonUtility.FromJson<ChronicleTexts>(Resources.Load<TextAsset>("TerraMir/chronicle").text);
        static Chronicle New(out SceneRig rig, params int[][] houses)
        {
            rig = new SceneRig(houses);
            rig.folk.Journal = new Journal(rig.land, rig.lands, new Earthworks(rig.land, rig.lands, new LandSurface(rig.land)), rig.sites, rig.folk);
            return new Chronicle(Texts(), rig.land, rig.lands, rig.sites, rig.folk);
        }

        [Test]
        public void TheTexts()
        {
            var t = Texts(); Assert.AreEqual(t.k.Length, t.t.Length); Assert.AreEqual(549, t.k.Length); CollectionAssert.AllItemsAreUnique(t.k);
            foreach (var s in t.t) { Assert.IsNotEmpty(s); Assert.IsFalse(s.EndsWith("."), s); }
            foreach (var k in new[] { "hw1", "moon1", "obs10", "obsAll", "tel1", Kids.TEL_CHRON, BedWatering.CHRON, "water1", "land1", "land8", "b:house", "b:nhall" }) CollectionAssert.Contains(t.k, k);
        }

        [Test]
        public void ANewGame()
        {
            var c = New(out var rig);
            rig.folk.ChronOnce("tel1"); rig.folk.ChronKeys.Clear();           // before it starts nothing is written
            c.Start(); c.Start();
            Assert.AreEqual(1, c.List.Count); Assert.AreEqual(Chronicle.FIRST, c.List[0].Text); Assert.AreEqual("Час игры 1", Chronicle.Heading(c.List[0]));
            rig.folk.Journal.PlayT = 130; Assert.IsTrue(rig.folk.ChronOnce("tel1")); Assert.IsFalse(rig.folk.ChronOnce("tel1")); rig.folk.ChronOnce("no such event");
            Assert.AreEqual(2, c.List.Count); Assert.AreEqual("2 мин. Вечером житель впервые смотрел в телескоп на звёзды", Chronicle.Line(c.List[1]));
            rig.sites.List.Add(new Building { T = "house", I = 15, J = 13, Done = true, Prog = 1, Lvl = 2, Style = "cottage" });
            rig.folk.Journal.PlayT = 3725; c.Update(.1);
            var said = c.List.ConvertAll(e => e.Text).GetRange(2, c.List.Count - 2);
            CollectionAssert.AreEquivalent(new[] { "Построен первый жилой дом", "Первый жилой дом улучшен до второго уровня", "В долине проведено 1 ч 2 мин" }, said);
            Assert.AreEqual("Час игры 2", Chronicle.Heading(c.List[2]));
            for (int k = 0; k < 100; k++) c.Update(.1);
            Assert.AreEqual(5, c.List.Count); Assert.AreEqual("5 записей", c.Count());
        }

        [Test]
        public void AGameFromBeforeTheChronicle()
        {
            var c = New(out var rig, new[] { 15, 13 }); rig.folk.Journal.PlayT = 5000;
            foreach (var k in new[] { "hw1", "tel1", "gone" }) rig.folk.ChronKeys.Add(k);
            c.Load(new SaveData()); c.Start(); int n = c.List.Count;
            Assert.AreEqual("Летопись начата. В поселении 5 жителей", c.List[n - 1].Text); Assert.AreEqual(5000, c.List[n - 1].T);
            for (int k = 0; k < n - 1; k++) { Assert.AreEqual(Chronicle.BEFORE, c.List[k].T); Assert.AreEqual("До начала летописи", Chronicle.Heading(c.List[k])); }
            Assert.AreEqual("Вечером житель впервые смотрел в телескоп на звёзды", Chronicle.Line(c.List[1])); Assert.IsTrue(c.List.Exists(e => e.Text == "Построен первый жилой дом"));
        }

        [Test]
        public void TheNameAndTheSave()
        {
            var c = New(out var rig); c.Start();
            Assert.AreEqual("Летопись поселения", c.Title()); Assert.IsNull(c.SetTown("   "));
            Assert.AreEqual("Теперь поселение зовётся «Тихая гавань»", c.SetTown("  Тихая \n <гавань> ")); Assert.IsNull(c.SetTown("Тихая гавань"));
            Assert.AreEqual("Поселение получило имя «Тихая гавань»", c.List[1].Text); Assert.AreEqual("Летопись: «Тихая гавань»", c.Title());
            Assert.AreEqual(24, Chronicle.Clean(new string('я', 40)).Length);
            rig.folk.Journal.PlayT = 60; rig.folk.ChronOnce("hw1");
            var s = new SaveData(); c.Save(s); CollectionAssert.AreEqual(new[] { 0, 0, 60 }, s.chT); Assert.AreEqual("hw1", s.chK[2]); StringAssert.StartsWith("=", s.chK[1]);
            var d = New(out _); d.Load(s); d.Start();
            Assert.AreEqual("Тихая гавань", d.Town); CollectionAssert.AreEqual(c.List.ConvertAll(Chronicle.Line), d.List.ConvertAll(Chronicle.Line));
            Assert.AreEqual("Имя поселения убрано", d.SetTown(""));
        }

        [Test]
        public void Plurals() { Assert.AreEqual("житель", Chronicle.Plur(21, "житель", "жителя", "жителей")); Assert.AreEqual("жителя", Chronicle.Plur(3, "житель", "жителя", "жителей")); Assert.AreEqual("жителей", Chronicle.Plur(12, "житель", "жителя", "жителей")); }
    }
}
