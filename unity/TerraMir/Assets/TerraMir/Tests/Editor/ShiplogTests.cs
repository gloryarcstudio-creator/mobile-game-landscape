// The log of the expedition's ship (step U1237): one entry after the other as the hours go by, other ones on each voyage, and the card of the shipyard leads on board while the ship is away.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class ShiplogTests
    {
        [Test]
        public void OneEntryAfterTheOther()
        {
            Assert.AreEqual(1, Shiplog.Written(5, 0).Count, "how it set out"); Assert.AreEqual(Shiplog.ALL, Shiplog.Written(5, .999).Count, "all of it before the land is found"); Assert.AreEqual(0, Shiplog.Written(0, .5).Count); Assert.AreEqual(0, Shiplog.Written(9, .5).Count);
            int before = 0; for (double over = 0; over <= 1; over += .01) { var L = Shiplog.Written(3, over); Assert.AreEqual(L.Count, Shiplog.Count(3, over)); Assert.That(L.Count - before, Is.InRange(0, 1)); before = L.Count; for (int k = 0; k < L.Count; k++) { Assert.LessOrEqual(L[k].At, over + 1e-6); if (k > 0) Assert.Greater(L[k].At, L[k - 1].At); } }
        }

        [Test]
        public void OthersOnEveryVoyage()
        {
            var ends = new HashSet<string>(); var seas = new HashSet<string>();
            for (int land = 1; land < Voyage.LANDS.Length; land++)
            {
                var all = Shiplog.Written(land, 1).Select(e => e.Text).ToList(); CollectionAssert.AllItemsAreUnique(all); foreach (string t in all) { Assert.That(t.Length, Is.InRange(20, 62), t); Assert.IsFalse(t.EndsWith(".") || t.Contains("—"), t); } seas.Add(string.Join("|", all.Skip(1).Take(Shiplog.SEA))); foreach (string t in all.Skip(1 + Shiplog.SEA)) Assert.IsTrue(ends.Add(t), t); StringAssert.EndsWith("Готовим шлюпку", all.Last());
            }
            Assert.AreEqual(8, seas.Count); Assert.AreEqual("", Shiplog.Text(0, 1)); Assert.AreEqual("", Shiplog.Text(1, -1)); Assert.AreEqual("", Shiplog.Text(1, Shiplog.ALL));
        }

        [Test]
        public void TheHourItWasWritten()
        {
            var now = new DateTime(2027, 1, 1, 9, 5, 0); Assert.AreEqual("9:05", Shiplog.Clock(now, now)); Assert.AreEqual("0:07", Shiplog.Clock(new DateTime(2027, 1, 1, 0, 7, 59), now)); Assert.AreEqual("вчера 23:40", Shiplog.Clock(new DateTime(2026, 12, 31, 23, 40, 0), now)); Assert.AreEqual("30 декабря 7:00", Shiplog.Clock(new DateTime(2026, 12, 30, 7, 0, 0), now));
        }

        [Test]
        public void WhatHasBeenRead()
        {
            Assert.AreEqual(0, Shiplog.Read("", 4)); Assert.AreEqual(0, Shiplog.Read(null, 4)); Assert.AreEqual(3, Shiplog.Read("4:3", 4)); Assert.AreEqual(0, Shiplog.Read("4:3", 2), "another voyage begins anew"); Assert.AreEqual(0, Shiplog.Read("4:x", 4)); Assert.AreEqual(0, Shiplog.Read("4:-2", 4));
            var r = new SceneRig(); int news = 0, day = 3; var a = new Amusements(r.sites) { News = () => news, Day = () => day, Wheel = () => 4 }; CollectionAssert.AreEqual(new[] { Amusements.Do.Clay }, a.Offers()); news = 1; Assert.AreEqual(Amusements.Do.Log, a.Offers()[0], "a new entry comes first"); string first = a.Line(Amusements.Do.Log); a.Done(Amusements.Do.Log); Assert.IsTrue(a.Can(Amusements.Do.Log), "and again on the same day when there is another"); Assert.AreNotEqual(first, a.Line(Amusements.Do.Log)); news = 0; Assert.IsFalse(a.Can(Amusements.Do.Log));
            Assert.AreEqual(Amusements.ALL, new Amusements(r.sites, "1,2,3,4").Saved.Split(',').Length, "what was kept before there was a log");
        }

        [Test]
        public void TheCardLeadsOnBoard()
        {
            var r = new SceneRig(); var b = new Building { T = "shipyard", I = 18, J = 13, Done = true, Prog = 1, Lvl = 1 }; r.sites.List.Add(b); r.sites.IndexBuildings(); Assert.IsFalse(BuildingCard.Of(b, r.sites).Acts.Exists(a => a.What == BuildingCard.Do.Aboard)); var act = BuildingCard.Of(b, r.sites, away: true).Acts.Single(a => a.What == BuildingCard.Do.Aboard); Assert.IsTrue(act.Can && act.First);
        }
    }
}
