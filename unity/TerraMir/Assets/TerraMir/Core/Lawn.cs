// Step U739: blades of grass and small flowers on the meadows. Where they grow: on what Land.shader paints as grass (Core/Turf), on level ground, not on paths, under houses, bridges or stairs,
// nor in a tree or a boulder. The meadow is not even: where its green is deep (Resources/TerraMir/Shaders/Meadow.cginc has the same noise) the grass stands thick, and where it is sunny flowers
// come up in families of one kind. What lies on sand, hill and snow comes from Core/Strewn when Bare is set (step U783). Everything follows from the cell alone, so the same blade stands in the same place in every game. Runtime/LawnView.cs draws it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed class Lawn
    {
        public const int SIDE = 6;                     // a patch is this many cells wide
        public const int GRASS = 0, DAISY = 1, BUTTERCUP = 2, CLOVER = 3, BELL = 4, POPPY = 5, CORNFLOWER = 6;
        public struct Sprig { public double X, Y, Z, Size, Turn, Wood, Ash; public int Kind, Cell; public bool Crag; }     // Wood: how much of the forest's darker green, 0 to 1; Cell: its cell in the patch; Ash: a stone of the volcano, 0 to 1 (step U972); Crag: in the turf of the crags (step U1114)

        const double LOW = 1.12;                       // step U983: the meadows of the lowlands (Core/Turf.Dry) lie lower than any beach does elsewhere
        public const int MANY = 13;                           // flowers in a cell of a field (Core/Glades)
        const double LEVEL = .085, REACH = .14;        // the ground may rise by this much within this far
        readonly LandShape land; readonly Func<int, bool> green, hidden;
        readonly double[] weights = new double[4];
        public Strewn Bare;                            // null: nothing but grass
        public Undergrowth Under;                      // step U956: the plants of the warm lands, or null
        public Verge Rim;                              // step U1128: grass wherever the shader lays turf on the slope to the beach, or null

        public int Wide => (land.W + SIDE - 1) / SIDE;
        public int Deep => (land.H + SIDE - 1) / SIDE;

        public Lawn(LandShape land, Func<int, bool> green, Func<int, bool> hidden) { this.land = land; this.green = green; this.hidden = hidden; }

        static double Hash(double x, double y) { x *= .1031; y *= .11369; x -= Math.Floor(x); y -= Math.Floor(y); double d = x * (y + 19.19) + y * (x + 19.19); x += d; y += d; double r = x * y; return r - Math.Floor(r); }
        public static double Noise(double x, double y)
        {
            double i = Math.Floor(x), j = Math.Floor(y), f = x - i, g = y - j; f = f * f * (3 - 2 * f); g = g * g * (3 - 2 * g);
            double a = Hash(i, j), b = Hash(i + 1, j), c = Hash(i, j + 1), d = Hash(i + 1, j + 1); return (a + (b - a) * f) * (1 - g) + (c + (d - c) * f) * g;
        }
        // how sunny the meadow is at a place of the world, 0 to 1 (z as the shader sees it, turned round)
        public static double Sunny(double x, double z) => Noise(x * .34 + 7.3, -z * .34 + 7.3) * .62 + Noise(x * .91 + 3.1, -z * .91 + 19.7) * .38;
        static double Own(int c, int q) { double s = Math.Sin(c * 12.9898 + q * 78.233) * 43758.5453; return s - Math.Floor(s); }

        public bool Grows(int c) => c >= 0 && c < land.N && green(c) && land.Bld[c] == 0 && land.Path[c] == 0 && land.BridgeAt[c] == 0 && land.StairCell[c] == 0 && land.Obj[c] != Flora.T_BOULDER && land.Obj[c] != Flora.T_ARCH && !hidden(c);

        bool Tilled(int c) => Under != null && land.Acre != null && Under.Jungle(c) && land.Acre.Contains(c);      // step U968: the ferns and heliconias of a cell that is ploughed are cleared away, and come back when it lies fallow

        // what the grass of a cell depends on: whether it grows there, what stands on it and the heights around; the cells of a patch by rows, 0: nothing grows. Returns whether one has changed
        public bool State(int patch, int[] was)
        {
            bool changed = false; int i0 = patch % Wide * SIDE, j0 = patch / Wide * SIDE;
            for (int k = 0; k < SIDE * SIDE; k++)
            {
                int i = i0 + k % SIDE, j = j0 + k / SIDE, s = 0; if (i < land.W && j < land.H && (Grows(land.Idx(i, j)) || Bare != null && Bare.Lies(land.Idx(i, j)))) unchecked { s = 17 + land.Obj[land.Idx(i, j)]; for (int q = 0; q < 9; q++) { int a = i + q % 3 - 1, b = j + q / 3 - 1; s = s * 31 + (land.Inb(a, b) ? land.Heights[land.Idx(a, b)] : -9); } if (s == 0) s = 1; }
                if (s != 0 && i < land.W && j < land.H && land.Heights[land.Idx(i, j)] == 2 && Grows(land.Idx(i, j))) unchecked { s = s * 31 + 3; }      // step U983: grass, or the beach since somebody has dug a pond beside it
                if (s != 0 && land.Heights[land.Idx(i, j)] == 2 && Bare != null && Bare.Lies(land.Idx(i, j)) && Bare.Alpine(land.Idx(i, j))) unchecked { s = s * 31 + 7; }      // step U1114
                if (s != 0 && Rim != null && land.Heights[land.Idx(i, j)] <= 3) unchecked { s = s * 31 + Rim.Key(land.Idx(i, j)); }      // step U1128
                if (s != 0 && land.Swept != null && land.Swept(land.Idx(i, j))) unchecked { s = s * 31 + 9; }      // step U1259
                if (s != 0 && land.Stream != null) unchecked { s = s * 31 + land.Stream.Key(land.Idx(i, j)); }   // step U891
                if (s != 0 && land.Lava != null) unchecked { s = s * 31 + land.Lava.Key(land.Idx(i, j)); }       // step U972
                if (s != 0 && Under != null && Under.Thorny(land.Idx(i, j))) unchecked { s = s * 31 + 1; }          // step U956
                if (s != 0 && Under != null && Glades.Golden(land, land.Idx(i, j)) > 0) unchecked { s = s * 31 + 4; }          // step U985
                if (s != 0 && Under != null && Glades.Torches(land, land.Idx(i, j)) > 0) unchecked { s = s * 31 + 6; }          // step U1011
                if (s != 0 && land.ByYard(land.Idx(i, j))) unchecked { s = s * 31 + 5; }          // step U987
                if (s != 0 && Tilled(land.Idx(i, j))) unchecked { s = s * 31 + 2; }          // step U968
                if (was[k] != s) { was[k] = s; changed = true; }
            }
            return changed;
        }

        public void Fill(int patch, List<Sprig> into)
        {
            into.Clear(); int i0 = patch % Wide * SIDE, j0 = patch / Wide * SIDE;
            for (int j = j0; j < Math.Min(land.H, j0 + SIDE); j++) for (int i = i0; i < Math.Min(land.W, i0 + SIDE); i++)
            {
                int c = land.Idx(i, j); if (land.Swept != null && !Grows(c) && land.Swept(c)) continue; if (!Grows(c)) { Bare?.Fill(c, (j - j0) * SIDE + i - i0, into); if (Under != null && Bare != null && Bare.Lies(c)) Under.Fill(c, (j - j0) * SIDE + i - i0, into); continue; } bool low = Rim != null && land.Heights[c] <= 3; if (low) Rim.Look(c);
                double sun = Sunny(i + .5, j + .5), family = Noise(i * .27 + 61, j * .27 + 23); LandSurface.BayWeights(i + .5, j + .5, weights, land.ArtRevision); double wood = weights[1];
                int tufts = 4 + (int)Math.Round((1 - sun) * 7 + Own(c, 1) * 2), flowers = family > .46 && wood < .5 && !(Under != null && Under.Jungle(c)) ? (int)(Own(c, 2) * 3 + sun * 4) : 0, kind = DAISY + (int)(Noise(i * .11 + 5, j * .11 + 88) * 15.99) % 4;
                double rich = Glades.Rich(land, c, out int field); if (rich > 0) { flowers = Math.Max(flowers, (int)Math.Round(rich * MANY)); kind = field; }      // step U983
                for (int q = 0; q < tufts + flowers; q++)
                {
                    double x = i + Own(c, q * 5 + 11), z = j + Own(c, q * 5 + 12); if (land.Obj[c] != 0 && Math.Abs(x - i - .5) + Math.Abs(z - j - .5) < .5) continue; if (land.Stream != null && land.Stream.Wet(x, z) || land.Lava != null && land.Lava.Wet(x, z)) continue; double y = land.SampleY(x, z); if (low ? y < LOW || Rim.Sand(x + TerraMath.Wdx(x, z), z + TerraMath.Wdz(x, z), y) > Verge.TURF : y < (land.Heights[c] == 2 ? LOW : Turf.BEACH + .04)) continue;
                    if (Math.Abs(land.SampleY(x + REACH, z) - y) > LEVEL || Math.Abs(land.SampleY(x - REACH, z) - y) > LEVEL || Math.Abs(land.SampleY(x, z + REACH) - y) > LEVEL || Math.Abs(land.SampleY(x, z - REACH) - y) > LEVEL) continue;
                    into.Add(new Sprig { X = x + TerraMath.Wdx(x, z), Y = y, Z = z + TerraMath.Wdz(x, z), Size = .72 + .56 * Own(c, q * 5 + 13), Turn = Math.PI * 2 * Own(c, q * 5 + 14), Wood = wood, Kind = q < tufts ? GRASS : Own(c, q * 5 + 15) < .82 ? kind : DAISY, Cell = (j - j0) * SIDE + i - i0 });
                }
                if (!Tilled(c)) Under?.Fill(c, (j - j0) * SIDE + i - i0, into, true);
            }
        }
    }
}
