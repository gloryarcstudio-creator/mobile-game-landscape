// Step U1240: the flight in the balloon (Core/Skyride, Core/Aerostat): the way over the lands and back, how it rises and lands, who is aboard, what is told, the cloth.
using System;
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class SkyrideTests
    {
        static double Hyp(double a, double b) => Math.Sqrt(a * a + b * b);
        static Skyride Ride(out SceneRig r, int open = 0, bool people = true)
        {
            r = new SceneRig(); r.land.ArtRevision = 455; for (int k = 1; k <= open; k++) r.lands.Open[k] = true; if (!people) r.folk.People.Clear(); var b = new Building { T = Skyride.KIND, I = 18, J = 13, Done = true, Prog = 1, Lvl = 1 }; r.sites.List.Add(b); r.sites.IndexBuildings(); return new Skyride(r.land, r.lands, r.sites, r.folk) { Eve = () => 0 };
        }
        static Building Camp(SceneRig r) => r.sites.List.Find(b => b.T == Skyride.KIND);

        [Test]
        public void ItRisesFliesRoundAndLandsWhereItRose()
        {
            var s = Ride(out var r); Assert.IsTrue(s.Can(Camp(r))); Assert.IsTrue(s.Begin(Camp(r))); Assert.IsTrue(s.Rises); double x = s.Bx, z = s.Bz, high = 0, low = 99; Assert.AreEqual(s.Gy, s.By, 1e-9); Assert.Greater(s.Guests.Count, 0); var told = new List<string>(); double t = 0; Skyride.Sight was = null;
            for (; t < 900 && !s.Over; t += .1) { s.Update(.1, t); if (s.Now != null && s.Now != was) told.Add(s.Now.Key); was = s.Now; if (!s.Rises && !s.Ends && s.S < s.Long - 18) { high = Math.Max(high, s.By); low = Math.Min(low, s.By - s.Top(s.Line[(int)(s.S / Skyride.STEP)][0], s.Line[(int)(s.S / Skyride.STEP)][1])); } foreach (var f in s.Guests) Assert.Less(Hyp(f.X - s.Bx, f.Z - s.Bz), .35); }
            Assert.IsTrue(s.Over, "it has not come home after " + t + " s, " + s.S + " of " + s.Long); Assert.AreEqual(x, s.Bx, .15); Assert.AreEqual(z, s.Bz, .15); Assert.AreEqual(s.Gy, s.By, .02); Assert.Greater(high, 6.5); Assert.Greater(low, -.1, "through a roof or a hill"); Assert.AreEqual(s.Seen, told.Count); CollectionAssert.Contains(told, "land0"); Assert.IsTrue(s.Log.Has(0));
            var aboard = new List<Folk.Person>(s.Guests); s.End(); Assert.IsFalse(s.On); foreach (var f in aboard) { Assert.AreEqual(0, f.SitY, 1e-9); Assert.IsFalse(f.Set); Assert.IsFalse(s.Holds(f)); } foreach (var p in s.Parts) Assert.AreEqual(0, p.N);
        }
        [Test]
        public void AllLandsThatAreOpenAreFlownOverAndNoOther()
        {
            var s = Ride(out var r, 4); Assert.IsTrue(s.Begin(Camp(r))); for (int k = 0; k < Skylog.LANDS; k++) { bool over = false; for (int q = 0; q < s.Line.Count && !over; q++) { int i = (int)s.Line[q][0], j = (int)s.Line[q][1]; over = r.land.Region[r.land.Idx(i, j)] == k && r.land.Heights[r.land.Idx(i, j)] >= 2; } if (k == 0 || r.lands.LandOpen(k)) Assert.IsTrue(over && s.Sights.Exists(p => p.Land == k), "land " + k); else Assert.IsFalse(s.Sights.Exists(p => p.Land == k), "land " + k); }
            for (int q = 1; q < s.Line.Count; q++) { double d = Hyp(s.Line[q][0] - s.Line[q - 1][0], s.Line[q][1] - s.Line[q - 1][1]); Assert.Less(d, Skyride.STEP * 1.02); } for (int k = 1; k < s.Sights.Count; k++) Assert.GreaterOrEqual(s.Sights[k].S, s.Sights[k - 1].S); Assert.Less(s.Long, 420);
        }
        [Test]
        public void FireLiftsItAndTheVentLetsItSink()
        {
            var s = Ride(out var r); s.Begin(Camp(r)); Assert.IsFalse(s.Lift(1), "still rising"); double t = 0; for (; t < 30; t += .1) s.Update(.1, t); s.Halts = true; for (; t < 45; t += .1) s.Update(.1, t); double at = s.By, where = s.S; Assert.IsTrue(s.Lift(1)); s.Update(.1, t); Assert.Greater(s.Burn, 1); for (; t < 65; t += .1) s.Update(.1, t); Assert.AreEqual(at + Skyride.TAP, s.By, .45); Assert.AreEqual(where, s.S, .2, "it hangs still");
            Assert.IsTrue(s.Lift(-1)); Assert.AreEqual(0, s.Burn); Assert.Greater(s.Blows, 0); for (; t < 90; t += .1) s.Update(.1, t); Assert.AreEqual(at, s.By, .45); for (int k = 0; k < 9; k++) s.Lift(1); Assert.AreEqual(Skyride.HIGH, s.Goal, 1e-9); Assert.IsFalse(s.Lift(1)); for (int k = 0; k < 9; k++) s.Lift(-1); Assert.AreEqual(Skyride.LOW, s.Goal, 1e-9); Assert.IsFalse(s.Lift(-1));
        }
        [Test]
        public void NobodyAboardAndNoCampAreFine()
        {
            var s = Ride(out var r, 0, false); Assert.IsTrue(s.Begin(Camp(r))); Assert.AreEqual(0, s.Guests.Count); for (double t = 0; t < 40; t += .1) s.Update(.1, t); Assert.IsNull(s.Teller); Camp(r).Done = false; s.Update(.1, 41); Assert.IsFalse(s.On); Assert.IsFalse(s.Can(Camp(r))); Assert.IsFalse(s.Begin(null));
        }
        [Test]
        public void TheEyeIsNeverInTheGroundAndLooksWhereItShould()
        {
            var s = Ride(out var r); s.Begin(Camp(r)); var g = new double[8]; for (double t = 0; t < 120; t += .1) { s.Update(.1, t); if ((int)(t * 10) % 7 != 0) continue; for (int k = 0; k < 8; k++) { s.Eye(false, k * .785, .05, g); double x = g[0] - Math.Sin(g[5]) * Math.Cos(g[4]) * g[3], y = g[1] + Math.Sin(g[4]) * g[3], z = g[2] - Math.Cos(g[5]) * Math.Cos(g[4]) * g[3]; Assert.Greater(y, r.land.StandY(Math.Max(0, Math.Min(r.land.W - 1, x)), Math.Max(0, Math.Min(r.land.H - 1, z))) + .2); } }
            s.Eye(true, 1, .2, g); Assert.Less(Hyp(g[0] - Math.Sin(1) * Math.Cos(.2) * g[3] - s.Bx, g[2] - Math.Cos(1) * Math.Cos(.2) * g[3] - s.Bz), .2); Assert.AreEqual(s.Deck + Skyride.EYE, g[1] + Math.Sin(.2) * g[3], .03);
        }
        [Test]
        public void TheLogAndTheClothAreKept()
        {
            var l = Skylog.Read(""); Assert.AreEqual(0, l.Count); Assert.IsTrue(l.Note(3)); Assert.IsFalse(l.Note(3)); Assert.IsFalse(l.Note(9)); l.Note(0); l.Cloth.Hue = 5; l.Cloth.Design = 2; var o = Skylog.Read(l.Saved); Assert.AreEqual(2, o.Count); Assert.IsTrue(o.Has(3) && o.Has(0)); Assert.AreEqual(5, o.Cloth.Hue); Assert.AreEqual(2, o.Cloth.Design); foreach (string bad in new[] { null, "x", "9,9,9", "1,2", "-1,0,-4" }) { var q = Skylog.Read(bad); Assert.That(q.Cloth.Hue, Is.InRange(0, Kitecraft.DYES.Length - 1)); Assert.That(q.Count, Is.InRange(0, Skylog.LANDS)); }
        }
        [Test]
        public void TheClothIsWholeInEveryCut()
        {
            for (int d = 0; d < Aircloth.DESIGNS.Length; d++)
            {
                int a = 0, b = 0; for (int g = 0; g < Aircloth.GORES; g++) for (int w = 0; w < Aircloth.ROWS; w++) if (Aircloth.Second(d, g, w)) b++; else a++; Assert.AreEqual(a, b, Aircloth.DESIGNS[d]); foreach (string n in new[] { "own_air_a" + d, "own_air_b" + d }) CollectionAssert.Contains(new List<string>(Herds.Names), n);
                var p = Aircloth.Picture(3, d, 36, 56); int full = 0; var seen = new HashSet<int>(); for (int k = 0; k < p.Length; k += 4) if (p[k + 3] > 200) { full++; seen.Add(p[k] >> 5 << 6 | p[k + 1] >> 5 << 3 | p[k + 2] >> 5); } Assert.That(full / (36.0 * 56), Is.InRange(.25, .75)); Assert.Greater(seen.Count, 4);
            }
            double was = 0; for (int k = 0; k <= 40; k++) { Aircloth.Round(k / 40.0, out double y, out double r); if (k > 0) Assert.Greater(y, was); was = y; Assert.LessOrEqual(r, Aircloth.WIDEST + 1e-9); } Aircloth.Round(1, out double top, out double none); Assert.AreEqual(Aircloth.CROWN, top, 1e-6); Assert.AreEqual(0, none, 1e-6);
        }
        [Test]
        public void WhatIsToldFitsTheCard()
        {
            foreach (var b in new[] { "hall", "light", "windmill", "pier", "shipyard", "teahouse", "obs", "nhall", "museum", "school", "inn", "stable", "fisher", "bayStilt", "market", "bakery", "farm", "mill", "fort", "tower", "manor", "terem", "birdst", "portbank", "pavil" }) { Assert.IsTrue(Skyride.Tells(b), b); Assert.Less(Skyride.Tale(b).Length, 92, b); } for (int k = 0; k < Skylog.LANDS; k++) { Assert.Less(Skyride.Lore(k).Length, 92); Assert.IsNotEmpty(Skyride.Called(k)); }
            var book = new HashSet<string>(); foreach (var s in JsonUtility.FromJson<SightSet>(Resources.Load<TextAsset>("TerraMir/sights").text).list) book.Add(s.k); foreach (string k in Skyride.AIRLIFE) Assert.IsTrue(book.Contains(k), k);
        }
    }
}
