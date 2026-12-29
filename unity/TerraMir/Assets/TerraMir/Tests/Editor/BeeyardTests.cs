using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    // Step U1054: the apiary (Core/Beeyard) and the houses of the boat station (Core/Boatsheds)
    public class BeeyardTests
    {
        sealed class Shape
        {
            public readonly List<double> P = new List<double>(), N = new List<double>(), C = new List<double>(); public readonly List<int> T = new List<int>(), Rest = new List<int>(); public int Count => P.Count / 3; public double[] At(int k) => new[] { P[k * 3], P[k * 3 + 1], P[k * 3 + 2] }; public IEnumerable<double[]> All => Enumerable.Range(0, Count).Select(At);
            public string Paint(int k) => string.Join(" ", Enumerable.Range(0, 3).Select(i => C[k * 3 + i].ToString("0.00")));
        }
        static Shape yard, boats;
        static Shape Yard { get { if (yard != null) return yard; var b = BuildingMesh.Read(Resources.Load<TextAsset>("TerraMir/restored").bytes).First(q => q.Type == "apiary"); yard = new Shape(); Assert.IsTrue(Fittings.Strip("apiary", b.Pos, b.Col, yard.Rest, yard.P, yard.N, yard.C, yard.T)); return yard; } }
        static Shape Boats { get { if (boats != null) return boats; var b = MeshSet.Read(Resources.Load<TextAsset>("TerraMir/meshes").bytes).meshes.First(q => q.name == "bld_boats"); boats = new Shape(); Assert.IsTrue(Fittings.Strip("bld_boats", b.pos, b.col, boats.Rest, boats.P, boats.N, boats.C, boats.T)); return boats; } }
        static string Told(double[] p) => string.Join(" ", p.Select(v => v.ToString("0.000"))); static bool Within(double[] p, double x0, double x1, double y0, double y1, double z0, double z1) => p[0] > x0 && p[0] < x1 && p[1] > y0 && p[1] < y1 && p[2] > z0 && p[2] < z1;

        [TestCase(true, 25000, 49000)]        // step U1112: with stones along the path
        [TestCase(false, 12000, 30000)]
        public void Shapes(bool bees, int least, int most)
        {
            var s = bees ? Yard : Boats; Assert.That(s.T.Count / 3, Is.InRange(least, most)); Assert.IsFalse(s.P.Concat(s.N).Concat(s.C).Any(double.IsNaN)); Assert.IsTrue(s.C.All(v => v >= 0 && v <= 1)); for (int k = 0; k < s.N.Count; k += 3) Assert.AreEqual(1, Math.Sqrt(s.N[k] * s.N[k] + s.N[k + 1] * s.N[k + 1] + s.N[k + 2] * s.N[k + 2]), .02);
            foreach (var p in s.All) if (Math.Abs(p[0]) > 2.15 || Math.Abs(p[2]) > 2.15 || p[1] < (bees ? -1.5 : -.35)) Assert.Fail(Told(p));
        }

        // Core/Beekeeper walks from the door between the hut and the hives and along both rows (grass is no hindrance), and the bees come home to the board of each hive
        [Test]
        public void TheBeekeeperHasRoom()
        {
            foreach (var p in Yard.All) if (Within(p, -.95, 1.80, .13, .60, -.69, -.52) || Within(p, -.39, -.21, .13, .60, -.62, .38) || Within(p, -.39, 1.80, .13, .60, .22, .38)) Assert.Fail("in the way: " + Told(p));
            foreach (var h in ApiaryBees.HV) { var board = Yard.All.Where(p => Within(p, h[0] - .09, h[0] + .09, .14, .19, h[1] + .20, h[1] + .26)).ToList(); Assert.Greater(board.Count, 4); Assert.AreEqual(.158, board.Max(p => p[1]), .02); }
        }

        // a bee knows its home by the picture on it: no two are the same
        [Test]
        public void EveryHiveHasItsOwnSign()
        {
            var signs = new List<string>(); foreach (var h in ApiaryBees.HV) { var of = Enumerable.Range(0, Yard.Count).Where(k => Yard.N[k * 3 + 2] > .999 && Math.Abs(Yard.P[k * 3] - h[0]) < .14 && Math.Abs(Yard.P[k * 3 + 1] - .32) < .08 && Yard.P[k * 3 + 2] > h[1] + .1538 && Yard.P[k * 3 + 2] < h[1] + .165).ToList(); Assert.Greater(of.Count, 40); signs.Add(of.Count + ": " + string.Join(", ", of.Select(Yard.Paint).Distinct().OrderBy(q => q, StringComparer.Ordinal))); }
            Assert.AreEqual(6, signs.Count); Assert.AreEqual(6, signs.Distinct().Count(), string.Join("\n", signs));
        }

        // looked at from above there is straw over every part of the hut, not the sky or the floor between two courses
        [Test]
        public void TheThatchHasNoHoles()
        {
            var up = new List<double[]>(); var s = Yard; for (int t = 0; t < s.T.Count; t += 3) { double[] a = s.At(s.T[t]), b = s.At(s.T[t + 1]), c = s.At(s.T[t + 2]); if (a[1] < .66 || a[0] > -.2) continue; double area = (b[0] - a[0]) * (c[2] - a[2]) - (b[2] - a[2]) * (c[0] - a[0]); if (area < -1e-12) up.Add(new[] { a[0], a[2], b[0], b[2], c[0], c[2], a[1], b[1], c[1] }); }
            Assert.Greater(up.Count, 2000); for (double x = -1.86; x < -.34; x += .043) for (double z = -1.84; z < -.66; z += .021)
                {
                    bool Over(double[] q) { double One(int i, int j) => (q[j * 2] - q[i * 2]) * (z - q[i * 2 + 1]) - (q[j * 2 + 1] - q[i * 2 + 1]) * (x - q[i * 2]); return One(0, 1) <= 1e-9 && One(1, 2) <= 1e-9 && One(2, 0) <= 1e-9 && Math.Max(q[6], Math.Max(q[7], q[8])) > .65 + .48 * (1 - Math.Abs(z + 1.25) / .624) - .02; } if (!up.Any(Over)) Assert.Fail($"a hole at {x:0.000} {z:0.000}");
                }
        }

        // the woven fence goes all round but for the gate, over which a board with a bee hangs higher than a head
        [Test]
        public void TheFenceIsClosedButForTheGate()
        {
            for (double a = -1.80; a < 1.81; a += .1) foreach (int s in new[] { -1, 1 })
                {
                    bool gate = s > 0 && a > -.99 && a < -.51; int along = Yard.All.Count(p => Math.Abs(p[0] - a) < .075 && Math.Abs(p[2] - s * 1.86) < .05 && p[1] > .06 && p[1] < .30); if (!gate) Assert.Greater(along, 8, "at " + a); Assert.Greater(Yard.All.Count(p => Math.Abs(p[2] - a) < .075 && Math.Abs(p[0] - s * 1.86) < .05 && p[1] > .06 && p[1] < .30), 8, "beside " + a);
                }
            foreach (var p in Yard.All) if (Within(p, -.95, -.55, .13, .51, 1.80, 1.92)) Assert.Fail("in the gate: " + Told(p)); Assert.Greater(Yard.All.Count(p => Within(p, -.85, -.65, .52, .70, 1.83, 1.89)), 100);
        }

        // ---- the boat station: both roofs are laid with tiles, a boat turns in the wind above them
        [Test]
        public void TheRoofsAreLaid()
        {
            var s = Boats; bool Shade(int k, int rgb) { double r = Evening.ToSrgb(s.C[k * 3]) * 255 / (rgb >> 16 & 255), g = Evening.ToSrgb(s.C[k * 3 + 1]) * 255 / (rgb >> 8 & 255), b = Evening.ToSrgb(s.C[k * 3 + 2]) * 255 / (rgb & 255); return Math.Abs(r - g) < .004 && Math.Abs(b - g) < .004 && r > .45 && r < 1.12; }
            var red = Enumerable.Range(0, s.Count).Where(k => Shade(k, 0x5E6E7C)).Select(s.At).Where(p => p[0] < 0 && p[1] > .8).ToList(); Assert.Greater(red.Count, 900); Assert.AreEqual(1.62, red.Max(p => p[1]), .04); Assert.AreEqual(-1.05 - red.Min(p => p[0]), red.Max(p => p[0]) + 1.05, .03);
            var hire = Enumerable.Range(0, s.Count).Where(k => Shade(k, 0x3F7FA6)).Select(s.At).Where(p => p[0] > .6 && p[1] > .6).ToList(); Assert.Greater(hire.Count, 400); Assert.AreEqual(1.12, hire.Max(p => p[1]), .04); Assert.AreEqual(1.93, s.All.Max(p => p[1]), .03, "the vane");
        }

        // a boat can be taken out through the doors: what hangs over them hangs high, the anchor leans beside them on the wall
        [Test]
        public void NothingStandsBeforeTheDoors()
        {
            foreach (var p in Boats.All) if (Within(p, -1.46, -.64, .10, .98, -.34, .20)) Assert.Fail("before the doors: " + Told(p)); var anchor = Boats.All.Where(p => Within(p, -1.83, -1.50, .05, .56, -.40, -.20)).ToList(); Assert.Greater(anchor.Count, 100); Assert.Less(anchor.Min(p => p[1]), .13, "it stands on the ground"); Assert.Greater(anchor.Min(p => p[0]), -1.83);
        }

        [Test]
        public void TheBenchLooksAtTheWater()
        {
            var seat = Boats.All.Where(p => Within(p, -1.52, -.88, .24, .33, .30, .75)).ToList(); Assert.Greater(seat.Count, 60); var back = Boats.All.Where(p => Within(p, -1.52, -.88, .40, .60, .30, .75)).ToList(); Assert.Greater(back.Count, 60); Assert.Less(back.Average(p => p[2]), seat.Average(p => p[2]) - .04);
        }
    }
}
