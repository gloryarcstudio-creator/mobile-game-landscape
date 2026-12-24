using System;
using System.Collections.Generic;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    // Step U797: the panes and lanterns of the harbour (Core/Quayside) and their light on the sea (Core/Glimmer).
    public class QuaysideTests
    {
        // the six sides of a box as single triangles
        static void Box(List<double> at, List<int> kind, int k, double x, double y, double z, double w, double h, double d)
        {
            double[][] q = { new double[] { 1, 0, 0 }, new double[] { -1, 0, 0 }, new double[] { 0, 1, 0 }, new double[] { 0, -1, 0 }, new double[] { 0, 0, 1 }, new double[] { 0, 0, -1 } };
            foreach (var n in q)
            {
                double[] u = { n[1], n[2], n[0] }, v = { n[1] * u[2] - n[2] * u[1], n[2] * u[0] - n[0] * u[2], n[0] * u[1] - n[1] * u[0] };
                foreach (var (a, b) in new[] { (-1, -1), (1, -1), (1, 1), (-1, -1), (1, 1), (-1, 1) }) { at.Add(x + (n[0] + a * u[0] + b * v[0]) * w / 2); at.Add(y + (n[1] + a * u[1] + b * v[1]) * h / 2); at.Add(z + (n[2] + a * u[2] + b * v[2]) * d / 2); }
                kind.Add(k); kind.Add(k);
            }
        }

        [Test] public void Glass_is_known_by_its_paint()
        {
            Assert.AreEqual(Quayside.PANE, Quayside.Glass(0xff / 255.0, 0xdb / 255.0, 0x86 / 255.0)); Assert.AreEqual(Quayside.LANTERN, Quayside.Glass(0xf8 / 255.0, 0xcf / 255.0, 0x79 / 255.0));
            Assert.AreEqual(Quayside.LANTERN, Quayside.Glass(1, 0xc0 / 255.0, 0x5e / 255.0)); Assert.AreEqual(Quayside.NONE, Quayside.Glass(0xff / 255.0, 0xda / 255.0, 0x8b / 255.0), "the floats of the nets"); Assert.AreEqual(Quayside.NONE, Quayside.Glass(.6, .4, .3));
        }

        [Test] public void Each_pane_looks_away_from_its_house()
        {
            var at = new List<double>(); var kind = new List<int>(); Box(at, kind, Quayside.NONE, 5, 1, 7, 1.2, 1, 1.2); Box(at, kind, Quayside.PANE, 5.3, 1, 7.6, .17, .17, .065); Box(at, kind, Quayside.PANE, 4.7, 1, 7.6, .17, .17, .065); Box(at, kind, Quayside.PANE, 4.4, 1, 7, .065, .16, .16);
            var all = Quayside.Find(at, kind); Assert.AreEqual(3, all.Count); foreach (var l in all) { Assert.AreEqual(Quayside.PANE, l.Kind); Assert.Greater((l.X - 5) * l.Nx + (l.Z - 7) * l.Nz, 0); Assert.AreEqual(1, l.Nx * l.Nx + l.Nz * l.Nz, 1e-9); }
            Assert.AreEqual(1, all[0].Nz, 1e-9); Assert.AreEqual(5.3, all[0].X, 1e-9); Assert.AreEqual(-1, all[2].Nx, 1e-9);
        }

        [Test] public void A_lantern_shines_to_all_sides()
        {
            var at = new List<double>(); var kind = new List<int>(); Box(at, kind, Quayside.NONE, 0, .4, 0, .06, .8, .06); Box(at, kind, Quayside.LANTERN, 0, .9, 0, .1, .15, .1); var l = Quayside.Find(at, kind)[0];
            Assert.AreEqual(0, l.Nx); Assert.AreEqual(0, l.Nz); Assert.AreEqual(.9, l.Y, 1e-9); Assert.AreEqual(.075, l.Size, 1e-9); Assert.AreEqual(1, Glimmer.Facing(l.Nx, l.Nz, 1, 0));
        }

        [Test] public void The_pier_has_one_lantern()
        {
            var d = DockMesh.HavenModel(); var at = new List<double>(); var kind = new List<int>(); for (int t = 0; t < d.Col.Count; t++) { int c = d.Col[t]; kind.Add(Quayside.Glass((c >> 16 & 255) / 255.0, (c >> 8 & 255) / 255.0, (c & 255) / 255.0)); for (int k = 0; k < 3; k++) { var p = d.Pos[t * 3 + k]; at.Add(p.X); at.Add(p.Y); at.Add(p.Z); } }
            var all = Quayside.Find(at, kind); Assert.AreEqual(1, all.Count); Assert.AreEqual(Quayside.LANTERN, all[0].Kind);
        }

        [Test] public void Windows_wait_for_their_turn() { double least = 1, most = 0; for (int k = 0; k < 40; k++) { double t = Quayside.Turn(k * .7, 1, k * 1.3); least = Math.Min(least, t); most = Math.Max(most, t); } Assert.Greater(least, 0); Assert.Less(most, 1); Assert.Greater(most - least, .6); }

        [Test] public void The_sea_mirrors_a_lamp_at_the_same_angle()
        {
            Assert.IsTrue(Glimmer.Spot(3, Glimmer.SEA + 1, 4, 3, Glimmer.SEA + 9, 24, out double x, out double z, out double dx, out double dz)); Assert.AreEqual(3, x, 1e-9); Assert.AreEqual(6, z, 1e-9); Assert.AreEqual(0, dx, 1e-9); Assert.AreEqual(1, dz, 1e-9);
            Assert.AreEqual(1 / (z - 4), 9 / (24 - z), 1e-9); Assert.IsFalse(Glimmer.Spot(3, Glimmer.SEA + .05, 4, 3, 9, 24, out _, out _, out _, out _), "it lies on the water");
        }

        [Test] public void Land_hides_the_path()
        {
            double y = Glimmer.SEA + 1; Glimmer.Spot(0, y, 0, 0, Glimmer.SEA + 9, 20, out double x, out double z, out double dx, out double dz); Func<double, double, double> sea = (a, b) => -1, shore = (a, b) => b < 1 ? Glimmer.SEA + .1 : -1, bank = (a, b) => b > .8 && b < 1.6 ? Glimmer.SEA + 1.5 : -1, field = (a, b) => Glimmer.SEA + .2;
            Assert.AreEqual(1, Glimmer.Open(0, y, 0, x, z, dx, dz, sea), .01); Assert.Greater(Glimmer.Open(0, y, 0, x, z, dx, dz, shore), .7); Assert.AreEqual(0, Glimmer.Open(0, y, 0, x, z, dx, dz, bank)); Assert.AreEqual(0, Glimmer.Open(0, y, 0, x, z, dx, dz, field), 1e-9);
        }

        [Test] public void A_window_is_seen_from_its_front() { Assert.AreEqual(1, Glimmer.Facing(0, 1, 0, 1)); Assert.AreEqual(0, Glimmer.Facing(0, 1, 0, -1)); Assert.Greater(Glimmer.Long(1), Glimmer.Long(.3)); Assert.AreEqual(Glimmer.FAR, Glimmer.Long(9)); }
    }
}
