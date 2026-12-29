// The way of a wheel round the corners (step U1093, Core/Wheeltrack) and the bicycle that goes along it from revision 455 on (Core/BikeRide).
using System;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class WheeltrackTests
    {
        static double Hyp(double a, double b) => TerraMath.JsHypot(a, b);
        static double Off(double a, double b) => Math.Abs(Math.Atan2(Math.Sin(a - b), Math.Cos(a - b)));

        // straight, a corner to the right, one to the left, then back the way it came
        [Test]
        public void RoundTheCornersInOneSweep()
        {
            var w = new Wheeltrack(); w.Begin(.5, .5); foreach (var p in new[] { (.5, .5), (.5, 1.5), (.5, 2.5), (1.5, 2.5), (1.5, 3.5), (1.5, 2.5), (.5, 2.5) }) w.Add(p.Item1, p.Item2);
            Assert.AreEqual(7, w.Count, "the place where it is already is none to go to"); Assert.AreEqual(3, w.Left(3), 1e-9); Assert.AreEqual(6, w.Left(99), 1e-9);
            double x = w.X, z = w.Z, last = double.NaN, most = 0, sharp = 0; int steps = 0; const double BY = .01;
            while (w.Go(BY))
            {
                double dx = w.X - x, dz = w.Z - z, d = Hyp(dx, dz); Assert.Less(d, BY * 1.05, "no leap"); Assert.Greater(d, BY * .3, "it stands nowhere"); double yaw = Math.Atan2(dx, dz); if (!double.IsNaN(last)) sharp = Math.Max(sharp, Off(yaw, last));
                last = yaw; x = w.X; z = w.Z; steps++; double near = 9; foreach (var s in new[] { (.5, .5, .5, 2.5), (.5, 2.5, 1.5, 2.5), (1.5, 2.5, 1.5, 3.5) }) near = Math.Min(near, Math.Max(Math.Max(s.Item1 - x, x - s.Item3), Math.Max(Math.Max(s.Item2 - z, z - s.Item4), 0))); most = Math.Max(most, near);
            }
            Assert.Less(most, .16, "it stays on the middle of the way"); Assert.Greater(most, .05); Assert.AreEqual(640, steps, 40); Assert.Less(sharp, .75, "nowhere on the spot"); Assert.AreEqual(.5, w.X, 1e-9); Assert.AreEqual(2.5, w.Z, 1e-9); Assert.AreEqual(0, w.Left(9)); Assert.IsFalse(w.Go(1));
        }

        // the frame of the bicycle stands under the rider in the same moment, looks where it goes, and is not as quick as the page's; it still comes home and is put away
        [Test]
        public void TheBicycleIsUnderItsRider()
        {
            var rig = new SceneRig(new[] { 15, 13 }, new[] { 9, 15 }, new[] { 4, 19 }); rig.land.ArtRevision = 455; var s = new BikeRide(rig.land, rig.lands, rig.sites, rig.folk); rig.Wire(s, 168); int rides = 0, slips = 0, ends = 0; double fastest = 0, x = 0, z = 0; string was = "off";
            for (int n = 0; n < 1400 && ends == 0; n++)
            {
                rig.Frame(s, 20 + n * .05, 924); var f = s.F; if (was == "off2" && s.St == "off") ends++;
                if (s.St == "ride" && was == "ride")
                {
                    rides++; Folk.Drawn(f, out double fx, out double fy, out double fz); var m = s.Frame.M[0]; Assert.Less(Hyp(m[12] - fx, m[14] - fz), .07, "under them"); Assert.AreEqual(f.SitY, fy - m[13], .03, "at the saddle's height");
                    // the hands reach the handlebar, and each foot is by its pedal
                    Grips.Find(s, f, out var right, out var left); Assert.IsTrue(right.HasValue && left.HasValue, "both hands"); Assert.AreEqual(1, s.Cranks.N); Assert.AreEqual(2, s.Pedals.N); double cr = Math.Cos(s.Yaw), sr = Math.Sin(s.Yaw);
                    for (int q = 0; q < 2; q++) { var p = s.Pedals.M[q]; double px = p[12] - m[12], pz = p[14] - m[14], ahead = px * sr + pz * cr; if (Math.Abs(Math.Cos(s.Crank)) > .5 && Math.Abs(f.RotZ) < .02 && Math.Abs(m[9]) < .02) Assert.IsTrue(ahead > 0 == (Math.Cos(s.Crank) > 0 == (px * cr - pz * sr < 0)), "forward with the foot of its side"); Assert.Greater(p[13], m[13] + .01); }
                    double d = Hyp(f.X - x, f.Z - z); fastest = Math.Max(fastest, d / .05); if (d > .02 && Off(Math.Atan2(f.X - x, f.Z - z), s.Yaw) > .6) slips++;
                }
                was = s.St; if (f != null) { x = f.X; z = f.Z; }
            }
            Assert.AreEqual(1, ends); Assert.Greater(rides, 300); Assert.Less(fastest, 3.8); Assert.Greater(fastest, 2); Assert.Less(slips, rides * .06); Assert.AreEqual(1, rig.says); Assert.GreaterOrEqual(s.Rings, 2);
        }
    }
}
