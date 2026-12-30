// Step U807: the small beasts of wood and brook: hedgehog, squirrel, badger, raccoon, lynx, otter, beaver. On the page a hedgehog is a smooth brown ball, a squirrel's tail three balls on one another.
// Here the hedgehog has spines, light in the middle and dark at the root and the point; the squirrel a tail of hair and tufted ears; the badger its striped face and grizzled fur; the raccoon its mask
// and rings; the lynx whiskers of fur at its cheeks. As large as before, and what turns by itself (the raccoon's head, tail and legs, the legs of the lynx) turns about the same points.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // hair over a hide that lies along it, back from the nose: from..till rows, w0..w1 round it. slant: how far it stands off
        static void Pelt(Sculpt m, Hide h, double u0, double u1, double w0, double w1, int n, double length, double wide, Func<double, double, double[]> paint, int seed, double slant = .22, double fall = .15)
        {
            for (int k = 0; k < n; k++)
            {
                double u = u0 + (u1 - u0) * ((k * .7548777 + .3) % 1), w = w0 + (w1 - w0) * ((k * .5698403 + .7) % 1); double[] p = h.At(u, w), g = h.Out(u, w), b = Sculpt.Unit(Sculpt.Less(h.At(Math.Max(0, u - .2), w), h.At(Math.Min(h.N - 1, u + .2), w)));
                Lock(m, Plus(p, g, -.003), Sculpt.Unit(C(b[0] + g[0] * slant + .25 * (Sculpt.Dice(k, seed) - .5), b[1] + g[1] * slant - fall, b[2] + g[2] * slant)), g, length * (.75 + .5 * Sculpt.Dice(k, seed + 1)), wide * (.8 + .4 * Sculpt.Dice(k, seed + 2)), paint(u, w), .88 + .22 * Sculpt.Dice(k, seed + 3), .08);
            }
        }
        static void Whiskers(Sculpt m, double x, double y, double z, double length, double[] c, int n = 3) { foreach (int s in new[] { -1, 1 }) for (int k = 0; k < n; k++) { double up = .10 - .16 * k; m.Stick(new[] { C(x * s, y - .003 * k, z), C((x + length * .55) * s, y - .003 * k + length * up * .6, z + length * .05), C((x + length) * s, y - .003 * k + length * (up - .10), z - length * .16) }, new[] { .0008, .0006, .0003 }, c, t => 1, 3); } }
        // a paw: a low ball with toes in front
        static void Paw(Sculpt m, double x, double z, double r, double[] c, double[] claw, double height = .55) { Ball(m, x, r * height, z, r * .82, r * height, r * 1.15, c); for (int k = -1; k <= 1; k++) { Ball(m, x + k * r * .50, r * .36, z + r * (1.02 - .12 * Math.Abs(k)), r * .30, r * .36, r * .42, c); if (claw != null) m.Stick(new[] { C(x + k * r * .52, r * .40, z + r * 1.30), C(x + k * r * .56, r * .08, z + r * 1.62) }, new[] { r * .11, r * .03 }, claw, t => 1, 4); } }

        // ---- the hedgehog
        static void Spine(Sculpt m, double[] p, double[] d, double length, double wide, double[] root, double[] mid, double[] tip)
        {
            var a = Sculpt.Unit(Rounding.Cross(d, Math.Abs(d[1]) < .9 ? C(0, 1, 0) : C(1, 0, 0))); var b = Rounding.Cross(d, a); int from = m.Count; for (int r = 0; r < 2; r++) for (int k = 0; k < 3; k++) { double w = 2 * Math.PI * k / 3, x = Math.Cos(w), y = Math.Sin(w); var g = C(a[0] * x + b[0] * y, a[1] * x + b[1] * y, a[2] * x + b[2] * y); m.Corner(Plus(Plus(p, d, r == 0 ? 0 : length * .58), g, wide * (r == 0 ? 1 : .78)), C(g[0] + d[0] * .5, g[1] + d[1] * .5, g[2] + d[2] * .5), r == 0 ? root : mid); }
            int end = m.Corner(Plus(p, d, length), d, tip); for (int k = 0; k < 3; k++) { int n = (k + 1) % 3; m.Face(from + k, from + n, from + 3 + k); m.Face(from + n, from + 3 + n, from + 3 + k); m.Face(from + 3 + k, from + 3 + n, end); }
        }
        // its spines (the rest of it: Core/Smallfry): rows from the brow to the rump
        static void Quillcoat(Sculpt m, double[] dark, double[] straw)
        {
            var h = new Hide(new[,] { { -.074, .042, .020, .020, .020 }, { -.062, .044, .042, .034, .032 }, { -.030, .046, .057, .043, .038 }, { .008, .046, .0590, .044, .038 }, { .042, .046, .049, .037, .036 }, { .062, .046, .036, .028, .031 }, { .074, .045, .026, .021, .025 } });
            int n = 0; for (int row = 0; row < 15; row++) { double u = 5.55 - 5.35 * row / 14, w0 = -.22 + (row < 2 ? .42 - .2 * row : 0); int count = row < 2 ? 11 : row > 12 ? 13 : 19; for (int k = 0; k < count; k++, n++) { double w = w0 + (Math.PI - 2 * w0) * (k + .5 + .30 * (row % 2 * 2 - 1) + .3 * (Sculpt.Dice(n, 201) - .5)) / count; double[] p = h.At(u, w), g = h.Out(u, w), b = Sculpt.Unit(Sculpt.Less(h.At(Math.Max(0, u - .2), w), h.At(Math.Min(h.N - 1, u + .2), w))); Spine(m, Plus(p, g, -.002), Sculpt.Unit(C(g[0] * .80 + b[0] * .62 + .30 * (Sculpt.Dice(n, 202) - .5), g[1] * .80 + b[1] * .62 + .18 * (Sculpt.Dice(n, 203) - .4), g[2] * .80 + b[2] * .62 + .2 * (Sculpt.Dice(n, 204) - .5))), .0215 + .0060 * Sculpt.Dice(n, 205), .0021, dark, straw, C(.16, .10, .06)); } }
        }

        // ---- the squirrel: it crouches on its haunches, its tail along its back and over
        static readonly double[] FLAME = { .52, .125, .024 }, EMBER = { .34, .066, .014 };
        // its tail (the rest of it: Core/Smallfry): up behind the back, its end turned over
        static void SquirrelTail(Sculpt m)
        {
            var tail = new Hide(new[,] { { -.056, .040, .010, .010, .010 }, { -.082, .054, .0165, .016, .016 }, { -.101, .088, .0245, .023, .023 }, { -.105, .130, .0290, .027, .027 }, { -.094, .170, .0280, .026, .026 }, { -.074, .200, .0215, .020, .020 }, { -.054, .211, .0110, .010, .010 } }); tail.Draw(m, 12, 3, (u, w) => EMBER);
            for (int k = 0; k < 300; k++) { double u = .4 + 5.5 * ((k * .7548777 + .3) % 1), w = 2 * Math.PI * ((k * .5698403) % 1); double[] p = tail.At(u, w), g = tail.Out(u, w), b = Sculpt.Unit(Sculpt.Less(tail.At(Math.Min(6, u + .2), w), tail.At(Math.Max(0, u - .2), w))); Lock(m, Plus(p, g, -.004), Sculpt.Unit(C(b[0] + g[0] * .75, b[1] + g[1] * .75, b[2] + g[2] * .75)), g, .031 + .010 * Sculpt.Dice(k, 211), .0034, Mix(EMBER, C(.72, .24, .055), Sculpt.Dice(k, 212)), .84 + .34 * Sculpt.Dice(k, 213), 0, k % 4 == 0); }
        }

        // ---- the badger: a white face with two black bands, grizzled back, black legs

        // ---- the raccoon: body, head, tail and legs are models of their own
        static void RaccoonTail(Sculpt m)
        {
            double[] Ring(double z) => Math.Sin((z + .010) * 2 * Math.PI / .034) > -.15 && z > -.146 ? C(.50, .46, .40) : MASK; var h = new Hide(new[,] { { -.166, 0, .008, .008, .008 }, { -.146, .001, .0165, .0165, .0165 }, { -.100, .002, .0195, .0195, .0195 }, { -.050, .001, .0170, .0170, .0170 }, { 0, 0, .0125, .0125, .0125 } }); h.Draw(m, 12, 5, (u, w) => Ring(h.At(u, w)[2]));
            for (int k = 0; k < 240; k++) { double u = .15 + 3.6 * ((k * .7548777 + .3) % 1), w = 2 * Math.PI * ((k * .5698403) % 1); double[] p = h.At(u, w), g = h.Out(u, w); Lock(m, Plus(p, g, -.003), Sculpt.Unit(C(g[0] * .38, g[1] * .38, -1)), g, .019, .0032, Ring(p[2] - .006), .86 + .3 * Sculpt.Dice(k, 237), .02); }
        }
        // a leg that hangs from its hip: y of its foot, how thick it is above

        // ---- the lynx: spotted, a ruff at its cheeks, tufts on its ears, a stub of a tail with a black end

        // ---- the beaver
        // its tail (the rest of it: Core/Smallfry): a flat paddle in scales
        static void Paddle(Sculpt m, double[] scale)
        {
            const int A = 9, B = 14; foreach (int up in new[] { 1, -1 }) { int from = m.Count; for (int i = 0; i <= B; i++) for (int k = 0; k <= A; k++) { double t = i / (double)B, x = 2.0 * k / A - 1, half = t < .16 ? .0145 + .0215 * Ease(0, .16, t) : .036 * Math.Sqrt(Math.Max(.0, 1 - Math.Pow(Math.Max(0, (t - .52) / .48), 2.6))), thin = (.0080 - .0045 * t) * Math.Min(1, (1 - t) * 8) * Math.Sqrt(Math.Max(0, 1 - x * x)); m.Corner(C(x * Math.Max(.0008, half), .036 - .012 * Ease(0, .5, t) + up * thin, -.092 - .120 * t), C(x * .5, up, 0), scale, (i + k) % 2 == 0 ? .78 : 1.35); } for (int i = 0; i < B; i++) for (int k = 0; k < A; k++) { int a = from + i * (A + 1) + k; m.Face(a, a + 1, a + A + 1); m.Face(a + 1, a + A + 2, a + A + 1); } }
        }
    }
}
