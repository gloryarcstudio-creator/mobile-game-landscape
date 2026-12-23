// Step U689: lights of the U455 island's evening which the page does not have, or has as flat shapes: every lighthouse sweeps a long soft beam (the
// page's is a short yellow cone, for the first of them only), and lanterns hang by the doors of the villages' huts and light the ground before them.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class NightLights
    {
        public const double LONG = 11, NARROW = .1, WIDE = 1.5;   // the beam: how far it reaches, half its width at the lamp and at its end
        public const double LAMP_X = .24, LAMP_Y = .6, LAMP_Z = .52, POOL_Z = .95, POOL = .75;   // a hut's lantern beside the door, the middle of its light on the ground, and that light's size (a door pool is 1)

        // the lamps of the finished lighthouses, as Evening.Beam gives the first
        public static void Lighthouses(Construction sites, LandShape land, Lands lands, double eve, List<double[]> to)
        {
            to.Clear(); if (!Evening.BeamOn(eve)) return;
            foreach (var b in sites.List)
                if (b.T == "light" && b.Done && !b.Ruin && !lands.Hidden(land.Idx(b.I, b.J))) { var m = Evening.Origin(land, b.I, b.J); m[1] += 1.92; to.Add(m); }
        }
        // each turns on its own, so that two do not sweep side by side
        public static double Yaw(double t, double x, double z) => Evening.BeamYaw(t) * (TerraMath.Hash(x, z) < .5 ? -.8 : 1) + TerraMath.Hash(z, x) * Math.PI * 2;
        public static double BeamLight(double eve) => .42 * Math.Min(1, eve * 1.3);
        // how the lamp dazzles, 0..1, as the beam comes round to who looks: c is the cosine between the two over the ground
        public static double Flare(double c) => c <= 0 ? 0 : Math.Pow(c, 14);
        // the beam's brightness at u of its length and v of its half width (−1..1)
        public static double Beam(double u, double v) { double e = Math.Max(0, 1 - v * v); return e * e * Math.Pow(Math.Max(0, 1 - u), 1.5); }

        // the huts of the villages: the lantern x, y, z and the middle of its light on the ground x, y, z
        public static void Huts(LandShape land, Lands lands, List<double[]> to)
        {
            to.Clear();
            foreach (var h in land.Neighbours)
            {
                if (lands.Hidden(land.Idx(h.i, h.j))) continue;
                double x = h.i + 1, z = h.j + 1, y = land.SampleY(x, z), a = h.angle * Math.PI / 180, s = Math.Sin(a), c = Math.Cos(a); double wx = TerraMath.Wdx(x, z), wz = TerraMath.Wdz(x, z); x += wx; z += wz;
                double px = x + POOL_Z * s, pz = z + POOL_Z * c;
                to.Add(new[] { x + LAMP_X * c + LAMP_Z * s, y + LAMP_Y, z - LAMP_X * s + LAMP_Z * c, px, land.SampleY(Math.Max(0, Math.Min(land.W - .01, px)), Math.Max(0, Math.Min(land.H - .01, pz))) + .05, pz });
            }
        }
        // a lantern comes on when it is dark enough, each at its own moment, and flickers a little
        public static double Lantern(double eve, double t, int k)
        {
            double at = .15 + TerraMath.Hash(k, 71) * .3, on = Math.Max(0, Math.Min(1, (eve - at) / .12));
            return on * (.92 + .05 * Math.Sin(t * 5.1 + k * 2.3) + .03 * Math.Sin(t * 8.7 + k));
        }
    }
}
