// The stars mirrored in the water (step U627), the prototype's updateStars: a hundred and fifty lights on open water, always on the same places by the hash,
// that twinkle each in its own time; they come out as it grows dark and rain hides them.
using System;

namespace TerraMir.Core
{
    public sealed class WaterStars : ResidentScene
    {
        public const int MANY = 150;                   // STAR_N
        protected override string Hook => "waterstars";
        readonly double[][] at = new double[MANY][];   // starPos, starPh
        int n; double again;
        public double Bright;                          // starMat.opacity
        public readonly Points Stars;

        public WaterStars(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 629) : base(land, lands, sites, folk, seed)
        {
            X = Z = -1e3; Stars = NewPoints(MANY, 5); Stars.Pixels = true;
        }

        // the first of 6000 places by the hash that are water; looked for again every five seconds, for the land may have changed
        void Place()
        {
            n = 0;
            for (int q = 0; q < 6000 && n < MANY; q++)
            {
                double x = .5 + TerraMath.Hash(q * 1.7 + .3, 3.1) * (land.W - 1), z = .5 + TerraMath.Hash(q * 2.3 + .1, 7.7) * (land.H - 1); int c = CellAt(x, z);
                if (land.Heights[c] > 1 || land.BridgeAt[c] != 0 || lands.Hidden(c)) continue;
                at[n++] = new[] { x + TerraMath.Wdx(x, z), LandShape.WATER + .03, z + TerraMath.Wdz(x, z), (float)(TerraMath.Hash(q * .7, 9.9) * 6.28) };
            }
        }

        public override void Update(double dt, double t)
        {
            Stars.N = 0; double k = Math.Max(0, Math.Min(1, (EveNow - .4) * 2.4)) * (1 - Wet); Bright = k * .95; if (k <= .01) return;
            if ((again -= dt) <= 0) { again = 5; Place(); }
            for (int i = 0; i < n; i++)
            {
                double b = .45 + .55 * Math.Max(0, Math.Sin(t * (.9 + i % 7 * .23) + at[i][3])); Stars.Add(at[i][0], at[i][1], at[i][2], b, b * .96, b * .82);
            }
            Stars.Alpha = Bright;
        }
    }
}
