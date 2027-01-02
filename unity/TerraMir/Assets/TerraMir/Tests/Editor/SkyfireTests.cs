// Step U1271: fireworks over the bay (Core/Skyfire, Core/Skyfirelife, the pictures of lights in Core/Rockets).
using System;
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class SkyfireTests
    {
        static Skyfire Evening1(int evenings = 0, int seed = 5) { var dice = new System.Random(seed); return new Skyfire(evenings, dice.NextDouble) { Crowd = () => 4 }; }
        static void Pass(Skyfire p, double seconds) { for (double t = 0; t < seconds; t += .05) p.Update(.05); }

        [Test]
        public void SixWishesComeTrueAndThenTheFinaleIsReady()
        {
            for (int seed = 0; seed < 12; seed++)
            {
                var p = Evening1(seed % 6, seed); int last = -1, grants = 0, opened = 0; bool ends = false; p.Grants = () => grants++; p.Opens = s => opened++; p.Ends = () => ends = true; Assert.IsFalse(p.Finale());
                for (int n = 0; n < Skyfire.WISHES; n++)
                {
                    Assert.IsTrue(p.Asking); Assert.AreNotEqual(last, p.Wish); last = p.Wish; Assert.Less(p.Wish, p.Open); Assert.That(p.Who, Is.InRange(0, 3)); StringAssert.Contains(Skyfire.Called(p.Wish, p.Dye), p.Words); int had = p.Granted; if (n == 1 && p.Fresh >= 0) Assert.AreEqual(p.Fresh, p.Wish, "the new shell is asked for");
                    Assert.IsTrue(p.Fire((p.Wish + 1) % p.Open, Math.Max(0, p.Dye), 0, 5)); Pass(p, 1.3); Assert.AreEqual(had, p.Granted, "another shell is not what was asked for"); if (p.Dye >= 0) { p.Fire(p.Wish, (p.Dye + 1) % 6, 0, 5); Pass(p, 1.3); Assert.AreEqual(had, p.Granted, "another colour"); }
                    Assert.IsTrue(p.Fire(p.Wish, Math.Max(0, p.Dye), 1, 5)); Pass(p, 1.3); Assert.AreEqual(had + 1, p.Granted); Assert.IsFalse(p.Asking); StringAssert.Contains((had + 1) + " из 6", p.Tells()); Pass(p, Skyfire.REST + .2);
                }
                Assert.AreEqual("last", p.St); Assert.AreEqual(Skyfire.WISHES, grants); opened = 0; Assert.IsTrue(p.Finale()); Assert.IsFalse(p.Fire(0, 0, 0, 5), "nobody puts in a word during the finale"); Pass(p, Skyfire.GRAND + 2); Assert.AreEqual("done", p.St); Assert.IsTrue(ends); Assert.Greater(opened, 25); Assert.IsTrue(p.Fire(0, 0, 0, 5), "afterwards one may go on");
            }
        }

        [Test]
        public void EveryEveningBringsAShellUntilAllAreThere()
        {
            Assert.AreEqual(Skyfire.FIRST, Skyfire.Kinds(0)); for (int e = 0; e < 9; e++) { var p = Evening1(e); Assert.AreEqual(Math.Min(Skyfire.KINDS, Skyfire.FIRST + e), p.Open); Assert.AreEqual(e is > 0 and <= 4 ? p.Open - 1 : -1, p.Fresh); Assert.IsFalse(p.Open < Skyfire.KINDS && p.Fire(p.Open, 0, 0, 5)); }
            Assert.AreEqual(Skyfire.KINDS, Skyfire.NAMES.Length); Assert.AreEqual(Skyfire.KINDS, Skyfire.WHOM.Length); Assert.AreEqual(Skyfire.KINDS, Skyfire.SHELLS.Length); Assert.AreEqual(Salute.Cols.Length, Skyfire.COLOURS.Length); Assert.AreEqual("красную бабочку", Skyfire.Called(8, 0)); Assert.AreEqual("зелёное кольцо", Skyfire.Called(2, 3)); Assert.AreEqual("золотую иву", Skyfire.Called(1, 4)); Assert.AreEqual("цветок", Skyfire.Called(7, -1));
            var b = new Skybook { Evenings = 3, Wishes = 20, Rockets = 77 }; var c = Skybook.Read(b.Saved); Assert.AreEqual(3, c.Evenings); Assert.AreEqual(20, c.Wishes); Assert.AreEqual(77, c.Rockets); Assert.AreEqual(0, Skybook.Read("nonsense.-4").Evenings);
        }

        [Test]
        public void ARocketAfterTheOtherAndNotTooMany()
        {
            var p = Evening1(); Assert.IsTrue(p.Fire(0, 0, 99, 99)); Assert.IsFalse(p.Fire(0, 0, 0, 5)); Assert.AreEqual(Skyfire.WIDE, p.Air[0].U); Assert.AreEqual(Skyfire.HIGH, p.Air[0].Y); int most = 0; for (int n = 0; n < 400; n++) { p.Fire(n % 6, n % 6, 0, 5); p.Update(.02); most = Math.Max(most, p.Air.Count); } Assert.That(most, Is.InRange(3, Skyfire.AIRBORNE));
        }

        [Test]
        public void ThePicturesOfLightsKeepTheirSizeAndTheirColours()
        {
            foreach (var kind in new[] { Salute.Shell.Heart, Salute.Shell.Star, Salute.Shell.Flower, Salute.Shell.Butterfly, Salute.Shell.Fish })
            {
                var d = Salute.Drawn(kind); Assert.That(d.Count, Is.InRange(70, 150), kind.ToString()); double far = 0, mean = 0; int second = 0; foreach (var q in d) { far = Math.Max(far, Math.Sqrt(q[0] * q[0] + q[1] * q[1])); mean += q[1] / d.Count; if (q[2] > 0) second++; } Assert.That(far, Is.InRange(1.0, 1.65), kind.ToString()); Assert.Less(Math.Abs(mean), .35, kind.ToString()); Assert.That(second, Is.InRange(8, 50), kind.ToString());
            }
            var s = new Salute { Grand = true }; s.Open1(3, 9, 4, Salute.Shell.Heart, 2, 5, .7); Assert.AreEqual(Salute.Drawn(Salute.Shell.Heart).Count, s.Lights.Count); Assert.IsTrue(s.Lights.TrueForAll(q => q.C is 2 or 5)); double co = Math.Cos(.7), si = Math.Sin(.7); foreach (var q in s.Lights) Assert.Less(Math.Abs(q.VX * si + q.VZ * co), .08, "the picture faces those who look on");
            s.Lights.Clear(); s.Most = 100; for (int k = 0; k < 4; k++) s.Open1(0, 9, 0, Salute.Shell.Ball, 0, 1, 0); Assert.AreEqual(100, s.Lights.Count); Assert.IsTrue(s.Lights.TrueForAll(q => q.C < 2)); s.Lights.Clear(); s.Most = Salute.MANY; s.Launch(0, 1, 0, 2, 7, 5, 1.05); Salute.Light was = s.Lights[0]; for (int n = 0; n < 40 && s.Lights.Exists(q => q.R); n++) { was = s.Lights.Find(q => q.R); s.Update(.03, false, 0, 0, 0); }
            Assert.IsFalse(s.Lights.Exists(q => q.R)); Assert.AreEqual(0, s.Bursts - 5, "a launched rocket opens nothing by itself"); Assert.Less(Math.Abs(was.X - 2) + Math.Abs(was.Y - 7) + Math.Abs(was.Z - 5), .7);
        }

        [Test]
        public void NeighboursSitAtTheShoreAndLookOverOpenWater()
        {
            var r = new SceneRig(); r.land.ArtRevision = 455; var salute = new Salute { Grand = true }; var s = new Skyfirelife(r.land, r.lands, r.sites, r.folk, null) { Salute = salute }; r.Wire(s, 3); s.Update(.05, 0); Assert.IsTrue(s.Calls, "no shore"); Assert.IsTrue(s.Start(0)); Assert.IsTrue(s.On); Assert.That(s.Actors.Count, Is.InRange(1, 5)); Assert.IsNotNull(r.land.Kept);
            double t = 0; void Go(double seconds) { for (double k = 0; k < seconds; k += .05) { t += .05; r.folk.Update(.05, t); s.Update(.05, t); } } Go(1); foreach (var a in s.Actors) { Assert.IsTrue(s.Holds(a.F)); Assert.Greater(r.land.StandY(a.F.X, a.F.Z), LandShape.WATER); Assert.Less(TerraMath.JsHypot(a.F.X - s.X, a.F.Z - s.Z), 1.8); var stance = Figure.Stance.Stand; var hands = Figure.Hands.Down; s.Pose(a.F, ref stance, ref hands); if (a.K < 2) Assert.AreEqual(Figure.Stance.Sit, stance); }
            // the eye is behind them, over the ground; the finger on the sky finds its point
            s.Eye(out double x, out double y, out double z, out double far, out double tilt, out double yaw); double ex = x - far * Math.Cos(tilt) * Math.Sin(yaw), ey = y + far * Math.Sin(tilt), ez = z - far * Math.Cos(tilt) * Math.Cos(yaw); TerraMath.Unwarp(ex, ez, out double gx, out double gz); Assert.Greater(ey, r.land.StandY(gx, gz) + .3); double dx = Math.Sin(yaw + .2), dz = Math.Cos(yaw + .2), dy = .35; Assert.IsTrue(s.Aim(ex, ey, ez, dx, dy, dz, out double u, out double up)); Assert.That(up, Is.InRange(3, 8)); Assert.That(Math.Abs(u), Is.InRange(1.5, 3.5)); Assert.IsFalse(s.Aim(ex, ey, ez, -dx, dy, -dz, out _, out _)); Assert.IsFalse(s.Aim(ex, ey, ez, dx, -.3, dz, out _, out _));
            int opened = 0; s.Opened = q => opened++; Assert.IsTrue(s.Play.Fire(0, 2, u, up)); Go(1.3); Assert.AreEqual(1, opened); Assert.AreEqual(1, s.Glows.Count); Assert.Greater(s.Glows[0].Now, .3); Assert.Greater(salute.Lights.Count, 60); bool up1 = false; for (int n = 0; n < 20 && !up1; n++) { Go(.1); foreach (var a in s.Actors) { var stance = Figure.Stance.Stand; var hands = Figure.Hands.Down; s.Pose(a.F, ref stance, ref hands); up1 |= hands == Figure.Hands.Up; } } Assert.IsTrue(up1, "nobody is glad"); Go(4); Assert.AreEqual(0, s.Glows.Count);
            var all = new List<Folk.Person>(); foreach (var a in s.Actors) all.Add(a.F); s.Stop(); Assert.IsFalse(s.On); Assert.IsNull(r.land.Kept); Assert.IsNull(r.land.Alone); foreach (var f in all) { Assert.IsFalse(s.Holds(f)); Assert.IsFalse(f.Hw); Assert.AreEqual(0, f.SitY); } Go(6); foreach (var f in all) Assert.Greater(r.land.StandY(f.X, f.Z), LandShape.WATER - .01);
        }

        [Test]
        public void NobodyIsCalledWhereThereIsNoShore()
        {
            var r = new SceneRig(); r.land.ArtRevision = 455; var s = new Skyfirelife(r.land, r.lands, r.sites, r.folk, null); r.Wire(s, 3); s.Sees = (x, y, z, dx, dy, dz, far) => 0; s.Update(.05, 0); Assert.IsFalse(s.Calls); Assert.IsFalse(s.Start(0)); Assert.IsFalse(s.On); Assert.IsNull(r.land.Kept); Assert.AreEqual(0, s.Actors.Count);
        }
    }
}
