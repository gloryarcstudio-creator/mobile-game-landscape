// The greenhouse (step U61), the prototype's ghFolk and updateGreenhouse's can. A resident (one at a time, 10..16 s)
// walks slowly up and down the aisle between the beds with a watering can, tipping it now and then so that water runs
// from the spout; the first watering (4 s in all) goes into the chronicle. In the evening the glass glows warm. The
// place is in Core/Folk.
using System;

namespace TerraMir.Core
{
    public sealed class Greenhouse
    {
        public double GhWater;                           // ghWater: seconds of watering in all
        readonly Folk folk;

        public Greenhouse(Folk folk)
        {
            this.folk = folk;
            folk.GhFolk = GhFolk;
        }

        // ghFolk(f, dt, t)
        public void GhFolk(Folk.Person f, double dt, double t)
        {
            double u = Math.Sin(t * .35 + f.Ph) * .17;
            folk.BanLocal(f.RestC, 0, u, out f.X, out f.Z); f.Rot = f.GhR;
            GhWater += dt;
            if (GhWater > 4) folk.ChronOnce("gh1");
        }

        // how far the can is tipped (updateGreenhouse); water runs past .45
        public static double Pour(double t, double ph) => Math.Max(0, Math.Sin(t * 1.4 + ph)) * .75;
        public static double Stream(double pour) => Math.Min(1, (pour - .45) * 4);

        // the glass's warm glow (ghGlassMat.emissive), linear, by how far the evening has come
        public static void Glow(double eve, out double r, out double g, out double b) { r = .55 * eve; g = .42 * eve; b = .16 * eve; }
    }
}
