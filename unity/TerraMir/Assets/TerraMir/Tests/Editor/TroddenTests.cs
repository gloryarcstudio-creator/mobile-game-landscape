// Step U913: the round the children tread lies on the ground as it is drawn, and is not there on ledges, in the water or under what stands beside it (Core/Trodden).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class TroddenTests
    {
        static LandShape Island() { var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); var land = LandShape.FromWorld(w); land.ArtRevision = 455; return land; }
        static List<double> Round(LandShape land, int c, int type, out List<double> pos, out List<int> tri) { byte was = land.Obj[c]; land.Obj[c] = (byte)type; pos = new List<double>(); var there = new List<double>(); tri = new List<int>(); Trodden.Ring(land, c, pos, there, tri); land.Obj[c] = was; return there; }

        [Test]
        public void ItLiesOnTheGroundAndEndsAtLedges()
        {
            var land = Island(); int whole = 0, broken = 0;
            for (int c = land.W * 4 + 4; c < land.N - land.W * 4; c += 7)
            {
                int i = c % land.W, j = c / land.W; if (i < 4 || i > land.W - 5 || land.Heights[c] < 2 || land.Obj[c] != 0 || land.Bld[c] != 0) continue; var there = Round(land, c, Strides.T_GIANT, out var pos, out var tri); int n = Trodden.ROUND * Trodden.ACROSS; Assert.AreEqual(n, there.Count); Assert.AreEqual(n * 3, pos.Count); Assert.AreEqual(Trodden.ROUND * (Trodden.ACROSS - 1) * 6, tri.Count);
                bool level = true, free = true; for (int di = -1; di <= 1; di++) for (int dj = -1; dj <= 1; dj++) { int q = land.Idx(i + di, j + dj); level &= land.Heights[q] == land.Heights[c]; free &= land.Obj[q] == 0 && land.Bld[q] == 0; }
                for (int k = 0; k < n; k++)
                {
                    double x = pos[k * 3], y = pos[k * 3 + 1], z = pos[k * 3 + 2]; Assert.AreEqual(land.Below(x, z) + Trodden.OVER, y, 1e-9); Assert.That(there[k], Is.InRange(0.0, 1.0)); if (k % Trodden.ACROSS == 0 || k % Trodden.ACROSS == Trodden.ACROSS - 1) Assert.AreEqual(0, there[k], 1e-9, "its edges");
                    if (there[k] > 0) { Assert.Greater(y, LandShape.WATER); double slope = Math.Abs(land.Below(x + .06, z) - land.Below(x - .06, z)) / .12; Assert.Less(slope, Trodden.STEEP * 2 + .01, "no part of it on a wall"); }
                }
                double full = Enumerable.Range(0, Trodden.ROUND).Count(k => there[k * Trodden.ACROSS + Trodden.ACROSS / 2] > .9) / (double)Trodden.ROUND; if (level && free) { whole++; Assert.Greater(full, .8, "a whole round on the level at " + i + ", " + j); } else if (full < .8) broken++;
            }
            Assert.Greater(whole, 40); Assert.Greater(broken, 40);
        }

        [Test]
        public void NothingUnderWhatStandsBesideIt()
        {
            var land = Island(); int c = -1; for (int q = land.W * 5 + 5; q < land.N - land.W * 5 && c < 0; q++) { bool ok = q % land.W > 4 && q % land.W < land.W - 5; for (int d = 0; ok && d < 9; d++) { int o = q + d % 3 - 1 + (d / 3 - 1) * land.W; ok = land.Heights[o] == land.Heights[q] && land.Heights[q] >= 3 && land.Obj[o] == 0 && land.Bld[o] == 0; } if (ok) c = q; }
            double Sum() => Round(land, c, Strides.T_STILTS, out _, out _).Sum(); double all = Sum(); land.Obj[c + 1] = 10; double less = Sum(); Assert.Less(less, all * .9); land.Bld[c + land.W] = 1; Assert.Less(Sum(), less * .95);
            Assert.AreEqual(0, Trodden.Radius(10)); var none = Round(land, c, 10, out var pos, out var tri); Assert.AreEqual(0, none.Count + pos.Count + tri.Count);
        }

        [TestCase("dec_87")] [TestCase("dec_90")]
        public void TheFlatRingOfTheModelIsGone(string type)
        {
            var b = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/decormesh").bytes).First(m => m.Type == type); var rest = new List<int>(); var made = new List<double>(); Assert.IsTrue(Ornaments.Strip(type, b.Pos, b.Col, rest, made, new List<double>(), new List<double>(), new List<int>())); Assert.Less(rest.Count, b.Pos.Length / 3);
            if (type == "dec_87") { Assert.IsEmpty(made); Assert.Greater(rest.Count, b.Pos.Length / 3 / 4); } else Assert.IsEmpty(rest);      // step U1034: the stand with the stilts is made anew (Core/Bathhouse)
            Assert.IsFalse(rest.Any(k => b.Pos[k * 3 + 1] < .05 && Math.Sqrt(b.Pos[k * 3] * b.Pos[k * 3] + b.Pos[k * 3 + 2] * b.Pos[k * 3 + 2]) > .5), "nothing of it is left on the ground so far out");
            for (int k = 0; k < made.Count; k += 3) Assert.IsFalse(made[k + 1] < .05 && Math.Sqrt(made[k] * made[k] + made[k + 2] * made[k + 2]) > .5, "and nothing new");
        }
    }
}
