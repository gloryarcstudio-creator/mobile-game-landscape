// Step U1225 (Core/Outlook): what is seen through the windows of a room.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TerraMir.Core;

namespace TerraMir.Tests
{
    public class OutlookTests
    {
        // the panes of a wall are told by their light: they lie as if under the open sky
        static bool Sky(List<double> nor, int k) => Math.Abs(nor[k * 3 + 1] - .87 / Math.Sqrt(.87 * .87 + .25)) < 3e-4;
        static double[] At(List<double> of, int k) => new[] { of[k * 3], of[k * 3 + 1], of[k * 3 + 2] };
        static double Dot(double[] a, double[] b) => a[0] * b[0] + a[1] * b[1] + a[2] * b[2];
        // along the wall, and from its inner face into the room
        static double Along(int side, double[] q) => side < 2 ? q[2] : q[0]; static double Into(Rooms.Plan p, int side, double[] q) => side == 0 ? p.A - q[0] : side == 1 ? p.A + q[0] : side == 2 ? p.B - q[2] : p.B + q[2];

        static int Windows(Rooms.Plan p, string name)
        {
            int all = 0; for (int side = 0; side < 4; side++)
            {
                var pos = new List<double>(); var nor = new List<double>(); var col = new List<double>(); var tri = new List<int>(); Herds.Roomwall(new Sculpt(pos, nor, col, tri), p, side); var sky = new List<double[][]>();
                for (int t = 0; t < tri.Count; t += 3) if (Sky(nor, tri[t]) && Sky(nor, tri[t + 1]) && Sky(nor, tri[t + 2])) { var c = new[] { tri[t], tri[t + 1], tri[t + 2] }.Select(k => At(pos, k)).ToArray(); if (c.All(q => Into(p, side, q) < -.010 && Into(p, side, q) > -.030)) sky.Add(c); }
                foreach (var h in p.Holes[side])
                {
                    all++; for (int i = 1; i < 8; i++) for (int j = 1; j < 8; j++)
                    {
                        double s = h[0] + (h[1] - h[0]) * i / 8, y = h[2] + (h[3] - h[2]) * j / 8; bool seen = sky.Any(c => { double Turn(int a, int b) => (Along(side, c[b]) - Along(side, c[a])) * (y - c[a][1]) - (c[b][1] - c[a][1]) * (s - Along(side, c[a])); double u = Turn(0, 1), v = Turn(1, 2), w = Turn(2, 0); return u >= -1e-9 && v >= -1e-9 && w >= -1e-9 || u <= 1e-9 && v <= 1e-9 && w <= 1e-9; });
                        Assert.IsTrue(seen, $"{name}: wall {side}, {s:0.000} along, {y:0.000} up: the back of the house is seen through the window");
                    }
                }
                // a pane looks into the room, and is lit from without: a lamp in the middle of the room does not shine on it
                foreach (var c in sky) { double[] u = new double[3], v = new double[3], mid = new double[3]; for (int i = 0; i < 3; i++) { u[i] = c[1][i] - c[0][i]; v[i] = c[2][i] - c[0][i]; mid[i] = -c[0][i]; } mid[1] = 0; Assert.Greater(Dot(new[] { u[1] * v[2] - u[2] * v[1], u[2] * v[0] - u[0] * v[2], u[0] * v[1] - u[1] * v[0] }, mid), 0, name + ": a pane looks away"); }
                for (int k = 0; k < pos.Count / 3; k++) if (Sky(nor, k) && Into(p, side, At(pos, k)) < -.010) { var lamp = new[] { -pos[k * 3], .55 - pos[k * 3 + 1], -pos[k * 3 + 2] }; if (Within(side, p, At(pos, k))) Assert.Less(Dot(At(nor, k), lamp), .06, name + ": the lamp shines on the sky"); }
            }
            return all; bool Within(int side, Rooms.Plan q, double[] at) => q.Holes[side].Any(h => Along(side, at) >= h[0] - 1e-6 && Along(side, at) <= h[1] + 1e-6 && at[1] >= h[2] - 1e-6 && at[1] <= h[3] + 1e-6);
        }

        [TestCase("bld_house_v0"), TestCase("bld_house_forest_v0"), TestCase("bld_house_stone1_v2")]
        public void NoWindowOpensOnTheBackOfTheHouse(string model) { var p = Rooms.Sample(model); Assert.Greater(Windows(p, model), 0, model + " has windows"); }

        // a house whose glass, or a board before it, stands in the wall nearer to the room than usual: the pane comes before it, and what stands out of the wall is cut away with the rest of the roof
        [TestCase(.030, -.012), TestCase(.018, -.012), TestCase(.012, -.019), TestCase(.000, -.019)]
        public void ThePaneIsBeforeTheHousesOwnGlass(double deep, double most)
        {
            var w = new List<float>(); void Wall(double x0, double z0, double x1, double z1, double low, double high) { foreach (var (x, y, z) in new[] { (x0, low, z0), (x1, low, z1), (x1, high, z1), (x0, low, z0), (x1, high, z1), (x0, high, z0) }) { w.Add((float)x); w.Add((float)y); w.Add((float)z); } }
            Wall(-.6, .5, .6, .5, 0, 1.1); Wall(.6, .5, .6, -.5, 0, 1.1); Wall(.6, -.5, -.6, -.5, 0, 1.1); Wall(-.6, -.5, -.6, .5, 0, 1.1); int glass = w.Count; Wall(-.12, .501, .12, .501, .30, .55); var panes = w.Skip(glass).ToArray(); Wall(.14, .5 - deep, -.14, .5 - deep, .28, .57);
            var p = Rooms.Measure(new OwnHouse("bld_none", w.ToArray(), panes), "bld_none"); var h = p.Holes[2].Single(); Assert.AreEqual(5, h.Length); double pane = Math.Max(-.0190, Math.Min(-.0120, h[4] + .0025)); Assert.AreEqual(most, pane, .0076); if (deep < Rooms.THICK - Rooms.SKIN && deep > .02) Assert.Greater(pane, -Rooms.THICK + deep, "before the board"); Assert.AreEqual(1, Windows(p, "a board so deep: " + deep));
        }
    }
}
