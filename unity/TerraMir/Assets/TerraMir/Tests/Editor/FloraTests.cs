// Checks the trees, bushes and boulders (step U5) against the prototype: the exported meshes are whole,
// a new game has the same number of each kind, and the first ones stand exactly where placeInst() put them.
using System;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class FloraTests
    {
        static WorldData World() => JsonUtility.FromJson<WorldData>(Resources.Load<TextAsset>("TerraMir/world").text);

        static MeshSet Meshes()
        {
            var json = Resources.Load<TextAsset>("TerraMir/meshes");
            Assert.IsNotNull(json, "Resources/TerraMir/meshes.json is missing");
            return JsonUtility.FromJson<MeshSet>(json.text);
        }

        [Test]
        public void MeshesAreWhole()
        {
            var set = Meshes();
            foreach (var k in Flora.Kinds)
            {
                var d = Array.Find(set.meshes, m => m.name == k);
                Assert.IsNotNull(d, "mesh " + k);
                Assert.Greater(d.n, 100, k);
                Assert.AreEqual(d.n * 3, d.pos.Length, k + " positions");
                Assert.AreEqual(d.n * 3, d.nor.Length, k + " normals");
                Assert.AreEqual(d.n * 3, d.col.Length, k + " colours");
                Assert.AreEqual(0, d.idx.Length % 3, k + " triangles");
                foreach (int i in d.idx) Assert.That(i, Is.InRange(0, d.n - 1), k + " index");
            }
        }

        [Test]
        public void NewGameHasThePrototypesTreesAndStones()
        {
            var w = World();
            var land = LandShape.FromWorld(w);
            var lands = Lands.FromWorld(w, land);
            var all = Flora.Build(land, lands);
            var set = Meshes();
            int trees = 0;
            foreach (var k in Flora.Kinds)
            {
                var d = Array.Find(set.meshes, m => m.name == k);
                Assert.AreEqual(d.count, all[k].Count, "how many " + k);
                if (k != "blossom" && k != "boulder" && k != "bush") trees += all[k].Count;
            }
            Assert.AreEqual(411, trees, "trees outside the closed far lands");
            Assert.AreEqual(86, all["boulder"].Count);
        }

        [Test]
        public void PlacementMatchesPrototype()
        {
            var w = World();
            var land = LandShape.FromWorld(w);
            var lands = Lands.FromWorld(w, land);
            var all = Flora.Build(land, lands);
            int checkedN = 0;
            foreach (var d in Meshes().meshes)
            {
                if (!all.TryGetValue(d.name, out var list)) continue;   // the residents' meshes are not flora
                for (int q = 0; q * 16 + 15 < d.first.Length; q++)
                {
                    var p = list[q]; int o = q * 16;
                    string at = $"{d.name} #{q} (cell {p.Cell})";
                    Assert.AreEqual(d.first[o + 12], p.X, 2e-4, at + " x");
                    Assert.AreEqual(d.first[o + 13], p.Y, 2e-4, at + " y");
                    Assert.AreEqual(d.first[o + 14], p.Z, 2e-4, at + " z");
                    Assert.AreEqual(d.first[o + 5], p.Scale, 2e-4, at + " scale");
                    Assert.AreEqual(d.first[o + 0], Math.Cos(p.Rot) * p.Scale, 2e-4, at + " turn (cos)");
                    Assert.AreEqual(d.first[o + 8], Math.Sin(p.Rot) * p.Scale, 2e-4, at + " turn (sin)");
                    checkedN++;
                }
            }
            Assert.Greater(checkedN, 80);
        }

        [Test]
        public void TreeKindsFollowTheRegions()
        {
            // a third of the meadow trees are birches, a third of the rock trees firs; elsewhere the region's own tree
            var land = LandShape.FromWorld(World());
            int birch = 0, meadow = 0;
            for (int c = 0; c < land.N; c++)
            {
                if (land.Obj[c] != Flora.T_TREE) continue;
                string z = Flora.TreeZone(c, land.W);
                Assert.Contains(z, Flora.Kinds);
                if (LandSurface.BayRegion(c % land.W, c / land.W) == "meadow") { meadow++; if (z == "birch") birch++; }
            }
            Assert.That(birch, Is.InRange(meadow / 5, meadow / 2));
        }
    }
}
