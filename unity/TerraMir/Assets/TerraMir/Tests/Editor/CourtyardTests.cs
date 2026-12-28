using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U787: the yards of the terem, the bird station and the apiary
    public class CourtyardTests
    {
        static (float[] p, float[] c) Of(string type) { var b = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/restored").bytes).First(q => q.Type == type); return (b.Pos, b.Col); }

        [TestCase("terem", 554)]        // the house itself is built anew (step U1048), the yard and its wall stay
        [TestCase("birdst", 5 * 80 + 668)]     // its five grey balls are stones now; step U1051: its roof, tower, table, bench, wind sock and nest boxes are built anew (Core/Rangers)
        [TestCase("apiary", 1456)]      // from step U1054 the hut's roof and logs, the hives, the fence and what stands about them too (Core/Beeyard)
        public void TheYardGetsAnEdge(string type, int gone)
        {
            var (p, c) = Of(type); var rest = new List<int>(); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Fittings.Strip(type, p, c, rest, pos, nor, col, tri)); Assert.AreEqual(gone * 3, p.Length / 3 - rest.Count); Assert.Less(tri.Count / 3, type == "terem" ? 31000 : type == "birdst" ? 24000 : 45000);
            Assert.IsTrue(pos.Concat(nor).All(v => !double.IsNaN(v)) && col.All(v => v >= 0 && v <= 1) && tri.All(k => k >= 0 && k < pos.Count / 3)); var x = Enumerable.Range(0, pos.Count / 3).ToArray(); Assert.IsTrue(x.All(k => Math.Abs(pos[k * 3]) < 2.15 && Math.Abs(pos[k * 3 + 2]) < 2.15), "the yard stays on its 4 by 4 cells"); bool Lamp(int k) => type == "birdst" && (TerraMath.JsHypot(pos[k * 3] - .76, pos[k * 3 + 2] - .18) < .06 || TerraMath.JsHypot(pos[k * 3] + 1.05, pos[k * 3 + 2] + .15) < .08); bool House(int k) => type == "apiary" && Math.Abs(pos[k * 3]) < 1.92 && Math.Abs(pos[k * 3 + 2]) < 1.97 && pos[k * 3 + 1] > .13 || type == "birdst" && Math.Abs(pos[k * 3 + 2]) < 1.75 && (Math.Abs(pos[k * 3]) < 1.75 || pos[k * 3 + 1] > 1.0) || type == "terem" && Math.Abs(pos[k * 3]) < 1.8 && pos[k * 3 + 2] > -1.6 && pos[k * 3 + 2] < 1.1; Assert.Less(x.Where(k => !Lamp(k) && !House(k)).Max(k => pos[k * 3 + 1]), .34, "nobody stumbles; the lanterns of step U1010 are on the table and in the lookout");
            // along every side there is something to see at the edge
            for (int k = 0; k < 40; k++) { double a = -1.4 + 2.8 * k / 39; foreach (int s in new[] { -1, 1 }) { Assert.IsTrue(x.Any(q => Math.Abs(pos[q * 3] - a) < .12 && Math.Abs(pos[q * 3 + 2] - s * 1.9) < .16), type); Assert.IsTrue(x.Any(q => Math.Abs(pos[q * 3 + 2] - a) < .12 && Math.Abs(pos[q * 3] - s * 1.9) < .16), type); } }
        }

        [TestCase("terem")]
        [TestCase("birdst")]
        public void ThePavingEndsInRoundCornersOnAWall(string type)
        {
            var (p, c) = Of(type); var w = Masonry.Of(type, p, c); Assert.IsNotNull(w); Assert.AreEqual(12, w.Gone.Count); int n = w.From.Count; Assert.IsTrue(w.From.All(f => w.Gone.Contains(f))); double top = 0; int walls = 0;
            for (int f = 0; f < n; f++)
            {
                double[] P(int k) => new[] { w.Pos[(f * 3 + k) * 3], w.Pos[(f * 3 + k) * 3 + 1], w.Pos[(f * 3 + k) * 3 + 2] }; double[] a = P(0), b = P(1), d = P(2), u = { b[0] - a[0], b[1] - a[1], b[2] - a[2] }, v = { d[0] - a[0], d[1] - a[1], d[2] - a[2] }, g = { u[1] * v[2] - u[2] * v[1], u[2] * v[0] - u[0] * v[2], u[0] * v[1] - u[1] * v[0] };
                double dot = g[0] * w.Nor[f * 9] + g[1] * w.Nor[f * 9 + 1] + g[2] * w.Nor[f * 9 + 2]; Assert.Greater(dot, 0, "it looks where its light looks"); if (w.What[f] == Cladding.FLAGS) { top += dot / 2; Assert.AreEqual(1, w.Nor[f * 9 + 1], 1e-9); } else { walls++; Assert.AreEqual(Cladding.STONE, w.What[f]); double ox = a[0] + b[0] + d[0], oz = a[2] + b[2] + d[2]; Assert.Greater(ox * w.Nor[f * 9] + oz * w.Nor[f * 9 + 2], 0, "outward"); }
            }
            Assert.AreEqual(4 * 1.89 * 1.89 - (4 - Math.PI) * .46 * .46, top, .25, "one closed floor"); Assert.AreEqual(2 * (n - walls), walls); double far = Enumerable.Range(0, n * 3).Max(k => Math.Sqrt(w.Pos[k * 3] * w.Pos[k * 3] + w.Pos[k * 3 + 2] * w.Pos[k * 3 + 2])); Assert.Less(far, 2.62, "no sharp corner sticks out over the slope");
        }
    }
}
