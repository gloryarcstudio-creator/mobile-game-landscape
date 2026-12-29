// Step U1128: the lawn on the slope between the meadows and the beach. The land shader lays turf there wherever the sand has thinned out, but the grass of Core/Lawn came up only above the height of a beach, and
// that was a hair above the third terrace (1.80), so the whole of it round every island was bare as a billiard cloth, and here and there a daisy stood on the sand. Now each blade asks for its own place, by the shader's sum, how much of it is sand.
using System;

namespace TerraMir.Core
{
    public sealed class Verge
    {
        public const double TURF = .46;                // so much sand and no more under a blade of grass
        readonly LandShape land; readonly Turf turf;
        readonly double[] dry = new double[9]; int around = -1;

        public Verge(LandShape land, Turf turf) { this.land = land; this.turf = turf; }

        // what its turf hangs on besides the heights around it: how far the water is
        public int Key(int c) => (int)(turf.Dry(c) * 16);

        // Look at a cell first; then how much sand there is at a place of the world in it or beside it, as high as this: Land.shader, `shore`
        public void Look(int c) { around = c; int i = c % land.W, j = c / land.W; for (int k = 0; k < 9; k++) { int a = Math.Max(0, Math.Min(land.W - 1, i + k % 3 - 1)), b = Math.Max(0, Math.Min(land.H - 1, j + k / 3 - 1)); dry[k] = turf.Dry(land.Idx(a, b)); } }
        public double Sand(double x, double z, double y)
        {
            double macro = Lawn.Noise(x * .23, -z * .23) - .5, shore = 1 - TerraMath.SStep(1.09, Turf.BEACH + macro * .32, y); if (shore <= 0) return 0;
            double u = Math.Max(0, Math.Min(1.999, x - around % land.W + .5)), v = Math.Max(0, Math.Min(1.999, z - around / land.W + .5)); int p = (int)u, q = (int)v; u -= p; v -= q; int k = q * 3 + p;
            double inland = (dry[k] * (1 - u) + dry[k + 1] * u) * (1 - v) + (dry[k + 3] * (1 - u) + dry[k + 4] * u) * v; return shore * (1 - TerraMath.SStep(.12, .88, inland) * TerraMath.SStep(1.0, 1.12, y));
        }
    }
}
