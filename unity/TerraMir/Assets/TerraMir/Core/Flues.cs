// The chimneys of the island's own houses (step U680). The houses of village455.bytes have none, so the smoke, the sweep and the jackdaws of the
// page were left in the air over their roofs. Here each model gets a place on its roof, found from the mesh (FluesTests looks at it again), and
// a stack of stone with a slab on top, which HeadlandArt adds to the model as it reads it. The huts of the hot land stay without.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Flues
    {
        // by the model's name without "bld_": x, the top, z, the turn, the foot (under the roof), from the house's origin
        static readonly Dictionary<string, double[]> AT = new Dictionary<string, double[]>
        {
            { "house_v0", new[] { 0.346, 1.327, -0.182, -0.211, 0.970 } }, { "house_v1", new[] { -0.261, 1.546, -0.396, 0.262, 1.247 } },
            { "house_v2", new[] { 0.317, 1.170, 0.188, -0.315, 0.800 } }, { "house2_v0", new[] { 0.346, 1.437, -0.182, -0.211, 1.080 } },
            { "house2_v1", new[] { -0.261, 1.656, -0.396, 0.262, 1.357 } }, { "house2_v2", new[] { 0.317, 1.280, 0.188, -0.315, 0.910 } },
            { "house_forest1_v0", new[] { 0.190, 1.323, -0.341, 0.369, 0.975 } }, { "house_forest1_v1", new[] { -0.018, 1.548, -0.474, -0.284, 1.247 } },
            { "house_forest1_v2", new[] { 0.369, 1.170, 0.010, 0.192, 0.800 } }, { "house_forest2_v0", new[] { 0.190, 1.433, -0.341, 0.369, 1.085 } },
            { "house_forest2_v1", new[] { -0.018, 1.658, -0.474, -0.284, 1.357 } }, { "house_forest2_v2", new[] { 0.369, 1.280, 0.010, 0.192, 0.910 } },
            { "house_stone1_v0", new[] { 0.367, 1.327, -0.133, -0.347, 0.970 } }, { "house_stone1_v1", new[] { -0.282, 1.547, -0.381, 0.315, 1.247 } },
            { "house_stone1_v2", new[] { 0.348, 1.170, 0.123, -0.121, 0.800 } }, { "house_stone2_v0", new[] { 0.367, 1.437, -0.133, -0.347, 1.080 } },
            { "house_stone2_v1", new[] { -0.282, 1.657, -0.381, 0.315, 1.357 } }, { "house_stone2_v2", new[] { 0.348, 1.280, 0.123, -0.121, 0.910 } },
            { "house_stilt1_v0", new[] { 0.262, 1.428, -0.290, 0.140, 1.080 } }, { "house_stilt1_v1", new[] { -0.047, 1.655, -0.472, -0.223, 1.354 } },
            { "house_stilt1_v2", new[] { 0.363, 1.275, -0.067, 0.401, 0.905 } }, { "house_stilt2_v0", new[] { 0.262, 1.538, -0.290, 0.140, 1.190 } },
            { "house_stilt2_v1", new[] { -0.047, 1.765, -0.472, -0.223, 1.464 } }, { "house_stilt2_v2", new[] { 0.363, 1.385, -0.067, 0.401, 1.015 } },
            { "pass_small", new[] { 0.000, 1.344, -0.450, 0.000, 1.013 } }, { "pass_large", new[] { 0.000, 1.464, -0.450, 0.000, 1.133 } },
            { "snow_small", new[] { 0.000, 1.484, -0.450, 0.000, 1.138 } }, { "snow_large", new[] { 0.000, 1.604, -0.450, 0.000, 1.258 } },
        };
        public const double HALF = .075, SLAB = .1, THICK = .035;     // half the stack's width, half the slab's, its height
        static string Name(string mesh) => mesh != null && mesh.StartsWith("bld_") ? mesh.Substring(4) : mesh;
        public static ICollection<string> Names => AT.Keys;
        public static bool Has(string mesh) => mesh != null && AT.ContainsKey(Name(mesh));
        // the chimney's top from the house's origin, or null
        public static double[] Top(string mesh) => mesh != null && AT.TryGetValue(Name(mesh), out var q) ? new[] { q[0], q[1], q[2] } : null;

        public static double Turn(string mesh) => mesh != null && AT.TryGetValue(Name(mesh), out var q) ? q[3] : 0;

        public struct Quad { public double[][] P, Uv; public double[] N, C; }   // four corners counter-clockwise from outside, their places in VillageSurfaces, the normal, the colour (sRGB)
        // the stack, the slab and the dark flue
        public static List<Quad> Build(string mesh)
        {
            var q = AT[Name(mesh)]; var L = new List<Quad>(); bool grey = mesh.Contains("stone") || mesh.Contains("snow") || mesh.Contains("pass");
            double[] body = grey ? new[] { .86, .83, .8 } : new[] { .95, .8, .72 }, slab = { .93, .89, .82 };
            Box(L, q, HALF, q[4], q[1] - THICK, body, grey ? 2 : 0); Box(L, q, SLAB, q[1] - THICK, q[1], slab, 2);
            Face(L, q, new[] { new[] { -.05, .05 }, new[] { .05, .05 }, new[] { .05, -.05 }, new[] { -.05, -.05 } }, q[1] + .002, new[] { .1, .085, .08 }, new[] { .5, .02, 3 });
            return L;
        }
        static double[] Turned(double[] q, double u, double y, double w) { double c = Math.Cos(q[3]), s = Math.Sin(q[3]); return new[] { q[0] + u * c + w * s, y, q[2] - u * s + w * c }; }
        // VillageSurfaces has eight tiles across and four down; fx, fy: from a tile's left and top
        static double[] At(double col, double row, double fx, double fy) => new[] { (col + fx) / 8, 1 - (row + fy) / 4 };
        static void Face(List<Quad> L, double[] q, double[][] uw, double y, double[] colour, double[] white)
        {
            L.Add(new Quad { P = Array.ConvertAll(uw, a => Turned(q, a[0], y, a[1])), Uv = Array.ConvertAll(uw, a => At(0, white[2], white[0], white[0])), N = new[] { 0, 1.0, 0 }, C = colour });
        }
        static void Box(List<Quad> L, double[] q, double r, double y0, double y1, double[] colour, int col)
        {
            double wide = Math.Min(.9, r * 2 * 2.6), high = Math.Min(.9, (y1 - y0) * 2.6);   // the stones about as big as the walls'
            for (int k = 0; k < 4; k++)
            {
                double c = k == 0 ? 0 : k == 2 ? 0 : k == 1 ? 1 : -1, s = k == 0 ? 1 : k == 2 ? -1 : 0;   // the way out: +w, +u, −w, −u
                double[] a = { c * r - s * r, s * r + c * r }, b = { c * r + s * r, s * r - c * r }; double x = .04 + .02 * k;
                var n = Turned(new[] { 0, 0, 0, q[3] }, c, 0, s);
                L.Add(new Quad { P = new[] { Turned(q, a[0], y0, a[1]), Turned(q, b[0], y0, b[1]), Turned(q, b[0], y1, b[1]), Turned(q, a[0], y1, a[1]) }, N = n, C = colour,
                    Uv = new[] { At(col, 2, x, .05 + high), At(col, 2, x + wide, .05 + high), At(col, 2, x + wide, .05), At(col, 2, x, .05) } });
            }
            L.Add(new Quad { P = new[] { Turned(q, -r, y1, r), Turned(q, r, y1, r), Turned(q, r, y1, -r), Turned(q, -r, y1, -r) }, N = new[] { 0, 1.0, 0 }, C = colour,
                Uv = new[] { At(col, 2, .05, .05 + wide), At(col, 2, .05 + wide, .05 + wide), At(col, 2, .05 + wide, .05), At(col, 2, .05, .05) } });
        }
    }
}
