using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U741: the plants on the farm's field stand where the page's bars were
    public class CropsTests
    {
        [Serializable] class One { public string name; public int n; public float[] pos, col; }
        [Serializable] class Set { public One[] meshes; }
        static One Farm(string name) => JsonUtility.FromJson<Set>(Resources.Load<TextAsset>("TerraMir/meshes").text).meshes.First(m => m.name == name);

        [Test]
        public void TheBarsAreFoundInBothFarms()
        {
            foreach (var name in new[] { "bld_farm", "bld_farm2" })
            {
                Assert.IsTrue(Crops.Is(name)); var m = Farm(name); var rows = new List<Crops.Row>(); var rest = new List<int>(); Crops.Bars(m.pos, m.col, rows, rest);
                Assert.AreEqual(5, rows.Count); CollectionAssert.AreEqual(new[] { false, true, false, true, false }, rows.Select(r => r.Gold)); Assert.AreEqual(m.n - 5 * Rounding.CORNERS, rest.Count); Assert.IsTrue(rows.All(r => Math.Abs(r.Y - .08) < .001 && Math.Abs(r.Long - 1.5) < .001), "on top of the bed");
            }
            Assert.IsFalse(Crops.Is("bld_market"));
        }

        [Test]
        public void ThePlantsStandOnTheirRidges()
        {
            var m = Farm("bld_farm"); var rows = new List<Crops.Row>(); Crops.Bars(m.pos, m.col, rows, new List<int>()); var f = new Crops(); f.Sow(rows); int n = f.Sway.Count;
            Assert.AreEqual(n * 3, f.Pos.Count); Assert.AreEqual(n * 3, f.Nor.Count); Assert.AreEqual(n * 3, f.Col.Count); Assert.Less(n, 16000); Assert.Less(f.Tri.Count / 3, 7000, "a few farms stand in the view"); Assert.IsTrue(f.Tri.All(k => k >= 0 && k < n)); Assert.IsFalse(f.Pos.Concat(f.Nor).Concat(f.Col).Any(x => double.IsNaN(x)));
            for (int k = 0; k < n; k++)
            {
                double x = f.Pos[k * 3], y = f.Pos[k * 3 + 1], z = f.Pos[k * 3 + 2]; Assert.IsTrue(Math.Abs(x) < .9 && Math.Abs(z) < .9 && y > .06 && y < .45, $"{x} {y} {z}"); Assert.AreEqual(1, f.Nor[k * 3] * f.Nor[k * 3] + f.Nor[k * 3 + 1] * f.Nor[k * 3 + 1] + f.Nor[k * 3 + 2] * f.Nor[k * 3 + 2], 1e-6);
                Assert.IsTrue(f.Sway[k] >= 0 && f.Sway[k] <= 1); if (y < .1) Assert.Less(f.Sway[k], .3, "the wind does not move the feet");
            }
            Assert.IsTrue(f.Sway.Any(s => s > .9), "the ears of the wheat go with the wind");
        }
    }
}
