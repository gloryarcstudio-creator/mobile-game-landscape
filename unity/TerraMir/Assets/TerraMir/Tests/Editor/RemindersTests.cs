// What the phone tells of while the game is closed (step U720).
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class RemindersTests
    {
        const long DAY = 86400, NOON = 20000 * DAY + 12 * 3600;
        Construction town; long now;

        [SetUp]
        public void Town()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land);
            now = NOON; town = new Construction(land, lands, new Earthworks(land, lands, new LandSurface(land))) { NowSeconds = () => now }; town.Campaign.Stage = 1;
        }
        // a site whose time began so long ago that `left` seconds remain
        Building Site(string kind, int left, int level = 1) { var b = new Building { T = kind, I = 10, J = 10, Lvl = level, BuildSince = now }; town.List.Add(b); b.BuildSince = now - (town.LeftSeconds(b) - left); Assert.AreEqual(left, town.LeftSeconds(b)); return b; }
        List<Reminder> Of(int land = 0, long due = 0, long offset = 0) => Reminders.Of(town, land, due, now, offset);

        [Test]
        public void WhatIsTold()
        {
            Assert.IsEmpty(Of()); Site("house", 300); Assert.IsEmpty(Of(), "in five minutes: the player has hardly put the phone away"); Site("sawmill", 1000);
            var r = Of(); Assert.AreEqual(1, r.Count); Assert.AreEqual(now + 1000, r[0].At); Assert.AreEqual("Достроено: лесопилка.", r[0].Text);
            r = Of(4, now + 1500); Assert.AreEqual(1, r.Count, "both within a quarter of an hour"); Assert.AreEqual(now + 1500, r[0].At); Assert.AreEqual("Экспедиция завершена: Большой остров. Можно осмотреть новый берег. Достроено: лесопилка.", r[0].Text);
            r = Of(4, now + 7200); Assert.AreEqual(2, r.Count); Assert.AreEqual("Экспедиция завершена: Большой остров. Можно осмотреть новый берег.", r[1].Text); Assert.AreEqual(1, Of(4, now - 5).Count, "it is over already");
        }

        [Test]
        public void ManyBuildings()
        {
            Site("carpenter", 1000, 2); Assert.AreEqual("Улучшено: столярная.", Of()[0].Text); Site("market", 1100); StringAssert.StartsWith("Достроено: ", Of()[0].Text); StringAssert.EndsWith(" и рынок.", Of()[0].Text);
            Site("pier", 1200); Assert.AreEqual("Закончено строек: 3. Жители ждут вас.", Of()[0].Text); town.List.Clear(); for (int k = 1; k <= 5; k++) Site("market", 1000 * k); Assert.AreEqual(Reminders.MOST, Of().Count);
            town.List[0].Ruin = true; Assert.AreEqual(now + 2000, Of()[0].At); town.List[1].BuildSince = 0; Assert.AreEqual(now + 3000, Of()[0].At, "nobody has begun there");
        }

        [Test]
        public void AtNightThePhoneIsSilent()
        {
            long morning = NOON - 3 * 3600 + DAY; Assert.AreEqual(NOON + 9 * 3600, Of(4, NOON + 9 * 3600)[0].At, "nine in the evening"); Assert.AreEqual(morning, Of(4, NOON + 10 * 3600)[0].At, "ten: the next morning at nine"); Assert.AreEqual(morning, Of(4, NOON + 14 * 3600)[0].At, "two at night");
            Assert.AreEqual(morning, Of(4, NOON + 8 * 3600, 2 * 3600)[0].At + 2 * 3600, "by the clock of the phone"); Site("market", 14 * 3600 - 60); var r = Of(4, NOON + 11 * 3600); Assert.AreEqual(1, r.Count, "one message in the morning"); Assert.AreEqual(morning, r[0].At); StringAssert.Contains("рынок", r[0].Text);
        }

        [Test]
        public void WhenItIsWorthAsking()
        {
            Assert.IsFalse(Reminders.Worth(town, 0, 0, now)); Assert.IsFalse(Reminders.Worth(town, 1, now + 600, now), "the first expedition is short"); Assert.IsTrue(Reminders.Worth(town, 4, now + 1800, now)); Site("house", 60); Assert.IsFalse(Reminders.Worth(town, 0, 0, now)); Site("market", 1800); Assert.IsTrue(Reminders.Worth(town, 0, 0, now));
            town.Land.ArtRevision = 454; Assert.IsFalse(Reminders.Worth(town, 4, now + 1800, now)); Assert.IsEmpty(Of(4, now + 7200), "the page's own game stays as it was");
        }

        // step U1214: a birthday, at ten in the morning, the next one only
        [Test]
        public void OnABirthday()
        {
            List<Reminder> With(params int[] days) => Reminders.Of(town, 0, 0, now, 0, d => days.Contains(d) ? "Савва" : null); long ten = NOON - 2 * 3600; Assert.IsEmpty(With()); Assert.IsEmpty(With(0), "ten is past"); Assert.IsEmpty(With(Reminders.AHEAD));
            var r = With(0, 2, 3); Assert.AreEqual(1, r.Count); Assert.AreEqual(ten + 2 * DAY, r[0].At); Assert.AreEqual("Сегодня день рождения: Савва. Друзья готовят торт и ждут вас.", r[0].Text); now = NOON - 6 * 3600; Assert.AreEqual(ten, With(0)[0].At); now = NOON;
            for (int k = 1; k <= 5; k++) Site("market", 3000 * k); r = With(1); Assert.AreEqual(Reminders.MOST, r.Count); Assert.AreEqual(ten + DAY, r[Reminders.MOST - 1].At, "the last of the others gives way"); Assert.AreEqual(ten + DAY - 7200, Reminders.Of(town, 0, 0, now, 7200, d => d == 1 ? "Зоя" : null)[Reminders.MOST - 1].At, "by the clock of the phone");
        }
    }
}
