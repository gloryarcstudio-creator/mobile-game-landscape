using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // step U795: the rooks over the village
    public sealed class CorvidsTests
    {
        readonly List<double> pos = new List<double>(), nor = new List<double>(), col = new List<double>(); readonly List<int> tri = new List<int>();
        void Make(Action<List<double>, List<double>, List<double>, List<int>> make) { pos.Clear(); nor.Clear(); col.Clear(); tri.Clear(); make(pos, nor, col, tri); }
        double Least(int x) => Enumerable.Range(0, pos.Count / 3).Min(k => pos[k * 3 + x]);
        double Most(int x) => Enumerable.Range(0, pos.Count / 3).Max(k => pos[k * 3 + x]);

        [Test]
        public void TheBirdIsAsLargeAsThePagesAndLooksForward()
        {
            Make(Corvids.Body); Assert.AreEqual(.153, Most(2), .004, "the beak"); Assert.Less(Least(2), -.15, "the tail"); Assert.Less(Most(0), .06); Assert.AreEqual(-Most(0), Least(0), .002);
            double wide = Corvids.SHOULDER[0] + Corvids.WRIST[0]; Make((p, n, c, t) => Corvids.Hand(1, p, n, c, t)); wide += Most(0); Assert.AreEqual(.27, wide, .015);
        }

        [Test]
        public void EveryTriangleLooksWhereItsLightLooks()
        {
            var parts = new List<Action<List<double>, List<double>, List<double>, List<int>>> { Corvids.Body }; foreach (int s in new[] { 1, -1 }) { int side = s; parts.Add((p, n, c, t) => Corvids.Arm(side, p, n, c, t)); parts.Add((p, n, c, t) => Corvids.Hand(side, p, n, c, t)); }
            foreach (var part in parts)
            {
                Make(part); Assert.AreEqual(pos.Count, nor.Count); Assert.AreEqual(pos.Count, col.Count); Assert.Less(tri.Count / 3, 900); int wrong = 0; for (int t = 0; t < tri.Count; t += 3)
                {
                    double[] P(int k, List<double> l) => new[] { l[tri[t + k] * 3], l[tri[t + k] * 3 + 1], l[tri[t + k] * 3 + 2] }; var a = P(0, pos); var b = P(1, pos); var c = P(2, pos); double[] u = { b[0] - a[0], b[1] - a[1], b[2] - a[2] }, v = { c[0] - a[0], c[1] - a[1], c[2] - a[2] };
                    double[] g = { u[1] * v[2] - u[2] * v[1], u[2] * v[0] - u[0] * v[2], u[0] * v[1] - u[1] * v[0] }; double dot = 0; for (int k = 0; k < 3; k++) { var n = P(k, nor); dot += g[0] * n[0] + g[1] * n[1] + g[2] * n[2]; } if (dot < -1e-12) wrong++;
                }
                Assert.AreEqual(0, wrong); foreach (double v in pos.Concat(nor)) Assert.IsFalse(double.IsNaN(v));
            }
        }

        [Test]
        public void TheRightWingIsTheLeftOneInAMirror()
        {
            Make((p, n, c, t) => Corvids.Arm(1, p, n, c, t)); var left = pos.ToList(); Make((p, n, c, t) => Corvids.Arm(-1, p, n, c, t)); Assert.AreEqual(left.Count, pos.Count); for (int k = 0; k < left.Count; k++) Assert.AreEqual(k % 3 == 0 ? -left[k] : left[k], pos[k], 1e-12);
        }

        [Test]
        public void TheyBeatAndGlideInTurn()
        {
            for (int k = 0; k < SkyBirds.N; k++)
            {
                int glides = 0, beats = 0; for (double from = 0; from < 40; from += 1)
                {
                    double lo = 9, hi = -9; for (double t = from; t < from + 1; t += .02) { Corvids.Beat(t, k, out double arm, out double hand, out double lift); Assert.Less(Math.Abs(arm), .8); Assert.Less(Math.Abs(arm + hand), 1.3); Assert.Less(Math.Abs(lift), .02); lo = Math.Min(lo, arm); hi = Math.Max(hi, arm); }
                    if (hi - lo > .9) beats++; if (hi - lo < .2) glides++;
                }
                Assert.Greater(beats, 8); Assert.Greater(glides, 5);
            }
        }

        [Test]
        public void TheyLookWhereTheyFly()
        {
            var b = new SkyBirds(); for (double t = 0; t < 60; t += 1.7) for (int k = 0; k < SkyBirds.N; k++)
            {
                b.Update(t); double x = b.At[k][0], z = b.At[k][2]; b.Update(t + .01); double dx = b.At[k][0] - x, dz = b.At[k][2] - z, l = Math.Sqrt(dx * dx + dz * dz), way = Corvids.Way(t, k); Assert.Greater((dx * Math.Sin(way) + dz * Math.Cos(way)) / l, .999, t + " " + k);
            }
        }

        [Test]
        public void TheyKeepAwayFromTheCamera()
        {
            Assert.AreEqual(6, Corvids.Level(6, 24), 1e-9, "far: as on the page"); for (double eye = 2; eye < 30; eye += .1) { double y = Corvids.Level(6, eye); Assert.IsTrue(y >= eye + 1.3 || eye - y >= Corvids.AWAY - 1e-9, eye.ToString()); Assert.GreaterOrEqual(y, Corvids.LOW - 1e-9); }
            Assert.AreEqual(0, Corvids.Shown(.9)); Assert.AreEqual(1, Corvids.Shown(2));
        }

        [Test]
        public void TheyGoToRoostInTheEvening()
        {
            var b = new SkyBirds(); b.Update(5); Assert.AreEqual(0, b.Hide); double y = b.At[0][1], eve = .5; b.Roost = () => eve; b.Update(5); Assert.AreEqual(.5, b.Hide, 1e-9); Assert.Greater(b.At[0][1], y + 2); eve = 1; b.Update(5); Assert.AreEqual(1, b.Hide);
        }
    }
}
