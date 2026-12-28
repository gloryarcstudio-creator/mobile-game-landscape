using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U794: the hay, the casks, the fire and the flag of the fort
    public class GarrisonTests
    {
        static (List<int> rest, Sculpt made, float[] p, float[] c) Fort(string type = "fort")
        {
            var mesh = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/restored").bytes).FirstOrDefault(m => m.Type == type); float[] p, c;
            if (mesh != null) { p = mesh.Pos; c = mesh.Col; } else { var m = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes.First(q => q.name == type); p = m.pos; c = m.col; }
            var rest = new List<int>(); var made = new Sculpt(new List<double>(), new List<double>(), new List<double>(), new List<int>()); Assert.IsTrue(Fittings.Strip(type, p, c, rest, made.Pos, made.Nor, made.Col, made.Tri)); return (rest, made, p, c);
        }
        static IEnumerable<int> Near(Sculpt m, double x, double z, double r) => Enumerable.Range(0, m.Count).Where(k => Math.Abs(m.Pos[k * 3] - x) < r && Math.Abs(m.Pos[k * 3 + 2] - z) < r);

        [Test]
        public void TheBallAndTheDrumsAreGone()
        {
            var (rest, made, p, c) = Fort(); var gone = Sculpt.Split(p, c).Where(q => !rest.Contains(q.At[0])).ToList(); Assert.AreEqual(6 + 27 + 8 + 1 + 4 + 4 + 4 + 1, gone.Count, "a ball, two casks, the cup and both bands of the flag; since step U1049 the cubes on the walls and on the great tower with its slab, the dark boards of both kinds of windows, the well and the roof of the shed"); Assert.AreEqual(p.Length / 3 - gone.Sum(q => q.At.Count), rest.Count);
            foreach (var q in gone.Where(q => q.Mid(1) < 1 && (q.Faces == 80 || q.Faces == 32))) { var by = Near(made, q.Mid(0), q.Mid(2), .30).Where(k => made.Pos[k * 3 + 1] < 1).ToList(); Assert.Greater(by.Count, 100); Assert.GreaterOrEqual(by.Min(k => made.Pos[k * 3 + 1]), .03, "it stands on the paving"); Assert.Less(by.Max(k => made.Pos[k * 3 + 1]), .65); }
        }

        [Test]
        public void EveryCornerHasItsLight()
        {
            foreach (string type in new[] { "fort", "mill" })
            {
                var m = Fort(type).made; Assert.IsTrue(m.Pos.Concat(m.Nor).Concat(m.Col).All(v => !double.IsNaN(v) && !double.IsInfinity(v)), type); Assert.IsTrue(m.Col.All(v => v >= 0 && v <= 1), type); Assert.IsTrue(m.Tri.All(k => k >= 0 && k < m.Count), type); Assert.Less(m.Tri.Count / 3, type == "fort" ? 35000 : 9000, type);
                for (int k = 0; k < m.Count; k++) Assert.AreEqual(1, Math.Sqrt(m.Nor[k * 3] * m.Nor[k * 3] + m.Nor[k * 3 + 1] * m.Nor[k * 3 + 1] + m.Nor[k * 3 + 2] * m.Nor[k * 3 + 2]), 1e-3, type);
            }
        }

        [Test]
        public void TheFireStandsOnTheGreatTowerAndTheFlagWaves()
        {
            var m = Fort().made; var by = Near(m, Garrison.FIRE[0], Garrison.FIRE[2], .2).Where(k => m.Pos[k * 3 + 1] > 1.8).ToList(); Assert.AreEqual(2.14, by.Min(k => m.Pos[k * 3 + 1]), .03, "on the floor between the battlements"); Assert.Less(Garrison.FIRE[1], by.Max(k => m.Pos[k * 3 + 1])); Assert.IsTrue(by.Any(k => m.Col[k * 3] > .9 && m.Col[k * 3 + 2] < .1), "embers");
            Assert.Greater(Fittings.Sway("fort", .60, 2.82, -.75), .8); Assert.AreEqual(0, Fittings.Sway("fort", .19, 2.82, -.75)); Assert.AreEqual(0, Fittings.Sway("fort", -1.68, 1.6, -1.68));
        }

        [Test]
        public void EveryRoundRoofHasAKnob()
        {
            var m = Fort().made; foreach (int sx in new[] { -1, 1 }) foreach (int sz in new[] { -1, 1 }) { var by = Near(m, sx * 1.68, sz * 1.68, .06).ToList(); Assert.Greater(by.Count, 50); Assert.Less(by.Min(k => m.Pos[k * 3 + 1]), 2.07, "it sits on the point"); Assert.Greater(by.Max(k => m.Pos[k * 3 + 1]), 2.2); }
            var mill = Fort("mill").made; Assert.Greater(Near(mill, 0, 0, .06).Count(), 50); Assert.Less(mill.Pos.Where((v, k) => k % 3 == 1).Min(), 1.79);
        }
    }
}
