// What drifts in the air (step U940). The page lets motes drift around the point one looks at: pollen over the meadows, dust over the sands, spores in the jungle, snowflakes in the snowy valley
// (configureMotes59, updateBiome59); they had never come over to this game. Here each kind has its own places at the same time, taken from the colours of the ground (LandSurface.BayWeights): the air
// changes where the land does. Runtime/MotesView draws them, Shaders/Motes moves them; this file says where, when and how many.
using System;

namespace TerraMir.Core
{
    public static class Motes
    {
        public enum Kind { Sand, Jungle, Snow, Meadow }
        public const int KINDS = 4; public static readonly int[] EACH = { 300, 420, 1000, 520 };      // so many of each kind in the box round the middle
        public const double SIDE = 34, HIGH = 5;                                        // the box over the map; so high above the ground they go
        public const double WALK_SIDE = 12, WALK_HIGH = 3.6, AHEAD = 4.2;               // the one round the eye on a walk, and how far before it
        public const double TALL = 12;                                                  // a height of 255 in the picture of the ground
        const double FAR = 40, GONE = 58;                                               // seen from so far they grow fewer, and from there one sees none

        // sRGB and how strong: the page's colours, but its .24 to .38 is lost on this game's bright grass
        public static readonly double[][] PAINT = { new[] { 1, .93, .76, .70 }, new[] { .93, 1, .70, 1.05 }, new[] { .985, .995, 1, .92 }, new[] { 1, .97, .78, 1.35 } };

        // how much of each kind every cell of the map has, four bytes a cell; hidden: it lies under the clouds
        public static byte[] Places(LandShape land, Func<int, bool> hidden)
        {
            var o = new byte[land.N * KINDS]; var w = new double[4]; var dry = new bool[land.N]; for (int c = 0; c < land.N; c++) dry[c] = land.Heights[c] >= 2;
            for (int c = 0; c < land.N; c++)
            {
                int i = c % land.W, j = c / land.W; if (hidden != null && hidden(c)) continue; int near = 0;
                for (int z = -1; z <= 1; z++) for (int x = -1; x <= 1; x++) { int a = i + x, b = j + z; if (a >= 0 && a < land.W && b >= 0 && b < land.H && dry[b * land.W + a]) near++; } if (near == 0) continue;
                double much = dry[c] ? 1 : near / 9.0; LandSurface.BayWeights(i + .5, j + .5, w, land.ArtRevision); double left = Math.Max(0, 1 - w[0] - w[1] - w[2] - w[3]);
                o[c * KINDS] = Byte(w[0] * much); o[c * KINDS + 1] = Byte(w[1] * much); o[c * KINDS + 2] = Byte(w[3] * much); o[c * KINDS + 3] = Byte(left * much);
            }
            return o;
        }
        // how high the ground is there, or the water: they drift over it, not in it
        public static byte[] Ground(LandShape land) { var o = new byte[land.N]; for (int c = 0; c < land.N; c++) o[c] = Byte(Math.Max(LandShape.WATER, land.SampleY(c % land.W + .5, c / land.W + .5)) / TALL); return o; }
        static byte Byte(double v) => (byte)Math.Round(255 * Math.Max(0, Math.Min(1, v)));

        // what is left of a kind in the evening: pollen and dust are seen in the sun only, and the fireflies come in their place; spores give a little light of their own
        public static double Left(Kind kind, double eve) => kind == Kind.Snow ? 1 - .30 * eve : kind == Kind.Jungle ? 1 - .15 * eve : 1 - Evening.Sstep(.30, .62, eve);
        public static double Shine(Kind kind, double eve) => kind == Kind.Jungle ? 1 + .7 * eve : 1;

        // how strong they are all together: none in the rain, none from far above, none while the camera goes down to a walk or comes back (their box is another one there)
        public static double Much(double wet, double dist, double walk) => (1 - Math.Min(1, Math.Max(0, wet) * 1.6)) * (walk > .5 ? 1 : 1 - Evening.Sstep(FAR, GONE, dist)) * Math.Max(0, Math.Abs(walk * 2 - 1) * 1.25 - .25);

        // the wind carries them a little way on: x and z of the map
        public static void Drift(double[] way, double a, double s, double dt) { double v = (.05 + .16 * s) * Math.Min(.1, Math.Max(0, dt)); way[0] += Math.Sin(a) * v; way[1] += Math.Cos(a) * v; }
    }
}
