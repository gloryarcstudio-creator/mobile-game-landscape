using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // step U906: windows of the round huts under the palms, on their models (village455.bytes)
    public sealed class HutWindowsTests
    {
        static Dictionary<string, float[]> all;
        static Dictionary<string, float[]> Read()
        {
            if (all != null) return all; all = new Dictionary<string, float[]>(); using var rd = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("TerraMir/village455").bytes));
            bool indexed = Encoding.ASCII.GetString(rd.ReadBytes(4)) == "V451"; int models = rd.ReadInt32();
            for (int k = 0; k < models; k++)
            {
                string key = Encoding.UTF8.GetString(rd.ReadBytes(rd.ReadInt32())); int n = rd.ReadInt32(), m = indexed ? rd.ReadInt32() : n; var v = new float[n][]; for (int j = 0; j < n; j++) { v[j] = new float[11]; for (int q = 0; q < 11; q++) v[j][q] = rd.ReadSingle(); }
                var p = new float[m * 3]; for (int j = 0; j < m; j++) { var c = v[indexed ? rd.ReadUInt16() : j]; for (int q = 0; q < 3; q++) p[j * 3 + q] = c[q]; } all[key] = p;
            }
            return all;
        }
        static (List<double> pos, List<double> nor, List<double> col, List<int> tri) Made(string key) { var m = (new List<double>(), new List<double>(), new List<double>(), new List<int>()); HutWindows.Make(Read()[key], m.Item1, m.Item2, m.Item3, m.Item4); return m; }

        [TestCase("palm_small")]
        [TestCase("palm_large")]
        public void FourWindowsShineOnTheHutsWalls(string key)
        {
            Assert.IsTrue(HutWindows.Is(key)); Assert.IsTrue(HutWindows.Is("bld_" + key)); Assert.IsTrue(Fittings.Own("bld_" + key)); var m = Made(key); var lit = new List<float>();
            for (int t = 0; t < m.tri.Count; t += 3) { int a = m.tri[t] * 3; if (HutWindows.Lit(m.col[a], m.col[a + 1], m.col[a + 2])) for (int q = 0; q < 3; q++) for (int i = 0; i < 3; i++) lit.Add((float)m.pos[m.tri[t + q] * 3 + i]); }
            var panes = OwnHouse.Glass(lit.ToArray()); Assert.AreEqual(4, panes.Count);
            foreach (var p in panes)
            {
                double wall = HutWindows.Out(Read()[key], p[3], p[4], p[1]), glass = p[0] * p[3] + (p[2] - HutWindows.MIDDLE) * p[4]; Assert.AreEqual(wall + .004, glass, .003, "before the wall, not in it and not in the air");
                Assert.AreEqual(HutWindows.WIDE, p[5], .002); Assert.AreEqual(HutWindows.HIGH, p[6], .003);
            }
        }

        [TestCase("palm_small")]
        [TestCase("palm_large")]
        public void NothingOfThemStandsInTheRoofOrBeforeTheDoor(string key)
        {
            var m = Made(key); double low = 9, high = -9, far = 0; Assert.Less(m.tri.Count / 3, 4000);
            for (int k = 0; k < m.pos.Count; k += 3)
            {
                double x = m.pos[k], y = m.pos[k + 1], z = m.pos[k + 2]; low = Math.Min(low, y); high = Math.Max(high, y); far = Math.Max(far, Math.Sqrt(x * x + (z - HutWindows.MIDDLE) * (z - HutWindows.MIDDLE)));
                Assert.IsFalse(x > -.06 && x < .22 && z > .30, "the door"); double n = Math.Sqrt(m.nor[k] * m.nor[k] + m.nor[k + 1] * m.nor[k + 1] + m.nor[k + 2] * m.nor[k + 2]); Assert.AreEqual(1, n, 1e-6);
            }
            Assert.Greater(low, .30, "over the deck"); Assert.Less(high, .64, "under the eaves"); Assert.Less(far, .66, "under the thatch");
        }

        [Test]
        public void EveryWindowIsWideEnoughForItsWall()
        {
            var walls = Read()["palm_small"]; foreach (double d in HutWindows.WALLS)
            {
                double a = d * Math.PI / 180, nx = Math.Sin(a), nz = Math.Cos(a), mid = HutWindows.Out(walls, nx, nz, HutWindows.LEVEL); Assert.IsFalse(double.IsNaN(mid));
                foreach (int s in new[] { -1, 1 }) { double w = s * (HutWindows.WIDE + .03), hit = SwallowNest.Ray(walls, nx * .62 + nz * w, HutWindows.LEVEL, HutWindows.MIDDLE + nz * .62 - nx * w, -nx, 0, -nz, .3); Assert.Greater(hit, 0); Assert.AreEqual(mid, .62 - hit, .004, "one flat wall"); }
            }
        }
    }
}
