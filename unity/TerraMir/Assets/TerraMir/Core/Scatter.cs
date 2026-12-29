// Step U1081: what flies up when somebody digs, chops, jumps in a puddle or dives nose first into the grass (Core/Clods). It was one small cube in many colours; now each thing has its own shape: a lump of earth with
// crumbs, a tuft of torn blades, a drop that flies with its round end first, a splinter of wood. As large as the cube was, so that Core/Clods keeps its sizes.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Scatter
    {
        public const int EARTH = 0, GRASS = 1, DROP = 2, CHIP = 3, KINDS = 4;
        // what a bit is by its colour: green is grass, bluish white is water, straw and sawn wood are chips, the rest is earth
        public static int Kind(int rgb)
        {
            int r = rgb >> 16 & 255, g = rgb >> 8 & 255, b = rgb & 255; return g > r + 12 && g > b + 24 ? GRASS : b >= r && Math.Min(r, b) > 120 ? DROP : r > 170 && g > 120 && r > b + 24 ? CHIP : EARTH;
        }
        // its shape; a drop's round end is at +y, the way it flies. The colours are shades of white: the bit's own colour goes over them
        public static void Shape(int kind, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            var m = new Sculpt(pos, nor, col, tri); switch (kind) { case GRASS: Herds.Tornblades(m); break; case DROP: Herds.Waterdrop(m); break; case CHIP: Herds.Woodchip(m); break; default: Herds.Earthlump(m); break; }
        }
    }

    public static partial class Herds
    {
        static readonly double[] BARE = { 1, 1, 1 };
        internal static void Earthlump(Sculpt m)
        {
            // a broken lump: a ball of few corners pushed in and out
            void Lump(double[] o, double r, int seed)
            {
                const int A = 7, U = 4; int from = m.Count, first = m.Tri.Count; for (int u = 0; u <= U; u++) for (int k = 0; k < A; k++) { double a = Math.PI * u / U, w = 2 * Math.PI * (k + .5 * (u % 2)) / A; var d = C(Math.Sin(a) * Math.Cos(w), Math.Cos(a), Math.Sin(a) * Math.Sin(w)); double q = r * (u == 0 || u == U ? .86 : .80 + .42 * Sculpt.Dice(u * 7 + k, seed)); m.Corner(C(o[0] + d[0] * q, o[1] + d[1] * q * .86, o[2] + d[2] * q), d, BARE, .82 + .30 * Sculpt.Dice(u * 5 + k, seed + 3)); }
                for (int u = 0; u < U; u++) for (int k = 0; k < A; k++) { int a = from + u * A + k, b = from + u * A + (k + 1) % A; m.Face(a, b, a + A); m.Face(b, b + A, a + A); } m.Light(from, first);
            }
            Lump(C(0, 0, 0), .066, 21); Lump(C(.098, .030, .024), .026, 22); Lump(C(-.052, -.036, .086), .020, 23); Lump(C(-.040, .078, -.058), .016, 24);
        }
        // five torn blades that hold together at one end, each bent its own way, seen from both sides
        internal static void Tornblades(Sculpt m)
        {
            for (int k = 0; k < 5; k++)
            {
                double w = 2 * Math.PI * k / 5 + .4 * Sculpt.Dice(k, 31), lean = .35 + .5 * Sculpt.Dice(k, 32), l = .150 + .080 * Sculpt.Dice(k, 33), half = .0125 + .0050 * Sculpt.Dice(k, 34); double[] side = { Math.Cos(w), 0, -Math.Sin(w) }; const int N = 4;
                foreach (int s in new[] { -1, 1 })
                {
                    int f = m.Count; for (int i = 0; i <= N; i++) { double t = i / (double)N, bend = lean * (.4 + 1.1 * t), y = l * t * Math.Cos(bend * .7) - .080, out_ = l * t * Math.Sin(bend * .8) + .006, wide = half * (i == N ? .08 : 1 - .45 * t * t); var n = Sculpt.Unit(C(s * Math.Sin(w) * Math.Cos(bend), -s * Math.Sin(bend), s * Math.Cos(w) * Math.Cos(bend))); foreach (int e in new[] { -1, 1 }) m.Corner(C(Math.Sin(w) * out_ + side[0] * wide * e, y, Math.Cos(w) * out_ + side[2] * wide * e), n, BARE, .78 + .34 * t + .06 * e); }
                    for (int i = 0; i < N; i++) { int a = f + i * 2; m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); }
                }
            }
        }
        // a drop with its thin tail behind, and two small ones that fly beside it
        internal static void Waterdrop(Sculpt m)
        {
            void Drop(double[] o, double r, double tail) => Ornaments.Put(m, q => Turn(q, new[,] { { 0, -tail }, { r * .16, -tail * .72 }, { r * .42, -tail * .42 }, { r * .80, -r * .45 }, { r, 0 }, { r * .90, r * .46 }, { r * .55, r * .84 }, { 0, r } }, 9, (k, w) => Lit(BARE, .86 + .035 * k)), o, 1); Drop(C(0, 0, 0), .050, .125); Drop(C(.074, -.050, .018), .020, .046); Drop(C(-.046, -.078, -.052), .015, .034);
        }
        // a splinter, curled as the plane or the saw leaves it, thick enough to be seen on its edge
        internal static void Woodchip(Sculpt m)
        {
            const int N = 6; double[] At(int i, double y, double e) { double t = i / (double)N - .5, w = t * 1.7, r = .118; return C(Math.Sin(w) * (r + y), (Math.Cos(w) - .80) * (r + y), e * (.036 - .020 * Math.Abs(t) + (e > 0 ? .008 * Math.Sin(i * 2.6) : 0))); }
            foreach (int s in new[] { -1, 1 }) { int f = m.Count; for (int i = 0; i <= N; i++) { double w = (i / (double)N - .5) * 1.7; foreach (int e in new[] { -1, 1 }) m.Corner(At(i, s * .0080, e), C(s * Math.Sin(w), s * Math.Cos(w), 0), BARE, (s > 0 ? 1.02 : .84) + .06 * (i % 2)); } for (int i = 0; i < N; i++) { int a = f + i * 2; m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); } }
            foreach (int e in new[] { -1, 1 }) { int f = m.Count; for (int i = 0; i <= N; i++) foreach (int s in new[] { -1, 1 }) m.Corner(At(i, s * .0080, e), C(0, 0, e), BARE, .80); for (int i = 0; i < N; i++) { int a = f + i * 2; m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); } }
            foreach (int i in new[] { 0, N }) { double w = (i / (double)N - .5) * 1.7; int q = i == 0 ? -1 : 1, f = m.Count; foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) m.Corner(At(i, s * .0080, e), C(q * Math.Cos(w), -q * Math.Sin(w), 0), BARE, .80); m.Face(f, f + 1, f + 2); m.Face(f + 1, f + 3, f + 2); }
        }
    }
}
