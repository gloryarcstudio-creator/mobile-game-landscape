// The bed of the mountain brook (step U891).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class BrookBedTests
    {
        // a valley that falls by one bank in the middle of the way
        static double Ground(double x, double z) => 2.4 - .6 * Math.Max(0, Math.Min(1, (x - 14) / .5)) - .02 * (x - 10);
        static List<double[]> Way() { var l = new List<double[]>(); for (double x = 10; x < 20; x += .12) l.Add(new[] { x, 12 + .5 * Math.Sin(x) }); return l; }

        [Test]
        public void ItWellsUpInAPoolTightensAtTheFallAndSpreadsAtTheMouth()
        {
            var rows = BrookBed.Rows(Way(), Ground); Assert.Greater(rows.Count, 150);
            double Half(double x) => rows.OrderBy(r => Math.Abs(r.X - x)).First().Half; double Steep(double x) => rows.OrderBy(r => Math.Abs(r.X - x)).First().Steep;
            Assert.Less(rows[0].Half, .06, "a round head"); Assert.Greater(Half(9.9), .21, "the pool"); Assert.Greater(Steep(14.25), .8, "the fall"); Assert.AreEqual(0, Steep(12), .01); Assert.Greater(rows.OrderBy(r => Math.Abs(r.X - 14.75)).First().Froth, .3, "froth below it"); Assert.AreEqual(0, rows.OrderBy(r => Math.Abs(r.X - 13)).First().Froth, .01);
            Assert.Greater(rows[rows.Count - 1].Half, Half(17) * 1.5); Assert.AreEqual(0, rows[rows.Count - 1].Whole, 1e-9, "it runs out"); foreach (var r in rows) { Assert.LessOrEqual(r.Half, .6); Assert.AreEqual(1, r.Sx * r.Sx + r.Sz * r.Sz, 1e-6); }
            for (int k = 1; k < rows.Count; k++) { if (k * BrookBed.STEP > BrookBed.HEAD) Assert.Less(Math.Abs(rows[k].Half - rows[k - 1].Half), .06, "no jerk after the round head"); Assert.AreEqual(BrookBed.STEP, TerraMath.JsHypot(rows[k].X - rows[k - 1].X, rows[k].Z - rows[k - 1].Z), .02); }
        }

        [Test]
        public void TheWaterLiesOnTheGroundAndItsFacesLookUp()
        {
            var rows = BrookBed.Rows(Way(), Ground); List<double> pos = new List<double>(), uv = new List<double>(), more = new List<double>(); var tri = new List<int>(); BrookBed.Water(rows, Ground, pos, uv, more, tri);
            Assert.AreEqual(rows.Count * BrookBed.ACROSS * 3, pos.Count); Assert.AreEqual(pos.Count / 3 * 2, uv.Count); Assert.AreEqual(pos.Count / 3 * 4, more.Count); Assert.AreEqual((rows.Count - 1) * (BrookBed.ACROSS - 1) * 6, tri.Count);
            for (int k = 0; k < pos.Count; k += 3) { TerraMath.Unwarp(pos[k], pos[k + 2], out double x, out double z); Assert.GreaterOrEqual(pos[k + 1], Ground(x, z)); Assert.Less(pos[k + 1], Ground(x, z) + .06); }
            for (int t = 0; t < tri.Count; t += 3) { int a = tri[t] * 3, b = tri[t + 1] * 3, c = tri[t + 2] * 3; double up = (pos[b + 2] - pos[a + 2]) * (pos[c] - pos[a]) - (pos[b] - pos[a]) * (pos[c + 2] - pos[a + 2]); Assert.GreaterOrEqual(up, -1e-9, "face " + t / 3); }
        }

        [Test]
        public void StonesLieAlongItAndNotInHousesNorInTheWater()
        {
            var rows = BrookBed.Rows(Way(), Ground); Sculpt Banks(Func<double, double, bool> green, Func<double, double, bool> free) { var m = new Sculpt(new List<double>(), new List<double>(), new List<double>(), new List<int>()); BrookBed.Banks(rows, Ground, green, free, m); return m; }
            var bare = Banks((x, z) => false, (x, z) => true); var grown = Banks((x, z) => true, (x, z) => true); Assert.Greater(bare.Count, 54 * 60, "stones"); Assert.Less(bare.Tri.Count / 3, 30000); Assert.Greater(grown.Count, bare.Count, "and grass"); Assert.AreEqual(0, Banks((x, z) => true, (x, z) => false).Count);
            for (int k = 0; k < bare.Count; k++) { TerraMath.Unwarp(bare.Pos[k * 3], bare.Pos[k * 3 + 2], out double x, out double z); if (x < 11 || x > 18) continue; var r = rows.OrderBy(q => TerraMath.JsHypot(q.X - x, q.Z - z)).First(); Assert.Greater(TerraMath.JsHypot(r.X - x, r.Z - z), r.Half * .5); }
        }

        [Test]
        public void NothingGrowsInTheWater()
        {
            var land = new SceneRig().land; var rows = BrookBed.Rows(Way(), Ground); var wets = new BrookBed.Wets(land, rows); foreach (var r in rows) { Assert.IsTrue(wets.Wet(r.X, r.Z)); Assert.IsFalse(wets.Wet(r.X + r.Sx * (r.Half + .3), r.Z + r.Sz * (r.Half + .3))); }
            int c = land.Idx(12, (int)Math.Floor(12 + .5 * Math.Sin(12.5))); Assert.AreNotEqual(0, wets.Key(c)); Assert.AreEqual(0, wets.Key(land.Idx(12, 30))); Assert.AreEqual(wets.Key(c), new BrookBed.Wets(land, rows).Key(c)); Assert.IsFalse(wets.Wet(-3, 5));
            Assert.AreEqual(0, BrookBed.Rows(null, Ground).Count); Assert.AreEqual(0, BrookBed.Rows(Way().Take(5).ToList(), Ground).Count);
        }
    }
}
