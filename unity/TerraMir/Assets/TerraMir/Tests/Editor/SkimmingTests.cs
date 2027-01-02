// Step U1290: flat stones on the water: Core/Skimming, Core/Skimware, Core/Skimlife, and nobody goes through the picture: Core/Wayfinder, Core/Gathering.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class SkimmingTests
    {
        static Skimming Made(int met = 0, int best = 0, int seed = 5) { var r = new Random(seed); return new Skimming(met, best, () => r.NextDouble()); }
        static void Till(Skimming p, string st) { for (int k = 0; k < 2000 && p.St != st; k++) p.Update(.02); Assert.AreEqual(st, p.St); }

        [Test]
        public void AnEvenStrongThrowHopsLongestAndACrookedOneGoesUnder()
        {
            var p = Made(); int Hops(double power, double tilt, int kind = 0) => p.Cast(kind, 0, power, tilt, false).Count; Assert.That(Hops(1, 0), Is.InRange(9, 16)); Assert.AreEqual(Hops(1, 0), Hops(1, Skimming.EVEN), "even enough"); int was = 99; foreach (double tilt in new[] { .2, .4, .6, .8 }) { int n = Hops(1, tilt); Assert.LessOrEqual(n, was); Assert.AreEqual(n, Hops(1, -tilt)); was = n; } Assert.Less(was, 6); Assert.AreEqual(0, Hops(1, .97)); Assert.AreEqual(0, Hops(1, -1));
            was = 0; foreach (double power in new[] { .1, .3, .5, .7, .9, 1 }) { int n = Hops(power, 0); Assert.GreaterOrEqual(n, was); was = n; } Assert.Less(Hops(.15, 0), 4); for (int k = 0; k < Skimming.KINDS; k++) { Assert.That(Hops(1, 0, k), Is.InRange(8, Skimming.LONGEST), Skimming.NAMES[k]); var t = p.Cast(k, .2, .8, .1, false); Assert.That(t.Lasts, Is.InRange(1.5, 6)); Assert.AreEqual(1, t.Path.Count(h => h.Sinks)); Assert.IsTrue(t.Path[t.Path.Count - 1].Sinks); for (int n = 1; n < t.Path.Count; n++) { Assert.LessOrEqual(t.Path[n].Long, t.Path[n - 1].Long, "each hop is shorter"); Assert.Greater(t.Path[n].V, t.Path[n - 1].V); } }
            // the way in the air has no leaps, and it ends under water
            var far = p.Cast(0, .1, 1, 0, false); double lu = p.U0, lv = p.V0, ly = p.Y0; for (double q = 0; q < far.Lasts - .001; q += .004) { Assert.IsTrue(far.At(q, out double u, out double v, out double y)); Assert.Less(Math.Abs(u - lu) + Math.Abs(v - lv) + Math.Abs(y - ly), .12, "at " + q); Assert.GreaterOrEqual(y, -1e-9); lu = u; lv = v; ly = y; } Assert.IsFalse(far.At(far.Lasts + .01, out _, out _, out _));
            p.Wet = (u, v) => v < 4; var short1 = p.Cast(0, 0, 1, 0, false); Assert.Less(short1.Path.Take(short1.Path.Count - 1).Max(h => h.V), 4, "no hops on the land"); Assert.Less(short1.Count, far.Count);
        }

        [Test]
        public void TheFingerDrawsBackAndTheStoneRocks()
        {
            var p = Made(); Assert.AreEqual("hold", p.St); Assert.IsFalse(p.Loose(), "nobody has drawn back"); Assert.IsTrue(p.Wind()); Assert.IsFalse(p.Wind()); p.Draw(9, 9); Assert.AreEqual(1, p.Power); Assert.Less(p.Aim, .5); p.Draw(-9, -9); Assert.AreEqual(0, p.Power); Assert.Greater(p.Aim, -.5); Assert.IsFalse(p.Loose(), "no throw: the finger went back"); Assert.AreEqual("hold", p.St); Assert.AreEqual(0, p.Casts);
            Assert.IsTrue(p.Wind()); Assert.IsFalse(p.Lies, "it begins with the nose down"); int even = 0, all = 0; double low = 9, high = -9; for (double t = 0; t < Skimming.ROCKS * 2; t += .01) { p.Update(.01); all++; if (p.Lies) even++; low = Math.Min(low, p.Rock); high = Math.Max(high, p.Rock); } Assert.That(even / (double)all, Is.InRange(.08, .3), "one can hit it, but must look"); Assert.Less(low, -.99); Assert.Greater(high, .99);
            p.Ask(Skimming.COUNT, 3, 0, 0); int lets = 0, hops = 0, sinks = 0; bool? met = null; p.Lets = () => lets++; p.Hops = h => { hops++; Assert.AreEqual(hops, h.Nth); Assert.AreEqual(1, lets); }; p.Sinks = h => sinks++; p.Ends = m => met = m; p.Draw(0, 1); for (int k = 0; k < 400 && !p.Lies; k++) p.Update(.01); Assert.IsTrue(p.Loose()); Assert.AreEqual("swing", p.St); Assert.AreEqual(0, p.Hopped); Till(p, "fly"); Assert.AreEqual(1, lets); Till(p, "rest"); Assert.AreEqual(p.Now.Count, hops); Assert.AreEqual(1, sinks); Assert.AreEqual(true, met); Assert.IsTrue(p.Granted); Assert.IsTrue(p.Record); Assert.AreEqual(1, p.Met); Assert.AreEqual(p.Now.Count, p.Best); Assert.IsNotEmpty(p.Answers());
            int asks = p.Asks; Till(p, "take"); Assert.IsTrue(p.Pick(1), "the wave has brought the second one"); Assert.IsFalse(p.Pick(2)); Till(p, "hold"); Assert.AreEqual(asks + 1, p.Asks); Assert.AreEqual(Skimming.BELL, p.Wish.Kind, "the second wish"); Assert.IsFalse(p.Granted); p.Ask(Skimming.COUNT, 12, 0, 0); hops = lets = 0; Assert.IsTrue(p.Loose(0, .2, 0)); Till(p, "rest"); Assert.IsFalse(p.Granted); Assert.IsFalse(p.Record); Assert.AreEqual(1, p.Met); asks = p.Asks; for (int k = 0; k < 40; k++) p.Update(.02); Assert.IsTrue(p.Wind(), "one need not wait"); Assert.AreEqual(asks, p.Asks, "the same wish again"); Assert.AreEqual(1, p.Kind, "the same kind of stone");
        }

        [Test]
        public void EveryWishCanBeGranted()
        {
            var seen = new HashSet<int>(); for (int seed = 0; seed < 60; seed++) foreach (int met in new[] { 0, 1, 4, 20 })
            {
                var p = Made(met, 0, seed); for (int n = 0; n < 2; n++) { if (n > 0) p.Again(); var w = p.Wish; seen.Add(w.Kind); Assert.That(p.Tells().Length, Is.InRange(15, 75)); if (met == 0 && n == 0) Assert.AreEqual(Skimming.COUNT, w.Kind, "first only hops"); bool can = false; for (double aim = -.44; aim <= .45 && !can; aim += .02) for (double power = .2; power <= 1.001 && !can; power += .05) can = p.Meets(p.Cast(0, aim, power, 0, false)); Assert.IsTrue(can, seed + "/" + met + ": " + w.Kind + " many " + w.Many + " at " + w.U + ", " + w.V); }
            }
            Assert.AreEqual(5, seen.Count); var b = Made(); b.Ask(Skimming.BELL, 0, 0, 3); var rings = b.Cast(0, 0, .8, 0, false); Assert.IsTrue(rings.Rang); Assert.AreEqual(1, rings.Path.Count(h => h.Rings)); Assert.IsFalse(b.Cast(0, .4, .8, 0, false).Rang); b.Ask(Skimming.GATE, 0, 0, 3); Assert.IsTrue(b.Cast(0, 0, 1, 0, false).Gated); Assert.IsFalse(b.Cast(0, .4, 1, 0, false).Gated);
            // where there is no room for it, one only counts
            var r = new Random(2); int tried = 0; var small = new Skimming(5, 0, () => r.NextDouble(), g => { tried++; return g.Kind == Skimming.COUNT; }); Assert.IsNull(small.Wish); small.Again(); Assert.AreEqual(Skimming.COUNT, small.Wish.Kind); Assert.Greater(tried, 0);
        }

        [Test]
        public void TheWaveBringsTenStonesAndTheBookKeepsThem()
        {
            foreach (var list in new[] { Skimming.NAMES, Skimming.SAYS }) { Assert.AreEqual(Skimming.KINDS, list.Length); Assert.AreEqual(Skimming.KINDS, list.Distinct().Count()); } foreach (string s in Skimming.SAYS) Assert.That(s[s.Length - 1], Is.EqualTo('.').Or.EqualTo('!')); Assert.AreEqual(Skimming.KINDS, Skimming.FOUNDAT.Length); for (int k = 1; k < Skimming.KINDS; k++) Assert.Greater(Skimming.FOUNDAT[k], Skimming.FOUNDAT[k - 1]);
            Assert.AreEqual(1, Skimbook.Finds(0)); Assert.AreEqual(Skimming.KINDS, Skimbook.Finds(18)); Assert.AreEqual(0, new Skimbook().Kinds, "nobody has thrown yet"); var b = new Skimbook { Throws = 7, Best = 9, Met = 5 }; Assert.AreEqual(5, b.Kinds); Assert.IsTrue(b.Has(4)); Assert.IsFalse(b.Has(5)); var c = Skimbook.Read(b.Saved); Assert.AreEqual(b.Saved, c.Saved); foreach (string bad in new[] { null, "", "x", "1.2", "1.2.3.4", "-1.2.3", "1.x.3" }) Assert.AreEqual(0, Skimbook.Read(bad).Throws, bad); Assert.AreEqual(Skimming.LONGEST, Skimbook.Read("1.999.0").Best);
            foreach (var (n, s) in new[] { (1, "раз"), (2, "раза"), (4, "раза"), (5, "раз"), (11, "раз"), (12, "раз"), (21, "раз"), (22, "раза") }) Assert.AreEqual(s, Skimming.Times(n), n.ToString());
            foreach (string name in Enumerable.Range(0, 10).SelectMany(k => new[] { "p" + k, "s" + k }).Concat(new[] { "pile", "bell", "ding", "hoop", "cask", "flag" })) { var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Herds.Shape("own_sk_" + name, pos, nor, col, tri); Assert.Greater(tri.Count, 60, name); Assert.Less(tri.Count / 3, 30000, name); }
        }

        [Test]
        public void NeighboursStandAtTheWaterAndTheStoneFlies()
        {
            foreach (bool children in new[] { false, true })
            {
                var r = new SceneRig(); r.land.ArtRevision = 455; r.folk.Ways = new Wayfinder(r.land, r.lands); var kids = new Kids(r.folk, r.land, r.lands, r.sites) { Eve = () => 0, RainNow = () => false, Rain = over => false }; double t = 0;
                if (children) { Assert.IsTrue(r.sites.SuggestSpot("house", out int i, out int j)); var b = r.sites.Place(i, j, "house"); b.Prog = 1; r.sites.Finish(b); b.Lvl = 3; for (int n = 0; n < 400 && kids.List.Count(h => kids.Idle(h)) == 0; n++) { t += .05; r.folk.Update(.05, t); kids.Update(.05, t); } Assert.Greater(kids.List.Count, 0); }
                var sky = new Skyfirelife(r.land, r.lands, r.sites, r.folk, null); r.Wire(sky, 3); var s = new Skimlife(r.land, r.lands, r.sites, r.folk, kids, () => sky); r.Wire(s, 1290); sky.Update(.05, t); Assert.IsTrue(s.Calls, "there is a shore"); int clods = 0; s.Clod = (x, y, z, vx, vy, vz, life, size, colour) => { clods++; Assert.That(y, Is.InRange(LandShape.WATER - .2, LandShape.WATER + 1)); }; bool? met = null; s.Ended = m => met = m; int counted = 0; s.Counted = n => counted = n;
                void Go(int n) { for (int k = 0; k < n; k++) { t += .04; r.folk.Update(.04, t); if (children) kids.Update(.04, t); s.Update(.04, t); } } void Comes(Func<bool> done, int most, string what) { for (int k = 0; k < most && !done(); k++) Go(1); Assert.IsTrue(done(), what); }
                Assert.IsTrue(s.Start(0, 0), "somebody comes"); Assert.IsNotNull(r.land.Kept); Assert.IsTrue(r.folk.Ways.Quiet); Assert.AreEqual(children, s.Who.H != null, "a child throws if there is one"); Assert.Greater(s.Actors.Count, 1); foreach (var a in s.Actors) { double x = a.H != null ? a.H.X : a.F.X, z = a.H != null ? a.H.Z : a.F.Z; Assert.Greater(r.land.StandY(x, z), LandShape.WATER, "with dry feet"); foreach (var o in s.Actors) if (o != a) Assert.Greater(Math.Abs(o.U - a.U), .25, "nobody stands in another"); Assert.Less(Math.Abs(a.V - s.Who.V), .6, "side by side"); if (a.F != null) Assert.IsTrue(s.Holds(a.F)); else Assert.IsTrue(s.Has(a.H)); Assert.IsNotEmpty(s.Called(a)); }
                Assert.AreNotSame(s.Who, s.Teller); Go(20); s.Eye(out double ex, out double ey, out double ez, out double far, out double tilt, out _); double wy = ey + far * Math.Sin(tilt); Assert.Greater(wy, LandShape.WATER + .5, "the eye is over the water"); Assert.IsTrue(s.Stone1(out _, out double hand, out _)); Assert.Greater(hand, LandShape.WATER + .05); Grips.At? right; if (children) s.Grasp(s.Who.H, out right, out _); else s.Grasp(s.Who.F, out right, out _); Assert.IsTrue(right.HasValue, "the stone is in the hand");
                s.Play.Ask(Skimming.COUNT, 2, 0, 0); Assert.IsTrue(s.Play.Loose(0, 1, 0)); Comes(() => s.Play.St == "rest", 400, "it flies"); Assert.AreEqual(s.Play.Now.Count, counted); Assert.Greater(counted, 1); Assert.Greater(clods, 4); Assert.AreEqual(true, met); foreach (int kind in new[] { Skimming.BELL, Skimming.HOOP, Skimming.GATE, Skimming.FLAG }) { s.Play.Ask(kind, 0, .1, s.Play.V0 + 3); Go(3); } Comes(() => s.Play.St == "hold", 400, "the next stone");
                var held = s.Actors.ToList(); s.Stop(); Assert.IsFalse(s.On); Assert.IsNull(r.land.Kept); Assert.IsNull(r.land.Alone); Assert.IsFalse(r.folk.Ways.Quiet); foreach (var a in held) if (a.F != null) Assert.IsFalse(a.F.Hw); Go(20);
            }
        }

        [Test]
        public void WhoIsOnTheWayGoesRoundThePicture()
        {
            var r = new SceneRig(); var way = new Wayfinder(r.land, r.lands); r.folk.Ways = way; int best = -1, end = -1; List<int> path = null; for (int c = 0; c < r.land.N && best < 0; c++) { int i = c % r.land.W; if (i + 6 >= r.land.W) continue; bool open = true; for (int dj = -3; dj <= 3 && open; dj++) for (int di = 0; di <= 6 && open; di++) { int q = c + di + dj * r.land.W; open = q >= 0 && q < r.land.N && r.folk.Walkable(q) && way.Free(q) && r.land.Heights[q] == r.land.Heights[c] && r.land.Path[q] == 0; } if (open) { best = c; end = c + 6; } } Assume.That(best, Is.GreaterThanOrEqualTo(0), "a meadow");
            path = r.folk.PathTo(best, end, 200); Assert.IsNotNull(path); double mx = best % r.land.W + 3.5, mz = best / r.land.W + .5; bool Through(List<int> p) => p.Any(c => Math.Sqrt(Math.Pow(c % r.land.W + .5 - mx, 2) + Math.Pow(c / r.land.W + .5 - mz, 2)) < 1.5); Assert.IsTrue(Through(path)); double free = way.Toll(best + 3); way.Hush(mx, mz, 1.5); Assert.IsFalse(way.Quiet, "nobody looks"); r.land.Kept = new[] { mx, mz, 3 }; way.Hush(mx, mz, 1.5); Assert.IsTrue(way.Quiet); Assert.IsTrue(way.Disturbs(best % r.land.W + .5, mz, path, 0)); Assert.IsFalse(way.Disturbs(mx, mz, path, 0), "who is there goes on"); Assert.AreEqual(Wayfinder.STONE, way.Toll(best + 3)); Assert.AreEqual(0, way.Toll(best)); path = r.folk.PathTo(best, end, 200); Assert.IsNotNull(path); Assert.IsFalse(Through(path), "round it"); Assert.IsFalse(way.Disturbs(best % r.land.W + .5, mz, path, 0)); r.land.Kept = null; Assert.AreEqual(free, way.Toll(best + 3));
        }
    }
}
