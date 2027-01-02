// Step U1281: how much ground a decoration takes, as a round place about the middle of its cell. Residents went straight through a statue, a well or a bed of flowers wherever a lane is full of them, for a way may
// lead through such a cell when there is none beside it. Core/Elbows goes round what stands here as it does round a trunk. 0: one walks under it, over it or beside it anyway (an arch, a rope of flags, a jetty)
namespace TerraMir.Core
{
    public static class Footprints
    {
        public const double MOST = .42;      // no wider: there has to be room for a walker beside it in its own cell
        static readonly double[] WIDE = Made();
        static double[] Made()
        {
            var r = new double[256]; void Put(double wide, params int[] kinds) { foreach (int t in kinds) r[t] = wide; }
            Put(.07, 11, 19, 20, 39, 42, 46); Put(.12, 23, 49, 87); Put(.18, 16, 21, 31, 47, 50, 52, 56, 64, 90); Put(.24, 17, 26, 30, 38, 41, 43, 57, 69, 94); Put(.28, 12, 13, 18, 29, 61, 67, 70, 71, 82); Put(.30, 48, 89);
            Put(.34, 10, 15, 22, 25, 28, 33, 40, 54, 55, 62, 68, 72, 73, 75, 76, 91, 34, 44, 80, 92); Put(.38, 27, 35, 37, 45, 53, 58, 59, 60, 78, 79, 81, 83, 84, 88); Put(.40, 51, 63, 65, 74, 85, 93);
            for (int t = Statues.FIRST; t < Souvenirs.FIRST; t++) r[t] = .30; for (int t = Souvenirs.FIRST; t < Trophies.FIRST; t++) r[t] = .32; for (int t = Trophies.FIRST; t < Trophies.FIRST + Trophies.LIST.Length; t++) r[t] = .34; return r;
        }
        public static double Of(int t) => t >= 0 && t < WIDE.Length ? WIDE[t] : 0;
    }
}
