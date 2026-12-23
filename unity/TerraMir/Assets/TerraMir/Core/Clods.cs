// Clods and splashes (step U83), the prototype's clods with spawnClods, snowPuff and updateClods: 96 small cubes, the
// oldest giving way, each thrown up and falling (7.5 a second each second), tumbling and shrinking at the end of its short
// life. A splash (snowPuff) throws five pale ones low from a point: the children jumping in the puddles. Clods of earth
// (spawnClods), or spray where the cell is under water, fly up from a cell as the ground is dug (step U84). Bits of grass fly
// where the fox dives (step U163).
using System;

namespace TerraMir.Core
{
    public sealed class Clods
    {
        public const int CLOD_N = 96;
        public const double SIZE = .13;                  // BoxGeometry(.13, .13, .13)
        public static readonly int[] CLOD_COLS = { 0x8a6a47, 0x9c7a52, 0x6f9a52 };
        public const int SPLASH_COL = 0xe6f6f8;

        public sealed class Clod { public double X, Y = -9, Z, Vx, Vy, Vz, A = 1, L = 1, S = 1, Sc; public int Col = 0x8a6a47; }

        public readonly Clod[] P = new Clod[CLOD_N];
        public int I;                                    // clodI: the last one thrown
        public double Live = .1;                         // clodLive: how long they still fly

        readonly Random rnd;
        double R() => rnd.NextDouble();

        public Clods(int seed = 107) { rnd = new Random(seed); for (int k = 0; k < CLOD_N; k++) P[k] = new Clod(); }

        Clod Next() { I = (I + 1) % CLOD_N; return P[I]; }

        // spawnClods(c): five from the cell (two on fast graphics)
        public void Spawn(LandShape land, int c, bool fast = false)
        {
            int i = c % land.W, j = c / land.W, n = fast ? 2 : 5;
            bool wet = land.Heights[c] < 2;
            for (int q = 0; q < n; q++)
            {
                var pt = Next();
                double x = i + .2 + R() * .6, z = j + .2 + R() * .6, a = R() * 6.28, sp = .5 + R() * .9;
                pt.X = x + TerraMath.Wdx(x, z); pt.Z = z + TerraMath.Wdz(x, z); pt.Y = Math.Max(land.CurY[c], LandShape.WATER) + .05;
                pt.Vx = Math.Cos(a) * sp; pt.Vz = Math.Sin(a) * sp; pt.Vy = 2 + R() * 1.8; pt.A = 0; pt.L = .55 + R() * .35; pt.S = .7 + R() * .9;
                pt.Col = wet ? SPLASH_COL : CLOD_COLS[(int)Math.Floor(R() * 3)];
            }
            Live = 1.2;
        }

        // snowPuff(x, y, z): a splash (never cutting short the clods still in the air)
        public void Puff(double x, double y, double z)
        {
            for (int q = 0; q < 5; q++)
            {
                var pt = Next();
                double a = R() * 6.28, sp = .3 + R() * .5;
                pt.X = x; pt.Y = y; pt.Z = z; pt.Vx = Math.Cos(a) * sp; pt.Vz = Math.Sin(a) * sp; pt.Vy = .8 + R() * .8;
                pt.A = 0; pt.L = .35 + R() * .2; pt.S = .3 + R() * .3; pt.Col = SPLASH_COL;
            }
            Live = Math.Max(Live, .8);
        }

        // foxGrass336(x, y, z): eight bits of grass and earth thrown up where the fox dives (step U163). The prototype leaves
        // clodLive as it is, so its bits fly only while other clods do; here they always fly
        public static readonly int[] GRASS_COLS = { 0x6fae3a, 0x8cc152, 0x5a8f2e, 0x7a5a3a };   // FOX_GR336
        public void Grass(double x, double y, double z)
        {
            for (int q = 0; q < 8; q++)
            {
                var pt = Next();
                double a = R() * 6.28, sp = .25 + R() * .45;
                pt.X = x; pt.Y = y; pt.Z = z; pt.Vx = Math.Cos(a) * sp; pt.Vz = Math.Sin(a) * sp; pt.Vy = .7 + R() * .8;
                pt.A = 0; pt.L = .4 + R() * .25; pt.S = .18 + R() * .2; pt.Col = GRASS_COLS[q < 6 ? q % 3 : 3];
            }
            Live = Math.Max(Live, .7);
        }

        // one bit of a resident's work (step U656: a chip of wood), as the scene throws it
        public void Bit(double x, double y, double z, double vx, double vy, double vz, double life, double size, int colour)
        {
            var pt = Next(); pt.X = x; pt.Y = y; pt.Z = z; pt.Vx = vx; pt.Vy = vy; pt.Vz = vz; pt.A = 0; pt.L = life; pt.S = size; pt.Col = colour; Live = Math.Max(Live, 1);
        }

        // updateClods(dt): false when none is flying
        public bool Update(double dt)
        {
            if (Live <= 0) return false;
            Live -= dt;
            foreach (var pt in P)
            {
                pt.Sc = 0;
                if (pt.A < pt.L)
                {
                    pt.A += dt; pt.Vy -= 7.5 * dt; pt.X += pt.Vx * dt; pt.Y += pt.Vy * dt; pt.Z += pt.Vz * dt;
                    pt.Sc = pt.S * Math.Min(1, (1 - pt.A / pt.L) * 3);
                }
            }
            return true;
        }
    }
}
