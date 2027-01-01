// Step U1265: the jam in the pan as one sees it (Core/Jamming tells how it is): a round sheet that sinks a little where it turns, rises before the spoon and trembles when it boils; and the picture on it, streaks of lighter and darker jam
// that were drawn out by the spoon, with its shine. The sheet's frame is the pan's: 1 = how wide it is within.
using System;

namespace TerraMir.Core
{
    public static class Jamsurface
    {
        public const int ROUNDS = 15, AROUND = 44, CORNERS = ROUNDS * AROUND + 1, SIDE = 128; public const double HIGH = .13;      // rings of corners round the middle; the picture's side; what Lift gives is a share of the pan
        static double Hyp(double a, double b) => Math.Sqrt(a * a + b * b);
        static double Ramp(double k) { k = Math.Max(0, Math.Min(1, k)); return k * k * (3 - 2 * k); }
        // how high the jam lies there over its level
        public static double Lift(Jamming j, double x, double z, double t, bool still)
        {
            double r2 = x * x + z * z, turn = Math.Min(1, Math.Abs(j.Spin) / 2.2), h = -.085 * turn * (1 - r2) + .03 * turn, boil = still ? 0 : Ramp((j.Juice - .5) / .3) * (j.St == "cook" || j.St == "drop" ? 1 : .15) * (1 - .45 * j.Done);
            if (boil > 0) h += boil * .016 * (Math.Sin(x * 11 + t * 5.1) * Math.Sin(z * 9.5 - t * 4.3) + .6 * Math.Sin((x - z) * 15 - t * 6.7) + .5 * Math.Sin(z * 21 + t * 7.9));
            if (j.St == "cook") { double dx = x - j.Sx, dz = z - j.Sz, d = Hyp(dx, dz), near = Math.Exp(-d * d / .035), ahead = (dx * -j.Sz + dz * j.Sx) * Math.Sign(j.Spin); h += j.Stirs * (near * .03 + .55 * Math.Max(-.06, Math.Min(.06, ahead)) * Math.Exp(-d * d / .06)) - .018 * near; }
            return h * (1 - .4 * Ramp((Math.Sqrt(r2) - .8) / .2));
        }
        // corners: three numbers each, and two for the picture; z is the pan's (Unity's is the other way round)
        public static void Form(Jamming j, double t, bool still, float[] at, float[] normal, float[] place)
        {
            double ca = Math.Cos(j.Angle), sa = Math.Sin(j.Angle); int k = 0; Corner(0, 0); for (int q = 1; q <= ROUNDS; q++) for (int i = 0; i < AROUND; i++) { double r = q / (double)ROUNDS, a = 2 * Math.PI * (i + .5 * (q & 1)) / AROUND; Corner(r * Math.Cos(a), r * Math.Sin(a)); }
            void Corner(double x, double z)
            {
                const double E = .035; double h = Lift(j, x, z, t, still), nx = (Lift(j, x - E, z, t, still) - Lift(j, x + E, z, t, still)) / (2 * E), nz = (Lift(j, x, z - E, t, still) - Lift(j, x, z + E, t, still)) / (2 * E), l = Math.Sqrt(nx * nx + nz * nz + 1); at[k * 3] = (float)x; at[k * 3 + 1] = (float)h; at[k * 3 + 2] = (float)z; normal[k * 3] = (float)(nx / l); normal[k * 3 + 1] = (float)(1 / l); normal[k * 3 + 2] = (float)(nz / l);
                place[k * 2] = (float)(.5 + .48 * (x * ca + z * sa)); place[k * 2 + 1] = (float)(.5 + .48 * (z * ca - x * sa)); k++;
            }
        }
        // counterclockwise seen from above in Core's frame
        public static int[] Faces()
        {
            var t = new int[(AROUND + (ROUNDS - 1) * AROUND * 2) * 3]; int n = 0; int At(int q, int i) => q == 0 ? 0 : 1 + (q - 1) * AROUND + (i % AROUND + AROUND) % AROUND; for (int i = 0; i < AROUND; i++) Face(0, At(1, i + 1), At(1, i));
            for (int q = 1; q < ROUNDS; q++) for (int i = 0; i < AROUND; i++) { int off = q & 1; int a = At(q, i), b = At(q, i + 1), c = At(q + 1, i + off), d = At(q + 1, i + off + (off == 0 ? 0 : 0)); if (off == 1) { Face(a, b, At(q + 1, i + 1)); Face(a, At(q + 1, i + 1), At(q + 1, i)); } else { Face(a, b, At(q + 1, i)); Face(a, At(q + 1, i), At(q + 1, i - 1)); } }
            return t; void Face(int a, int b, int c) { t[n++] = a; t[n++] = b; t[n++] = c; }
        }
        static double Grain(int x, int y) { int h = unchecked(x * 374761393 + y * 668265263); h = unchecked((h ^ (h >> 13)) * 1274126177); return ((h ^ (h >> 16)) & 0xffff) / 65535.0; }
        static double Soft(double x, double y) { int i = (int)Math.Floor(x), j = (int)Math.Floor(y); double u = Ramp(x - i), v = Ramp(y - j); return (Grain(i, j) * (1 - u) + Grain(i + 1, j) * u) * (1 - v) + (Grain(i, j + 1) * (1 - u) + Grain(i + 1, j + 1) * u) * v; }
        // the picture: four bytes a point, screen colours, the last how it shines. Little juice: one sees the copper through it
        public static byte[] Paint(double[] jam, double juice, double done, int side)
        {
            var px = new byte[side * side * 4]; for (int y = 0; y < side; y++) for (int x = 0; x < side; x++)
            {
                double a = (x + .5) / side * 2.083 - 1.0417, b = (y + .5) / side * 2.083 - 1.0417, r = Hyp(a, b), w = Math.Atan2(b, a), bend = w + 2.6 * r, streak = Soft(40 + 5 * Math.Cos(bend) * (1 + r), 40 + 5 * Math.Sin(bend) * (1 + r)) * .6 + Soft(80 + r * 15, 80 + 3 * Math.Cos(bend) + 3 * Math.Sin(bend * 2)) * .4, fine = Soft(a * 26 + 90, b * 26 + 90);
                double light = .74 + .52 * streak + .10 * (fine - .5), thin = (1 - Ramp(juice / .8)) * .62; int at = (y * side + x) * 4; for (int c = 0; c < 3; c++) { double copper = c == 0 ? .52 : c == 1 ? .20 : .085, l = jam[c] * light * (1 - thin) + copper * thin; l += .05 * Ramp((streak - .62) / .2) * (jam[c] + .06); px[at + c] = Byte(l); }
                px[at + 3] = (byte)(255 * Math.Max(0, Math.Min(1, .42 + .30 * done + .22 * (streak - .5))));
            }
            return px;
        }
        static byte Byte(double l) { l = Math.Max(0, Math.Min(1, l)); l = l <= .0031308 ? l * 12.92 : 1.055 * Math.Pow(l, 1 / 2.4) - .055; return (byte)(l * 255 + .5); }
    }
}
