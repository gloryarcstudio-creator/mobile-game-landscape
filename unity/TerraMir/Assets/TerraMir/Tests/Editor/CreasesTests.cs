// Soft light on the round things of the page's models (step U696, Core/Creases).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class CreasesTests
    {
        static float[] Faces(List<float> p)
        {
            var nr = new float[p.Count]; for (int t = 0; t < p.Count; t += 9)
            {
                double ax = p[t + 3] - p[t], ay = p[t + 4] - p[t + 1], az = p[t + 5] - p[t + 2], bx = p[t + 6] - p[t], by = p[t + 7] - p[t + 1], bz = p[t + 8] - p[t + 2], x = ay * bz - az * by, y = az * bx - ax * bz, z = ax * by - ay * bx, l = Math.Sqrt(x * x + y * y + z * z);
                for (int k = 0; k < 3; k++) { nr[t + k * 3] = (float)(x / l); nr[t + k * 3 + 1] = (float)(y / l); nr[t + k * 3 + 2] = (float)(z / l); }
            }
            return nr;
        }
        static void Quad(List<float> p, double[] a, double[] b, double[] c, double[] d) { foreach (var q in new[] { a, b, c, a, c, d }) p.AddRange(q.Select(v => (float)v)); }
        // the side of a barrel of so many staves, and its lid
        static List<float> Barrel(int n)
        {
            var p = new List<float>(); double[] At(int k, double y) => new[] { Math.Sin(k * 2 * Math.PI / n), y, Math.Cos(k * 2 * Math.PI / n) };
            for (int k = 0; k < n; k++) Quad(p, At(k, 0), At(k + 1, 0), At(k + 1, 1), At(k, 1)); for (int k = 0; k < n; k++) p.AddRange(new double[] { 0, 1, 0 }.Concat(At(k, 1)).Concat(At(k + 1, 1)).Select(v => (float)v)); return p;
        }

        [Test]
        public void ABarrelIsRoundAndItsRimSharp()
        {
            var p = Barrel(8).ToArray(); var nr = Faces(p.ToList()); Creases.Soften(p, nr);
            for (int k = 0; k < p.Length; k += 3)
                if (k < 8 * 18) { Assert.AreEqual(p[k], nr[k], 1e-4, "straight out from the middle"); Assert.AreEqual(0, nr[k + 1], 1e-4); Assert.AreEqual(p[k + 2], nr[k + 2], 1e-4); } else { Assert.AreEqual(0, nr[k], 1e-4); Assert.AreEqual(1, nr[k + 1], 1e-4, "the lid"); }
        }

        [Test]
        public void ABoxStaysAsItIs()
        {
            foreach (int n in new[] { 4, 6 }) { var p = Barrel(n).ToArray(); var nr = Faces(p.ToList()); var was = nr.ToArray(); Creases.Soften(p, nr); for (int k = 0; k < nr.Length; k++) Assert.AreEqual(was[k], nr[k], 1e-5); }
            var b = Barrel(8).ToArray(); var br = Faces(b.ToList()); var own = br.ToArray(); Creases.Soften(b, br, Creases.ANGLE, .9); Assert.AreEqual(own, br, "nor what is as large as a roof");
        }

        // eight faces: a crystal when it is large, a ball when it is a berry
        [Test]
        public void ABerryIsABall()
        {
            foreach (float r in new[] { 1f, .08f })
            {
                var p = new List<float>(); foreach (int x in new[] { -1, 1 }) foreach (int y in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) { var q = new[] { new float[] { x, 0, 0 }, new float[] { 0, y, 0 }, new float[] { 0, 0, z } }; if (x * y * z < 0) Array.Reverse(q); foreach (var a in q) p.AddRange(a.Select(v => v * r)); }
                var nr = Faces(p); var was = nr.ToArray(); Creases.Soften(p.ToArray(), nr, Creases.LIVE); for (int k = 0; k < nr.Length; k++) Assert.AreEqual(r == 1 ? was[k] : p[k] / r, nr[k], 1e-4);
            }
        }

        [Test]
        public void ThinWingsAndNothingAtAll()
        {
            var p = new List<float>(); double[] a = { 0, 0, 0 }, b = { 1, 0, 0 }, c = { 1, 0, 1 }, d = { 0, 0, 1 }; Quad(p, a, b, c, d); Quad(p, d, c, b, a); var nr = Faces(p); var was = nr.ToArray(); Creases.Soften(p.ToArray(), nr); Assert.AreEqual(was, nr, "the two sides of a wing do not mix");
            var flat = new float[9]; var up = new float[] { 0, 1, 0, 0, 1, 0, 0, 1, 0 }; Creases.Soften(flat, up); Assert.AreEqual(1, up[1]); Creases.Soften(new float[0], new float[0]);
        }
    }
}
