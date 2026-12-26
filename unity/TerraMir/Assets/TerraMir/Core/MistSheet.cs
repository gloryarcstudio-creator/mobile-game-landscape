// Step U919: the evening's mist over the water. The page has 44 soft balls of light facing the camera, and near by they looked like a picture out of focus. In the campaign the mist lies on the water as one
// sheet: here is where it is thick and where it ends (over deep water whole, thinner to the shore, gone over land and far from what one looks at), and the picture its wisps are cut from. Core/PondMist still says
// when it gathers and when it melts; Shaders/Mist draws it.
using System;

namespace TerraMir.Core
{
    public sealed class MistSheet
    {
        public const int PER = 2, HX = 20, HZ = 16;         // points of the net in a cell; so many cells to each side of what one looks at
        public const int WIDE = 2 * HX * PER + 1, LONG = 2 * HZ * PER + 1;
        public const double RISE = .15, DEEP = .32;         // how high over the water it lies; the water is so deep where it is whole
        readonly LandShape land; readonly float[] over; readonly int nx, nz;      // over: how much of it a point of the map has, less than nothing: not asked yet
        public readonly float[] Alpha = new float[WIDE * LONG]; public int I = int.MinValue, J;                     // the sheet's points, row after row; the cell in its middle
        public MistSheet(LandShape land) { this.land = land; nx = land.W * PER + 1; nz = land.H * PER + 1; over = new float[nx * nz]; Forget(); }

        // the land has changed
        public void Forget() { for (int k = 0; k < over.Length; k++) over[k] = -1; I = int.MinValue; }

        // how much mist there is at a point of the picture, 0 to 1
        public double Over(double x, double z) => TerraMath.SStep(.02, DEEP, LandShape.WATER - land.Below(TerraMath.Clamp(x, 0, land.W), TerraMath.Clamp(z, 0, land.H)));
        double At(int a, int b)
        {
            if (a < 0 || b < 0 || a >= nx || b >= nz) return 1; int k = b * nx + a; if (over[k] < 0) over[k] = (float)Over((double)a / PER, (double)b / PER); return over[k];
        }

        // lays the sheet round a place; true: it has moved
        public bool Lay(double x, double z)
        {
            int i = (int)Math.Floor(x), j = (int)Math.Floor(z); if (i == I && j == J) return false; I = i; J = j;
            for (int b = 0; b < LONG; b++) for (int a = 0; a < WIDE; a++)
            {
                double dx = (double)(a - HX * PER) / (HX * PER), dz = (double)(b - HZ * PER) / (HZ * PER), rim = 1 - TerraMath.SStep(.55, 1, Math.Sqrt(dx * dx + dz * dz));
                Alpha[b * WIDE + a] = rim <= 0 ? 0 : (float)(rim * At((i - HX) * PER + a, (j - HZ) * PER + b));
            }
            return true;
        }

        // a picture of clouds without a seam, SIDE to a side, 0 to 1
        public const int SIDE = 128;
        public static float[] Wisps(int seed = 919)
        {
            var sum = new double[SIDE * SIDE]; double least = 9, most = -9; for (int o = 0, n = 4; o < 5; o++, n *= 2) for (int y = 0; y < SIDE; y++) for (int x = 0; x < SIDE; x++)
            {
                double u = (double)x * n / SIDE, v = (double)y * n / SIDE; int i = (int)u, j = (int)v; double p = u - i, q = v - j; p = p * p * (3 - 2 * p); q = q * q * (3 - 2 * q);
                double D(int a, int b) => TerraMath.Hash(a % n + o * 57 + seed, b % n + o * 131); sum[y * SIDE + x] += ((D(i, j) * (1 - p) + D(i + 1, j) * p) * (1 - q) + (D(i, j + 1) * (1 - p) + D(i + 1, j + 1) * p) * q) / Math.Pow(1.8, o);
            }
            foreach (double s in sum) { least = Math.Min(least, s); most = Math.Max(most, s); } var r = new float[sum.Length]; for (int k = 0; k < r.Length; k++) r[k] = (float)((sum[k] - least) / (most - least)); return r;
        }
    }
}
