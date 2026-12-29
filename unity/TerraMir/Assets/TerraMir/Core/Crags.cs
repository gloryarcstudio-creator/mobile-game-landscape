// Step U1114: where the slabs lie in the turf of the crags. The shader draws them (Resources/TerraMir/Shaders/Crag.cginc and Land.shader, step U1113) and here is the same sum again, so that blades of mountain grass and
// small bells stand in the turf between the slabs and not upon the stone (Core/Strewn). The grain of the picture, which frays the rims a little, is left out.
using System;

namespace TerraMir.Core
{
    public static class Crags
    {
        static double Frac(double v) => v - Math.Floor(v);
        // the shader's Luck: four numbers from 0 to 1 that belong to a square
        static void Luck(double x, double y, double[] r)
        {
            double a = Frac(x * .1031), b = Frac(y * .1030), c = Frac(x * .0973), d = Frac(y * .1099), plus = a * (d + 33.33) + b * (c + 33.33) + c * (a + 33.33) + d * (b + 33.33); a += plus; b += plus; c += plus; d += plus;
            r[0] = Frac((a + b) * c); r[1] = Frac((a + c) * b); r[2] = Frac((b + c) * d); r[3] = Frac((c + d) * a);
        }

        // how far a place of the world lies from the nearest slab: above 0 it is turf, below stone; rock: how much of a crag the land is there, 0 to 1
        public static double Turf(double x, double z, double rock)
        {
            double u = x, v = -z, lobe = Lawn.Noise(u * 3.1 + 11, v * 3.1 + 3), blade = Lawn.Noise(u * 8.3, v * 8.3), macro = Lawn.Noise(u * .23, v * .23) - .5;
            double Smooth(double a, double b, double t) { t = Math.Max(0, Math.Min(1, (t - a) / (b - a))); return t * t * (3 - 2 * t); }
            double over = Smooth(.34, .72, Lawn.Noise(u * .62 + 23, v * .62 + 4) * .7 + Lawn.Noise(u * 1.7, v * 1.7) * .3) * .62; over += (1 - over) * (1 - Smooth(.10, .72, rock));
            double qx = u * 1.12 + (lobe - .5) * .36, qy = v * 1.12 + ((blade - .5) * .5 + macro) * .36, cx = Math.Floor(qx), cy = Math.Floor(qy), a0 = 9, b0 = 9; var luck = new double[4];
            for (int k = 0; k < 9; k++) { double ox = k % 3 - 1, oy = k / 3 - 1; Luck(cx + ox, cy + oy, luck); double rx = ox + .10 + .80 * luck[0] - (qx - cx), ry = oy + .10 + .80 * luck[1] - (qy - cy), d = rx * rx + ry * ry; if (d < a0) { b0 = a0; a0 = d; } else b0 = Math.Min(b0, d); }
            return .045 + 1.105 * over + (blade * .6 + lobe * .4 - .5) * .13 - (Math.Sqrt(b0) - Math.Sqrt(a0));
        }
    }
}
