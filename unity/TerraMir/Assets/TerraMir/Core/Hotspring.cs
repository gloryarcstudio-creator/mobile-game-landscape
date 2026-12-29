// Step U1102: the warm spring at the foot of the smoking hill. On the page a flat turquoise disc with a lighter one on it and nine grey balls round it. Here what such springs build for themselves: a bowl of pale sinter
// with a scalloped rim, steps below it like those of a stair, stained yellow and rust where the warm water runs over, and stones that lay there before. The water is a sheet of its own (Water, Shaders/Spring): a deep
// blue eye and the bright rings of what lives in water of just the right warmth. As large as before, the same middle; it is not laid out over the ground (Spreads.Lies), for water stands level: it has a skirt instead.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const double SPRINGLEVEL = .0395, SPRINGWIDE = .474;      // the water's height over the middle, and how far it goes at most: under the rim
        const int SPRINGAROUND = 72;
        // how far the rim lies that way (1: on average), and how the steps bulge: every step has its own scallops
        static double Springrim(double w) => 1 + .045 * Math.Sin(2 * w + .6) + .030 * Math.Sin(3 * w + 2.1) + .014 * Math.Sin(7 * w + 4);
        static double Scallop(double w, int n, double p) => Math.Abs(Math.Sin((w + .22 * Math.Sin(3 * w + p)) * n / 2 + p));
        // how far, how high, how much of the scallops, how light; the first is under the water, the last deep in the ground
        static readonly double[,] SPRINGBED =
        {
            { .380, .0080, 0, .70 }, { .430, .0260, .2, .84 }, { .452, .0400, .4, 1.0 }, { .468, .0490, .6, 1.12 }, { .486, .0505, .8, 1.10 }, { .500, .0455, 1, 1.0 }, { .506, .0290, 1, .78 },
            { .530, .0275, 1.3, .98 }, { .545, .0290, 1.4, 1.10 }, { .553, .0240, 1.5, .98 }, { .557, .0120, 1.5, .76 }, { .580, .0105, 1.6, .96 }, { .594, .0115, 1.7, 1.05 }, { .602, .0060, 1.8, .92 }, { .612, -.0200, 1.8, .74 }, { .640, -.1600, 1.5, .60 },
        };

        static void Hotspring(Sculpt m)
        {
            double[] sinter = C(.74, .68, .55), cream = C(.86, .83, .74), straw = C(.80, .56, .17), rust = C(.52, .20, .06), grey = C(.40, .36, .30); int rows = SPRINGBED.GetLength(0), from = m.Count, first = m.Tri.Count;
            for (int r = 0; r < rows; r++) for (int k = 0; k < SPRINGAROUND; k++)
            {
                double w = 2 * Math.PI * k / SPRINGAROUND, scallop = SPRINGBED[r, 2], bulge = (r < 7 ? Scallop(w, 11, .4) : r < 11 ? Scallop(w, 14, 1.3) : Scallop(w, 17, 2.2)) - .6, far = SPRINGBED[r, 0] * (r < 7 ? Springrim(w) : .5 + .5 * Springrim(w)) + .016 * scallop * bulge, y = SPRINGBED[r, 1] + (r > 2 && r < 14 ? .0022 * Math.Sin(5 * w + r) : 0);
                // where it runs over: two broad tongues and a narrow one; the colour lies on the faces of the steps and fades outwards
                double run = Math.Max(Math.Max(Tongue(w, .7, 1.0), .9 * Tongue(w, 3.4, .75)), .8 * Tongue(w, 5.2, .5)), speck = Sculpt.Dice(k * 7 + r, 3401), stain = run * (.45 + .55 * speck); bool face = r == 6 || r == 10 || r == 14;
                double[] c = Mix(r > 2 && r < 6 ? cream : sinter, grey, r > 12 ? .55 : r > 10 ? .22 : 0); c = Mix(c, straw, Math.Min(.92, stain * (r < 3 ? .5 : r < 12 ? 1.25 : .8))); c = Mix(c, rust, (face ? .75 : r < 2 ? .7 : r > 6 ? .22 : .10) * (.22 + .78 * run) * (.6 + .4 * speck));
                m.Corner(C(far * Math.Cos(w), y, far * Math.Sin(w)), C(0, 1, 0), c, SPRINGBED[r, 3] * (.95 + .08 * speck));
            }
            for (int r = 1; r < rows; r++) for (int k = 0; k < SPRINGAROUND; k++) { int a = from + (r - 1) * SPRINGAROUND + k, b = from + (r - 1) * SPRINGAROUND + (k + 1) % SPRINGAROUND; m.Lay(a, b, a + SPRINGAROUND); m.Lay(b, b + SPRINGAROUND, a + SPRINGAROUND); }
            m.Settle(first); m.Light(from, first);
            // the stones: a large one with its neighbours, two apart, a flat one with one foot in the water
            foreach (var (w, r, x, y, z, up, seed) in new[] { (2.35, .575, .098, .072, .080, .030, 11), (2.62, .590, .062, .046, .056, .022, 12), (2.08, .600, .052, .038, .046, .014, 13), (4.45, .580, .074, .050, .064, .022, 14), (4.70, .600, .044, .034, .040, .010, 15), (.02, .590, .060, .042, .070, .016, 16), (1.42, .610, .040, .030, .036, .006, 17), (5.75, .600, .046, .032, .052, .008, 18), (3.90, .520, .050, .026, .038, .042, 19) })
            {
                int own = m.Count; Cobble(m, C(r * Math.Cos(w), up, r * Math.Sin(w)), x, y, z, seed % 3 == 0 ? C(.235, .205, .175) : C(.170, .150, .130), 3400 + seed);
                // pale sinter as far as the water splashes, a little moss on the lee
                for (int k = own; k < m.Count; k++) { double h = m.Pos[k * 3 + 1], wet = 1 - Math.Max(0, Math.Min(1, (h - .030) / .026)), moss = Math.Max(0, m.Nor[k * 3 + 1] - .55) * Math.Max(0, Sculpt.Dice(k / 3, 3411 + seed) - .35) * 1.6; for (int i = 0; i < 3; i++) { double c = m.Col[k * 3 + i]; c += (sinter[i] * .82 - c) * .62 * wet; c += (C(.17, .22, .05)[i] - c) * Math.Min(.7, moss); m.Col[k * 3 + i] = c; } }
            }
            static double Tongue(double w, double at, double wide) { double d = Math.Abs(Math.IEEERemainder(w - at, 2 * Math.PI)) / wide; return d >= 1 ? 0 : (1 - d * d) * (1 - d * d); }
        }

        // a place on the water, from the middle of the spring as it is modelled, in the measure of the sheet: 1 at the rim
        public static void Springspot(double x, double z, out double u, out double v) { double k = 1 / (SPRINGWIDE * Springrim(Math.Atan2(z, x))); u = x * k; v = z * k; }

        // the sheet of water: corners x, y, z, and for the shader how far each is from the middle (1: at the rim) as x and z over the rim that way
        public static (float[] pos, float[] uv, int[] tri) Springwater()
        {
            const int ROWS = 6; int n = 1 + ROWS * SPRINGAROUND; var pos = new float[n * 3]; var uv = new float[n * 2]; var tri = new List<int>(); pos[1] = (float)SPRINGLEVEL;
            for (int r = 0; r < ROWS; r++) for (int k = 0; k < SPRINGAROUND; k++)
            {
                int v = 1 + r * SPRINGAROUND + k; double w = 2 * Math.PI * k / SPRINGAROUND, f = (r + 1.0) / ROWS, far = f * SPRINGWIDE * Springrim(w); pos[v * 3] = (float)(far * Math.Cos(w)); pos[v * 3 + 1] = (float)SPRINGLEVEL; pos[v * 3 + 2] = (float)(far * Math.Sin(w)); uv[v * 2] = (float)(f * Math.Cos(w)); uv[v * 2 + 1] = (float)(f * Math.Sin(w));
                int next = 1 + r * SPRINGAROUND + (k + 1) % SPRINGAROUND; if (r == 0) tri.AddRange(new[] { 0, next, v }); else { int a = v - SPRINGAROUND, b = next - SPRINGAROUND; tri.AddRange(new[] { a, b, v, b, next, v }); }
            }
            return (pos, uv, tri.ToArray());
        }
    }
}
