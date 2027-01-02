// Step U1279: the invitation of the day and its postcards (Core/Daycard, Core/Daycardart).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class DaycardTests
    {
        static List<Freetime.Row> Rows(params int[] open) => Enumerable.Range(0, Freetime.ALL).Select(k => new Freetime.Row { What = (Freetime.What)k, Way = open.Contains(k) ? Freetime.Way.Go : Freetime.Way.Wait }).ToList();
        static readonly int[] EVERY = Enumerable.Range(0, Freetime.ALL).ToArray(); static readonly int[] KIDS = { 3, 7 };

        [Test]
        public void EveryOneHasItsOwnWords()
        {
            Assert.AreEqual(Freetime.ALL, Daycard.ALL.Length); foreach (var w in Daycard.ALL)
            {
                Assert.That(w.Call.Length, Is.InRange(12, 60), w.Call); Assert.That(w.Front.Length, Is.InRange(3, 23), w.Front); Assert.That(w.Note.Length, Is.InRange(30, 100), w.Note);
                foreach (string s in new[] { w.Call, w.Front, w.Note }) { Assert.AreEqual(s.Trim(), s); Assert.IsTrue(char.IsUpper(s[0]), s); StringAssert.DoesNotContain("|", s); } Assert.IsTrue(".!?".IndexOf(w.Note[w.Note.Length - 1]) >= 0, w.Note); Assert.IsTrue(".!?".IndexOf(w.Call[w.Call.Length - 1]) >= 0, w.Call);
            }
            Assert.AreEqual(Freetime.ALL, Daycard.ALL.Select(w => w.Call).Distinct().Count()); Assert.AreEqual(Freetime.ALL, Daycard.ALL.Select(w => w.Front).Distinct().Count()); Assert.AreEqual(Freetime.ALL, Daycard.ALL.Select(w => w.Note).Distinct().Count());
        }

        [Test]
        public void EachDaySomebodyAsksToWhatCanBeBegun()
        {
            var d = new Daycard(); var some = Rows(1, 2, 13, 24, 25); Assert.IsTrue(d.Ask(100, some, 9, KIDS)); int what = d.What; CollectionAssert.Contains(new[] { 1, 2, 13, 24, 25 }, what); Assert.That(d.Who, Is.InRange(0, 8)); Assert.IsNotEmpty(Daycard.Name(d.Who));
            Assert.IsFalse(d.Ask(100, some, 9, KIDS), "once a day"); Assert.AreEqual(what, d.What);
            // what cannot be begun any more stays as it is, until the page is opened: then somebody asks to another thing
            var less = Rows(new[] { 1, 2, 13, 24, 25 }.Where(k => k != what).ToArray()); Assert.IsFalse(d.Ask(100, less, 9, KIDS)); Assert.AreEqual(what, d.What); Assert.IsTrue(d.Ask(100, less, 9, KIDS, true)); Assert.AreNotEqual(what, d.What); Assert.IsFalse(d.Ask(100, less, 9, KIDS, true));
            // a new game can begin next to nothing: nobody asks yet, and as soon as it can, somebody does
            var few = new Daycard(); few.Ask(5, Rows(1, 2), 5, KIDS); Assert.AreEqual(-1, few.What); Assert.IsFalse(few.Finish()); Assert.IsTrue(few.Ask(5, some, 5, KIDS)); Assert.GreaterOrEqual(few.What, 0); var nobody = new Daycard(); nobody.Ask(5, some, 0, KIDS); Assert.AreEqual(-1, nobody.What);
        }

        [Test]
        public void AllTheCardsComeOneAfterAnother()
        {
            var d = new Daycard(); var all = Rows(EVERY); var met = new List<int>();
            for (int day = 1; day <= Freetime.ALL; day++)
            {
                Assert.IsTrue(d.Ask(day, all, 30, KIDS)); CollectionAssert.DoesNotContain(met, d.What, "what has no card yet comes first"); bool young = d.What == (int)Freetime.What.Kite || d.What is (int)Freetime.What.Seek or (int)Freetime.What.Sand; Assert.AreEqual(young, d.Who < 0); if (young) CollectionAssert.Contains(KIDS, -1 - d.Who); Assert.IsNotEmpty(Daycard.Name(d.Who));
                met.Add(d.What); Assert.IsTrue(d.Finish()); Assert.IsFalse(d.Finish(), "one card a day"); Assert.IsFalse(d.Ask(day, all, 30, KIDS, true)); Assert.AreEqual(day, d.Cards); CollectionAssert.AreEqual(met, d.Album());
            }
            // then once more, never the same within a few days; the day a card first came stays
            var last = new List<int>(met); var first = (int[])d.First.Clone(); for (int day = Freetime.ALL + 1; day < 200; day++) { d.Ask(day, all, 30, KIDS); CollectionAssert.DoesNotContain(last.Skip(last.Count - Daycard.LATELY), d.What); last.Add(d.What); d.Finish(); } CollectionAssert.AreEqual(first, d.First); Assert.Greater(d.Times.Min(), 3); Assert.AreEqual(199, d.Times.Sum());
            // without children no child asks; who was not visited is not pressed
            var lone = new Daycard(); for (int day = 0; day < 120; day++) { lone.Ask(day, all, 30, new int[0]); Assert.GreaterOrEqual(lone.Who, 0); if (day % 3 > 0) lone.Finish(); } Assert.AreEqual(Freetime.ALL - 3, lone.Cards);
        }

        [Test]
        public void WhatHasComeIsKept()
        {
            var d = new Daycard(); var all = Rows(EVERY); for (int day = 2550; day < 2562; day++) { d.Ask(day, all, 30, KIDS); if (day != 2561) d.Finish(); } var e = Daycard.Read(d.Saved); Assert.AreEqual(d.Saved, e.Saved); Assert.AreEqual(2561, e.Day); Assert.AreEqual(d.What, e.What); Assert.AreEqual(d.Who, e.Who); Assert.IsFalse(e.Done); CollectionAssert.AreEqual(d.Album(), e.Album()); Assert.AreEqual(11, e.Cards); StringAssert.DoesNotContain("|", d.Saved);
            d.Finish(); Assert.IsTrue(Daycard.Read(d.Saved).Done); d.Ask(2562, all, 30, KIDS); e = Daycard.Read(d.Saved); e.Ask(2563, all, 30, KIDS); d.Ask(2563, all, 30, KIDS); Assert.AreEqual(d.What, e.What);
            foreach (string bad in new[] { null, "", "/", "//", "1.2/3/4", "a.b.c.d//", "5.99.1.0//", "5.-7.1.0//x", "5.1.0.0/1.1.99/7.1,..,a.b.c,-3.1.1,2.0.5" }) { var got = Daycard.Read(bad); Assert.That(got.What, Is.InRange(-1, Freetime.ALL - 1)); Assert.That(got.Cards, Is.InRange(0, 1)); got.Ask(9, all, 30, KIDS); Assert.GreaterOrEqual(got.What, 0); Assert.IsTrue(got.Finish()); }
            // days are counted from the first of January 2020, a card keeps the day before it
            Assert.AreEqual("01.01", Daycard.Stamped(1)); Assert.AreEqual("1 января 2020", Daycard.Written(1)); int now = (new DateTime(2027, 2, 28) - new DateTime(2020, 1, 1)).Days + 1; Assert.AreEqual("28.02", Daycard.Stamped(now)); Assert.AreEqual("2027", Daycard.Year(now)); Assert.AreEqual("28 февраля 2027", Daycard.Written(now));
        }

        [Test]
        public void TheCardsArePainted()
        {
            var seen = new HashSet<long>(); for (int k = 0; k < Freetime.ALL; k++)
            {
                int w = Daycardart.WIDE / 2, h = Daycardart.HIGH / 2; var px = Daycardart.Front(k, w, h); Assert.AreEqual(w * h * 4, px.Length); Assert.AreEqual(0, px[3], "round corners"); Assert.AreEqual(255, px[(h / 2 * w + w / 2) * 4 + 3]); long sum = 17; for (int q = 0; q < px.Length; q += 7) sum = unchecked(sum * 31 + px[q]); seen.Add(sum);
                var at = Daycardart.Stamp(k, 52, 62); Assert.AreEqual(52 * 62 * 4, at.Length); Assert.AreEqual(255, at[(31 * 52 + 26) * 4 + 3]);
            }
            Assert.Greater(seen.Count, 8, "one sees at once that they are different");
            var back = Daycardart.Back(); Assert.AreEqual(Daycardart.WIDE * Daycardart.HIGH * 4, back.Length); Assert.AreEqual(0, back[3]); var mark = Daycardart.Postmark("02.01", "2027"); Assert.AreEqual(Daycardart.POSTW * Daycardart.POSTH * 4, mark.Length); int ink = 0; for (int q = 3; q < mark.Length; q += 4) if (mark[q] > 90) ink++; Assert.That(ink / (double)(mark.Length / 4), Is.InRange(.05, .45));
        }
    }
}
