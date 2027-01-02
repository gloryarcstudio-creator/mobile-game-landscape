// Step U1283: models for «Картина своей рукой»: the small scene for the page «Занятия» (an easel with a picture, paints and brushes at its foot), and the reward for half of its shelf, a giant's palette (Core/Trophies).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static double[] Paintof(int k) { int c = Watercolour.HEX[k]; double L(int v) => Math.Pow(v / 255.0, 2.2); return C(L(c >> 16 & 255), L(c >> 8 & 255), L(c & 255)); }

        // a board of any outline, standing: its front looks to +z; out: x, y … around against the clock as seen from the front, no point behind another as seen from the middle
        static void Cutboard(Sculpt m, double[] mid, double[] o, double deep, double[] c, Func<double, double, double> light)
        {
            int n = o.Length / 2; foreach (int s in new[] { 1, -1 }) { var at = C(0, 0, s); int hub = m.Corner(C(mid[0], mid[1], mid[2] + s * deep), at, c, light(mid[0], mid[1])), first = m.Count; const int RINGS = 9; for (int r = 1; r <= RINGS; r++) for (int k = 0; k < n; k++) { double t = r == RINGS ? 1 : .965 * r / (RINGS - 1), x = mid[0] + (o[k * 2] - mid[0]) * t, y = mid[1] + (o[k * 2 + 1] - mid[1]) * t; m.Corner(C(x, y, mid[2] + s * (r == RINGS ? deep - .004 : deep)), r == RINGS ? Sculpt.Unit(C((x - mid[0]) * 2, (y - mid[1]) * 2, s * .5)) : at, c, light(x, y)); }
                for (int k = 0; k < n; k++) { int q = (k + 1) % n; m.Face(hub, first + k, first + q); for (int r = 0; r < RINGS - 1; r++) { m.Face(first + r * n + k, first + (r + 1) * n + k, first + (r + 1) * n + q); m.Face(first + r * n + k, first + (r + 1) * n + q, first + r * n + q); } } }
            int rim = m.Count; for (int k = 0; k < n; k++) { int q = (k + 1) % n, b = (k + n - 1) % n; double nx = o[q * 2 + 1] - o[b * 2 + 1], ny = o[b * 2] - o[q * 2]; foreach (int s in new[] { 1, -1 }) m.Corner(C(o[k * 2], o[k * 2 + 1], mid[2] + s * (deep - .004)), Sculpt.Unit(C(nx, ny, 0)), c, light(o[k * 2], o[k * 2 + 1]) * .78); } for (int k = 0; k < n; k++) { int a = rim + k * 2, b = rim + (k + 1) % n * 2; m.Face(a, a + 1, b + 1); m.Face(a, b + 1, b); }
        }
        // a brush from its tip to the end of its handle
        static void Paintstick(Sculpt m, double[] tip, double[] end, double r, double[] wood, double[] ink)
        {
            var d = Sculpt.Less(end, tip); double[] On(double t) => C(tip[0] + d[0] * t, tip[1] + d[1] * t, tip[2] + d[2] * t); m.Stick(new[] { On(0), On(.05), On(.11), On(.17) }, new[] { r * .12, r * .72, r * 1.05, r * .88 }, ink, t => .9 + .2 * t, 9); m.Stick(new[] { On(.165), On(.17), On(.27), On(.275) }, new[] { r * .80, r * .96, r * .90, r * .80 }, C(.62, .60, .55), t => 1.05, 10); m.Stick(new[] { On(.27), On(.38), On(.60), On(.97), On(1) }, new[] { r * .84, r * 1.10, r * .80, r * .44, r * .20 }, wood, t => 1.08 - .1 * t, 9);
        }

        static void Toypaint(Sculpt m)
        {
            Toylawn(m, 1283); var oak = C(.46, .25, .10); Posed(m, C(-.045, 0, -.03), C(0, 1, 0), C(.16, 0, .99), q =>
            {
                Timber(q, C(-.165, -.01, .085), C(-.050, .66, -.035), .014, .011, 31); Timber(q, C(.165, -.01, .085), C(.050, .66, -.035), .014, .011, 32); Timber(q, C(0, -.01, -.215), C(0, .63, -.050), .013, .010, 33); Beam(q, C(0, .205, .072), C(.185, .013, .022), Lit(oak, 1.12), 5, 2); Beam(q, C(0, .640, -.018), C(.042, .016, .016), Lit(oak, 1.05), 6, 1);
                Posed(q, C(0, .398, .034), Sculpt.Unit(C(0, 1, -.175)), Sculpt.Unit(C(0, .175, 1)), p =>
                {
                    const double W = .212, H = .176; Beam(p, C(0, 0, -.008), C(W, H, .010), C(.80, .74, .60), 7, 1); /* the picture: flat shapes one before another */ var at = C(0, 0, 1); double z = .0026; void Flat(int ink, double light, params double[] o) { z += .0005; int hub = p.Count; double cx = 0, cy = 0; for (int k = 0; k < o.Length; k += 2) { cx += o[k] * 2 / o.Length; cy += o[k + 1] * 2 / o.Length; } var c = Lit(Paintof(ink), light); p.Corner(C(cx * (W - .012), cy * (H - .012), z), at, c, 1.06); for (int k = 0; k < o.Length; k += 2) p.Corner(C(o[k] * (W - .012), o[k + 1] * (H - .012), z), at, c, .94 + .10 * Sculpt.Dice(k, ink)); int n = o.Length / 2; for (int k = 0; k < n; k++) p.Face(hub, hub + 1 + k, hub + 1 + (k + 1) % n); }
                    double[] Wave(double y, double deep, double way) { var o = new List<double>(); for (int k = 0; k <= 16; k++) { double x = -1 + k / 8.0; o.Add(x); o.Add(y + deep * Math.Sin(x * 7 + way)); } o.Add(1); o.Add(-1); o.Add(-1); o.Add(-1); return o.ToArray(); } double[] Round(double x, double y, double r) { var o = new double[36]; for (int k = 0; k < 18; k++) { o[k * 2] = x + r * Math.Cos(k * Math.PI / 9); o[k * 2 + 1] = y + r * 1.2 * Math.Sin(k * Math.PI / 9); } return o; }
                    Flat(Sketches.AZURE, 1.35, -1, -1, 1, -1, 1, 1, -1, 1); Flat(Sketches.LEMON, 1.1, Round(.52, .55, .22)); Flat(Sketches.PEACH, 1.25, -.95, .62, -.74, .78, -.52, .72, -.34, .80, -.20, .64, -.50, .58); Flat(Sketches.GRASS, 1.1, -1, -.3, -1, .02, -.6, .12, -.2, -.02, .3, .10, .7, .02, 1, -.06, 1, -.3); Flat(Sketches.TEAL, 1.05, Wave(-.16, .025, 0)); Flat(Sketches.UMBER, 1.1, -.66, -.14, .04, -.14, -.06, -.34, -.54, -.34); Flat(Sketches.PEACH, 1.35, -.34, -.08, -.34, .60, -.74, -.08); Flat(Sketches.SCARLET, 1.1, -.28, -.08, .06, -.08, -.28, .50); Flat(Sketches.MARINE, 1.05, Wave(-.44, .035, 2)); Flat(Sketches.MARINE, .75, Wave(-.74, .03, 4));
                });
            });
            // the box of paints, open, and a jar with brushes
            Posed(m, C(.135, .006, .190), C(0, 1, 0), C(-.24, 0, .97), q => { Beam(q, C(0, .010, 0), C(.108, .012, .058), C(.84, .80, .70), 3, 1); for (int k = 0; k < 8; k++) { double x = -.078 + k % 4 * .052, z = -.025 + k / 4 * .050; Orb(q, C(x, .021, z), .021, .007, .019, v => Paintof(new[] { 1, 3, 7, 9, 2, 4, 6, 8 }[k]), 10, 5); } Posed(q, C(0, .022, -.058), Sculpt.Unit(C(0, 1, -.42)), Sculpt.Unit(C(0, .42, 1)), p => Beam(p, C(0, .052, -.005), C(.108, .052, .005), C(.90, .86, .76), 4, 1)); });
            Turn(m, new[,] { { 0, -.004 }, { .040, -.004 }, { .043, .004 }, { .042, .070 }, { .047, .082 }, { .042, .084 }, { .036, .076 }, { .035, .030 }, { 0, .028 } }, 20, (k, w) => Lit(C(.16, .42, .42), k > 5 ? .5 : .96 + .12 * Math.Sin(w * 2)), C(-.205, 0, .165)); int s = 0; foreach (var (x, z, h) in new[] { (-.222, .168, .215), (-.200, .150, .245), (-.190, .180, .200) }) { var low = C(-.205 + (x + .205) * .3, .032, .165 + (z - .165) * .3); Paintstick(m, C(x + (x + .205) * 1.6, h, z + (z - .165) * 1.6), low, .0125, new[] { C(.50, .10, .06), C(.06, .28, .28), C(.75, .50, .15) }[s], Paintof(new[] { 3, 6, 1 }[s])); s++; }
        }

        // ---- a giant's palette with a brush through its hole
        static void Trpalette(Sculpt m, double under)
        {
            Trfloor(m, .225, .058, under, 23, 8); var wood = C(.62, .35, .145); Posed(m, C(0, .060, .010), Sculpt.Unit(C(0, 1, -.16)), Sculpt.Unit(C(0, .16, 1)), q =>
            {
                const int N = 48; var o = new double[N * 2]; for (int k = 0; k < N; k++) { double a = k * 2 * Math.PI / N, r = 1 - .34 * Math.Exp(-Math.Pow((a - 5.45) / .30, 2)) + .05 * Math.Cos(a * 2 + .5); o[k * 2] = Math.Cos(a) * .262 * r; o[k * 2 + 1] = .252 + Math.Sin(a) * .212 * r; }
                Cutboard(q, C(-.02, .27, 0), o, .015, wood, (x, y) => .90 + .13 * Math.Sin(y * 62 + 3.2 * Math.Sin(x * 11)) * .6 + .06 * Math.Sin(y * 170 + x * 9)); foreach (int s in new[] { -1, 1 }) Beam(q, C(s * .085, .022, -.004), C(.030, .046, .034), C(.30, .15, .06), 8 + s, 1);
                double[][] blobs = { C(-.170, .190, .034), C(-.196, .275, .038), C(-.140, .352, .036), C(-.052, .396, .039), C(.048, .398, .034), C(.136, .354, .037), C(.180, .280, .033) }; int[] inks = { 1, 2, 3, 4, 6, 8, 9 }; for (int k = 0; k < blobs.Length; k++) { var b = blobs[k]; var c = Paintof(inks[k]); double spin = k * 1.3; Orb(q, C(b[0], b[1], .015), b[2], b[2] * .92, .017, v => c, 14, 6); Orb(q, C(b[0] + b[2] * .30 * Math.Cos(spin), b[1] + b[2] * .25 * Math.Sin(spin), .027), b[2] * .52, b[2] * .46, .012, v => Lit(c, 1.25), 10, 5); }
                Orb(q, C(-.045, .262, .0145), .070, .048, .0042, v => Mix(Paintof(7), C(.9, .9, .85), .35), 24, 6); Orb(q, C(.014, .292, .0148), .040, .030, .0046, v => Mix(Paintof(4), C(.9, .8, .8), .45), 22, 6); Posed(q, C(.098, .148, 0), C(0, 0, 1), C(0, -1, 0), h => Turn(h, new[,] { { 0, .010 }, { .040, .010 }, { .041, .0150 }, { .037, .0190 }, { .031, .0180 }, { .030, .0156 }, { 0, .0156 } }, 24, (k, w) => k > 4 ? C(.045, .022, .010) : Lit(wood, .62)));
            });
            Paintstick(m, C(-.120, .560, .110), C(.235, .078, .140), .019, C(.42, .055, .035), Paintof(Sketches.AZURE)); foreach (var (x, z, s) in new[] { (-.165, .125, 1.0), (.150, -.130, .8) }) Trtuft(m, x, z + .05, .07 * s, 5);
        }
    }
}
