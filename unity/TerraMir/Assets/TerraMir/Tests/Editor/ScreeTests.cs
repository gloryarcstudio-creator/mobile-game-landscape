using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U970: nobody goes through a large stone: round it where there is a way, over it where there is none
    public class ScreeTests
    {
        LandShape land; Lands lands; int i, j;

        [SetUp]
        public void SetUp()
        {
            var w = JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text); land = LandShape.FromWorld(w); lands = Lands.FromWorld(w, land); var ring = Enumerable.Range(0, 25).Select(k => (a: k % 5 - 2, b: k / 5 - 2)).ToArray();
            int c = Enumerable.Range(0, land.N).First(q => ring.All(r => land.Inb(q % land.W + r.a, q / land.W + r.b) && Free(q, land.Idx(q % land.W + r.a, q / land.W + r.b)))); i = c % land.W; j = c / land.W; foreach (var r in ring) land.Obj[land.Idx(i + r.a, j + r.b)] = 0;
        }
        bool Free(int q, int c) => land.Heights[c] >= 2 && Math.Abs(land.Lvl(c) - land.Lvl(q)) < .01 && land.Bld[c] == 0 && !land.NeighbourAt(c) && land.Path[c] == 0 && land.StairCell[c] == 0 && land.BridgeAt[c] == 0 && land.BridgeEnd[c] == 0;

        // a stone like a box, one cell wide and .4 high
        Scree Box(double size = 1)
        {
            var s = new Scree(land); s.Add("boulder", new[] { -.5f, .4f, -.5f, .5f, .4f, -.5f, .5f, .4f, .5f, -.5f, .4f, .5f }, new[] { 0, 1, 2, 0, 2, 3 }); double x = i + .5, z = j + .5; x += TerraMath.Wdx(i + .5, j + .5); z += TerraMath.Wdz(i + .5, j + .5);
            s.Lay(0, new[] { new Scree.Stone { Kind = "boulder", X = x, Z = z, Y = land.StandY(i + .5, j + .5), Rot = .7, Size = size }, new Scree.Stone { Kind = "unknown", X = x, Z = z, Size = 1 } }); return s;
        }

        [Test]
        public void TheFeetAreOnTheStoneAndNowhereJump()
        {
            Assert.AreEqual(0, land.Kerb(i + .5, j + .5), "without the scene everything is as on the page"); land.Scree = Box(); Assert.AreEqual(1, land.Scree.Count); Assert.AreEqual(.4, land.Kerb(i + .5, j + .5), .03); Assert.AreEqual(0, land.Kerb(i + 1.7, j + .5)); Assert.AreEqual(land.StandY(i + .5, j + .5) + land.Kerb(i + .5, j + .5), land.Tread(i + .5, j + .5), 1e-12);
            double was = 0, most = 0; for (double x = i - .6; x < i + 1.6; x += .005) { double y = land.Kerb(x, j + .5); most = Math.Max(most, Math.Abs(y - was)); was = y; } Assert.Less(most, .06, "a step, no jump"); land.Scree = Box(3); Assert.LessOrEqual(land.Kerb(i + .5, j + .5), Scree.MOST, "nobody is lifted onto a crag");
        }

        [Test]
        public void TheStonesOfTheMapAndOfTheGardenAreChangedOneByOne()
        {
            var s = land.Scree = Box(); s.Lay(1, new List<Scree.Stone>()); Assert.AreEqual(1, s.Count); s.Lay(0, new List<Scree.Stone>()); Assert.AreEqual(0, s.Count); Assert.AreEqual(0, land.Kerb(i + .5, j + .5)); Assert.IsTrue(s.Knows("boulder")); Assert.IsFalse(s.Knows("bench"));
        }

        // step U1108: three blocks like boxes, each its own piece: one in the middle, two beside it
        static void Heap(Scree s, string kind)
        {
            var pos = new List<float>(); var tri = new List<int>(); foreach (var (x, z, h) in new[] { (0f, 0f, .3f), (.42f, .1f, .16f), (-.3f, -.36f, .14f) })
            {
                int from = pos.Count / 3; for (int k = 0; k < 8; k++) { pos.Add(x + (k % 2 * 2 - 1) * h); pos.Add(k / 4 * h * 1.6f); pos.Add(z + (k / 2 % 2 * 2 - 1) * h); }
                foreach (int k in new[] { 0, 1, 2, 1, 3, 2, 4, 6, 5, 5, 6, 7, 0, 4, 1, 1, 4, 5, 2, 3, 6, 3, 7, 6, 0, 2, 4, 2, 6, 4, 1, 5, 3, 3, 5, 7 }) tri.Add(from + k);
            }
            s.Add(kind, pos.ToArray(), tri.ToArray());
        }

        [Test]
        public void AHeapHasTheGroundUnderEachOfItsStones()
        {
            var s = new Scree(land); foreach (string kind in new[] { "cragA", "cragB", "cragC", "bluff" }) Heap(s, kind); int all = 0, hung = 0, went = 0;
            foreach (var d in HeadlandPlanting.Sample(land, lands).Where(d => s.Knows(d.Kind)))
            {
                var was = new Scree.Stone { Kind = d.Kind, X = d.X, Y = d.Y, Z = d.Z, Rot = d.Turn, Size = d.Size }; var now = s.Seat(was); all++; if (s.Hangs(was) > Scree.GAP) hung++; else Assert.AreEqual(was, now, "what lies well stays as it is");
                Assert.LessOrEqual(s.Hangs(now), Scree.GAP + 1e-9, $"{d.Kind} at {d.X:0.00}, {d.Z:0.00}"); Assert.LessOrEqual(Math.Sqrt(now.A * now.A + now.B * now.B), Scree.LEANS + 1e-9); double far = Math.Sqrt((now.X - d.X) * (now.X - d.X) + (now.Z - d.Z) * (now.Z - d.Z)); Assert.LessOrEqual(far, Scree.STEP * 2.9); if (far > 0) went++;
                TerraMath.Unwarp(now.X, now.Z, out double u, out double v); int c = land.Idx((int)Math.Floor(u), (int)Math.Floor(v)); Assert.AreEqual(0, land.Bld[c]);
            }
            Assert.Greater(all, 40); Assert.Greater(hung, all / 4, "without that they hung"); Assert.Greater(went, 5);
        }

        [Test]
        public void ABoulderOfTheMapLiesTheSameForAllWhoAsk()
        {
            var s = new Scree(land); foreach (string kind in new[] { "boulder", "graniteBoulder", "snowBoulder" }) Heap(s, kind); int leans = 0; var before = Enumerable.Range(0, land.N).Where(c => land.Obj[c] == Flora.T_BOULDER).ToDictionary(c => c, c => Flora.Place(land, c, 1)); land.Scree = s; Assert.Greater(before.Count, 20);
            foreach (var (c, was) in before)
            {
                var at = Flora.Place(land, c, 1); Assert.AreEqual(at, Flora.Place(land, c, 1)); Assert.AreEqual(at.X, Flora.Place(land, c, .5).X, "while it shrinks away too"); Assert.AreEqual(was.Scale * .5, Flora.Place(land, c, .5).Scale, 1e-9); if (at.A != 0 || at.B != 0) leans++;
                var foot = Flora.Foot(land, c); Assert.AreEqual(at.X, foot.X); Assert.AreEqual(at.Z, foot.Z);
            }
            Assert.Greater(leans, 5); s.Lay(0, before.Keys.Select(c => Flora.Place(land, c, 1)).Select(p => new Scree.Stone { Kind = "boulder", X = p.X, Y = p.Y, Z = p.Z, Rot = p.Rot, Size = p.Scale, A = p.A, B = p.B })); Assert.AreEqual(before.Count, s.Count);
        }

        [Test]
        public void AWayRoundAStoneMayBeLongerThanRoundABush()
        {
            var ways = new Wayfinder(land, lands); int c = land.Idx(i, j); Assert.AreEqual(0, ways.Toll(c)); land.Obj[c] = Flora.T_BOULDER; Assert.AreEqual(Wayfinder.AROUND, ways.Toll(c), "as before without the scene"); land.Scree = Box();
            Assert.AreEqual(Wayfinder.STONE, ways.Toll(c)); land.Obj[c] = Flora.T_BUSH; Assert.AreEqual(Wayfinder.AROUND, ways.Toll(c)); land.Obj[c] = 0; ways.Solid[c] = true; Assert.AreEqual(Wayfinder.STONE, ways.Toll(c));
        }

        [Test]
        public void TheScenesKnowTheGardenBeforeItIsDrawn()
        {
            var cells = HeadlandPlanting.Cells(land, lands); int n = 0; foreach (var d in HeadlandPlanting.Sample(land, lands)) { TerraMath.Unwarp(d.X, d.Z, out double x, out double z); Assert.IsTrue(cells[land.Idx((int)Math.Floor(x), (int)Math.Floor(z))], d.Kind); n++; } Assert.Greater(n, 50);
            int c = Array.IndexOf(cells, true); Assert.IsFalse(land.Thorny(c)); land.Garden = cells; Assert.IsTrue(land.Thorny(c)); Assert.IsTrue(land.Planted(c)); Assert.IsFalse(land.Thorny(Array.IndexOf(cells, false)));
        }
    }
}
