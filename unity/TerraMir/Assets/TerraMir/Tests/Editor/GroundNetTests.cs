// Step U796 (Core/GroundNet): the ground with larger squares where it is flat.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class GroundNetTests
    {
        const int PIECE = 70;
        static LandSurface Ground() { var s = new LandSurface(LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text))); s.RebuildAll(); return s; }
        // every triangle of the map, by the numbers of the corners of the whole net
        static List<int> Whole(LandSurface s, GroundNet net)
        {
            var all = new List<int>(); for (int b = 0; b < s.NZ - 1; b += PIECE) for (int a = 0; a < s.NX - 1; a += PIECE)
            {
                int na = Math.Min(PIECE, s.NX - 1 - a) + 1, nb = Math.Min(PIECE, s.NZ - 1 - b) + 1; foreach (int k in net.Piece(a, b, na, nb)) { Assert.IsTrue(k >= 0 && k < na * nb); all.Add((b + k / na) * s.NX + a + k % na); }
            }
            return all;
        }
        static void Tight(LandSurface s, List<int> tri)
        {
            var edges = new HashSet<(int, int)>(); long area = 0; for (int t = 0; t < tri.Count; t += 3)
            {
                int i = tri[t], j = tri[t + 1], k = tri[t + 2], ax = i % s.NX, ay = i / s.NX; long twice = (long)(j % s.NX - ax) * (k / s.NX - ay) - (long)(j / s.NX - ay) * (k % s.NX - ax); if (twice <= 0) Assert.Fail("a triangle lies the wrong way round at " + ax + " " + ay); area += twice;
                foreach (var e in new[] { (i, j), (j, k), (k, i) }) if (!edges.Add(e)) Assert.Fail("two triangles on one side of " + e);
            }
            Assert.AreEqual(2L * (s.NX - 1) * (s.NZ - 1), area, "it covers the whole map"); bool Rim(int v) => v % s.NX == 0 || v % s.NX == s.NX - 1 || v / s.NX == 0 || v / s.NX == s.NZ - 1;
            foreach (var (a, b) in edges) if (!edges.Contains((b, a)) && !(Rim(a) && Rim(b))) Assert.Fail("a gap between " + a % s.NX + "," + a / s.NX + " and " + b % s.NX + "," + b / s.NX);
        }

        [Test]
        public void ThereAreFewerTrianglesAndNoGaps()
        {
            var s = Ground(); var net = new GroundNet(s); int all = (s.NX - 1) * (s.NZ - 1) * 2; Assert.AreEqual(all * 3, Whole(s, net).Count, "before it has looked every square stays");
            net.Look(0, s.NX - 1, 0, s.NZ - 1); var tri = Whole(s, net); Assert.Less(tri.Count / 3, all * .60); Assert.Greater(tri.Count / 3, all * .2); Tight(s, tri);
        }

        [Test]
        public void TheGroundStaysWhereItIsAboveTheWater()
        {
            var s = Ground(); var net = new GroundNet(s); net.Look(0, s.NX - 1, 0, s.NZ - 1); var tri = Whole(s, net); int seen = 0; double worst = 0; for (int t = 0; t < tri.Count; t += 3)
            {
                int i = tri[t], j = tri[t + 1], k = tri[t + 2]; int x0 = Math.Min(i % s.NX, Math.Min(j % s.NX, k % s.NX)), x1 = Math.Max(i % s.NX, Math.Max(j % s.NX, k % s.NX)), y0 = Math.Min(i / s.NX, Math.Min(j / s.NX, k / s.NX)), y1 = Math.Max(i / s.NX, Math.Max(j / s.NX, k / s.NX)); if (x1 - x0 < 2 && y1 - y0 < 2 || Math.Max(s.Hgt[i], Math.Max(s.Hgt[j], s.Hgt[k])) < .1) continue;
                double ax = i % s.NX, ay = i / s.NX, bx = j % s.NX - ax, by = j / s.NX - ay, cx = k % s.NX - ax, cy = k / s.NX - ay, d = bx * cy - by * cx; for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
                {
                    double px = x - ax, py = y - ay, u = (px * cy - py * cx) / d, v = (bx * py - by * px) / d; if (u < 0 || v < 0 || u + v > 1) continue; double at = s.Hgt[i] + (s.Hgt[j] - s.Hgt[i]) * u + (s.Hgt[k] - s.Hgt[i]) * v; worst = Math.Max(worst, Math.Abs(at - s.Hgt[y * s.NX + x])); seen++;
                }
            }
            Assert.Greater(seen, 1000); Assert.Less(worst, .08);
        }

        [Test]
        public void WhereTheGroundIsChangedItIsLookedAtAgain()
        {
            var s = Ground(); var net = new GroundNet(s); net.Look(0, s.NX - 1, 0, s.NZ - 1); int before = Whole(s, net).Count; int a = 200, b = 300; for (int y = -3; y <= 3; y++) for (int x = -3; x <= 3; x++) s.Hgt[(b + y) * s.NX + a + x] += 2 + .3f * ((x * 7 + y * 3) & 3);
            net.Look(a - 3, a + 3, b - 3, b + 3); var tri = Whole(s, net); Assert.Greater(tri.Count, before); Tight(s, tri); var used = new HashSet<int>(tri); for (int y = -3; y <= 3; y++) for (int x = -3; x <= 3; x++) Assert.IsTrue(used.Contains((b + y) * s.NX + a + x), "the hill has all its corners");
            var fresh = new GroundNet(s); fresh.Look(0, s.NX - 1, 0, s.NZ - 1); Assert.AreEqual(Whole(s, fresh).Count, tri.Count, "as if everything had been looked at");
        }

        [Test]
        public void ItIsForAfar()
        {
            Assert.IsTrue(GroundNet.Far(4, false)); Assert.IsFalse(GroundNet.Far(9, true)); double edge = GroundNet.SQUARE * 1.04; Assert.IsTrue(GroundNet.Far(edge, true)); Assert.IsFalse(GroundNet.Far(edge, false), "it does not change back and forth");
        }
    }
}
