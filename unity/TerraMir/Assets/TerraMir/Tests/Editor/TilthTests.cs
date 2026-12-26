// The ploughed field of step U900: the furrow's shape, the soil that comes up behind the share, the rye that grows and turns yellow as Shaders/Rye reckons it.
using System.Collections.Generic;
using System.IO;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class TilthTests
    {
        const double LONG = 3.3, FLOOR = 1.2;
        static double[] On(double s, double u) => new[] { 10 + s, 20 + u };

        [Test]
        public void AFurrowIsATrenchWithSodsBesideIt([NUnit.Framework.Range(0, 4)] int k)
        {
            var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); var along = new List<double>(); var low = new List<double>(); Tilth.Furrow(k, LONG, On, (x, z) => FLOOR, new Sculpt(pos, nor, col, tri), along, low);
            int n = pos.Count / 3; Assert.AreEqual(n, along.Count); Assert.AreEqual(n, low.Count); Assert.That(n, Is.InRange(600, 1600)); Assert.Less(tri.Count / 3, 1800); double trench = 0, sod = 0, most = 0; int a = 0, b = 0, under = 0;
            for (int q = 0; q < n; q++)
            {
                double s = along[q], u = pos[q * 3 + 2] - TerraMath.Wdz(10 + s, 20) - 20, h = pos[q * 3 + 1] - FLOOR; Assert.AreEqual(FLOOR, low[q]); Assert.That(s, Is.InRange(-Tilth.END - 1e-9, LONG + Tilth.END + 1e-9)); Assert.That(u, Is.InRange(-.32, .32)); most = System.Math.Max(most, h); if (h < 0) under++;
                if (s < .3 || s > 3) continue; if (u > -.07 && u < -.03) { trench += h; a++; } if (u > .08 && u < .12) { sod += h; b++; }
                Assert.IsTrue(nor[q * 3 + 1] > -1.01 && !double.IsNaN(nor[q * 3])); for (int c = 0; c < 3; c++) Assert.That(col[q * 3 + c], Is.InRange(.008, .5));
            }
            Assert.Greater(under, 100, "its edges go into the ground"); Assert.Greater(sod / b, trench / a + .025); Assert.That(most, Is.InRange(.06, .12));
            double up = 0, all = 0; for (int t = 0; t < tri.Count; t += 3) { double[] e = new double[3], f = new double[3]; for (int c = 0; c < 3; c++) { e[c] = pos[tri[t + 1] * 3 + c] - pos[tri[t] * 3 + c]; f[c] = pos[tri[t + 2] * 3 + c] - pos[tri[t] * 3 + c]; } double y = e[2] * f[0] - e[0] * f[2], x = e[1] * f[2] - e[2] * f[1], z = e[0] * f[1] - e[1] * f[0]; all += System.Math.Sqrt(x * x + y * y + z * z); up += y; }
            Assert.Greater(up / all, .7, "it is seen from above");
        }

        [Test]
        public void TheSoilComesUpBehindTheShare()
        {
            Assert.AreEqual(0, Tilth.Up(1, .9)); Assert.AreEqual(0, Tilth.Up(1, 1)); Assert.That(Tilth.Up(1, 1.05), Is.InRange(.3, .7)); Assert.AreEqual(1, Tilth.Up(1, 1.2));
            Assert.Less(Tilth.Lift(1.26, 1.2, 0), 1.2 - .04, "under the ground"); Assert.AreEqual(1.26, Tilth.Lift(1.26, 1.2, 1)); double last = 0; for (int k = 0; k <= 10; k++) { double y = Tilth.Lift(1.26, 1.2, k / 10.0); Assert.Greater(y, last); last = y; }
        }

        [Test]
        public void TheRyeStandsOnItsRow()
        {
            var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var root = new List<double>(); var more = new List<double>(); var tri = new List<int>(); Tilth.Rye(2, LONG, On, (x, z) => FLOOR, pos, nor, col, root, more, tri);
            int n = pos.Count / 3; Assert.AreEqual(n * 4, root.Count); Assert.AreEqual(n * 4, more.Count); Assert.AreEqual(n * 3, nor.Count); Assert.Less(tri.Count / 3, 5600); double top = 0; int ears = 0, leaves = 0; foreach (int t in tri) Assert.That(t, Is.InRange(0, n - 1));
            for (int q = 0; q < n; q++)
            {
                double s = root[q * 4 + 3], own = more[q * 4], ear = more[q * 4 + 1], up = more[q * 4 + 2], leaf = more[q * 4 + 3]; Assert.That(s, Is.InRange(-.02, LONG)); Assert.That(own, Is.InRange(0, 1)); Assert.That(up, Is.InRange(0, 1)); ears += (int)ear; leaves += (int)leaf; Assert.Less(ear + leaf, 1.5);
                Assert.AreEqual(root[q * 4 + 1], pos[q * 3 + 1] - System.Math.Max(0, pos[q * 3 + 1] - root[q * 4 + 1]), 1e-9, "nothing under its root"); top = System.Math.Max(top, pos[q * 3 + 1] - FLOOR); Assert.Less(System.Math.Abs(pos[q * 3] - root[q * 4]), .17); Assert.Less(System.Math.Abs(pos[q * 3 + 2] - root[q * 4 + 2]), .17);
            }
            Assert.Greater(ears, 1500); Assert.Greater(leaves, 1200); Assert.That(top, Is.InRange(.27, .36), "to a resident's chest");
        }

        [Test]
        public void ItGrowsAndTurnsYellow()
        {
            foreach (double own in new[] { 0, .5, 1 })
            {
                double tall = 0, gold = 0; for (double t = 0; t <= Tilth.RIPE; t += 1) { double a = Tilth.Tall(t, own), b = Tilth.Gold(t, own); Assert.GreaterOrEqual(a, tall); Assert.GreaterOrEqual(b, gold); if (b > 0) Assert.Greater(a, .9, "first it grows, then it ripens"); tall = a; gold = b; }
                Assert.AreEqual(0, Tilth.Tall(Tilth.SPROUT, own)); Assert.AreEqual(1, tall, 1e-9); Assert.AreEqual(1, gold, 1e-9);
            }
            Assert.IsFalse(Tilth.Ripe(Tilth.RIPE + 3, LONG), "the end of the row was sown later"); Assert.IsTrue(Tilth.Ripe(Tilth.RIPE + LONG * Tilth.PACE + .1, LONG));
        }

        [Test]
        public void TheShaderReckonsWithTheSameTimes()
        {
            string s = File.ReadAllText(Path.Combine(Application.dataPath, "TerraMir/Resources/TerraMir/Shaders/Rye.shader")); string N(double v) => v.ToString(System.Globalization.CultureInfo.InvariantCulture);
            StringAssert.Contains("= (" + N(Tilth.SPROUT) + ", " + N(Tilth.LEAF) + ", " + N(Tilth.STALK) + ", " + N(Tilth.HIGH) + ")", s); StringAssert.Contains("= (" + N(Tilth.TURN) + ", " + N(Tilth.RIPE - Tilth.SCATTER) + ", " + N(Tilth.SCATTER) + ", .3)", s);
        }
    }
}
