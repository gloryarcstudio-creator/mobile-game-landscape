using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U770: whatever sits on a tree sits on the crown that is drawn
    public class CanopyTests
    {
        LandShape land; int tree;

        [SetUp]
        public void SetUp()
        {
            land = LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text)); tree = Enumerable.Range(0, land.N).First(c => land.Obj[c] == Flora.T_TREE && Flora.TreeZone(c, land.W, land.ArtRevision) == "meadow");
        }
        static double Size(LandShape land, int c) => .85 + TerraMath.Hash(c % land.W + 13, c / land.W + 29) * .4;

        // a crown like a box: .6 to 1.6 high, .5 to each side, and a step .4 higher over its +x half
        static Canopy Box(LandShape land)
        {
            var pos = new List<float>(); var tri = new List<int>();
            void Plate(float x0, float x1, float z0, float z1, float y) { int k = pos.Count / 3; pos.AddRange(new[] { x0, y, z0, x1, y, z0, x1, y, z1, x0, y, z1 }); tri.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 }); }
            Plate(-.5f, .5f, -.5f, .5f, .6f); Plate(-.5f, 0, -.5f, .5f, 1.6f); Plate(0, .5f, -.5f, .5f, 2); var r = new Canopy(land); r.Add("meadow", pos, tri); return r;
        }

        [Test]
        public void WithoutTheDrawnCrownsATreeIsAsHighAsThePages()
        {
            Assert.AreEqual(land.CurY[tree] + 1.31 * 1.1, land.Treetop(tree, 1.1), 1e-12); Assert.AreEqual(7, land.Perch(tree, 1, 3, 4, .1, 7)); Assert.IsFalse(land.Needles(tree));
            land.Canopy = new Canopy(land); Assert.AreEqual(land.CurY[tree] + 1.31 * 1.1, land.Treetop(tree, 1.1), 1e-12, "a kind of tree it does not know"); Assert.AreEqual(7, land.Perch(tree, 1, 3, 4, .1, 7));
        }

        [Test]
        public void APerchIsOnTheLeavesAsTheTreeIsTurned()
        {
            land.Canopy = Box(land); double sc = Size(land, tree); var p = Flora.Place(land, tree, 1); double cos = Math.Cos(p.Rot), sin = Math.Sin(p.Rot);
            double At(double x, double z) => land.Canopy.Over(tree, sc, p.X + (x * cos + z * sin) * sc, p.Z + (-x * sin + z * cos) * sc);       // three.js: a turn about y
            Assert.AreEqual(p.Y + 2 * sc, At(.3, .1), 1e-6); Assert.AreEqual(p.Y + 1.6 * sc, At(-.3, .1), 1e-6); Assert.AreEqual(p.Y + 2 * sc, At(.3, -.4), 1e-6); Assert.IsTrue(double.IsNaN(At(.8, 0))); Assert.IsTrue(double.IsNaN(At(0, 3)));
            double wx = p.X + .3 * cos * sc, wz = p.Z - .3 * sin * sc; Assert.AreEqual(p.Y + 2 * sc + .1, land.Perch(tree, sc, wx, wz, .1, 0), 1e-6); Assert.AreEqual(p.Y + .6 * sc, land.Canopy.Under(tree, sc, wx, wz), 1e-6);
            Assert.That(land.Treetop(tree, sc), Is.InRange(p.Y + 1.55 * sc, p.Y + 2.01 * sc));
        }

        [Test]
        public void ANestHangsUnderTheRimAndAFlowerIsOnTheSkin()
        {
            land.Canopy = Box(land); double sc = Size(land, tree); var p = Flora.Place(land, tree, 1);
            for (int k = 0; k < 24; k++)
            {
                double a = k * Math.PI / 12; var r = land.Canopy.Rim(tree, sc, a, .9); Assert.IsNotNull(r); double far = Math.Sqrt((r[0] - p.X) * (r[0] - p.X) + (r[2] - p.Z) * (r[2] - p.Z)) / sc; Assert.That(far, Is.InRange(.42, .70), "at " + k); Assert.AreEqual(p.Y + .6 * sc, r[1], 1e-6); Assert.AreEqual(Math.Cos(a) * far * sc, r[0] - p.X, 1e-6);
                foreach (double up in new[] { 0, .5, 2 }) { var s = land.Canopy.Skin(tree, sc, Math.Cos(a), up, Math.Sin(a)); double over = land.Canopy.Over(tree, sc, s[0], s[2]); Assert.IsFalse(double.IsNaN(over)); Assert.That(s[1], Is.InRange(p.Y + 1 * sc, over + 1e-6)); if (up == 2) Assert.Less(over - s[1], .06); }
            }
        }

        // step U1167: the howlers sat inside the crown of the tree beside theirs, and nobody saw them
        [Test]
        public void NobodySitsInTheLeavesOfTheTreeBesideHis()
        {
            land.Canopy = Box(land); int over = 0, seen = 0; foreach (int c in Enumerable.Range(0, land.N).Where(q => land.Obj[q] == Flora.T_TREE && land.Canopy.Knows(Flora.TreeZone(q, land.W, land.ArtRevision))))
            {
                double sc = Size(land, c); var p = Flora.Place(land, c, 1); for (int k = 0; k < 6; k++)
                {
                    double x = p.X + Math.Cos(k * 1.047) * .35 * sc, z = p.Z + Math.Sin(k * 1.047) * .35 * sc, own = land.Canopy.Over(c, sc, x, z), y = land.Perch(c, sc, x, z, .01, 0); if (double.IsNaN(own)) continue; seen++; if (y > own + .02) over++;
                    foreach (int n in new[] { c - 1, c + 1, c - land.W, c + land.W, c - land.W - 1, c - land.W + 1, c + land.W - 1, c + land.W + 1 }) if (n >= 0 && n < land.N && Math.Abs(n % land.W - c % land.W) < 2 && land.Obj[n] == Flora.T_TREE) { double h = land.Canopy.Over(n, Size(land, n), x, z); if (!double.IsNaN(h)) Assert.GreaterOrEqual(y, h + .01 - 1e-9, "tree " + c + " in the leaves of " + n); }
                }
                Assert.GreaterOrEqual(land.Treetop(c, sc), land.Canopy.Top(c, sc) - .02 * sc - 1e-9);
            }
            Assert.Greater(seen, 100); Assert.Greater(over, 5, "in a wood the crowns do overlap");
        }

        [Test]
        public void TreesOfOtherLooksAndYoungOnesHaveTheirOwnHeight()
        {
            land.Canopy = Box(land); double sc = Size(land, tree); var p = Flora.Place(land, tree, 1); var pos = new List<float> { -1, 3, -1, 1, 3, -1, 1, 3, 1, -1, 3, 1 }; land.Canopy.Add("meadow7", pos, new[] { 0, 1, 2, 0, 2, 3 });
            land.Canopy.Named = (c, kind) => c == tree && kind == "meadow" ? "meadow7" : null; Assert.AreEqual(p.Y + 3 * sc, land.Canopy.Over(tree, sc, p.X, p.Z), 1e-6); land.Canopy.Named = (c, kind) => "unheard of"; Assert.Less(land.Canopy.Over(tree, sc, p.X, p.Z), p.Y + 2.1 * sc);
            land.Canopy.Named = null; int near = tree + 1; double old = land.Canopy.Highest(near, p.X, p.Z, -9); Assert.Greater(old, p.Y + 1.5 * sc); land.Canopy.Grown = c => .5; Assert.Less(land.Canopy.Highest(near, p.X, p.Z, -9), p.Y + 1.1 * sc);
        }

        [Test]
        public void ATailLiesOnTheLeaves()
        {
            land.Canopy = new Canopy(land) { Grown = c => .01 }; land.Canopy.Add("meadow", new List<float> { -.6f, 1.5f, -.6f, .6f, 1.5f, -.6f, .6f, 1.5f, .6f, -.6f, 1.5f, .6f }, new[] { 0, 1, 2, 0, 2, 3 }); double sc = Size(land, tree); var p = Flora.Place(land, tree, 1); double y = p.Y + 1.5 * sc + .10;
            for (int k = 0; k < 8; k++) { double a = land.Canopy.Laid(tree, sc, p.X, y, p.Z, Math.Cos(k * .785), Math.Sin(k * .785), .3); Assert.That(a, Is.InRange(1.2, 1.4), "out over the crown, not down through it"); Assert.That(y - .3 * Math.Cos(a), Is.InRange(y - .10, y - .05), "its end is on the leaves"); }
            Assert.AreEqual(.35, land.Canopy.Laid(tree, sc, p.X, y, p.Z, 1, 0, 4), 1e-12, "beyond the crown it hangs");
        }

        [Test]
        public void GlorysTreesAreHigherThanThePages()
        {
            land.Canopy = new Canopy(land) { Grown = c => .01 }; foreach (var m in MeshSet.Read(Resources.Load<TextAsset>("TerraMir/groves454").bytes).meshes) if (new[] { "meadow", "birch", "jungle", "blossom" }.Contains(m.name)) land.Canopy.Add(m.name, m.pos, m.idx);
            Assert.IsTrue(land.Canopy.Knows("birch")); foreach (int c in Enumerable.Range(0, land.N).Where(q => land.Obj[q] == Flora.T_TREE).Take(400))
            {
                string kind = Flora.TreeZone(c, land.W, land.ArtRevision); double sc = Size(land, c), y = (land.Treetop(c, sc) - Flora.Place(land, c, 1).Y) / sc; if (land.Canopy.Knows(kind)) Assert.That(y, Is.InRange(1.45, 2.1), kind); Assert.AreEqual(kind == "fir" || kind == "rock" || kind == "snow", land.Needles(c));
            }
        }

        [Test]
        public void TheGoldenTreesBunchIsAsWideAsThePages()
        {
            var m = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes).First(b => b.Type == Blooms.IPE); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Blooms.Is(Blooms.IPE)); Assert.IsTrue(Blooms.Shape(Blooms.IPE, pos, nor, col, tri));
            Assert.Less(tri.Count / 3, 260, "two hundred and fifty of them are in bloom at once"); Assert.IsTrue(tri.All(k => k >= 0 && k < pos.Count / 3)); Assert.AreEqual(pos.Count, nor.Count); Assert.AreEqual(pos.Count, col.Count); Assert.IsTrue(col.All(c => c >= 0 && c <= 1)); Assert.IsFalse(pos.Concat(nor).Any(double.IsNaN));
            for (int i = 0; i < 3; i++) { double wide = Enumerable.Range(0, pos.Count / 3).Max(k => pos[k * 3 + i]) - Enumerable.Range(0, pos.Count / 3).Min(k => pos[k * 3 + i]), was = Enumerable.Range(0, m.N).Max(k => m.Pos[k * 3 + i]) - Enumerable.Range(0, m.N).Min(k => m.Pos[k * 3 + i]); Assert.That(wide / was, Is.InRange(.8, 1.6), "axis " + i); }
        }
    }
}
