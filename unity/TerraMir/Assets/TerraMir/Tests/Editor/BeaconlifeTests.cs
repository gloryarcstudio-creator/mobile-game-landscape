// Step U1277: an evening at the lighthouse (Core/Beaconing, Core/Beaconlife, Core/Beaconware).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class BeaconlifeTests
    {
        static List<Beaconing.Ship> Some(int n) => Enumerable.Range(0, n).Select(k => new Beaconing.Ship { Kind = k, Way = new[] { new[] { -8.0 + 6 * k, 40.0 }, new[] { -4.0 + 4 * k, 22.0 }, new[] { -5.0 + 5 * k, 11.0 } } }).ToList();
        static bool Until(Beaconing p, Func<bool> done, Action each = null, double most = 60) { for (double t = 0; t < most; t += .05) { if (done()) return true; each?.Invoke(); p.Update(.05); } return done(); }
        // a keeper who does it well: the light on whoever needs it most, the answer as it was asked
        static void Keeper(Beaconing p)
        {
            Beaconing.Ship s = p.Ships.FirstOrDefault(q => q.St is "asks" or "listens") ?? p.Ships.Where(q => q.St == "sails").OrderByDescending(q => q.Out).FirstOrDefault(q => q.Out > 2) ?? p.Ships.FirstOrDefault(q => q.St == "far") ?? p.Ships.FirstOrDefault(q => q.St == "sails"); if (s == null) return; p.Point(s.U, s.V); if (s.St == "listens" && s.Given < s.Flashes && p.Shutter <= 0 && s.Since > .3 && p.Lights(s.U, s.V)) p.Blink();
        }

        [Test]
        public void AShipWantsAsManyFlashesAsItHasGiven()
        {
            for (int seed = 0; seed < 12; seed++)
            {
                var heard = new List<string>(); var p = new Beaconing(Some(1), seed) { Heard = (w, q) => heard.Add(w) }; Assert.AreEqual(1, p.All); Assert.IsTrue(Until(p, () => p.Ships.Count == 1)); var s = p.Ships[0]; Assert.AreEqual("far", s.St); double at = s.S; Assert.IsFalse(Until(p, () => s.St != "far", null, 8), "nobody has lit it"); Assert.AreEqual(at, s.S);
                Assert.IsNull(p.Blink(), "nobody waits for it"); p.Point(s.U, s.V); Assert.IsTrue(Until(p, () => s.St == "asks")); Assert.IsTrue(Until(p, () => s.St == "listens")); Assert.AreEqual(s.Flashes, heard.Count(w => w == "flash")); Assert.That(s.Flashes, Is.InRange(1, 3));
                // too often: it asks once more, and goes nowhere
                void Answer(int n) { for (int k = 0; k < n; k++) { Assert.AreSame(s, p.Blink()); Assert.IsNull(p.Blink(), "the lamp is still covered"); for (int q = 0; q < 6; q++) p.Update(.05); } }
                Answer(s.Flashes + 1); Assert.IsTrue(Until(p, () => s.St == "asks", null, 2)); Assert.AreEqual(1, s.Misses); Assert.AreEqual(at, s.S); Assert.IsTrue(Until(p, () => s.St == "listens")); if (seed % 2 == 0) { Answer(s.Flashes); } else { Answer(s.Flashes % 3 + 1); Assert.IsTrue(Until(p, () => s.St == "asks", null, 2)); Assert.IsTrue(Until(p, () => s.St == "listens")); Answer(s.Flashes % 3 + 1); }      // the third time any answer will do
                Assert.IsTrue(Until(p, () => s.St == "sails", null, 2)); Assert.Contains("aye", heard); Assert.Contains("again", heard); Assert.IsTrue(Until(p, () => s.St == "moored", () => Keeper(p))); Assert.AreEqual(s.Long, s.S, .06); Assert.IsTrue(Until(p, () => p.Over, null, 1)); Assert.AreEqual(1, heard.Count(w => w == "over")); Assert.AreEqual(1, p.Moored); Assert.IsNotEmpty(p.Tells(true));
            }
        }

        [Test]
        public void WithoutAnAnswerItAsksAgainAndInTheDarkItWaits()
        {
            var heard = new List<string>(); var p = new Beaconing(Some(1), 5) { Heard = (w, q) => heard.Add(w) }; Until(p, () => p.Ships.Count == 1); var s = p.Ships[0]; p.Point(s.U, s.V); Assert.IsTrue(Until(p, () => s.St == "listens")); Assert.IsTrue(Until(p, () => s.St == "asks", null, Beaconing.CALLS + 1)); Assert.AreEqual(0, s.Misses); Assert.IsTrue(Until(p, () => s.St == "sails", () => Keeper(p)));
            // the light goes elsewhere: it sails on for a while, then stops and calls
            Until(p, () => false, () => Keeper(p), 2); p.Point(-s.U - 30, 20); Assert.IsTrue(Until(p, () => s.Out > 1, null, 4)); double at = s.S; Until(p, () => false, null, 2); Assert.Greater(s.S, at + .5, "it remembers the way"); Assert.IsTrue(Until(p, () => heard.Contains("lost"), null, 12)); at = s.S; Until(p, () => false, null, 5); Assert.Less(s.S - at, .1); Assert.AreEqual("Кораблю темно. Верните ему луч", p.Tells(true)); Assert.AreEqual("sails", s.St); int calls = heard.Count(w => w == "lost"); Until(p, () => false, null, 12); Assert.Greater(heard.Count(w => w == "lost"), calls, "now and then it calls again");
            Assert.IsTrue(Until(p, () => s.St == "moored", () => Keeper(p), 90));
            // fog: it forgets sooner
            double Keeps(bool fog) { var q = new Beaconing(Some(1), 5) { Fog = fog }; Until(q, () => q.Ships.Count == 1); var w = q.Ships[0]; Assert.IsTrue(Until(q, () => w.St == "sails" && w.V < q.FogFar - 1, () => Keeper(q), 90)); double t = 0; q.Point(30, 8); Until(q, () => w.Out > .01); double v = w.S; Until(q, () => { t += .05; return w.Speed < .1; }, null, 30); return w.S - v; }
            Assert.Less(Keeps(true), Keeps(false) - 1);
        }

        [Test]
        public void AGoodKeeperBringsThemAllHome()
        {
            for (int n = 2; n <= 5; n++) for (int seed = 0; seed < 8; seed++) { var p = new Beaconing(Some(n), seed) { Fog = seed % 2 == 1 }; int most = 0; double was = 9; Assert.IsTrue(Until(p, () => p.Over, () => { Keeper(p); most = Math.Max(most, p.Ships.Count(s => s.St != "moored")); Assert.That(p.Ships.Count + 0, Is.LessThanOrEqualTo(n)); foreach (var s in p.Ships) Assert.IsFalse(double.IsNaN(s.U + s.V + s.Yaw + s.Speed)); double r = Math.Sqrt(p.U * p.U + p.V * p.V); Assert.That(r, Is.InRange(Beaconing.NEAR - .1, Beaconing.FAR + .1)); was = r; }, 300), n + "/" + seed + ": " + string.Join(" ", p.Ships.Select(s => s.St))); Assert.AreEqual(n, p.Moored); Assert.LessOrEqual(most, 3); Assert.That(p.Clock, Is.InRange(15, 240)); }
        }

        [Test]
        public void TheBookKeepsWhoCame()
        {
            var b = new Beaconbook(); Assert.AreEqual(2, b.Tonight); Assert.IsFalse(b.Fog); var dice = new System.Random(3); var met = new HashSet<int>(); for (int e = 0; e < 9; e++) { var come = b.Coming(dice.NextDouble); Assert.AreEqual(b.Tonight, come.Count); Assert.AreEqual(come.Count, come.Distinct().Count()); int fresh = Beaconing.KINDS - met.Count; Assert.AreEqual(Math.Min(fresh, come.Count), come.Count(k => !met.Contains(k)), "first those who have never been here"); foreach (int k in come) { b.Came(k); met.Add(k); } b.Evenings++; } Assert.AreEqual(Beaconing.KINDS, b.Found); Assert.AreEqual(5, b.Tonight);
            var c = Beaconbook.Read(b.Saved); Assert.AreEqual(b.Saved, c.Saved); Assert.AreEqual(b.Ships, c.Ships); Assert.AreEqual(9, c.Evenings); Assert.IsFalse(b.Saved.Contains("|"), "the stand splits there"); foreach (string bad in new[] { null, "", "x", "1.2", "1.2.3.4.5.6.7.8.y", "-1.0.0.0.0.0.0.0.0", "99999999999.0.0.0.0.0.0.0.0" }) { var q = Beaconbook.Read(bad); Assert.AreEqual(0, q.Evenings); Assert.AreEqual(0, q.Ships); Assert.AreEqual(Beaconing.KINDS, q.Times.Length); } b.Came(-1); b.Came(99); Assert.AreEqual(c.Ships, b.Ships);
            Assert.AreEqual(Beaconing.KINDS, Beaconing.CRAFTS.Length); Assert.AreEqual(Beaconing.KINDS, Herds.CARGOAT.Length); Assert.AreEqual(Beaconing.KINDS, Beaconing.CRAFTS.Select(k => k.Name).Distinct().Count()); Assert.AreEqual(Beaconing.KINDS, Beaconing.CRAFTS.Select(k => k.Side * 10 + k.Band).Distinct().Count()); foreach (var k in Beaconing.CRAFTS) { Assert.That(k.Says.Length, Is.InRange(20, 72), k.Name); Assert.That(k.Calls.Length, Is.InRange(8, 30), k.Name); Assert.That(k.Hint.Length, Is.InRange(15, 60), k.Name); }
        }

        static SceneRig Rig(out Beaconlife s, out Building tower)
        {
            var r = new SceneRig(); r.land.ArtRevision = 455; for (int k = 1; k <= 8; k++) r.lands.Open[k] = true; tower = r.sites.List.FirstOrDefault(b => b.T == Rooms.BEACON); if (tower == null) { r.sites.SuggestSpot("house", out int i, out int j); tower = new Building { T = Rooms.BEACON, I = i, J = j, Prog = 1, Lvl = 1 }; r.sites.List.Add(tower); r.sites.IndexBuildings(); } tower.Done = true; tower.Ruin = false; s = new Beaconlife(r.land, r.lands, r.sites, r.folk); r.Wire(s, 7); return r;
        }
        [Test]
        public void TheShipsComeOverOpenWaterAndLieApart()
        {
            var r = Rig(out var s, out var tower); Assert.IsFalse(s.On); Assert.AreSame(tower, s.Lighthouse()); Assert.IsTrue(s.Ready1(), "it sees the sea"); for (int e = 0; e < 12; e++)
            {
                s.Book.Evenings = e; Assert.IsTrue(s.Start()); Assert.IsTrue(s.On); Assert.That(s.Order.Count, Is.InRange(1, s.Book.Tonight)); if (e < 3) Assert.AreEqual(s.Book.Tonight, s.Order.Count); Assert.AreEqual(e % 3 == 2, s.Play.Fog); foreach (var o in s.Order)
                {
                    foreach (var p in o.Way) { s.World(p[0], p[1], out double x, out double z); TerraMath.Unwarp(x, z, out double gx, out double gz); int i = (int)Math.Floor(gx), j = (int)Math.Floor(gz); if (r.land.Inb(i, j)) Assert.IsTrue(r.sites.Navigable(r.land.Idx(i, j)), "over water only: " + i + "," + j); s.Frame(x, z, out double u, out double v); Assert.AreEqual(p[0], u, 1e-6); Assert.AreEqual(p[1], v, 1e-6); foreach (var reef in s.Reefs) Assert.Greater(Math.Sqrt(Math.Pow(reef[0] - u, 2) + Math.Pow(reef[1] - v, 2)), 2); }
                    var end = o.Way[o.Way.Length - 1]; foreach (var q in s.Order) if (q != o) { var to = q.Way[q.Way.Length - 1]; Assert.Greater(Math.Sqrt(Math.Pow(end[0] - to[0], 2) + Math.Pow(end[1] - to[1], 2)), 3); }
                }
                s.Stop(); Assert.IsFalse(s.On); Assert.IsNull(s.Play);
            }
            tower.Ruin = true; Assert.IsNull(s.Lighthouse()); Assert.IsFalse(s.Start(), "first it has to be restored");
        }

        [Test]
        public void AnEveningFromTheFirstLampToTheLastAnchor()
        {
            var r = Rig(out var s, out _); var glass = new float[8]; int kept = 0, moored = 0; s.Kept = () => kept++; s.Heard = (w, q) => { if (w == "moored") moored++; }; Assert.IsTrue(s.Start()); int all = s.Order.Count; double t = 0; for (; t < 200 && !s.Play.Over; t += .05)
            {
                Keeper(s.Play); r.folk.Update(.05, t); s.Update(.05, t); s.Eye(.05, glass); foreach (float g in glass) Assert.IsFalse(float.IsNaN(g) || float.IsInfinity(g)); foreach (var o in s.Play.Ships) { s.Lampat(o, out double x, out double y, out double z); Assert.That(y, Is.InRange(1.5, 4.5)); s.World(o.U, o.V, out double ox, out double oz); Assert.Less(Math.Sqrt(Math.Pow(ox - x, 2) + Math.Pow(oz - z, 2)), 1.2); }
            }
            Assert.IsTrue(s.Play.Over); Assert.AreEqual(all, moored); Assert.AreEqual(all + 1, kept); Assert.AreEqual(1, s.Book.Evenings); Assert.AreEqual(all, s.Book.Ships); Assert.AreEqual(all, s.Book.Found);
            // where one points, there the light goes
            Assert.IsTrue(s.Start()); s.World(6, 24, out double px, out double pz); s.Aim(px, pz); for (int k = 0; k < 80; k++) s.Update(.05, t += .05); s.Light1(out double lx, out double lz, out double wide, out double power); Assert.AreEqual(px, lx, .1); Assert.AreEqual(pz, lz, .1); Assert.Greater(wide, 2); Assert.AreEqual(1, power); s.Play.Blink(); s.Light1(out _, out _, out _, out power); Assert.AreEqual(0, power); s.World(0, -20, out px, out pz); s.Aim(px, pz); for (int k = 0; k < 80; k++) s.Update(.05, t += .05); Assert.Greater(s.Play.V, 0, "never back over the village");
            s.Stop(); s.Update(.05, t); Assert.IsFalse(s.On); s.Aim(1, 1);
        }

        [Test]
        public void ItsModelsAreThere()
        {
            foreach (string name in Enumerable.Range(0, Beaconing.KINDS).Select(k => "own_bc_ship" + k).Append("own_toy_beacon")) { var p = new List<double>(); var tri = new List<int>(); Herds.Shape(name, p, new List<double>(), new List<double>(), tri); Assert.Greater(p.Count, 300, name); Assert.Less(tri.Count / 3, 30000, name); }
        }
    }
}
