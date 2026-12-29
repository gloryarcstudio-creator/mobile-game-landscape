// Step U1078: the pier (Core/Haven) as a carpenter would build it. DockMesh still says where every plank, pile and rail stands, how long and how high it is; when it is given a Sculpt it hands each of them to what is
// here: boards with worn edges, grain and nails, round piles with an iron hoop and a turn of rope, a crane with a winch, a wheel and a hook, kegs of staves, crates, coils of rope and the lantern of the quay.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class DockMesh
    {
        Sculpt fine; int own;                                     // where the shaped pier goes (null: flat triangles, as on the page); how many pieces it has got

        static double[] D(V3 p) => new[] { p.X, p.Y, p.Z };
        void Nails(V3 a, V3 b, double half, double up) { var v = b - a; double l = Math.Sqrt(v.X * v.X + v.Y * v.Y + v.Z * v.Z), flat = Math.Sqrt(v.X * v.X + v.Z * v.Z); if (flat < .001) return; Herds.Piernails(fine, D(a.Lerp(b, .5)), new[] { -v.X * v.Y / l / flat, flat / l, -v.Z * v.Y / l / flat }, D(v), half, l * .28, up); }
        // a box of the page as a squared piece of wood or iron
        void Shaped(double w, double h, double d, Func<V3, V3> to, int color)
        {
            var o = to(new V3(0, 0, 0)); var up = to(new V3(0, 1, 0)) - o; var front = to(new V3(0, 0, 1)) - o; Herds.Pierboard(fine, D(o), D(up), D(front), w, h, d, color, 9600 + 7 * own++);
        }
    }

    public static partial class Herds
    {
        internal static void Pierboard(Sculpt m, double[] o, double[] up, double[] front, double w, double h, double d, int color, int seed)
        {
            var c = Workshops.Tint(color, .90 + .16 * Sculpt.Dice(seed, 11)); double wear = Math.Min(.34, .0110 / Math.Min(w, Math.Min(h, d))); Posed(m, o, up, front, q => { Beam(q, C(0, 0, 0), C(w / 2, h / 2, d / 2), c, seed, 2, wear); });
        }
        // the heads of four nails in a plank that lies across two beams, so far apart
        internal static void Piernails(Sculpt m, double[] o, double[] up, double[] front, double half, double broad, double high)
        {
            Posed(m, o, up, front, q => { foreach (int s in new[] { -1, 1 }) foreach (int t in new[] { -1, 1 }) { double x = s * half, z = t * broad, r = .0062; int f = q.Corner(C(x, high + .0030, z), C(0, 1, 0), WROUGHT, 2.1); for (int k = 0; k < 6; k++) q.Corner(C(x + Math.Cos(k * Math.PI / 3) * r, high + .0008, z + Math.Sin(k * Math.PI / 3) * r), Sculpt.Unit(C(Math.Cos(k * Math.PI / 3), 1, Math.Sin(k * Math.PI / 3))), WROUGHT, 1.5); for (int k = 0; k < 6; k++) q.Face(f, f + 1 + k, f + 1 + (k + 1) % 6); } });
        }

        // a pile: from its foot in the bed to its head, green where the water stands, an iron hoop under its worn head; roped: a line is made fast to it
        internal static void Pierpile(Sculpt m, double x, double z, double foot, double head, double sea, double r, bool roped, int seed)
        {
            double top = head - .0100, lean = .010 * (Sculpt.Dice(seed, 3) - .5); double[] P(double y) => C(x + lean * (y - foot), y, z - lean * (y - foot) * .6); var wood = Workshops.Tint(0x82573d, .92 + .20 * Sculpt.Dice(seed, 4)); double dry = foot;
            if (sea > foot)
            {
                double wet = Math.Min(sea + .035, top); dry = wet; int n = Math.Max(3, (int)Math.Ceiling((wet - foot) / .16)); double[,] row = new double[n + 1, 2]; for (int k = 0; k <= n; k++) { row[k, 1] = foot + (wet - foot) * k / n; row[k, 0] = r * (.90 + .04 * Math.Sin(k * 2.3 + seed)) + (k == n ? .002 : 0); }
                Ornaments.Put(m, q => Turn(q, row, 11, (k, w) => { double under = Math.Max(0, Math.Min(1, (sea - row[k, 1]) / .30)); return Mix(Mix(C(.095, .140, .045), C(.060, .050, .028), .30 + .30 * Math.Sin(w * 3 + k)), C(.115, .260, .215), under); }, (k, w) => 1 + .05 * Math.Sin(w * 3 + k * 1.7)), C(x, 0, z), 1);
            }
            double end = top - .0340; if (end > dry + .01) { int n = Math.Max(1, (int)Math.Ceiling((end - dry) / .30)); var at = new double[n + 1][]; var wide = new double[n + 1]; for (int k = 0; k <= n; k++) { at[k] = P(dry - (k == 0 ? .01 : 0) + (end - dry) * k / n); wide[k] = r * (1 - .05 * k / n) * (1 + .025 * Math.Sin(k * 1.9 + seed)); } m.Stick(at, wide, wood, t => .92 + .14 * t, 10); }
            var e = P(top); Ornaments.Put(m, q => { Turn(q, new[,] { { r * .96, -.0340 }, { r * 1.10, -.0330 }, { r * 1.11, -.0070 }, { r * .96, -.0040 } }, 12, (k, w) => Lit(WROUGHT, k == 1 || k == 2 ? 2.0 : 1.3)); var sawn = Workshops.Tint(0xa9764c, .92 + .14 * Sculpt.Dice(seed, 5)); Turn(q, new[,] { { r * .97, -.0060 }, { r * .97, .0030 }, { r * .86, .0100 }, { r * .60, .0122 }, { r * .36, .0136 }, { 0, .0150 } }, 11, (k, w) => k < 2 ? wood : k == 3 ? Lit(sawn, .72) : sawn, (k, w) => k < 2 ? 1 : 1 + .05 * Math.Sin(w * 2 + seed) + .02 * Math.Sin(w * 7 + k)); }, e, 1);
            if (!roped) return; double low = top - .150; const int N = 28; var line = new double[N][]; for (int k = 0; k < N; k++) { double t = k / (N - 1.0), w = t * 3 * 2 * Math.PI + seed; line[k] = C(e[0] + Math.Cos(w) * (r + .0070), low + .0480 * t, e[2] + Math.Sin(w) * (r + .0070)); } m.Stick(line, Even(N, .0090), HEMPEN, t => .95 + .12 * Math.Sin(t * 60), 5);
            double a0 = seed + 6 * Math.PI; m.Stick(new[] { line[N - 1], C(e[0] + Math.Cos(a0 + .25) * (r + .012), low + .020, e[2] + Math.Sin(a0 + .25) * (r + .012)), C(e[0] + Math.Cos(a0 + .30) * (r + .015), low - .060, e[2] + Math.Sin(a0 + .30) * (r + .015)) }, new[] { .0090, .0088, .0070 }, HEMPEN, t => 1, 5);
        }

        // a keg: staves that belly out, three hoops, a lid with a bung
        internal static void Pierkeg(Sculpt m, double[] o, double r, double high, int color, int seed) => Ornaments.Put(m, q =>
        {
            double R(double t) => r * (.84 + .16 * Math.Sin(Math.PI * Math.Max(0, Math.Min(1, t)))); var wood = Workshops.Tint(color, 1); Staves(q, R, 0, high, 14, wood, .0060, high - .0100, Lit(wood, .8), seed); foreach (double t in new[] { .10, .34, .66, .90 }) { double w = high * .028, a = R(t - .028) + .0022, b = R(t + .028) + .0022; Turn(q, new[,] { { a, high * t - w }, { a + .0016, high * t - w * .6 }, { b + .0016, high * t + w * .6 }, { b, high * t + w } }, 18, (k, v) => Lit(WROUGHT, 1.7)); }
            Turn(q, new[,] { { .0090, high - .0100 }, { .0085, high - .0010 }, { 0, high } }, 7, (k, v) => OAKEN, C(r * .34, 0, r * .10));
        }, o, 1, seed);

        // the crane beside the berth: its mast at x, z on the deck, the jib out to `reach`, the hook at this height. All of it looks along +z
        internal static void Quaycrane(Sculpt m, double x, double z, double deck, double reach, double hook)
        {
            const double MAST = .0420; double[] P(double up, double far, double side = 0) => C(x + side, deck + up, z + far); double far = reach - z; var jib = Workshops.Tint(0xbf9166, 1);
            // the mast in its shoe of iron, two bands, a cap of copper
            Beam(m, P(.0160, 0), C(.0880, .0160, .0880), WROUGHT, 9801, 1, .3); foreach (int s in new[] { -1, 1 }) foreach (int t in new[] { -1, 1 }) Orb(m, P(.0330, t * .0660, s * .0660), .0095, .0080, .0095, y => Lit(WROUGHT, 2.2), 7, 4); Beam(m, P(.5250, 0), C(MAST, .4950, MAST), OAKEN, 9802, 3, .22); foreach (double y in new[] { .1000, .5400, .8000 }) Beam(m, P(y, 0), C(MAST + .0050, .0140, MAST + .0050), WROUGHT, 9803, 1, .2);
            Posed(m, P(1.0180, 0), C(0, 1, 0), Sculpt.Unit(C(1, 0, 1)), q => Turn(q, new[,] { { 0, -.0010 }, { .0820, -.0010 }, { .0820, .0060 }, { .0420, .0330 }, { .0130, .0620 }, { 0, .0680 } }, 4, (k, w) => Lit(COPPER, .9 + .1 * k))); Orb(m, P(1.0880, 0), .0150, .0150, .0150, y => LEAFGOLD, 9, 6);
            // the jib between two cheeks, its strut, a stay of iron from the mast's head
            double[] tail = P(.8500, -.2000), tip = P(1.0900, far - .0200); Slat(m, tail, tip, C(1, 0, 0), .0290, .0230, jib, 9811); foreach (int s in new[] { -1, 1 }) Slat(m, P(.5650, .0200, s * .0150), P(.9860, far * .56, s * .0150), C(1, 0, 0), .0200, .0110, OAKEN, 9812 + s); m.Stick(new[] { P(1.0100, .0250), P(1.0950, far * .80) }, Even(2, .0055), WROUGHT, t => 1.6, 5); foreach (int s in new[] { -1, 1 }) { Slat(m, P(.9350, far * .50, s * .0290), P(1.0350, far * .60, s * .0290), C(1, 0, 0), .0130, .0030, WROUGHT, 9815); Orb(m, P(.9600, far * .525, s * .0330), .0050, .0050, .0040, y => Lit(WROUGHT, 2.2), 6, 4); }
            // the wheels the rope runs over
            void Wheel(double[] o, double r) => Posed(m, o, C(1, 0, 0), C(0, 1, 0), q => { Turn(q, new[,] { { 0, -.0110 }, { r, -.0110 }, { r, -.0070 }, { r * .78, -.0020 }, { r * .78, .0020 }, { r, .0070 }, { r, .0110 }, { 0, .0110 } }, 16, (k, w) => k == 0 || k == 7 ? HONEYWOOD : Lit(HONEYWOOD, k == 3 || k == 4 ? .6 : 1.15)); foreach (int s in new[] { -1, 1 }) Orb(q, C(0, s * .0170, 0), .0110, .0060, .0110, y => LEAFGOLD, 8, 5); });
            const double R = .0400; var end = P(1.0850, far - R * .85); Wheel(end, R); foreach (int s in new[] { -1, 1 }) Slat(m, P(1.0500, far - .1300, s * .0190), P(1.0930, far - R * .4, s * .0190), C(1, 0, 0), .0180, .0040, WROUGHT, 9821); Wheel(P(.8900, -.1950), .0300);
            // the winch: a drum with the rope on it between two plates, a crank on each side
            var drum = P(.4100, -.0900); foreach (int s in new[] { -1, 1 }) { Beam(m, P(.4100, -.0720, s * .0560), C(.0070, .0480, .0420), WROUGHT, 9831, 1, .2); m.Stick(new[] { C(drum[0] + s * .0600, drum[1], drum[2]), C(drum[0] + s * .0900, drum[1], drum[2]) }, Even(2, .0065), WROUGHT, t => 1.7, 6); double a = s > 0 ? .7 : .7 + Math.PI; var h = C(drum[0] + s * .0900, drum[1] + Math.Cos(a) * .0700, drum[2] + Math.Sin(a) * .0700); m.Stick(new[] { C(drum[0] + s * .0900, drum[1], drum[2]), h }, Even(2, .0060), WROUGHT, t => 1.7, 6); m.Stick(new[] { h, C(h[0] + s * .0480, h[1], h[2]) }, Even(2, .0095), HONEYWOOD, t => 1.1, 7); }
            Posed(m, drum, C(1, 0, 0), C(0, 1, 0), q => Turn(q, new[,] { { .0360, -.0470 }, { .0360, -.0420 }, { .0230, -.0420 }, { .0270, -.0300 }, { .0235, -.0200 }, { .0275, -.0100 }, { .0240, 0 }, { .0275, .0100 }, { .0235, .0200 }, { .0270, .0300 }, { .0230, .0420 }, { .0360, .0420 }, { .0360, .0470 } }, 14, (k, w) => k < 2 || k > 10 ? OAKEN : Lit(HEMPEN, k % 2 == 1 ? 1.05 : .72)));
            // the rope: from the drum up over both wheels and down to the hook
            const double THIN = .0072; m.Stick(new[] { C(x, drum[1], drum[2] - .0270), P(.8900, -.2230), P(.9130, -.2130), P(.9210, -.1950), C(x, end[1] + R * .84, end[2] - .010), C(x, end[1] + R * .74, end[2] + R * .55), C(x, end[1], end[2] + R * .85), C(x, hook + .0800, reach) }, Even(8, THIN), HEMPEN, t => .95 + .1 * Math.Sin(t * 90), 6);
            // the hook's block, and the crate in its sling
            Beam(m, C(x, hook + .0600, reach), C(.0190, .0260, .0140), OAKEN, 9841, 2, .3); Beam(m, C(x, hook + .0600, reach), C(.0205, .0080, .0155), WROUGHT, 9842, 1, .2); var bow = new double[9][]; for (int k = 0; k <= 8; k++) { double w = -1.1 + k * .56; bow[k] = C(x + Math.Sin(w) * .0140, hook + .0140 + Math.Cos(w) * .0140, reach); } m.Stick(new[] { C(x, hook + .0360, reach), C(x, hook + .0260, reach) }, Even(2, .0050), WROUGHT, t => 1.8, 5); m.Stick(bow, new[] { .0050, .0055, .0060, .0062, .0062, .0060, .0055, .0045, .0020 }, WROUGHT, t => 1.8, 6);
            const double HALF = .0950, TURN = .35; double mid = hook - .1300; Crate(m, C(x, mid - HALF, reach), HALF, HALF * .94, HALF, TURN, 9851, false); Posed(m, C(x, mid, reach), C(0, 1, 0), C(Math.Sin(TURN), 0, Math.Cos(TURN)), q =>
            {
                double g = HALF + .0085; foreach (int a in new[] { 0, 1 }) foreach (int s in new[] { -1, 1 }) { double u = s * .0480; double[] Q(double v, double y) => a == 0 ? C(u, y, v) : C(v, y, u); q.Stick(new[] { C(0, .1380, 0), Q(-g * .96, HALF * .96), Q(-g, HALF * .80), Q(-g, -HALF * .92), Q(-g * .94, -g), Q(g * .94, -g), Q(g, -HALF * .92), Q(g, HALF * .80), Q(g * .96, HALF * .96), C(0, .1380, 0) }, Even(10, .0052), HEMPEN, t => 1, 5); }
            });
        }

        // a pennant that hangs a little in waves from its pole: at x, y, z, so long along +z
        internal static void Pennon(Sculpt m, double[] o, double high, double length, double[] c)
        {
            const int N = 8; foreach (int s in new[] { -1, 1 }) { int f = m.Count; for (int k = 0; k <= N; k++) { double t = k / (double)N, wave = .022 * t * Math.Sin(t * 7), slope = .022 * Math.Sin(t * 7) + .154 * t * Math.Cos(t * 7); var n = Sculpt.Unit(C(s, 0, -s * slope / length)); foreach (int e in new[] { -1, 1 }) m.Corner(C(o[0] + wave + s * .0008, o[1] - high / 2 - .035 * t * t + e * high / 2 * (1 - t), o[2] + length * t), n, c, 1 + .14 * Math.Cos(t * 7) * s); } for (int k = 0; k < N; k++) { int a = f + 2 * k; m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); } }
        }
        internal static void Pierseat(Sculpt m, double x, double top, double z, double half, double wide) => Posed(m, C(x, 0, z), C(0, 1, 0), C(1, 0, 0), q => { int from = m.Count; Boardbench(q, 0, top, 0, half, wide, 9871); });
        internal static void Piercoil(Sculpt m, double[] o, double r) { Skiffs.Coil(m, o, r, .0125, HEMPEN); Skiffs.Coil(m, C(o[0], o[1] + .0230, o[2]), r * .88, .0120, Lit(HEMPEN, .92)); m.Stick(new[] { C(o[0] + r * .9, o[1] + .0120, o[2]), C(o[0] + r * 1.35, o[1] + .0115, o[2] + r * .30), C(o[0] + r * 1.50, o[1] + .0115, o[2] + r * .85) }, new[] { .0115, .0115, .0105 }, HEMPEN, t => 1, 5); }
        internal static void Piercrate(Sculpt m, double[] mid, double size, double turn, int seed) => Crate(m, C(mid[0], mid[1] - size / 2, mid[2]), size / 2, size / 2 * .94, size / 2, turn, seed, false);
        internal static void Pierbuoy(Sculpt m, double[] at) => Lifebuoy(m, at, C(0, 0, 1));
        internal static void Pierlamp(Sculpt m, double[] at) => Ornaments.Put(m, Quaylamp, at, 1);
        internal static void Pierpole(Sculpt m, double[] foot, double high) { m.Stick(new[] { C(foot[0], foot[1], foot[2]), C(foot[0], foot[1] + high, foot[2]) }, new[] { .0240, .0140 }, SAILWHITE, t => 1, 9); Beam(m, C(foot[0], foot[1] + .0300, foot[2]), C(.0400, .0300, .0400), OAKEN, 9881, 2, .3); Orb(m, C(foot[0], foot[1] + high + .0150, foot[2]), .0220, .0200, .0220, y => LEAFGOLD, 10, 7); }
    }
}
