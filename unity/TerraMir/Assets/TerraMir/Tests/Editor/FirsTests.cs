using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U756: conifers with boughs in layers (Core/Firs)
    public class FirsTests
    {
        [Serializable] public class M { public string name; public int n; public float[] pos; public int[] idx; }
        [Serializable] public class S { public M[] meshes; }

        [Test]
        public void TheyAreAsLargeAsTheExportedOnesAndNoHeavier()
        {
            var all = JsonUtility.FromJson<S>(Resources.Load<TextAsset>("TerraMir/groves454").text).meshes;
            foreach (string kind in new[] { "fir", "rock", "snow" })
                foreach (bool far in new[] { false, true })
                {
                    Assert.IsTrue(Firs.Is(kind)); var was = all.First(q => q.name == kind + (far ? "__lod" : "")); var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Firs.Make(kind, far, p, n, c, t);
                    Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count); Assert.LessOrEqual(t.Count, was.idx.Length, kind); foreach (int k in t) Assert.IsTrue(k >= 0 && k < p.Count / 3); foreach (double v in p) Assert.IsFalse(double.IsNaN(v)); foreach (double v in c) Assert.IsTrue(v >= 0 && v <= 1);
                    double Lo(int i) => Enumerable.Range(0, p.Count / 3).Min(k => p[k * 3 + i]); double Hi(int i) => Enumerable.Range(0, p.Count / 3).Max(k => p[k * 3 + i]);
                    Assert.AreEqual(Enumerable.Range(0, was.n).Max(k => was.pos[k * 3 + 1]), Hi(1), .02, kind); Assert.Less(Lo(1), 0);
                    foreach (int i in new[] { 0, 2 }) Assert.AreEqual(Enumerable.Range(0, was.n).Max(k => was.pos[k * 3 + i]) - Enumerable.Range(0, was.n).Min(k => was.pos[k * 3 + i]), Hi(i) - Lo(i), .22, kind + " " + i);
                }
            Assert.IsFalse(Firs.Is("birch"));
        }

        [Test]
        public void OnlyTheOnesInTheSnowCarrySnow()
        {
            int White(string kind) { var c = new List<double>(); Firs.Make(kind, false, new List<double>(), new List<double>(), c, new List<int>()); return Enumerable.Range(0, c.Count / 3).Count(k => c[k * 3] > .5); }
            Assert.AreEqual(0, White("fir")); Assert.AreEqual(0, White("rock")); Assert.Greater(White("snow"), 60);
        }
    }
}
