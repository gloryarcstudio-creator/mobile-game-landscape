// Step U1213 (Core/Birthdays): everybody's day of the real calendar, given out once and kept in the save.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class BirthdaysTests
    {
        DateTime now; Birthdays days;
        [SetUp] public void Today() { now = new DateTime(2026, 12, 30, 15, 0, 0); days = new Birthdays { Clock = () => now }; }
        static IEnumerable<(int, bool)> People(int n, int kids = 0) => Enumerable.Range(0, n).Select(k => (k, false)).Concat(Enumerable.Range(0, kids).Select(k => (k, true)));

        [Test]
        public void EverybodyHasOneOfTheirOwn()
        {
            days.Give(People(60, 6), false); var all = People(60, 6).Select(q => days.Of(q.Item1, q.Item2)).ToList(); Assert.IsTrue(all.All(d => d > 0)); Assert.AreEqual(66, all.Distinct().Count(), "no two on one day");
            var wait = People(60, 6).Select(q => days.Until(q.Item1, q.Item2)).OrderBy(n => n).ToList(); Assert.AreEqual(0, wait[0], "the first one is today"); for (int k = 1; k < wait.Count; k++) { Assert.GreaterOrEqual(wait[k] - wait[k - 1], 1); Assert.LessOrEqual(wait[k] - wait[k - 1], Birthdays.GAP); }
            Assert.IsFalse(Enumerable.Range(0, 60).Select(k => days.Until(k, false)).SequenceEqual(Enumerable.Range(0, 60).Select(k => days.Until(k, false)).OrderBy(n => n)), "not in the order they came");
        }

        [Test]
        public void ANewcomerGetsOneAfterTheOthersAndNobodysChanges()
        {
            days.Give(People(5), false); var was = Enumerable.Range(0, 5).Select(k => days.Of(k, false)).ToList(); int most = Enumerable.Range(0, 5).Max(k => days.Until(k, false)); days.Give(People(6, 1), false); CollectionAssert.AreEqual(was, Enumerable.Range(0, 5).Select(k => days.Of(k, false)).ToList());
            Assert.Greater(days.Until(5, false), most); Assert.Greater(days.Until(0, true), most); Assert.AreNotEqual(days.Of(5, false), days.Of(0, true));
        }

        [Test]
        public void InANewGameNotOnItsFirstDay()
        {
            days.Give(People(5), true); Assert.IsFalse(days.Due(out _, out _)); Assert.AreEqual(1, Enumerable.Range(0, 5).Min(k => days.Until(k, false))); now = now.AddDays(1); Assert.IsTrue(days.Due(out int k0, out bool kid)); Assert.IsFalse(kid); Assert.AreEqual(0, days.Until(k0, false));
        }

        [Test]
        public void APartyWaitsTwoDaysAndIsHeldOnce()
        {
            days.Give(People(3), false); Assert.IsTrue(days.Due(out int first, out _)); now = now.AddDays(Birthdays.LATE); Assert.IsTrue(days.Due(out int still, out _)); Assert.AreEqual(first, still, "the oldest first"); days.Keep(first, false);
            Assert.IsTrue(!days.Due(out int next, out _) || next != first); now = now.AddDays(400); days.Due(out int later, out _); Assert.AreNotEqual(first == later && days.Until(first, false) > 0, true); var alone = new Birthdays { Clock = () => now }; alone.Give(People(1), false); now = now.AddDays(Birthdays.LATE + 1); Assert.IsFalse(alone.Due(out _, out _), "too late");
            now = now.AddDays(-Birthdays.LATE - 1).AddYears(1); Assert.IsTrue(alone.Due(out _, out _), "and again a year later"); alone.Keep(0, false); Assert.IsFalse(alone.Due(out _, out _));
        }

        [Test]
        public void TheSaveKeepsThem()
        {
            Assert.IsNull(days.Save()); days.Give(People(20, 3), false); days.Due(out int k, out bool kid); days.Keep(k, kid); var o = days.Save(); var other = new Birthdays { Clock = () => now }; other.Load(o); foreach (var (n, small) in People(20, 3)) Assert.AreEqual(days.Of(n, small), other.Of(n, small));
            Assert.IsFalse(other.Due(out _, out _), "it knows that today's was held"); other.Give(People(21, 3), false); Assert.Greater(other.Until(20, false), Enumerable.Range(0, 20).Max(n => other.Until(n, false)));
            other.Load(new Calendar { who = new[] { 1345, 230, 0, 501 }, last = 20261230, kept = 20261229 }); Assert.AreEqual(0, other.Of(0, false)); Assert.AreEqual(0, other.Of(1, false)); Assert.AreEqual(501, other.Of(3, false)); other.Load(null); Assert.AreEqual(0, other.Of(3, false)); other.Load(new Calendar { who = new[] { 501 }, last = -7 }); Assert.AreEqual(0, other.Of(0, false));
        }

        [Test]
        public void InWords()
        {
            Assert.AreEqual("", days.Line(0, false)); days.Give(People(1), false); Assert.AreEqual("30 декабря, сегодня!", days.Line(0, false)); now = now.AddDays(-1); Assert.AreEqual("30 декабря, завтра", days.Line(0, false)); now = now.AddDays(30); Assert.AreEqual("30 декабря", days.Line(0, false));
        }

        [Test]
        public void SoonAndFartherAhead()
        {
            days.Load(new Calendar { who = new[] { 1230, 1231, 102, 104, 110, 120, 131, 501, 1229 }, kid = new[] { 105 }, last = 20271229, kept = 20261229 }); CollectionAssert.AreEqual(new[] { 0, 1, 3, 5, 11, 21, 32, 122, 364 }, Enumerable.Range(0, 9).Select(k => days.Until(k, false)));
            CollectionAssert.AreEqual(new[] { "Сегодня, 30 декабря", "Завтра, 31 декабря", "Через 3 дня, 2 января", "Через 5 дней, 4 января", "Через 11 дней, 10 января", "Через 21 день, 20 января", "31 января", "1 мая", "29 декабря" }, Enumerable.Range(0, 9).Select(k => days.Soon(k, false))); Assert.AreEqual("Через 6 дней, 5 января", days.Soon(0, true)); Assert.AreEqual("", days.Soon(20, false));
        }

        [Test]
        public void WhoseIsInSoManyDays()
        {
            days.Give(People(4), false); int k0 = Enumerable.Range(0, 4).First(k => days.Until(k, false) == 0), k1 = Enumerable.Range(0, 4).OrderBy(k => days.Until(k, false)).ElementAt(1); Assert.IsTrue(days.In(0, out int who, out bool kid)); Assert.AreEqual(k0, who); Assert.IsFalse(kid);
            days.Keep(k0, false); Assert.IsFalse(days.In(0, out who, out _), "it has been held"); Assert.AreEqual(-1, who); Assert.IsTrue(days.In(days.Until(k1, false), out who, out _)); Assert.AreEqual(k1, who);
        }
    }
}
