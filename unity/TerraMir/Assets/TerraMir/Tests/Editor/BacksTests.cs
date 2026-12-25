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
    // step U880: windows on the blank walls of the island's own houses, on their models (village455.bytes)
    public sealed class BacksTests
    {
        static Dictionary<string, (float[] p, bool[] glass)> all;
        static Dictionary<string, (float[] p, bool[] glass)> Read()
        {
            if (all != null) return all; all = new Dictionary<string, (float[], bool[])>(); using var rd = new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("TerraMir/village455").bytes));
            bool indexed = Encoding.ASCII.GetString(rd.ReadBytes(4)) == "V451"; int models = rd.ReadInt32();
            for (int k = 0; k < models; k++)
            {
                string key = Encoding.UTF8.GetString(rd.ReadBytes(rd.ReadInt32())); int n = rd.ReadInt32(), m = indexed ? rd.ReadInt32() : n; var v = new float[n][]; for (int j = 0; j < n; j++) { v[j] = new float[11]; for (int q = 0; q < 11; q++) v[j][q] = rd.ReadSingle(); }
                var p = new float[m * 3]; var glass = new bool[m / 3]; for (int j = 0; j < m; j++) { var c = v[indexed ? rd.ReadUInt16() : j]; for (int q = 0; q < 3; q++) p[j * 3 + q] = c[q]; if (j % 3 == 0) glass[j / 3] = Evening.Glass(c[8], c[9], c[10]); }
                all[key.StartsWith("p") || key.StartsWith("s") || key == "hall" ? "bld_" + key : key] = (p, glass);
            }
            return all;
        }
        static List<Backs.Copy> Made(string key) { var m = Read()[key]; string from = Backs.Lender(key); var d = from == null ? m : Read()[from]; return Backs.Find(m.p, m.glass, Backs.Of(d.p, d.glass), from != null); }
        static IEnumerable<string> Kinds() => Read().Keys.Where(k => k.StartsWith("bld_") && Backs.Is(k));

        [Test]
        public void EveryHouseHasWindowsBehind()
        {
            Assert.AreEqual(24, Kinds().Count(k => k.StartsWith("bld_house")));
            foreach (string key in Kinds())
            {
                var L = Made(key); if (key.StartsWith("bld_house") || key.StartsWith("bld_lumber") || key.StartsWith("bld_gather")) Assert.AreEqual(2, L.Count, key + ": the back is as wide as two windows"); else Assert.GreaterOrEqual(L.Count, 1, key);
                foreach (var w in L) { double far = Math.Sqrt(w.To[0] * w.To[0] + w.To[2] * w.To[2]); Assert.Less(far, .95, key); Assert.Greater(far, .2, key); Assert.That(w.To[1], Is.InRange(.3, .65), key); Assert.That(w.Corners.Count % 3, Is.EqualTo(0)); Assert.That(w.Corners.Count / 3, Is.InRange(12, 200), key + ": a frame, a glass, its shutters"); }
            }
        }

        [Test]
        public void AWindowStandsOnTheWall()
        {
            foreach (string key in Kinds())
            {
                var m = Read()[key]; string from = Backs.Lender(key); var d = from == null ? m : Read()[from]; int glass = 0;
                foreach (var w in Made(key))
                {
                    double least = 9, most = -9; var pattern = Backs.Of(d.p, d.glass); double c = Math.Cos(w.Turn), s = Math.Sin(w.Turn), ox = pattern.Nx * c + pattern.Nz * s, oz = pattern.Nz * c - pattern.Nx * s;
                    foreach (int k in w.Corners) { var q = Backs.Set(w, d.p[k * 3], d.p[k * 3 + 1], d.p[k * 3 + 2]); double o = q[0] * ox + q[2] * oz - (w.To[0] * ox + w.To[2] * oz); least = Math.Min(least, o); most = Math.Max(most, o); if (d.glass[k / 3]) glass++; }
                    Assert.Greater(least, -.08, key); Assert.That(most, Is.InRange(.02, .17), key + ": it stands a little out of the wall");
                    // from the middle of the glass outwards there is nothing in the way for a while
                    double far = SwallowNest.Ray(m.p, w.To[0] + ox * .5, w.To[1], w.To[2] + oz * .5, -ox, 0, -oz, .6); Assert.AreEqual(.5, far, .02, key + ": the wall is bare there");
                }
                Assert.Greater(glass, 0, key + ": its glass is lit in the evening");
            }
        }

        [Test]
        public void TwoWindowsDoNotTouch()
        {
            foreach (string key in Kinds()) { var L = Made(key); for (int a = 0; a < L.Count; a++) for (int b = 0; b < a; b++) Assert.Greater(Math.Sqrt(Math.Pow(L[a].To[0] - L[b].To[0], 2) + Math.Pow(L[a].To[2] - L[b].To[2], 2)), .3, key); }
        }

        [Test]
        public void ACopyIsTurnedWithoutBeingMirrored()
        {
            var w = new Backs.Copy { From = new[] { 1.0, 0, 0 }, To = new[] { 0, .5, 1.0 }, Turn = -Math.PI / 2 }; var out1 = Backs.Set(w, 1, 0, 0, true); Assert.AreEqual(0, out1[0], 1e-9); Assert.AreEqual(1, out1[2], 1e-9, "the way out stays the way out"); var at = Backs.Set(w, 1.1, .2, 0); Assert.AreEqual(0, at[0], 1e-9); Assert.AreEqual(.7, at[1], 1e-9); Assert.AreEqual(1.1, at[2], 1e-9);
        }
    }
}
