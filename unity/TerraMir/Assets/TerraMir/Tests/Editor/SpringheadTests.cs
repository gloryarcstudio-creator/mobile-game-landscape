// The source of the brook, and nuts, eggs and seeds, drawn anew in step U1104 (Core/Springhead).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;
using UnityEngine;

namespace TerraMir.Tests
{
    public class SpringheadTests
    {
        static double[] Bounds(IReadOnlyList<double> p) { var r = new double[6]; for (int i = 0; i < 3; i++) { r[i] = double.MaxValue; r[i + 3] = double.MinValue; for (int k = i; k < p.Count; k += 3) { r[i] = Math.Min(r[i], p[k]); r[i + 3] = Math.Max(r[i + 3], p[k]); } } return r; }
        static double[] Page(string type) { var b = BuildingMesh.Heads(Resources.Load<TextAsset>("TerraMir/critters").bytes).First(x => x.Type == type); var p = new List<double>(); for (int k = 0; k < b.N; k++) { b.World(k, out double x, out double y, out double z); p.Add(x); p.Add(y); p.Add(z); } return Bounds(p); }

        [TestCase("odp_stone", 340)] [TestCase("kpc_nut", 700)] [TestCase("kpc_stone", 100)] [TestCase("cmp_fig", 700)] [TestCase("wtn_egg", 600)] [TestCase("trt_egg", 200)] [TestCase("tcn_berry", 600)] [TestCase("kln_stone", 700)] [TestCase("brd_seed", 400)] [TestCase("ppz_seed", 400)] [TestCase("gr_twig", 500)]
        public void AsLargeAsThePagesAndNotTooHeavy(string type, int most)
        {
            var pos = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Herds.Shape(type, pos, new List<double>(), new List<double>(), tri), type); double[] was = Page(type), now = Bounds(pos); double side = Math.Max(was[3] - was[0], Math.Max(was[4] - was[1], was[5] - was[2]));
            string all = type + " " + string.Join(" ", was.Select(v => Math.Round(v * 1000))) + " | " + string.Join(" ", now.Select(v => Math.Round(v * 1000))); for (int i = 0; i < 6; i++) Assert.AreEqual(was[i], now[i], .24 * side, all); Assert.Less(tri.Count / 3, most, type);
        }

        // moss is greener than it is red: it lies on what looks up and nowhere below
        [Test]
        public void MossGrowsOnTop()
        {
            var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Assert.IsTrue(Herds.Shape("odp_stone", pos, nor, col, tri)); int above = 0, green = 0;
            for (int k = 0; k < pos.Count; k += 3) { bool moss = col[k + 1] > 1.25 * col[k]; if (nor[k + 1] > .85) { above++; if (moss) green++; } if (nor[k + 1] < -.3) Assert.IsFalse(moss); } Assert.Greater(green, above * .7);
        }

        // a brook that begins behind the brow of a hillock and runs down it
        static double Hillock(double x, double z) => 3 - .28 * Math.Max(0, 10.45 - x) - .22 * Math.Max(0, x - 10.45);
        static List<BrookBed.Row> Rows(Func<double, double, double> ground) { var way = new List<double[]>(); for (int k = 0; k < 40; k++) way.Add(new[] { 10.2 + k * .15, 12.0 }); return BrookBed.Rows(way, ground); }
        static Sculpt Fresh() => new Sculpt(new List<double>(), new List<double>(), new List<double>(), new List<int>());

        [Test]
        public void ThePoolLiesLevelBehindItsWall()
        {
            var rows = Rows(Hillock); var spring = new Springhead(rows, Hillock, (x, z) => true); Assert.IsTrue(spring.Shown); List<double> pos = new List<double>(), uv = new List<double>(), more = new List<double>(); var tri = new List<int>(); BrookBed.Water(rows, Hillock, pos, uv, more, tri);
            int brook = pos.Count / 3; var was = new List<double>(pos); spring.Water(pos, uv, more, tri); int brow = 0; for (int k = 1; k < 14; k++) if (rows[k].Y > rows[brow].Y) brow = k; Assert.Greater(brow, 1); for (int k = 0; k < (brow + 1) * BrookBed.ACROSS; k++) Assert.AreEqual(spring.Level, pos[k * 3 + 1], 1e-9, "level up to the brow");
            for (int k = 0; k < brook; k++) { Assert.GreaterOrEqual(pos[k * 3 + 1], was[k * 3 + 1] - 1e-9, "never under the ground"); if (k >= 20 * BrookBed.ACROSS) Assert.AreEqual(was[k * 3 + 1], pos[k * 3 + 1], "further down it runs as it ran"); }
            // the water of the trough comes down all the way and ends in the pool
            Assert.Greater(pos.Count / 3, brook); Assert.AreEqual(pos.Count / 3 * 2, uv.Count); Assert.AreEqual(pos.Count / 3 * 4, more.Count); int middle = BrookBed.ACROSS / 2; for (int k = brook + BrookBed.ACROSS + middle; k < pos.Count / 3; k += BrookBed.ACROSS) Assert.Less(pos[k * 3 + 1], pos[(k - BrookBed.ACROSS) * 3 + 1]);
            int last = pos.Count / 3 - 1 - middle; Assert.AreEqual(spring.Level, pos[last * 3 + 1], .01); Assert.AreEqual(spring.Fall[0], pos[last * 3], .001); Assert.AreEqual(spring.Fall[2], pos[last * 3 + 2], .001);
            foreach (int t in tri) Assert.Less(t, pos.Count / 3); for (int k = 0; k < tri.Count; k += 3) { int a = tri[k] * 3, b = tri[k + 1] * 3, c = tri[k + 2] * 3; if (tri[k] >= brook + 8 * BrookBed.ACROSS) continue; Assert.Greater((pos[b + 2] - pos[a + 2]) * (pos[c] - pos[a]) - (pos[b] - pos[a]) * (pos[c + 2] - pos[a + 2]), 0, "every face looks up"); }
        }

        // from the ground up to over the water there is stone wherever the water stands higher than the ground
        [Test]
        public void TheWallHoldsTheWater()
        {
            var rows = Rows(Hillock); var spring = new Springhead(rows, Hillock, (x, z) => true); var m = Fresh(); spring.Works(m, (x, z) => true); Assert.Less(m.Tri.Count / 3, 13000, "triangles " + m.Tri.Count / 3); Assert.Greater(m.Count, 1000);
            for (int n = 0; n < 3; n++) foreach (int side in new[] { -1, 1 })
            {
                var r = rows[n]; double x = r.X + r.Sx * side * (r.Half + .02), z = r.Z + r.Sz * side * (r.Half + .02), top = 0, low = 9; x += TerraMath.Wdx(x, z); z += TerraMath.Wdz(x, z); for (int k = 0; k < m.Count; k++) if (Math.Abs(m.Pos[k * 3] - x) < .06 && Math.Abs(m.Pos[k * 3 + 2] - z) < .06) { top = Math.Max(top, m.Pos[k * 3 + 1]); low = Math.Min(low, m.Pos[k * 3 + 1]); }
                Assert.Greater(top, spring.Level, $"row {n} side {side}"); Assert.Less(low, spring.Level - .05);
            }
        }

        [Test]
        public void NoneWhereItWouldStandInTheWayOrTooHigh()
        {
            var rows = Rows(Hillock); var none = new Springhead(rows, Hillock, (x, z) => false); Assert.IsFalse(none.Shown); var m = Fresh(); none.Works(m, (x, z) => false); Assert.AreEqual(0, m.Count); var pos = new List<double>(); var uv = new List<double>(); var more = new List<double>(); var tri = new List<int>(); BrookBed.Water(rows, Hillock, pos, uv, more, tri); var was = new List<double>(pos); none.Water(pos, uv, more, tri); CollectionAssert.AreEqual(was, pos);
            double Cliff(double x, double z) => 4 - 3 * Math.Max(0, 10.45 - x) - .22 * Math.Max(0, x - 10.45); Assert.IsFalse(new Springhead(Rows(Cliff), Cliff, (x, z) => true).Shown); Assert.IsFalse(new Springhead(new List<BrookBed.Row>(), Hillock, (x, z) => true).Shown); Assert.AreEqual(0, new Springhead(null, Hillock, (x, z) => true).Key((x, z) => true));
            var spring = new Springhead(rows, Hillock, (x, z) => true); long key = spring.Key((x, z) => true); Assert.AreEqual(key, new Springhead(rows, Hillock, (x, z) => true).Key((x, z) => true)); Assert.AreNotEqual(key, spring.Key((x, z) => x > 9.7)); double Raised(double x, double z) => Hillock(x, z) + (x < 9.6 ? .1 : 0); Assert.AreNotEqual(key, new Springhead(rows, Raised, (x, z) => true).Key((x, z) => true));
        }
    }
}
