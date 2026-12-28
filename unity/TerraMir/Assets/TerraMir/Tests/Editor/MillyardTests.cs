using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U994: the sacks and the handcart of the windmill (Core/Millyard); the fort's gatehouse and the banners on its great tower (Core/Gatehouse)
    public class MillyardTests
    {
        sealed class Shape { public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public int Count => P.Count / 3; public int Gone; }
        static Shape Of(string type)
        {
            float[] p, c; var mesh = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/restored").bytes).FirstOrDefault(m => m.Type == type); if (mesh != null) { p = mesh.Pos; c = mesh.Col; } else { var m = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes.First(q => q.name == type); p = m.pos; c = m.col; }
            var s = new Shape(); Assert.IsTrue(Fittings.Strip(type, p, c, s.Rest, s.P, s.N, s.C, s.T)); s.Gone = p.Length / 9 - s.Rest.Count / 3; Assert.AreEqual(s.P.Count, s.N.Count); Assert.AreEqual(s.P.Count, s.C.Count); foreach (int k in s.T) Assert.IsTrue(k >= 0 && k < s.Count); foreach (double v in s.P.Concat(s.N).Concat(s.C)) Assert.IsFalse(double.IsNaN(v) || double.IsInfinity(v)); return s;
        }
        static List<double[]> In(Shape s, double x0, double x1, double y0, double y1, double z0, double z1) { var r = new List<double[]>(); for (int k = 0; k < s.Count; k++) { double x = s.P[k * 3], y = s.P[k * 3 + 1], z = s.P[k * 3 + 2]; if (x >= x0 && x <= x1 && y >= y0 && y <= y1 && z >= z0 && z <= z1) r.Add(new[] { x, y, z }); } return r; }

        [Test]
        public void TheYardOfTheMill()
        {
            var s = Of("bld_windmill"); Assert.AreEqual(4 * 80 + 2 * 40 + 5 * 12 + 4 * 32 + 7 * 12, s.Gone, "four balls, two discs, the tray, its two sides, two shafts; step U1052: four belts, the doors, a step, a window, the roof of the store (Core/Hostelry)"); Assert.That(s.Count, Is.InRange(16000, 40000)); Assert.Greater(s.P.Where((v, k) => k % 3 == 1).Min(), -.012, "nothing in the ground");
            var sacks = In(s, .35, .90, -.02, .6, 1.46, 2.0); Assert.Greater(sacks.Count, 600); Assert.That(sacks.Max(p => p[1]), Is.InRange(.36, .46), "one lies on the others");
            // the cart stands on both wheels and its leg, its sacks lie in it
            foreach (double z in new[] { 1.04, 1.46 }) Assert.AreEqual(0, In(s, -1.6, -1.1, -.02, .4, z - .03, z + .03).Min(p => p[1]), .01, "a wheel at " + z); Assert.AreEqual(0, In(s, -.92, -.80, -.02, .4, 1.0, 1.5).Min(p => p[1]), .02, "the leg"); Assert.Greater(In(s, -1.7, -1.0, .40, .62, 1.05, 1.42).Count, 200);
        }

        // whatever lies on the gatehouse stays before its face and leaves the door free
        [Test]
        public void TheGatehouseIsDressed()
        {
            var s = Of("fort"); var g = In(s, -.52, .52, .07, 1.12, 1.80, 2.0).Where(p => Math.Abs(Math.Abs(p[0]) - .315) > .045 || p[1] < .60 || p[1] > .82).ToList();      // without the two lanterns of step U1049
            Assert.Greater(g.Count, 900); Assert.Less(g.Max(p => p[2]), Herds.GATE_FACE + .045); Assert.AreEqual(Herds.GATE_HALF + .016, g.Max(p => p[0]), .010); Assert.AreEqual(-g.Max(p => p[0]), g.Min(p => p[0]), .004, "as wide to the left"); Assert.IsFalse(g.Any(p => Math.Abs(p[0]) < .20 && p[1] < .60), "the door");
        }

        [Test]
        public void TheGreatTowerHasItsBanners()
        {
            var s = Of("fort"); bool Cloth(int k) { double r = s.C[k * 3]; return r > .01 && r < .04 && Math.Abs(s.C[k * 3 + 1] / r - .190 / .026) < .05 && Math.Abs(s.C[k * 3 + 2] / r - .215 / .026) < .05; }      // the teal of the banners
            var b = Enumerable.Range(0, s.Count).Where(Cloth).Select(k => new[] { s.P[k * 3], s.P[k * 3 + 1], s.P[k * 3 + 2] }).Where(p => p[0] > -.86 && p[0] < .36 && p[1] > 1.0 && p[1] < 1.96 && p[2] > Herds.KEEP_FACE - .01 && p[2] < Herds.KEEP_FACE + .10).ToList(); Assert.Greater(b.Count, 250); Assert.IsFalse(b.Any(p => p[0] > -.34 && p[0] < -.16), "the windows between them stay free"); Assert.That(b.Min(p => p[1]), Is.InRange(1.10, 1.25)); Assert.Greater(b.Where(p => p[1] < 1.85).Min(p => p[2]), Herds.KEEP_FACE, "they hang before the wall");
        }
    }
}
