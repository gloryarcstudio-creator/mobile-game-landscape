// The pumpkin bed (step U910). On the page its pumpkins grow with the seasons; this game keeps the summer, and nothing but the first leaves ever stood on it. Now each bed goes round on its own in 18 minutes: leaves, small green
// pumpkins, large ones that turn orange, and then they have been picked and the next ones begin. Beds beside each other are not at the same point.
using System;

namespace TerraMir.Core
{
    public sealed class PumpkinPatch : ResidentScene
    {
        public const int T_PUMPKINS = 37, MANY = 60; public const double ROUND = 1080, SPROUTS = .12, RIPE = .62, PICKED = .95;
        public static readonly double[][] SPOTS = { new[] { -.19, -.13, 1.0 }, new[] { .19, -.15, .86 }, new[] { .0, .03, 1.12 }, new[] { -.17, .17, .84 }, new[] { .20, .17, .98 } };     // x, z, how large
        const double SOIL_Y = .092;
        protected override string Hook => "pmk37";
        public readonly Part Green, Orange;
        public PumpkinPatch(LandShape land, Lands lands, Construction sites, Folk folk, int seed = 37) : base(land, lands, sites, folk, seed) { X = Z = -1e3; Green = NewPart("rs_pmk_green", MANY * 5, true); Orange = NewPart("rs_pmk_ripe", MANY * 5, true); }

        // where in its round the bed on this cell is, 0..1
        public static double At(int c, double t) { double w = t / ROUND + c * .6180339887; return w - Math.Floor(w); }
        // how large the k-th pumpkin is, 0..1, and whether it has turned orange
        public static double Large(double round, int k, out bool ripe) { double late = k * .02; ripe = round > RIPE + late; if (round < SPROUTS + late || round >= PICKED) return 0; return .18 + .82 * SStep(0, 1, (round - SPROUTS - late) / (RIPE - SPROUTS)); }

        public override void Update(double dt, double t)
        {
            Hide();
            foreach (int c in folk.CellsOf(T_PUMPKINS))
            {
                if (lands.Hidden(c)) continue; double round = At(c, t), x = c % land.W + .5, z = c / land.W + .5; if (round < SPROUTS || round >= PICKED) continue; var at = M4.Mul(M4.T(x + TerraMath.Wdx(x, z), land.CurY[c], z + TerraMath.Wdz(x, z)), M4.RY(folk.DecRot(c)));
                for (int k = 0; k < SPOTS.Length; k++) { double s = Large(round, k, out bool ripe) * SPOTS[k][2]; if (s > 0) (ripe ? Orange : Green).Add(M4.Mul(at, M4.T(SPOTS[k][0], SOIL_Y, SPOTS[k][1]), M4.RY(k * 2.3 + c), M4.S(s, s, s))); }
            }
        }
    }
}
