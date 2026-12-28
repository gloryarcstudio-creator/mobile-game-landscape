// Step U1010: lanterns that burn in the evening where nothing had shone: on the crate before the explorers' tent, under the roof of the watchtower, on the bird watchers' table and in their lookout. The lantern is
// like the night watchman's (Core/Household), but plainer, for it is seen from further away, and its glass has the one colour that Quayside.Lamp looks for: that colour glows and lights the ground, the walls
// and whoever stands there.
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const int GLOWS = 0xffe9a8; public const double HANGS = .0890;                // the colour of its glass; how far its foot is under the point it hangs from (at size 1)
        public static void WatchLamp(Sculpt m)
        {
            double[] iron = C(.040, .038, .042); var glow = Evening.Lin(GLOWS); const int N = 8; double[,] rim = { { .0120, -.0800 }, { .0200, -.0760 }, { .0205, -.0480 }, { .0110, -.0320 } }; int from = m.Count, rows = rim.GetLength(0);
            for (int k = 0; k < rows; k++) for (int s = 0; s < N; s++) { double a = 2 * Math.PI * s / N; m.Corner(C(Math.Sin(a) * rim[k, 0], rim[k, 1], Math.Cos(a) * rim[k, 0]), C(Math.Sin(a), 0, Math.Cos(a)), glow, 1); }
            for (int k = 0; k + 1 < rows; k++) for (int s = 0; s < N; s++) { int a = from + k * N + s, b = from + k * N + (s + 1) % N; m.Face(a, b, b + N); m.Face(a, b + N, a + N); }
            // its foot, its hood, four bars and the ring it hangs by
            Turn(m, new[,] { { .0250, -.0890 }, { .0280, -.0855 }, { .0210, -.0795 }, { 0, -.0790 } }, N, (k, w) => Lit(iron, k == 1 ? 2.2 : 1.1)); Turn(m, new[,] { { .0290, -.0335 }, { .0305, -.0310 }, { .0120, -.0220 }, { .0055, -.0165 }, { 0, -.0160 } }, N, (k, w) => Lit(iron, k == 1 ? 2.6 : 1.3));
            for (int k = 0; k < 4; k++) { double a = Math.PI / 4 + k * Math.PI / 2, x = .0236 * Math.Cos(a), z = .0236 * Math.Sin(a); m.Stick(new[] { C(x, -.0325, z), C(x, -.0835, z) }, Even(2, .0025), iron, t => 1.4, 4); }
            var ring = new double[9][]; for (int k = 0; k < 9; k++) { double a = 2 * Math.PI * k / 8; ring[k] = C(.0145 * Math.Cos(a), -.0070 + .0145 * Math.Sin(a), 0); } m.Stick(ring, Even(9, .0022), iron, t => 1.6, 4);
        }
        // what stands in these yards of the restored places; q: a part of the page's model beside which a lantern belongs
        internal static void Watching(Sculpt m, string type, Sculpt.Part q)
        {
            if (q.Faces != 12) return; bool At(double x, double y, double z) => Math.Abs(q.Mid(0) - x) < .03 && Math.Abs(q.Mid(1) - y) < .03 && Math.Abs(q.Mid(2) - z) < .03;
            if (type == "tower" && At(0, 1.62, 0)) Ornaments.Put(m, WatchLamp, C(0, 2.2300, .3000), 2.60, .3);
            else if (type == "birdst" && At(.60, .32, .25)) Ornaments.Put(m, WatchLamp, C(.7600, .3400 + HANGS * 1.50, .1800), 1.50, .5);
            else if (type == "birdst" && At(-1.05, 2.0, -.15)) { m.Stick(new[] { C(-.7200, 2.5500, .1800), C(-.7200, 2.6700, .1800) }, Even(2, .0045), WROUGHT, t => 1.3, 5); Ornaments.Put(m, WatchLamp, C(-.7200, 2.5600, .1800), 1.90, .2); }      // step U1051: at a corner; in the middle it hung before the watcher's eyes
        }
    }
}
