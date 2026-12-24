// Step U773 (Core/SeaRim): the bottom of the sea beyond the map.
using System;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class SeaRimTests
    {
        static LandSurface Ground() { var s = new LandSurface(LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text))); s.RebuildAll(); return s; }

        [Test]
        public void ItBeginsAtTheEdgeAndSinksToTheFloor()
        {
            var s = Ground(); var rim = new SeaRim(s); var land = s.Land; int edge = 0, deep = 0;
            foreach (var p in rim.Pieces)
                for (int k = 0; k < p.Pos.Count; k += 3)
                {
                    double x = p.Pos[k], y = p.Pos[k + 1], z = p.Pos[k + 2]; Assert.Greater(p.Nor[k + 1], 0, "seen from above"); Assert.AreEqual(1, p.Nor[k] * p.Nor[k] + p.Nor[k + 1] * p.Nor[k + 1] + p.Nor[k + 2] * p.Nor[k + 2], 1e-6);
                    double out_ = Math.Max(Math.Max(-x, x - land.W), Math.Max(-z, z - land.H)); if (out_ > SeaRim.REACH - .4) { Assert.AreEqual(SeaRim.FLOOR, y, .02); deep++; }
                    // on the edge: the very vertices of the ground
                    int at = Enumerable.Range(0, s.NX).Where(a => Math.Abs(s.PosX[a] - x) < 1e-4 && Math.Abs(s.PosZ[a] - z) < 1e-4).DefaultIfEmpty(-1).First(); if (at >= 0) { Assert.AreEqual(s.Hgt[at], y, 1e-4); edge++; }
                }
            Assert.GreaterOrEqual(edge, s.NX); Assert.Greater(deep, 400);
        }

        [Test]
        public void ItsFacesLookUpAndLeaveNoGap()
        {
            var s = Ground(); var rim = new SeaRim(s); double area = 0;
            foreach (var p in rim.Pieces)
                for (int t = 0; t < p.Tri.Count; t += 3)
                {
                    int a = p.Tri[t] * 3, b = p.Tri[t + 1] * 3, c = p.Tri[t + 2] * 3; double up = (p.Pos[b + 2] - p.Pos[a + 2]) * (p.Pos[c] - p.Pos[a]) - (p.Pos[b] - p.Pos[a]) * (p.Pos[c + 2] - p.Pos[a + 2]); Assert.Greater(up, 0, "counter-clockwise from above"); area += up / 2;
                }
            // the whole border, REACH cells wide, once
            double R = SeaRim.REACH, all = 2 * R * (s.Land.W + s.Land.H) + 4 * R * R; Assert.AreEqual(all, area, all * .03);
        }

        [Test]
        public void ItFollowsTheGroundAtTheEdge()
        {
            var s = Ground(); var rim = new SeaRim(s); Assert.IsFalse(rim.Pieces.Any(p => rim.Fill(p)), "nothing has changed");
            int c = s.Land.Idx(0, 60); s.Land.SetLevel(c, 6); s.Land.CurY[c] = s.Land.TgtY[c]; s.Rebuild(0, 0, 60, 60); int n = rim.Pieces.Count(p => rim.Fill(p)); Assert.That(n, Is.InRange(1, 2), "only the piece beside it"); Assert.IsTrue(rim.Pieces.Where(p => p.Side == 0).Any(p => Enumerable.Range(0, p.Pos.Count / 3).Any(k => p.Pos[k * 3 + 1] > LandShape.WATER)));
            // a bank at the edge is under water three cells farther
            Assert.Less(SeaRim.Height(s, -3, 60.5), LandShape.WATER - 1);
        }
    }
}
