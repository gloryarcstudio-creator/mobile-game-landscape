using System;
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U863: what makes the game start sooner must not change what is seen.
    public class StartTests
    {
        static byte[] Models() => Resources.Load<TextAsset>("TerraMir/meshes").bytes;

        [Test]
        public void TheModelsAreWhole()
        {
            var set = MeshSet.Read(Models()); Assert.Greater(set.meshes.Length, 90); var names = new HashSet<string>();
            foreach (var d in set.meshes)
            {
                Assert.IsTrue(names.Add(d.name), d.name + " stands there twice"); Assert.Greater(d.n, 0, d.name);
                Assert.AreEqual(d.n * 3, d.pos.Length, d.name); Assert.AreEqual(d.n * 3, d.nor.Length, d.name); if (d.col.Length > 0) Assert.AreEqual(d.n * 3, d.col.Length, d.name);
                foreach (float x in d.pos) Assert.Less(Math.Abs(x), 100, d.name);
                foreach (float x in d.nor) Assert.Less(Math.Abs(x), 1.01, d.name);
            }
            foreach (var n in new[] { "bld_house_v0", "scaffold", "wm_cap" }) Assert.IsTrue(names.Contains(n), n);
            Assert.Greater(MeshSet.Read(Resources.Load<TextAsset>("TerraMir/groves454").bytes).meshes.Length, 3);
        }

        [Test]
        public void AFileCutShortIsNotTakenForModels()
        {
            var whole = Models(); var half = new byte[whole.Length / 2]; Array.Copy(whole, half, half.Length);
            Assert.Catch(() => MeshSet.Read(half)); Assert.Catch(() => MeshSet.Read(new byte[] { (byte)'{', (byte)'"', 1, 2, 3, 4, 5, 6 }));
        }

        [Test]
        public void ManyHandsMakeTheSameLand()
        {
            LandSurface Of() => new LandSurface(LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text)));
            var all = Of(); all.RebuildAll();
            var strip = Of(); for (int j = 0; j < strip.Land.H; j++) strip.Rebuild(0, strip.Land.W - 1, j, j);
            CollectionAssert.AreEqual(strip.Hgt, all.Hgt); CollectionAssert.AreEqual(strip.Layer, all.Layer); CollectionAssert.AreEqual(strip.Nor, all.Nor);
            CollectionAssert.AreEqual(strip.Col, all.Col); CollectionAssert.AreEqual(strip.Paving, all.Paving); CollectionAssert.AreEqual(strip.Mark, all.Mark);
        }

        // step U864: the game has pictures of grass, sand and stone for its ground and asks for no colours
        [Test]
        public void AGroundWithoutColoursIsTheSameGround()
        {
            LandSurface Of(bool coloured) => new LandSurface(LandShape.FromWorld(JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world-u455").text)), coloured);
            LandSurface with = Of(true), without = Of(false); Assert.IsNull(without.Col);
            foreach (var g in new[] { with, without }) { g.SelOK[g.Land.Idx(20, 20)] = 1; g.SelBad[g.Land.Idx(24, 20)] = 1; g.Flash[g.Land.Idx(28, 20)] = 1; g.RebuildAll(); }
            CollectionAssert.AreEqual(with.Hgt, without.Hgt); CollectionAssert.AreEqual(with.Nor, without.Nor); CollectionAssert.AreEqual(with.Paving, without.Paving); CollectionAssert.AreEqual(with.Mark, without.Mark);
            Assert.Greater(with.Mark[(20 * LandSurface.S + 3) * with.NX * 3 + (20 * LandSurface.S + 3) * 3], .1f);
        }

        [Test]
        public void PackedNumbersFallApart()
        {
            // the edges of a model, two corners in one number
            var seen = new HashSet<int>(); int n = 0; for (long a = 0; a < 200; a++) for (long b = 0; b < 200; b++) { n++; seen.Add(TerraMath.Apart(a << 32 | b).GetHashCode() & 0xffff); }
            Assert.Greater(seen.Count, 25000, "of " + n);
        }
    }
}
