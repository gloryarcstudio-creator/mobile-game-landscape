// The campaign's chronicle (step U719): its own events, the two halves, pictures and places.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class HistoryTests
    {
        SceneRig rig;
        Chronicle New(int art = 455)
        {
            rig = new SceneRig(); rig.land.ArtRevision = art; rig.folk.Journal = new Journal(rig.land, rig.lands, new Earthworks(rig.land, rig.lands, new LandSurface(rig.land)), rig.sites, rig.folk);
            return new Chronicle(JsonUtility.FromJson<ChronicleTexts>(Resources.Load<TextAsset>("TerraMir/chronicle").text), rig.land, rig.lands, rig.sites, rig.folk);
        }
        static List<string> Said(Chronicle c, int from = 0) => c.List.Skip(from).Select(e => e.Text).ToList();
        Building Add(string kind) { var b = new Building { T = kind, I = 15, J = 13, Done = true, Prog = 1, Lvl = 1 }; rig.sites.List.Add(b); return b; }

        [Test]
        public void ItTellsOfTheCampaign()
        {
            var c = New(); Assert.IsTrue(c.History); c.Start(); int n = c.List.Count; rig.folk.Journal.PlayT = 4000;
            rig.sites.Campaign.Stage = 2; rig.sites.Campaign.Discoveries = 1; var court = Add("songcourt"); Add("lumber"); c.Update(.1);
            CollectionAssert.AreEquivalent(new[] { "Начался этап «Первые соседи»", "Начался этап «Поселковая площадь»", "Изучен памятник «Круг солнцестояния»", "Открыто место досуга «Двор сказителей»", "Лесорубы получили свой дом у леса" }, Said(c, n), "and nothing of the hours");
            rig.sites.Campaign.FestivalHeld = true; c.Update(3); Assert.AreEqual("c:f", c.List.Last().Key); foreach (var e in c.List) Assert.IsTrue(Chronicle.Own(e), e.Text);
            var stage = c.List.Find(e => e.Key == "c:s1"); Assert.AreEqual("bunting", Chronicle.Picture(stage)); Assert.IsFalse(c.Place(stage, out _, out _, out _)); Assert.AreEqual("1 ч 6 мин от высадки", Chronicle.When(stage));
            var place = c.List.Find(e => e.Key == "b:songcourt"); Assert.AreEqual("songcourt", Chronicle.Picture(place)); Assert.IsTrue(c.Place(place, out var b, out double x, out double z)); Assert.AreSame(court, b); Assert.AreEqual(16, x); Assert.AreEqual(14, z);
            rig.sites.List.Remove(court); Assert.IsFalse(c.Place(place, out _, out _, out _), "it stands no more"); Assert.IsTrue(c.Place(c.List.Find(e => e.Key == "c:w0"), out b, out x, out _)); Assert.IsNull(b); Assert.AreEqual(IslandCampaign.Wonders[0].X + .5, x);

            var s = new SaveData(); c.Save(s); var d = New(); d.Load(s); CollectionAssert.AreEqual(Said(c), Said(d), "the keys are known again after loading");
        }

        [Test]
        public void TwoHalves()
        {
            var c = New(); c.Start(); rig.folk.ChronOnce("tel1"); rig.folk.ChronOnce("land4"); rig.folk.ChronOnce("grebe1"); rig.folk.ChronOnce("wed1"); c.SetTown("Лужки"); var own = new List<Chronicle.Entry>(); var first = new List<Chronicle.Entry>(); c.Half(true, own); c.Half(false, first);
            CollectionAssert.AreEqual(new[] { "grebe1", "tel1" }, first.Select(e => e.Key), "the newest first"); Assert.AreEqual(c.List.Count, own.Count + first.Count); Assert.AreEqual("Поселение получило имя «Лужки»", own[0].Text); Assert.AreEqual("mailbox", Chronicle.Picture(own[0]));
            var land = own.Find(e => e.Key == "land4"); Assert.AreEqual("Экспедиция открыла новую землю: Большой остров", land.Text); Assert.AreEqual("@land4", Chronicle.Picture(land)); Assert.IsFalse(c.Place(land, out _, out _, out _)); rig.lands.Open[4] = true; Assert.IsTrue(c.Place(land, out _, out double x, out _)); Assert.AreEqual(35, x);
            Assert.AreEqual(Chronicle.LANDING, Chronicle.When(own.Last())); Assert.AreEqual("1 ч от высадки", Chronicle.When(new Chronicle.Entry { T = 3610 })); Assert.AreEqual(Chronicle.EARLIER, Chronicle.When(new Chronicle.Entry { T = Chronicle.BEFORE }));
        }

        [Test]
        public void AnOlderGameAndAnOlderWorld()
        {
            var c = New(); c.Load(new SaveData { chT = new[] { 5, 90 }, chK = new[] { "=" + Chronicle.FIRST, "tel1" } }); rig.sites.Campaign.Stage = 1; rig.folk.Journal.PlayT = 5000; c.Start();
            Assert.AreEqual("Начался этап «Первые соседи»", c.List[0].Text); Assert.AreEqual(Chronicle.EARLIER, Chronicle.When(c.List[0])); Assert.AreEqual("tel1", c.List.Last().Key); int n = c.List.Count; c.Update(3); Assert.AreEqual(n, c.List.Count, "told once");
            c = New(454); Assert.IsFalse(c.History); c.Start(); rig.sites.Campaign.Stage = 2; Add("songcourt"); rig.folk.Journal.PlayT = 4000; c.Update(3); CollectionAssert.Contains(Said(c), "В долине проведено 1 ч 6 мин"); Assert.IsFalse(Said(c).Any(t => t.Contains("этап") || t.Contains("досуга")));
        }

        static bool There(string p, List<string> decor) => p[0] == '@' ? Glyphs.Names.Contains(p.Substring(1)) : Construction.Kinds.ContainsKey(p) || decor.Contains(p);

        [Test]
        public void EveryPictureIsThere()
        {
            var c = New(); var decor = JsonUtility.FromJson<DecorSet>(Resources.Load<TextAsset>("TerraMir/decor").text).kinds.Select(k => k.k).ToList(); var texts = JsonUtility.FromJson<ChronicleTexts>(Resources.Load<TextAsset>("TerraMir/chronicle").text);
            for (int k = 0; k < texts.k.Length; k++) { var e = new Chronicle.Entry { Key = texts.k[k], Text = texts.t[k] }; if (Chronicle.Own(e)) { string p = Chronicle.Picture(e); Assert.IsTrue(There(p, decor), texts.k[k] + ": " + p); } }
            foreach (var t in new[] { "Первый жилой дом улучшен до второго уровня", "Через воду перекинули первый мост", "Жители выкопали первый пруд", "Выполнено 10 просьб жителей", "Поставили первый улей: над цветами летают пчёлы", "Собрана первая коллекция находок", "что-то другое" })
            { string p = Chronicle.Picture(new Chronicle.Entry { Text = t }); Assert.IsTrue(There(p, decor), t + ": " + p); }
        }
    }
}
