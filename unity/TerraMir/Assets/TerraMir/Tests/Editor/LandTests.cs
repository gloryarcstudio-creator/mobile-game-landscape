// Checks that the C# port computes the ground exactly like the HTML5 prototype.
// Window > General > Test Runner > EditMode > Run All.
using System;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class LandTests
    {
        static WorldData World()
        {
            var json = Resources.Load<TextAsset>("TerraMir/world");
            Assert.IsNotNull(json, "Resources/TerraMir/world.json is missing");
            return JsonUtility.FromJson<WorldData>(json.text);
        }

        [Test]
        public void WorldLoads()
        {
            var w = World();
            Assert.AreEqual(70, w.w);
            Assert.AreEqual(130, w.h);
            Assert.AreEqual(w.w * w.h, w.heights.Length);
            Assert.AreEqual(w.w * w.h, w.rock.Length);
            Assert.Greater(w.golden.Length, 3000);
            Assert.AreEqual(0, w.puffs.Length % 7, "puffs come in sevens");
            Assert.Greater(w.puffs.Length / 7, 1000);
            Assert.AreEqual(18, w.landC.Length);
        }

        [Test]
        public void SampleYMatchesPrototype()
        {
            var w = World();
            var land = LandShape.FromWorld(w);
            int bad = 0; double worst = 0; string first = null;
            for (int k = 0; k + 2 < w.golden.Length; k += 3)
            {
                double y = land.SampleY(w.golden[k], w.golden[k + 1]);
                double e = Math.Abs(y - w.golden[k + 2]);
                if (e > worst) worst = e;
                if (e > 1e-5) { bad++; if (first == null) first = $"x={w.golden[k]} z={w.golden[k + 1]}: C# {y}, prototype {w.golden[k + 2]}"; }
            }
            Assert.AreEqual(0, bad, $"{bad} points differ, worst {worst}; first: {first}");
        }

        [Test]
        public void SurfaceIsSane()
        {
            var land = LandShape.FromWorld(World());
            var s = new LandSurface(land);
            s.RebuildAll();
            for (int v = 0; v < s.NV; v += 97)
            {
                double n = Math.Sqrt(s.Nor[v * 3] * s.Nor[v * 3] + s.Nor[v * 3 + 1] * s.Nor[v * 3 + 1] + s.Nor[v * 3 + 2] * s.Nor[v * 3 + 2]);
                Assert.AreEqual(1, n, 1e-4, "normal length at vertex " + v);
                for (int k = 0; k < 3; k++) Assert.That(s.Col[v * 3 + k], Is.InRange(0f, 1f), "colour at vertex " + v);
            }
        }

        [Test]
        public void GroundColoursMatchPrototype()
        {
            var w = World();
            Assert.IsNotNull(w.goldenCol); Assert.AreEqual(5000 * 4, w.goldenCol.Length);
            var land = LandShape.FromWorld(w);
            var s = new LandSurface(land);
            s.RebuildAll();
            int bad = 0; double worst = 0; string first = null;
            for (int k = 0; k + 3 < w.goldenCol.Length; k += 4)
            {
                int v = (int)w.goldenCol[k];
                double e = 0;
                for (int q = 0; q < 3; q++) e = Math.Max(e, Math.Abs(s.Col[v * 3 + q] - w.goldenCol[k + 1 + q]));
                if (e > worst) worst = e;
                if (e > 2e-4)
                {
                    bad++;
                    if (first == null) first = $"vertex {v} (x={(double)(v % s.NX) / LandSurface.S:0.###}, z={(double)(v / s.NX) / LandSurface.S:0.###}): C# {s.Col[v * 3]:0.#####} {s.Col[v * 3 + 1]:0.#####} {s.Col[v * 3 + 2]:0.#####}, prototype {w.goldenCol[k + 1]} {w.goldenCol[k + 2]} {w.goldenCol[k + 3]}";
                }
            }
            Assert.AreEqual(0, bad, $"{bad} of 5000 vertex colours differ, worst {worst:0.######}; first: {first}");
        }

        [Test]
        public void BayRegionsSitWhereThePrototypePutsThem()
        {
            // bayPlaces: Седые скалы, Рыбачий мыс, Южная чаща, Белое нагорье; the home bay and the far south stay meadow
            Assert.AreEqual("rock", LandSurface.BayRegion(8, 8));
            Assert.AreEqual("sand", LandSurface.BayRegion(26, 17));
            Assert.AreEqual("jungle", LandSurface.BayRegion(21, 34));
            Assert.AreEqual("snow", LandSurface.BayRegion(61, 11));
            Assert.AreEqual("meadow", LandSurface.BayRegion(14, 14));
            Assert.AreEqual("meadow", LandSurface.BayRegion(30, 112));
            var land = LandShape.FromWorld(World());
            int caches = 0; foreach (var b in land.Secret) caches += b;
            Assert.AreEqual(16, caches, "buried caches in a new game");
        }

        [Test]
        public void RaisedCellEasesToNewHeight()
        {
            var land = LandShape.FromWorld(World());
            var s = new LandSurface(land);
            s.RebuildAll();
            int c = land.Idx(20, 15), lvl = land.Heights[c];
            land.SetLevel(c, lvl + 1);
            s.Activate(c);
            for (int k = 0; k < 120 && s.Moving; k++) s.Step(1 / 60.0);
            Assert.IsFalse(s.Moving);
            Assert.AreEqual((float)LandShape.LevelY(lvl + 1), land.CurY[c], 1e-6f);
        }
    }
}
