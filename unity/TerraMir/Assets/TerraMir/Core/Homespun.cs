// Step U1143: which corners of the figures (Core/Townsfolk) are cloth, and how its threads lie there: so many round the limb, so far up it (Shaders/Linen.cginc draws them on a walk).
using System;

namespace TerraMir.Core
{
    public static class Homespun
    {
        public const double THREAD = .0036;      // how thick a thread is
        // leather and brass are no cloth, in whatever shade
        static readonly double[][] OTHER = { Herds.HIDE, Herds.CLASP };
        static bool Cloth(MeshData d, int k, bool dyed)
        {
            if (d.own[k] < .5f) return true; if (dyed) return false; double r = d.col[k * 3], g = d.col[k * 3 + 1], b = d.col[k * 3 + 2]; if (r < 1e-6) return false;
            foreach (var o in OTHER) if (Math.Abs(g / r - o[1] / o[0]) < .012 && Math.Abs(b / r - o[2] / o[0]) < .012) return false; return true;
        }
        // wide: half the limb where it is widest; along: how far up the cloth a height lies (null: as far as it is high); dyed: only what takes the person's colour is cloth, the rest is boots
        internal static MeshData Woven(MeshData d, double wide, Func<double, double> along = null, bool dyed = false, Func<double, double, double, double> aside = null)
        {
            float round = (float)Math.Round(2 * Math.PI * wide / THREAD); d.twig = new float[d.n * 3];
            for (int k = 0; k < d.n; k++) if (Cloth(d, k, dyed)) { double y = d.pos[k * 3 + 1]; d.twig[k * 3] = round; d.twig[k * 3 + 1] = (float)(((along == null ? y : along(y)) - (aside == null ? 0 : aside(d.pos[k * 3], y, d.pos[k * 3 + 2]))) / THREAD); d.twig[k * 3 + 2] = 1; } else d.twig[k * 3] = round;
            return d;
        }
    }
}
