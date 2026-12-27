// Step U682: which cells the land shader paints as grass. In U455 the lowest terrace (level 2) is a sandy beach, and parts of the islands are sand, bare
// rock or snow, while the prototype's meadow is green down to the shore; the scenes and plants that came from it therefore mowed and grew on sand. The
// rule follows Land.shader: the beach band fades out below 1.77 over the ground's zero, then the climate of BayWeights. LandShape.Turf is null in the
// tests and in the older art, where any ground is green.
// Step U982: only a strip along the water is beach. Every lowland of the archipelago was sand from shore to shore, with elk, bison and firs standing in a desert; further inland the lowest terrace is a meadow now (in
// the hills bare rock). The strip is wider here and narrower there; Dry says how much of a cell the meadow has, the land shader has it as a picture of the cells (_Inland).
using System;

namespace TerraMir.Core
{
    public sealed class Turf
    {
        public const double BEACH = 1.77;              // Land.shader: shore
        const double MOST = .5;                        // more sand, rock or snow than this shows as such
        readonly LandShape land;
        readonly bool[] meadow;                        // by the climate alone; the height may change, this does not

        public Turf(LandShape land)
        {
            this.land = land; meadow = new bool[land.N]; var w = new double[4];
            for (int c = 0; c < land.N; c++)
            {
                LandSurface.BayWeights(c % land.W + .5, c / land.W + .5, w, land.ArtRevision);
                meadow[c] = w[0] < MOST && w[2] < MOST && w[3] < MOST;
            }
        }

        public bool Green(int c) => meadow[c] && (LandShape.LevelY(land.Heights[c]) > BEACH || land.Heights[c] == 2 && Dry(c) > .5);

        // how far inland a cell of land lies: 0 the beach, 1 far enough from the water for grass. In the water 0
        const int LOOK = 3; const double WIDE = 2.1, UNEVEN = 1.3, SOFT = .5;
        public double Dry(int c)
        {
            if (land.Heights[c] < 2) return 0; int i = c % land.W, j = c / land.W, least = 99;
            for (int b = -LOOK; b <= LOOK; b++) for (int a = -LOOK; a <= LOOK; a++) { int d = a * a + b * b; if (d < least && land.Inb(i + a, j + b) && land.Heights[land.Idx(i + a, j + b)] < 2) least = d; }
            double wide = WIDE + (Lawn.Noise(i * .27 + 5, j * .27 + 61) - .5) * UNEVEN; return TerraMath.SStep(wide - SOFT, wide + SOFT, Math.Sqrt(least));
        }

        // a place at the edge of a wood (Bear.Spot) for berries and brushwood: on grass when one of three tries finds it, else one above the water, else -1;
        // the shore cells of these islands slope into the sea
        public int Edge(Func<int> spot)
        {
            int dry = -1;
            for (int k = 0; k < 3; k++)
            {
                int c = spot(); if (c < 0) break;
                if (Green(c)) return c;
                if (dry < 0 && land.StandY(c % land.W + .5, c / land.W + .5) > LandShape.WATER + .15) dry = c;
            }
            return dry;
        }
    }
}
