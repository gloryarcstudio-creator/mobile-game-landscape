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
            foreach (var b in BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes))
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
            Assert.AreEqual(3, crowns); Assert.AreEqual(17, holes); Assert.AreEqual(4, antlers);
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
                    var coat = new Barks.Coat(); if (!Crowns.Strip(b.Type, b.Pos, b.Col, rest, p, n, c, t, coat)) { Assert.AreEqual(b.N, rest.Count, b.Type); continue; }
                    with.Add(file + " " + b.Type); most = Math.Max(most, t.Count / 3); int gone = (b.N - rest.Count) / 3; Assert.Greater(gone, 0); if (coat.At.Count == 0) Assert.AreEqual(0, gone % 20, b.Type); Assert.AreEqual(rest.Count, rest.Distinct().Count());   // step U1007: a tree's trunk goes too
                    foreach (int k in t) Assert.IsTrue(k >= 0 && k < p.Count / 3); foreach (double v in p) Assert.IsFalse(double.IsNaN(v), b.Type); foreach (double v in c) Assert.IsTrue(v >= 0 && v <= 1);
                    var kept = new HashSet<int>(rest); var left = Enumerable.Range(0, b.N).Where(k => !kept.Contains(k)).ToList();
                    // step U1147: the board of the rope swing and the stand of its paddles have piles that go down to the bottom of the water: they are looked at by themselves
                    if (b.Type.EndsWith("_89")) { int piles = 0; for (int k = p.Count / 3 - 1; k >= 0; k--) if (p[k * 3 + 1] < -.10) { double x = p[k * 3], z = p[k * 3 + 2]; Assert.IsTrue(Math.Abs(Math.Abs(x) - .108) < .02 && z > 0 && z < .2 || Math.Abs(x + .26) < .03 && Math.Abs(z - .04) < .03, "a pile stands under its board"); piles++; p.RemoveRange(k * 3, 3); } Assert.Greater(piles, 40, b.Type); }
                    // step U965: a tree has roots and branches as well, lower than its crown was
                    for (int i = 0; i < 3; i++) { double least = left.Min(k => b.Pos[k * 3 + i]), now = Enumerable.Range(0, p.Count / 3).Min(k => p[k * 3 + i]); if (i == 1 && least > .2) { Assert.Less(now, least + .18, b.Type); Assert.Greater(now, -.06, b.Type); } else Assert.AreEqual(least, now, .115, b.Type + " " + i); Assert.AreEqual(left.Max(k => b.Pos[k * 3 + i]), Enumerable.Range(0, p.Count / 3).Max(k => p[k * 3 + i]), .115, b.Type + " " + i); }
                }
            Console.WriteLine(most + " " + string.Join(", ", with));
            foreach (string s in new[] { "buildings448 garden", "buildings448 fort", "restored apiary", "restored manor", "decormesh dec_56" }) Assert.Contains(s, with);
            foreach (string s in new[] { "decormesh dec_10", "decormesh dec_24", "restored terem" }) Assert.Contains(s, with);   // flowers with petals (Core/Posies, step U754), the cherry in blossom
            CollectionAssert.DoesNotContain(with, "buildings448 mill"); Assert.LessOrEqual(most, 9600);
        }

        // Step U755: the rocks, termite mounds and heaps of the scenes keep their size, place and top; hewn rocks take a light tint only where they are drawn with the painted rock
        [Test]
        public void RocksAndMoundsKeepTheirPlaceAndTop()
        {
            int all = 0; bool was = Outcrops.Painted; try { Outcrops.Painted = false;
            foreach (var b in BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes))
            {
                if (!Outcrops.Is(b.Type)) continue; all++; var w = new float[b.N * 3]; for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); w[k * 3] = (float)x; w[k * 3 + 1] = (float)y; w[k * 3 + 2] = (float)z; }
                var rest = new List<int>(); var p = new List<double>(); var n = new List<double>(); var c = new List<double>(); var t = new List<int>(); Assert.IsTrue(Outcrops.Shape(b.Type, w, b.Col, rest, p, n, c, t)); Assert.LessOrEqual(t.Count / 3, 4200, b.Type); Assert.Greater(t.Count, 0); foreach (double v in p) Assert.IsFalse(double.IsNaN(v), b.Type); foreach (double v in n) Assert.IsFalse(double.IsNaN(v), b.Type);
                double low = Enumerable.Range(0, b.N).Min(k => w[k * 3 + 1]);
                for (int i = 0; i < 3; i++)
                {
                    double size = Enumerable.Range(0, b.N).Max(k => w[k * 3 + i]) - Enumerable.Range(0, b.N).Min(k => w[k * 3 + i]), far = .02 * size + .001; Assert.AreEqual(Enumerable.Range(0, b.N).Max(k => w[k * 3 + i]), Math.Max(Enumerable.Range(0, p.Count / 3).Max(k => p[k * 3 + i]), rest.Count == 0 ? -9 : rest.Max(k => w[k * 3 + i])), far, b.Type + " " + i);
                    Assert.AreEqual(Enumerable.Range(0, b.N).Min(k => w[k * 3 + i]), Math.Min(Enumerable.Range(0, p.Count / 3).Min(k => p[k * 3 + i]), rest.Count == 0 ? 9 : rest.Min(k => w[k * 3 + i])), far, b.Type + " " + i);
                }
                for (int k = 0; k < t.Count; k += 3) { int a = t[k] * 3, d = t[k + 1] * 3, e = t[k + 2] * 3; double ux = p[d] - p[a], uz = p[d + 2] - p[a + 2], vx = p[e] - p[a], vz = p[e + 2] - p[a + 2], y = uz * vx - ux * vz; if (n[a + 1] > .9 && n[d + 1] > .9 && n[e + 1] > .9) Assert.Greater(y, 0, b.Type); }     // what looks up is seen from above
                if (!Outcrops.Hewn(b.Type)) continue; Outcrops.Painted = true; var light = new List<double>(); Outcrops.Shape(b.Type, w, b.Col, new List<int>(), new List<double>(), new List<double>(), light, new List<int>()); Outcrops.Painted = false; Assert.AreEqual(c.Count, light.Count); Assert.Greater(light.Average(), .45, b.Type); Assert.Greater(light.Average(), c.Average() + .15, b.Type);
            }
            } finally { Outcrops.Painted = was; }
            Assert.AreEqual(17, all);
        }
    }
}
