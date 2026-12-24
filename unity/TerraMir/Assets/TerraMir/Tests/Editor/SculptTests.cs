using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U751: crowns with leaves, burrows, antlers (Core/Crowns, Dugouts, Antlers)
    public class SculptTests
    {
        [Test]
        public void TheyAreAsLargeAsTheExportedOnesAndWhole()
        {
            int crowns = 0, holes = 0, antlers = 0;
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/critters").bytes))
            {
                bool crown = Crowns.Is(b.Type), hole = Dugouts.Is(b.Type), antler = Antlers.Is(b.Type); if (!crown && !hole && !antler) continue;
                var w = new float[b.N * 3]; for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); w[k * 3] = (float)x; w[k * 3 + 1] = (float)y; w[k * 3 + 2] = (float)z; }
                var rest = new List<int>(); var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>();
                Assert.IsTrue(crown ? Crowns.Shape(b.Type, w, b.Col, rest, p, n, c, t) : hole ? Dugouts.Shape(b.Type, w, b.Col, rest, p, n, c, t) : Antlers.Shape(b.Type, w, b.Col, p, n, c, t), b.Type); if (crown) crowns++; else if (hole) holes++; else antlers++;
                Assert.AreEqual(p.Count, n.Count); Assert.AreEqual(p.Count, c.Count); Assert.AreEqual(0, rest.Count % 3); Assert.LessOrEqual(t.Count / 3, 2600, b.Type); foreach (int k in t) Assert.IsTrue(k >= 0 && k < p.Count / 3); foreach (double v in p) Assert.IsFalse(double.IsNaN(v), b.Type); foreach (double v in c) Assert.IsTrue(v >= 0 && v <= 1);
                for (int i = 0; i < 3; i++)   // (of a burrow, what lies under the ground is left out)
                {
                    double was0 = Enumerable.Range(0, b.N).Min(k => w[k * 3 + i]), was1 = Enumerable.Range(0, b.N).Max(k => w[k * 3 + i]), now0 = Math.Min(Enumerable.Range(0, p.Count / 3).Min(k => p[k * 3 + i]), rest.Count == 0 ? 1e9 : rest.Min(k => w[k * 3 + i])), now1 = Math.Max(Enumerable.Range(0, p.Count / 3).Max(k => p[k * 3 + i]), rest.Count == 0 ? -1e9 : rest.Max(k => w[k * 3 + i])), far = crown ? .085 : antler ? .045 : .09 * (was1 - was0) + .03;
                    if (!(hole && i == 1)) Assert.AreEqual(was0, now0, far, b.Type + " " + i); Assert.AreEqual(was1, now1, far, b.Type + " " + i);
                }
                for (int k = 0; k < t.Count; k += 3)
                {
                    int a = t[k] * 3, d = t[k + 1] * 3, e = t[k + 2] * 3; double ux = p[d] - p[a], uy = p[d + 1] - p[a + 1], uz = p[d + 2] - p[a + 2], vx = p[e] - p[a], vy = p[e + 1] - p[a + 1], vz = p[e + 2] - p[a + 2], x = uy * vz - uz * vy, y = uz * vx - ux * vz, z = ux * vy - uy * vx;
                    Assert.Greater(x * (n[a] + n[d] + n[e]) + y * (n[a + 1] + n[d + 1] + n[e + 1]) + z * (n[a + 2] + n[d + 2] + n[e + 2]), 0, b.Type + " " + k);
                }
                if (antler) Assert.AreEqual(-Enumerable.Range(0, p.Count / 3).Min(k => p[k * 3]), Enumerable.Range(0, p.Count / 3).Max(k => p[k * 3]), .004, b.Type);   // alike on both sides
            }
            Assert.AreEqual(4, crowns); Assert.AreEqual(12, holes); Assert.AreEqual(4, antlers);
        }

        // Step U753: the green balls beside the ruins, restored places and decorations are leafy bushes; nothing else of them is touched
        [Test]
        public void BushesTakeThePlaceOfGreenBalls()
        {
            var with = new List<string>(); int most = 0;
            foreach (string file in new[] { "buildings448", "restored", "decormesh" })
                foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/" + file).bytes))
                {
                    var rest = new List<int>(); var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>();
                    if (!Crowns.Strip(b.Type, b.Pos, b.Col, rest, p, n, c, t)) { Assert.AreEqual(b.N, rest.Count, b.Type); continue; }
                    with.Add(file + " " + b.Type); most = Math.Max(most, t.Count / 3); int gone = (b.N - rest.Count) / 3; Assert.Greater(gone, 0); Assert.AreEqual(0, gone % 20, b.Type); Assert.AreEqual(rest.Count, rest.Distinct().Count());
                    foreach (int k in t) Assert.IsTrue(k >= 0 && k < p.Count / 3); foreach (double v in p) Assert.IsFalse(double.IsNaN(v), b.Type); foreach (double v in c) Assert.IsTrue(v >= 0 && v <= 1);
                    var kept = new HashSet<int>(rest); var left = Enumerable.Range(0, b.N).Where(k => !kept.Contains(k)).ToList();
                    for (int i = 0; i < 3; i++) { Assert.AreEqual(left.Min(k => b.Pos[k * 3 + i]), Enumerable.Range(0, p.Count / 3).Min(k => p[k * 3 + i]), .115, b.Type + " " + i); Assert.AreEqual(left.Max(k => b.Pos[k * 3 + i]), Enumerable.Range(0, p.Count / 3).Max(k => p[k * 3 + i]), .115, b.Type + " " + i); }
                }
            Console.WriteLine(most + " " + string.Join(", ", with));
            foreach (string s in new[] { "buildings448 garden", "buildings448 fort", "restored apiary", "restored manor", "decormesh dec_56" }) Assert.Contains(s, with);
            foreach (string s in new[] { "decormesh dec_10", "decormesh dec_16", "decormesh dec_24", "decormesh dec_31", "decormesh dec_55", "restored terem" }) Assert.Contains(s, with);   // flowers with petals (Core/Posies, step U754), the cherry in blossom
            CollectionAssert.DoesNotContain(with, "buildings448 mill"); Assert.LessOrEqual(most, 9000);
        }
    }
}
