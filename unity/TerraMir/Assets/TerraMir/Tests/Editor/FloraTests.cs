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

        // Step U832: a sapling grows all the time somewhere on the island. That must not count as a change of what stands on the land
        // (everything on it is laid out anew then), and the view changes only the young tree: it has to stand as Build puts it.
        [Test]
        public void ASaplingGrowsWithoutAnythingElseLaidOutAnew()
        {
            var w = World(); var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land);
            var works = new Earthworks(land, lands, new LandSurface(land)); var sites = new Construction(land, lands, works);
            foreach (var b in BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/buildings").bytes)) if (b.I >= 0) sites.AddStart(b.Type, b.I, b.J, b.Ruin);
            var folk = new Folk(land, lands, sites.Hall.I, sites.Hall.J, 7, works.Stock) { Sites = sites }; sites.Folk = folk;
            int c = Array.FindIndex(land.Obj, k => k == Flora.T_TREE), objects = land.ObjVersion, grown = land.GrowVersion; Assert.GreaterOrEqual(c, 0);
            folk.GrowS[c] = .5f; string kind = Flora.TreeZone(c, land.W, land.ArtRevision); int looks = 0;
            for (int q = 0; q < 400; q++)
            {
                float before = folk.GrowS[c]; folk.Update(.05, q * .05); if (folk.GrowS[c] == before) continue;
                looks++; Assert.Greater(land.GrowVersion, grown); grown = land.GrowVersion;
                var stands = Flora.Build(land, lands, null, folk.GrowS)[kind].Find(o => o.Cell == c); var alone = Flora.Sapling(land, c, folk.GrowS[c]);
                Assert.AreEqual(stands.Scale, alone.Scale, 1e-12); Assert.AreEqual(stands.X, alone.X, 1e-12); Assert.AreEqual(stands.Y, alone.Y, 1e-12); Assert.AreEqual(stands.Rot, alone.Rot, 1e-12);
            }
            Assert.That(looks, Is.InRange(15, 20)); Assert.AreEqual(1, folk.GrowS[c]); Assert.AreEqual(objects, land.ObjVersion);
        }

        // what was cleared shrinks where it stood, drawn by itself
        [Test]
        public void WhatWasClearedShrinksWhereItStood()
        {
            var w = World(); var land = LandShape.FromWorld(w); var lands = Lands.FromWorld(w, land);
            foreach (int type in new[] { Flora.T_TREE, Flora.T_BOULDER, Flora.T_BUSH })
            {
                int c = Array.FindIndex(land.Obj, k => k == type); Assert.GreaterOrEqual(c, 0);
                string stood = null; foreach (var kv in Flora.Build(land, lands)) if (kv.Value.Exists(o => o.Cell == c)) stood = kv.Key;
                var before = Flora.Build(land, lands)[stood].Find(o => o.Cell == c);
                string kind = Flora.Falling(land, new Folk.Dying { C = c, Type = type, T = .25 }, out var at);
                Assert.AreEqual(type == Flora.T_BUSH ? "bushEmpty" : stood, kind); Assert.AreEqual(before.X, at.X, 1e-12); Assert.AreEqual(before.Y, at.Y, 1e-12); Assert.AreEqual(before.Z, at.Z, 1e-12);
                Assert.AreEqual(before.Scale * .75, at.Scale, 1e-9);
            }
        }
    }
}
