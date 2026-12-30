// Step U1134: the rain as one sees it. The page has 420 lines a hair thick in a box of 36 by 36 cells: one saw two or three of them, and what lay on the ground were flat grey spots. Here is where the streaks are
// that Shaders/Rain draws (a box round the point one looks at, as wide as the picture shows, leaning with the wind), the drops that burst on the ground or draw a ring on the water, and how wet the land is: it
// darkens while it rains and dries slowly afterwards. Looks only. Runtime/WeatherView draws it, in the island's own world (ArtRevision 455 and later).
using System;

namespace TerraMir.Core
{
    public sealed class Rainfall
    {
        public const int STREAKS = 6000, DROPS = 340;
        public const double SPEED = 10.5, LEAN = .34;                       // cells a second; how far the strongest wind bends it aside
        public const double FAR = 34;                                       // from further away a burst drop is smaller than a dot
        const double TALL = .44, SOAKS = 7, DRIES = 55;                                 // the box's height by its width: what falls above the eye is not seen; seconds until all is wet, and until it is dry

        public struct Drop { public double X, Y, Z, T, Life, Size, Dice; public bool Water; }
        public readonly Drop[] Drops = new Drop[DROPS]; public int Count;   // the first Count of them are on
        public double Wet, Much, Side = 17, High = 7;                      // how wet the land is; how hard it rains; the box
        public readonly double[] Fallen = new double[3], Way = new double[3];      // how far the streaks have come since it began, and where they fall to (length 1)
        readonly Random rnd; public Rainfall(int seed = 1134) { rnd = new Random(seed); for (int k = 0; k < DROPS; k++) Drops[k].Life = 0; }

        // the box grows in steps: while one zooms, it would drag all streaks with it
        public static double Wide(double dist) => 12 * Math.Pow(2, Math.Round(Math.Log(TerraMath.Clamp(dist * 2.25, 9, 96) / 12, 2) * 2) / 2);
        // a storm pours harder
        public static double Pours(double rain, double storm) => TerraMath.Clamp(rain, 0, 1) * (.72 + .28 * TerraMath.Clamp(storm, 0, 1));

        // rain, storm: 0..1; a, s: the wind; x, z: the point one looks at, in the picture; near: how far round it drops burst; falls: how high the ground (or the water) is where one falls, false: nothing is seen of it there
        public delegate bool Falls(double x, double z, out double y, out bool water);
        public void Update(double dt, double rain, double storm, double a, double s, double x, double z, double dist, Falls falls)
        {
            dt = TerraMath.Clamp(dt, 0, .1); Much = Pours(rain, storm); Wet = TerraMath.Clamp(Wet + (rain > .25 ? dt / SOAKS * (.4 + .6 * rain) : -dt / DRIES), 0, 1); if (Much < .01) { Count = 0; Array.Clear(Fallen, 0, 3); return; }
            Side = Wide(dist); High = Side * TALL; Come(dt, a, s); Burst(dt, x, z, Math.Min(Side * .42, 9), (int)Math.Round(DROPS * Much * Seen(dist)), falls);
        }

        // step U1136: under one small cloud that passes by (Core/PassingShower) it rains in a round box as wide as the cloud, from its underside down to the lowest ground below it
        public const int UNDER = 1500, UNDER_DROPS = 70; public const double SUNNY = .55;      // streaks and drops there; how hard a shower falls out of a clear sky (Core/SunShower)
        public void Under(double dt, double much, double a, double s, double x, double z, double round, double high, double dist, Falls falls)
        {
            dt = TerraMath.Clamp(dt, 0, .1); Much = TerraMath.Clamp(much, 0, 1); if (Much < .01) { Count = 0; Array.Clear(Fallen, 0, 3); return; }
            Side = round * 2; High = high; Come(dt, a, s); Burst(dt, x, z, round * .9, (int)Math.Round(UNDER_DROPS * Much * Seen(dist)), falls);
        }

        static double Seen(double dist) => TerraMath.Clamp((FAR - dist) / 8, 0, 1);
        void Come(double dt, double a, double s)
        {
            double lean = LEAN * TerraMath.Clamp(s, 0, 1.2), l = Math.Sqrt(1 + lean * lean); Way[0] = Math.Sin(a) * lean / l; Way[1] = -1 / l; Way[2] = Math.Cos(a) * lean / l; for (int k = 0; k < 3; k++) Fallen[k] += Way[k] * SPEED * dt;
        }

        void Burst(double dt, double x, double z, double round, int count, Falls falls)
        {
            Count = falls == null ? 0 : count;
            for (int k = 0; k < Count; k++)
            {
                ref var d = ref Drops[k]; if (d.Life > 0 && (d.T += dt) < d.Life) continue;
                double r = Math.Sqrt(rnd.NextDouble()) * round, w = rnd.NextDouble() * 2 * Math.PI, px = x + Math.Cos(w) * r, pz = z + Math.Sin(w) * r; bool on = falls(px, pz, out double y, out bool water); if (!on) { d.Life = 0; continue; }
                bool first = d.Life <= 0; d.X = px; d.Y = y; d.Z = pz; d.Water = water; d.Dice = rnd.NextDouble(); d.Life = (water ? .85 : .36) * (.8 + .4 * d.Dice); d.Size = (water ? .13 : .085) * (.75 + .5 * rnd.NextDouble()); d.T = first ? rnd.NextDouble() * d.Life : 0;
            }
        }
    }
}
