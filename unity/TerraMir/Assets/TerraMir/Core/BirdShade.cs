// Step U774: the shadow of a large bird that circles high over the land (hawk, condors): the page laid a flat oval with a sharp rim under it. Here it is the bird's own outline, wings, tail and head,
// in a few layers that lie on each other from a small one to a large one, so that its edge is soft. The wings go along x, the bird looks along +z, everything within hx and hz of the middle.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class BirdShade
    {
        public const int LAYERS = 5;
        // half of the outline, from the head round the wing to the tail: x and z in parts of hx and hz
        static readonly double[] X = { 0, .055, .10, .30, .58, .86, .99, .97, .80, .52, .26, .10, .13, .07, 0 }, Z = { .80, .72, .42, .50, .46, .20, -.14, -.30, -.26, -.24, -.24, -.30, -.86, -.95, -.90 };

        public static void Make(double hx, double hz, List<double> pos, List<int> tri)
        {
            int n = X.Length, all = 2 * n - 2;
            for (int q = 0; q < LAYERS; q++)
            {
                double u = q / (LAYERS - 1.0), grow = .16 * (u - .45); int mid = pos.Count / 3; pos.Add(0); pos.Add(0); pos.Add(.08 * hz);
                for (int k = 0; k < all; k++)
                {
                    int i = k < n ? k : all - k; double side = k < n ? 1 : -1, x = X[i] * side, z = Z[i], l = Math.Sqrt(x * x + z * z); double f = Math.Min(1.0, 1 / 1.09) * (1 + grow * .55 / Math.Max(.35, l)); pos.Add(x * f * hx + (k == 0 || k == n - 1 ? 0 : side * grow * .22 * hx)); pos.Add(0); pos.Add(z * f * hz + Math.Sign(z) * grow * .4 * hz);
                }
                for (int k = 0; k < all; k++) { tri.Add(mid); tri.Add(mid + 1 + k); tri.Add(mid + 1 + (k + 1) % all); }
            }
        }

        // how dark a layer is, so that all of them together are as dark as this
        public static double Layer(double dark) => 1 - Math.Pow(1 - Math.Min(.9, dark), 1.0 / LAYERS);
    }
}
