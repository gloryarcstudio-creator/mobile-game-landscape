// Step U1244: the things of the music on the lawn (Core/Songlawn): the stool of the one with the balalaika, the tambourine, and the table harp itself for the pictures of the cards; on the screen it is painted (Core/Guslipaint).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        // told from above downwards; Turn wants them from below
        static void Lid(Sculpt m, double[,] rows, int around, Func<int, double, double[]> paint) { int n = rows.GetLength(0); var up = new double[n, 2]; for (int k = 0; k < n; k++) { up[k, 0] = rows[n - 1 - k, 0]; up[k, 1] = rows[n - 1 - k, 1]; } Turn(m, up, around, (k, w) => paint(n - 1 - k, w)); }
        // the skin towards +z, a wooden hoop with brass plates in it
        static void Gstambour(Sculpt m)
        {
            double[] hoop = Toyhex(0xd9503a), skin = Toyhex(0xf6ead0), line = Toyhex(0x2f9aa0); Posed(m, C(0, 0, 0), C(0, 0, 1), C(0, 1, 0), q =>
            {
                Lid(q, new[,] { { 0, .0080 }, { .030, .0082 }, { .030, .0082 }, { .0345, .0082 }, { .0345, .0082 }, { .0530, .0084 }, { .0530, .0084 }, { .0560, .0100 }, { .0590, .0090 }, { .0605, .0060 }, { .0605, -.0100 }, { .0590, -.0120 }, { .0555, -.0120 }, { .0545, -.0100 }, { .0545, .0030 }, { 0, .0040 } }, 30, (k, w) => k < 2 ? skin : k < 5 ? line : k < 6 ? skin : k < 13 ? Lit(hoop, .94 + .10 * Math.Sin(w * 7)) : Lit(skin, .8));
                for (int k = 0; k < 7; k++) { double a = 2 * Math.PI * k / 7 + .2; foreach (int e in new[] { -1, 1 }) Orb(q, C(.0570 * Math.Cos(a), -.0015 + e * .0022, .0570 * Math.Sin(a)), .0080, .0013, .0080, y => Lit(BRASSY, 1.15 + .25 * y), 10, 5); }
            });
        }

        // the harp: as wide as 1, its foot at y 0, its face towards +z
        static void Gsharp(Sculpt m)
        {
            double[] pale = C(.66, .385, .145), rim = C(.185, .082, .030), teal = Toyhex(0x2f9aa0), coral = Toyhex(0xd9503a), cream = Toyhex(0xf4e6c8); double Top(double s) => .400 - .125 * s;
            Plate(m, 96, 28, (s, t) => C(s - .5, t * Top(s), 0), (s, t) => .040, (s, t, e) => { double y = (1 - t) * Top(s), side = Math.Min(s, 1 - s); if (e <= 0) return e == 0 ? rim : Lit(pale, .7); if (side < .03 || y < .055 || t < .03) return Lit(rim, 1.25); return Lit(pale, .94 + .12 * Math.Sin(s * 61) * Math.Sin(s * 23)); });
            // the painted band under the edge: a strip and its teeth
            double Band(double s, double down) => Top(s) - .058 - down; Plate(m, 20, 1, (s, t) => { double p = .036 + .928 * s; return C(p - .5, Band(p, .046 * (1 - t)), .0400); }, (s, t) => .0012, (s, t, e) => cream);
            for (int k = 0; k < 20; k++) { double a = .036 + .928 * k / 20, b = .036 + .928 * (k + 1) / 20, mid = (a + b) / 2; var dye = k % 2 == 0 ? teal : coral; Plate(m, 1, 1, (s, t) => { double p = mid + (a + (b - a) * s - mid) * t; return C(p - .5, Band(p, .046 * (1 - t)), .0410); }, (s, t) => .0012, (s, t, e) => dye); }
            foreach (var (x, y, r) in new[] { (0.0, .165, .062), (-.29, .200, .046), (.29, .135, .036) }) Posed(m, C(x, y, .0405), C(0, 0, 1), C(0, 1, 0), q => { Lid(q, new[,] { { 0, .0050 }, { r * .82, .0050 }, { r * .86, .0085 }, { r, .0085 }, { r * 1.06, .0050 }, { r * 1.06, 0 }, { 0, 0 } }, 24, (k, w) => k < 2 ? C(.040, .019, .009) : rim); for (int k = 0; k < 6; k++) { double a = Math.PI * k / 3; q.Stick(new[] { C(Math.Cos(a) * r * .84, .0060, Math.Sin(a) * r * .84), C(0, .0065, 0) }, new[] { r * .17, r * .05 }, Lit(pale, .9), t => 1, 5); } Orb(q, C(0, .0070, 0), r * .22, .004, r * .22, t => pale, 10, 5); });
            Posed(m, C(0, .045, .050), C(1, 0, 0), C(0, 0, 1), q => Turn(q, new[,] { { 0, -.455 }, { .0095, -.455 }, { .0095, .455 }, { 0, .455 } }, 10, (k, w) => BRASSY)); for (int k = 0; k < 9; k++) { double x = -.42 + .84 * k / 8, top = Top(x + .5) - .030; m.Stick(new[] { C(x, .045, .060), C(x, top, .058) }, Even(2, .0042 - .0002 * k), C(.88, .82, .68), t => 1.1, 5); Orb(m, C(x, top + .004, .056), .0155, .0130, .0230, y => Lit(rim, 1.7), 9, 6); }
        }
        // the harp leans on its stool, a tambourine beside it
        static void Toyharp(Sculpt m)
        {
            Toylawn(m, 9); Toy(m, "own_gs_stool", C(.020, .004, -.190), 2.1, .5); Toy(m, "own_gs_harp", C(-.010, .010, .010), .80, .10, -.34); Toy(m, "own_gs_tambour", C(.300, .084, .215), 1.45, .30, -.42); foreach (var (x, z, h, c) in new[] { (-.300, .220, .120, 0xf0b445), (-.245, .290, .090, 0xffffff), (-.350, .130, .105, 0xe2513f) }) { m.Stick(new[] { C(x, 0, z), C(x + .008, h * .6, z), C(x, h, z) }, Even(3, .0055), C(.14, .33, .05), t => 1, 6); Shrubs.Bloom(m, C(x, h + .004, z), C(.10, 1, .45), .046, 8, Toyhex(c), C(.95, .62, .08), .25, x * 31); }
        }
    }
}
