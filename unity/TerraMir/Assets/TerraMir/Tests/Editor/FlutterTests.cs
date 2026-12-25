using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U745: the wings of butterflies and dragonflies are as large as the exported ones and lie in the same place
    public class FlutterTests
    {
        [Test]
        public void AWingIsWhereThePagesIs()
        {
            var all = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes).Where(b => Flutter.Is(b.Type)).ToList(); Assert.AreEqual(17, all.Count);
            foreach (var m in all)
            {
                var p = new List<double>(); var c = new List<double>(); for (int k = 0; k < m.N; k++) { m.World(k, out double x, out double y, out double z); p.Add(x); p.Add(y); p.Add(z); for (int q = 0; q < 3; q++) c.Add(m.Col[k * 3 + q]); }
                var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsFalse(Plumage.Is(m.Type) || Blades.Is(m.Type) || Blooms.Is(m.Type), m.Type); Assert.IsTrue(Flutter.Shape(m.Type, p, c, pos, nor, col, tri), m.Type);
                Assert.AreEqual(pos.Count, nor.Count); Assert.AreEqual(pos.Count, col.Count); Assert.IsTrue(tri.All(k => k >= 0 && k < pos.Count / 3)); Assert.IsTrue(col.All(v => v >= 0 && v <= 1)); Assert.LessOrEqual(tri.Count / 3, m.Type == "rs_bfl_wings" ? 260 : 140, m.Type + ": a hundred monarchs fly at once");
                double Low(List<double> l, int i) => Enumerable.Range(0, l.Count / 3).Min(k => l[k * 3 + i]); double High(List<double> l, int i) => Enumerable.Range(0, l.Count / 3).Max(k => l[k * 3 + i]);
                foreach (int i in new[] { 0, 2 }) { double size = High(p, i) - Low(p, i); Assert.AreEqual(Low(p, i), Low(pos, i), size * .13, m.Type + " " + i); Assert.AreEqual(High(p, i), High(pos, i), size * .13, m.Type + " " + i); }
                for (int t = 0; t < tri.Count; t += 3)   // each piece is seen from the side it is lit on
                {
                    double A(int a, int b, int i) => pos[tri[t + b] * 3 + i] - pos[tri[t + a] * 3 + i]; double up = A(0, 1, 2) * A(0, 2, 0) - A(0, 1, 0) * A(0, 2, 2); Assert.GreaterOrEqual(up * nor[tri[t] * 3 + 1], -1e-12, m.Type);
                }
            }
            Assert.IsFalse(Flutter.Is("sparrow_wing")); Assert.IsFalse(Flutter.Is("monarch"));
        }
    }
}
