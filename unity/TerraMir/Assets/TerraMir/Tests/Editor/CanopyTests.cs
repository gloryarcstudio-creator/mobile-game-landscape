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
        [Serializable] class S { public MeshData[] meshes = null; }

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

        [Test]
        public void GlorysTreesAreHigherThanThePages()
        {
            land.Canopy = new Canopy(land); foreach (var m in JsonUtility.FromJson<S>(Resources.Load<TextAsset>("TerraMir/groves454").text).meshes) if (new[] { "meadow", "birch", "jungle", "blossom" }.Contains(m.name)) land.Canopy.Add(m.name, m.pos, m.idx);
            Assert.IsTrue(land.Canopy.Knows("birch")); foreach (int c in Enumerable.Range(0, land.N).Where(q => land.Obj[q] == Flora.T_TREE).Take(400))
            {
                string kind = Flora.TreeZone(c, land.W, land.ArtRevision); double sc = Size(land, c), y = (land.Treetop(c, sc) - Flora.Place(land, c, 1).Y) / sc; if (land.Canopy.Knows(kind)) Assert.That(y, Is.InRange(1.45, 2.1), kind); Assert.AreEqual(kind == "fir" || kind == "rock" || kind == "snow", land.Needles(c));
            }
        }

        [Test]
        public void TheGoldenTreesBunchIsAsWideAsThePages()
        {
            var m = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/critters").bytes).First(b => b.Type == Blooms.IPE); var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Blooms.Is(Blooms.IPE)); Assert.IsTrue(Blooms.Shape(Blooms.IPE, pos, nor, col, tri));
            Assert.Less(tri.Count / 3, 260, "two hundred and fifty of them are in bloom at once"); Assert.IsTrue(tri.All(k => k >= 0 && k < pos.Count / 3)); Assert.AreEqual(pos.Count, nor.Count); Assert.AreEqual(pos.Count, col.Count); Assert.IsTrue(col.All(c => c >= 0 && c <= 1)); Assert.IsFalse(pos.Concat(nor).Any(double.IsNaN));
            for (int i = 0; i < 3; i++) { double wide = Enumerable.Range(0, pos.Count / 3).Max(k => pos[k * 3 + i]) - Enumerable.Range(0, pos.Count / 3).Min(k => pos[k * 3 + i]), was = Enumerable.Range(0, m.N).Max(k => m.Pos[k * 3 + i]) - Enumerable.Range(0, m.N).Min(k => m.Pos[k * 3 + i]); Assert.That(wide / was, Is.InRange(.8, 1.6), "axis " + i); }
        }
    }
}
