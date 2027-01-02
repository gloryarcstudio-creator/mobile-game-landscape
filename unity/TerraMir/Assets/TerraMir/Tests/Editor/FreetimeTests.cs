// Step U1241: the page «Занятия» (Core/Freetime) and its small scenes (Core/Toybox).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class FreetimeTests
    {
        static Building Put(SceneRig r, string kind, bool done = true) { var b = new Building { T = kind, I = 18, J = 13, Done = done, Prog = done ? 1 : .3, Lvl = 1 }; r.sites.List.Add(b); r.sites.IndexBuildings(); return b; }
        static Freetime.Row Of(Freetime f, Freetime.What w) => f.Rows().Single(q => q.What == w);

        [Test]
        public void EveryOneHasItsWordsAndItsScene()
        {
            var names = new HashSet<string>(Herds.Names); Assert.AreEqual(Freetime.ALL, Herds.TOYS.Length); var f = new Freetime(new SceneRig().sites);
            for (int k = 0; k < Freetime.ALL; k++)
            {
                var w = (Freetime.What)k; Assert.LessOrEqual(Freetime.Name(w).Length, 20, Freetime.Name(w)); Assert.LessOrEqual(Freetime.Act(w).Length, 10, Freetime.Act(w)); Assert.IsTrue(names.Contains(Freetime.Picture(w)), Freetime.Picture(w)); string kind = Freetime.Kind(w); Assert.IsTrue(kind == "" || Construction.Kinds.ContainsKey(kind), kind);
                var r = f.Of(w); Assert.LessOrEqual(r.Words.Length, 110, r.Words); Assert.IsFalse(r.Words.EndsWith("."), r.Words);
            }
        }

        [Test]
        public void EveryOneHasItsGroupAndOneStandsAtTheHead()
        {
            var all = Enum.GetValues(typeof(Freetime.What)).Cast<Freetime.What>().ToList(); Assert.AreEqual(Freetime.GROUPS, Freetime.GROUP.Length); for (int g = 0; g < Freetime.GROUPS; g++) Assert.That(all.Count(w => Freetime.Group(w) == g), Is.InRange(5, 12), Freetime.GROUP[g]); Assert.AreEqual(Freetime.WATER, Freetime.Group(Freetime.What.Regatta)); Assert.AreEqual(Freetime.CRAFTS, Freetime.Group(Freetime.What.Jam)); Assert.AreEqual(Freetime.GAMES, Freetime.Group(Freetime.What.Rings)); Assert.AreEqual(Freetime.WALKS, Freetime.Group(Freetime.What.Berries));
            var rows = all.Select((w, k) => new Freetime.Row { What = w, Way = k % 3 == 0 ? Freetime.Way.Wait : Freetime.Way.Go }).ToList(); var shown = new HashSet<Freetime.What>(); for (int day = 0; day < 60; day++)
            {
                int k = Freetime.Offer(rows, w => (int)w < 13, day); Assert.AreEqual(Freetime.Way.Go, rows[k].Way); Assert.GreaterOrEqual((int)rows[k].What, 13, "what was never tried comes first"); shown.Add(rows[k].What); var fewer = rows.Where((r, n) => n == k || n % 2 == 0).ToList(); Assert.AreEqual(rows[k].What, fewer[Freetime.Offer(fewer, w => (int)w < 13, day)].What, "it stays when others go");
            }
            Assert.Greater(shown.Count, 5, "another one on other days"); Assert.GreaterOrEqual(Freetime.Offer(rows, w => true, 3), 0); Assert.AreEqual(-1, Freetime.Offer(new List<Freetime.Row>(), w => false, 3));
        }

        [Test]
        public void TheSmallScenesStandOnTheirStands()
        {
            foreach (string toy in Herds.TOYS)
            {
                List<double> p = new List<double>(), n = new List<double>(), c = new List<double>(); var t = new List<int>(); Herds.Shape("own_toy_" + toy, p, n, c, t); double low = 9, high = -9, wide = 0, far = 0; for (int k = 0; k < p.Count; k += 3) { low = Math.Min(low, p[k + 1]); high = Math.Max(high, p[k + 1]); wide = Math.Max(wide, Math.Abs(p[k])); far = Math.Max(far, Math.Abs(p[k + 2])); }
                Assert.AreEqual(-.115, low, .020, toy); Assert.Greater(high, .25, toy); Assert.Less(high, 1.45, toy); Assert.Less(wide, .66, toy); Assert.Less(far, .62, toy); Assert.Less(t.Count / 3, 30000, toy);
                for (int k = 0; k < n.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(n[k] * n[k] + n[k + 1] * n[k + 1] + n[k + 2] * n[k + 2]), 1e-3, toy); foreach (double v in c) Assert.IsTrue(v >= 0 && v <= 1, toy);
            }
        }

        [Test]
        public void WhatIsMissingIsNamed()
        {
            var r = new SceneRig(); var f = new Freetime(r.sites); var boat = Of(f, Freetime.What.Sail); Assert.AreEqual(Freetime.Way.Shut, boat.Way); StringAssert.StartsWith("Нужна лодочная станция, а для неё ", boat.Words); Assert.AreEqual(1, boat.Words.Split(new[] { "Нуж" }, StringSplitOptions.None).Length - 1, boat.Words);
            Assert.AreEqual(Freetime.Way.Lay, Of(f, Freetime.What.Clay).Way); f.Wheel = () => 11; Assert.AreEqual(Freetime.Way.Go, Of(f, Freetime.What.Clay).Way); Assert.AreEqual(Freetime.Way.Lay, Of(f, Freetime.What.Bed).Way);
            var site = Put(r, "boats", false); boat = Of(f, Freetime.What.Sail); Assert.AreEqual(Freetime.Way.Show, boat.Way); Assert.AreSame(site, boat.At); Assert.AreEqual("Скоро: лодочная станция строится", boat.Words);
            f.Shown = b => false; boat = Of(f, Freetime.What.Sail); Assert.AreEqual(Freetime.Way.Shut, boat.Way); StringAssert.EndsWith("она на неоткрытой земле", boat.Words); f.Shown = b => true; site.Done = true; boat = Of(f, Freetime.What.Sail); Assert.AreEqual(Freetime.Way.Go, boat.Way);
            site.Ruin = true; Assert.AreEqual(Freetime.Way.Show, Of(f, Freetime.What.Sail).Way);
        }

        [Test]
        public void RainAndTheSeaHaveToBeWaitedFor()
        {
            var r = new SceneRig(); Put(r, "explorer"); bool dry = true, child = false, out_ = false; var f = new Freetime(r.sites) { Dry = () => dry, Child = () => child, Aboard = () => out_ };
            Assert.AreEqual(Freetime.Way.Go, Of(f, Freetime.What.Fly).Way); Assert.AreEqual(Freetime.Way.Go, Of(f, Freetime.What.Tube).Way); Assert.AreEqual(Freetime.Way.Wait, Of(f, Freetime.What.Kite).Way); child = true; Assert.AreEqual(Freetime.Way.Go, Of(f, Freetime.What.Kite).Way);
            dry = false; Assert.AreEqual(Freetime.Way.Wait, Of(f, Freetime.What.Fly).Way); Assert.AreEqual(Freetime.Way.Wait, Of(f, Freetime.What.Kite).Way); Assert.AreEqual(Freetime.Way.Go, Of(f, Freetime.What.Tube).Way, "the telescope stands dry"); Assert.AreEqual(Freetime.Way.Wait, Of(f, Freetime.What.Log).Way); out_ = true; Assert.AreEqual(Freetime.Way.Go, Of(f, Freetime.What.Log).Way);
            (int, int) bed = (0, 0); f.Beds = () => bed; Assert.AreEqual(Freetime.Way.Go, Of(f, Freetime.What.Bed).Way); var said = new HashSet<string>(); foreach (var b in new[] { (0, 0), (1, 0), (2, 0), (3, 4000) }) { bed = b; said.Add(Of(f, Freetime.What.Bed).Words); } Assert.AreEqual(4, said.Count);
        }

        // step U1282: nobody to play with, and where children come from
        [Test]
        public void WithoutChildrenTheWayLeadsToAHouse()
        {
            var r = new SceneRig(); foreach (var b in r.sites.List) if (b.T == "house") b.Ruin = true; var f = new Freetime(r.sites); foreach (var w in new[] { Freetime.What.Kite, Freetime.What.Seek }) { var none = Of(f, w); Assert.AreEqual(Freetime.Way.Wait, none.Way); StringAssert.Contains("постройте", none.Words); }
            var home = Put(r, "house"); foreach (var w in new[] { Freetime.What.Kite, Freetime.What.Seek }) { home.Lvl = 1; var low = Of(f, w); Assert.AreEqual(Freetime.Way.Show, low.Way); Assert.AreSame(home, low.At); StringAssert.Contains("улучшите", low.Words); home.Lvl = 2; var busy = Of(f, w); Assert.AreEqual(Freetime.Way.Wait, busy.Way); StringAssert.Contains("некогда", busy.Words); }
        }

        [Test]
        public void WhatCanBeBegunComesFirstAndIsNewOnce()
        {
            var r = new SceneRig(); var tried = new HashSet<Freetime.What>(); var f = new Freetime(r.sites) { Tried = tried.Contains, Count = w => w == Freetime.What.Fish ? 40 : w == Freetime.What.Kite ? 3 : 0, Most = w => w == Freetime.What.Fish ? 13 : w == Freetime.What.Kite ? 8 : 0, Child = () => true };
            var rows = f.Rows(); Assert.AreEqual(Freetime.ALL, rows.Count); Assert.AreEqual(Freetime.ALL, rows.Select(q => q.What).Distinct().Count()); bool past = false; foreach (var q in rows) { if (q.Way != Freetime.Way.Go) past = true; else Assert.IsFalse(past, "one that can be begun stands behind one that cannot"); }
            var kite = Of(f, Freetime.What.Kite); Assert.IsTrue(kite.Fresh); Assert.AreEqual("Показано фигур: 3 из 8", kite.Words); tried.Add(Freetime.What.Kite); Assert.IsFalse(Of(f, Freetime.What.Kite).Fresh); tried.Clear(); Assert.IsTrue(f.See(f.Rows())); Assert.IsFalse(f.See(f.Rows())); Assert.IsFalse(f.Rows().Any(q => q.Fresh));
            Put(r, "fisher"); var fish = Of(f, Freetime.What.Fish); Assert.IsTrue(fish.Fresh); Assert.AreEqual(13, fish.Done, "never more than there are"); var again = new Freetime(r.sites, f.Saved) { Child = () => true }; Assert.IsFalse(Of(again, Freetime.What.Kite).Fresh); Assert.IsTrue(Of(again, Freetime.What.Fish).Fresh); Assert.IsFalse(Freetime.Worth(new List<Freetime.Row>())); Assert.AreEqual(rows.Count(q => q.Way == Freetime.Way.Go) >= Freetime.FEW, Freetime.Worth(rows));
        }

        [Test]
        public void RoomsAreCountedWithoutTheTrips()
        {
            Assert.AreEqual(Peeks.KINDS.Length - 2, Peeks.ROOMS); var p = new Peeks("hall,boats,fisher,inn"); Assert.AreEqual(4, p.Count); Assert.AreEqual(2, p.Rooms); Assert.IsFalse(Peeks.Room(null)); Assert.IsFalse(Peeks.Room("boats")); Assert.IsTrue(Peeks.Room("teahouse"));
        }
    }
}
