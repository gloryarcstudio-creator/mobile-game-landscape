// Step U1268: what belongs to the meadow that is mown (Core/Mowlife): tufts of tall grass and what is left of them, four flowers, the scythe and the rake as they are held, the stack with its pole, and the small scene for the page of activities.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const double MOWRAKE = .600, MOWHIP = .115; public static double[] Mowright() => C(-.055, .190, .190); public static double[] Mowleft() => C(.045, .290, .115);      // how long the rake's handle is; the hands on the scythe, in the frame of whoever holds it

        // a blade of grass with three sides, bent once: from a over b to c, so wide at its foot and at the bend; its light grows upwards
        static void Mwblade(Sculpt m, double[] a, double[] b, double[] c, double w0, double w1, double turn, double[] tone, bool lies = false)      // lies: it is lit as one that lies on its side, −z up
        {
            int f = m.Count; for (int r = 0; r < 2; r++) { var p = r == 0 ? a : b; double w = r == 0 ? w0 : w1; for (int k = 0; k < 3; k++) { double t = turn + k * 2.0943951, x = Math.Cos(t), z = Math.Sin(t); m.Corner(C(p[0] + x * w, p[1], p[2] + z * w), Sculpt.Unit(lies ? C(x * .7, .1, z * .7 - .75) : C(x * .6, .8, z * .6)), Lit(tone, lies ? r == 0 ? .74 : .96 : r == 0 ? .50 : .88)); } } int tip = m.Corner(c, lies ? C(0, 0, -1) : C(0, 1, 0), Lit(tone, lies ? 1.08 : 1.16));
            void T(int p, int q, int r) { m.Tri.Add(p); m.Tri.Add(q); m.Tri.Add(r); } T(f, f + 1, f + 2); for (int k = 0; k < 3; k++) { int q = (k + 1) % 3; T(f + k, f + 3 + k, f + 3 + q); T(f + k, f + 3 + q, f + q); T(f + 3 + k, tip, f + 3 + q); }      // not Face: it asks the light, which is not the shape's here
        }
        // a tuft as high as somebody's waist, white: the scene gives the colour; the second one has ears
        internal static void Mwgrass(Sculpt m, int form)
        {
            for (int k = 0; k < (form == 0 ? 8 : 6); k++) { double a = k * 2.399963 + form, d = Sculpt.Dice(k, 1268 + form), r = .024 * Math.Sqrt((k + .5) / 8), h = .135 + .070 * d, o = .018 + .036 * Sculpt.Dice(k, 1269 + form), x = Math.Cos(a), z = Math.Sin(a); Mwblade(m, C(r * x, 0, r * z), C((r + o * .34) * x, h * .58, (r + o * .34) * z), C((r + o) * x, h, (r + o) * z), .0052, .0040, a, C(1, 1, 1)); }
            if (form == 0) return; for (int k = 0; k < 3; k++) { double a = k * 2.2 + .7, h = .185 + .030 * Sculpt.Dice(k, 1271), o = .020 + .014 * k, x = Math.Cos(a), z = Math.Sin(a); Mwblade(m, C(.006 * x, 0, .006 * z), C((.006 + o * .3) * x, h * .6, (.006 + o * .3) * z), C((.006 + o) * x, h, (.006 + o) * z), .0026, .0022, a, C(1, 1, .9)); Posed(m, C((.006 + o * .92) * x, h * .93, (.006 + o * .92) * z), C(o * 2.2 * x, h, o * 2.2 * z), null, q => Turn(q, new[,] { { 0, 0 }, { .0052, .006 }, { .0064, .016 }, { .0042, .030 }, { 0, .040 } }, 6, (i, w) => Lit(C(1.25, 1.06, .78), i % 2 == 0 ? 1 : 1.15))); }
        }
        // the same when it has fallen: an armful that lies on its side, loose, some of it raised (the scene lays +y along the ground and −z up)
        internal static void Mwhay(Sculpt m, int form)
        {
            for (int k = 0; k < 13; k++) { double d = Sculpt.Dice(k, 1274 + form), e = Sculpt.Dice(k, 1276 + form), g = Sculpt.Dice(k, 1278 + form), x0 = (e - .5) * .060, x1 = x0 + (d - .5) * .110, h = .120 + .085 * g, up = .004 + .030 * (k % 4) / 3.0 * (1 - .5 * d); Mwblade(m, C(x0, -.010 + .030 * d, -up * .5), C((x0 + x1) * .5, h * .55, -up - .006), C(x1, h, -up * .35), .0048, .0042, d * 3, Lit(C(1, 1, 1), .88 + .22 * e), true); }
            if (form == 1) for (int k = 0; k < 3; k++) { double x = (k - 1) * .030, y = .165 + .016 * k; Posed(m, C(x, y, -.010), C((k - 1) * .5, 1, -.05), C(0, 0, -1), q => Turn(q, new[,] { { 0, 0 }, { .0052, .006 }, { .0064, .016 }, { .0042, .030 }, { 0, .040 } }, 6, (i, w) => Lit(C(1.25, 1.06, .78), i % 2 == 0 ? 1 : 1.15))); }
        }
        // what the scythe leaves of it
        internal static void Mwstub(Sculpt m) { for (int k = 0; k < 6; k++) { double a = k * 2.399963, d = Sculpt.Dice(k, 1272), r = .032 * Math.Sqrt((k + .5) / 6), h = .010 + .012 * d, x = Math.Cos(a), z = Math.Sin(a); Mwblade(m, C(r * x, 0, r * z), C(r * 1.05 * x, h * .6, r * 1.05 * z), C(r * 1.12 * x, h, r * 1.12 * z), .0050, .0044, a, C(1, 1, 1)); } }

        // petals round a middle: so many, from r0 to r1, rising by so much, each a small closed leaf
        static void Mwpetals(Sculpt m, double[] o, int n, double r0, double r1, double rise, double wide, double[] c, double turn = 0)
        {
            for (int k = 0; k < n; k++) { double a = turn + 2 * Math.PI * k / n, x = Math.Cos(a), z = Math.Sin(a); double[] At(double r, double side, double up) => C(o[0] + r * x - side * z, o[1] + rise * (r - r0) / (r1 - r0) + up, o[2] + r * z + side * x); int f = m.Count; double mid = r0 + (r1 - r0) * .62; var up1 = Sculpt.Unit(C(-x * rise * 12, 1, -z * rise * 12)); m.Corner(At(r0, 0, 0), up1, Lit(c, .74)); m.Corner(At(mid, wide, 0), up1, Lit(c, .96)); m.Corner(At(r1, 0, .0004), up1, Lit(c, 1.06)); m.Corner(At(mid, -wide, 0), up1, Lit(c, .96)); m.Corner(At(mid, 0, -.0022), C(0, -1, 0), Lit(c, .60)); m.Corner(At(mid, 0, .0018), up1, Lit(c, 1.02)); foreach (var (i, j) in new[] { (0, 1), (1, 2), (2, 3), (3, 0) }) { m.Tri.Add(f + 5); m.Tri.Add(f + i); m.Tri.Add(f + j); m.Tri.Add(f + 4); m.Tri.Add(f + j); m.Tri.Add(f + i); } }
        }
        // the flowers of the meadow on their stems: a daisy, a cornflower, clover, a buttercup
        internal static void Mwbloom(Sculpt m, int kind)
        {
            double[] green = C(.150, .330, .060); void Stem(double x, double z, double h) { m.Stick(new[] { C(0, 0, 0), C(x * .35, h * .55, z * .35), C(x, h, z) }, new[] { .0024, .0022, .0019 }, green, t => .6 + .5 * t, 5); } void Leaves(double x, double z, double h, double r) { for (int k = 0; k < 2; k++) { double a = 1.1 + k * 2.8, q = (.22 + .2 * k) / .55 * .35, ox = x * q, oz = z * q; Mwblade(m, C(ox, h * (.22 + .2 * k), oz), C(ox + r * .45 * Math.Cos(a), h * (.38 + .2 * k), oz + r * .45 * Math.Sin(a)), C(ox + r * Math.Cos(a), h * (.48 + .2 * k), oz + r * Math.Sin(a)), .0028, .0036, a, C(.26, .52, .12)); } }
            if (kind == 0) { Stem(.012, .004, .196); Leaves(.012, .004, .196, .030); var o = C(.012, .197, .004); Mwpetals(m, o, 11, .0050, .0235, .0035, .0042, C(.90, .89, .85)); Orb(m, C(o[0], o[1] + .0016, o[2]), .0072, .0042, .0072, y => Lit(C(.92, .58, .030), .86 + .24 * y), 10, 6); }
            else if (kind == 1) { Stem(-.010, .010, .205); Leaves(-.010, .010, .205, .026); var o = C(-.010, .205, .010); Mwpetals(m, o, 8, .0040, .0215, .0110, .0064, C(.060, .150, .760)); Mwpetals(m, C(o[0], o[1] + .0016, o[2]), 6, .0020, .0120, .0110, .0036, C(.170, .100, .620), .4); Turn(m, new[,] { { 0, -.0120 }, { .0052, -.0105 }, { .0062, -.0040 }, { .0042, .0020 }, { 0, .0020 } }, 8, (k, w) => Lit(green, k % 2 == 0 ? .8 : 1.1), o); }
            else if (kind == 2) { Stem(.006, -.012, .168); var o = C(.006, .172, -.012); Orb(m, o, .0135, .0125, .0135, y => Mix(C(.58, .130, .330), C(.82, .360, .560), .5 + .5 * y), 12, 8); Mwpetals(m, C(o[0], o[1] + .0010, o[2]), 9, .0060, .0158, .0070, .0040, C(.72, .220, .440)); Mwpetals(m, C(o[0], o[1] + .0050, o[2]), 7, .0040, .0125, .0090, .0036, C(.80, .320, .530), .3); foreach (double h in new[] { .070, .105 }) Mwpetals(m, C(.002, h, -.004), 3, .0020, .0230, .0060, .0095, C(.130, .340, .080), h * 20); }
            else { Stem(-.006, -.008, .182); Leaves(-.006, -.008, .182, .028); var o = C(-.006, .183, -.008); Mwpetals(m, o, 5, .0020, .0170, .0085, .0090, C(.94, .690, .030)); Orb(m, C(o[0], o[1] + .0030, o[2]), .0042, .0036, .0042, y => C(.78, .56, .050), 8, 5); }
        }

        // the scythe as it is held: in the frame of whoever mows, the blade a finger over the ground before the feet and to the left
        internal static void Mwscythe(Sculpt m)
        {
            double[] wood = C(.400, .225, .092), right = Mowright(), left = Mowleft(), heel = C(-.212, .026, .322), top = C(.066, .311, .100); m.Stick(new[] { heel, Plus(Lit(heel, .5), right, .5), right, Plus(Lit(right, .5), left, .5), left, top }, new[] { .0078, .0074, .0072, .0072, .0074, .0082 }, wood, t => .9 + .16 * Math.Sin(t * 19), 9);
            var along = Sculpt.Unit(Sculpt.Less(left, right)); foreach (var (at, to) in new[] { (right, C(.25, .55, .80)), (left, C(-.30, .75, .58)) }) Posed(m, Plus(at, along, .012), to, null, q => Turn(q, new[,] { { 0, 0 }, { .0046, 0 }, { .0042, .012 }, { .0062, .024 }, { .0046, .0320 }, { 0, .0325 } }, 8, (k, w) => Lit(C(.27, .140, .055), k == 3 ? 1.3 : 1)));
            Posed(m, Plus(heel, C(0, 0, 0), 1), Sculpt.Less(right, heel), null, q => Turn(q, new[,] { { 0, -.006 }, { .0100, -.004 }, { .0112, .008 }, { .0104, .024 }, { 0, .025 } }, 10, (k, w) => Lit(WROUGHT, .9 + .3 * Sculpt.Dice(k, Math.Round(w * 2)))));
            ScytheBlade(m, new[] { C(-.214, .019, .326), C(-.160, .016, .368), C(-.090, .014, .404), C(-.010, .013, .426), C(.070, .013, .434), C(.140, .014, .424), C(.196, .016, .398) }, new[] { .0300, .0360, .0360, .0330, .0270, .0180, .0040 }, 1);
        }
        // the rake: its head at the origin, the handle back along −z; the head is set askew, so that it lies flat when the handle is raised
        internal static void Mwrake(Sculpt m)
        {
            /* the handle ends at the right hip, MOWHIP beside the middle of whoever rakes */ double[] wood = C(.470, .280, .115), pale = C(.600, .400, .190); Helve(m, C(0, 0, 0), C(0, 0, -MOWRAKE), .0066, wood, 1.15); var flat = C(0, Math.Cos(.56), -Math.Sin(.56)); Posed(m, C(0, 0, 0), flat, C(0, Math.Sin(.56), Math.Cos(.56)), q =>
            {
                Beam(q, C(0, 0, 0), C(.1080, .0070, .0080), wood, 12680, 2, .25); for (int k = 0; k < 9; k++) { double x = -.096 + .024 * k; q.Stick(new[] { C(x, .0090, 0), C(x, -.0060, 0), C(x, -.0330, .0040), C(x, -.0390, .0050) }, new[] { .0032, .0036, .0026, .0010 }, pale, t => 1.05 - .2 * t, 6); }
            });
            foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(s * .0720, .0020, -.0010), C(s * .0360, .0050, -.0560), C(0, .0030, -.1250) }, new[] { .0036, .0034, .0032 }, wood, t => 1.1, 6);
        }

        static double[] Hayes(double d) => Mix(C(.560, .470, .120), C(.800, .610, .215), d);
        // the stack: as wide and as high as one, straws all over it
        internal static void Mwstack(Sculpt m)
        {
            var row = new[,] { { 0, 0 }, { .94, 0 }, { 1.03, .05 }, { 1.05, .16 }, { 1.00, .30 }, { .91, .46 }, { .78, .61 }, { .61, .75 }, { .41, .87 }, { .20, .96 }, { 0, 1.0 } }; double Swell(int k, double w) => k == 0 || k == 10 ? 1 : 1 + .030 * Math.Sin(w * 5 + k * 1.3) + .022 * Math.Sin(w * 9 - k * 2.1); Turn(m, row, 34, (k, w) => Lit(Hayes(.35 + .35 * Math.Sin(w * 7 + k * 1.9) * Math.Sin(w * 3 - k)), .62 + .045 * k), Swell);
            for (int k = 0; k < 440; k++)
            {
                double u = (k + .5) / 440, w = k * 2.399963, d = Sculpt.Dice(k, 12681), e = Sculpt.Dice(k, 12682), at = 2 + 7.6 * Math.Pow(u, 1.25); int i = Math.Min(9, (int)at); double f = at - i, r = row[i, 0] + (row[i + 1, 0] - row[i, 0]) * f, y = row[i, 1] + (row[i + 1, 1] - row[i, 1]) * f, l = .16 + .16 * d, side = (e - .5) * 1.7, down = -.85 + .5 * d, sw = Math.Sin(w), cw = Math.Cos(w); double[] On(double t, double off) { double a = w + side * l * t / Math.Max(.25, r), yy = Math.Max(.01, y + down * l * t), rr = r - (row[i + 1, 0] - row[i, 0]) / Math.Max(.04, row[i + 1, 1] - row[i, 1]) * 0 + (y - yy) * Math.Min(1.4, (row[i, 0] - row[i + 1, 0]) / Math.Max(.05, row[i + 1, 1] - row[i, 1])); rr = Math.Min(1.10, Math.Max(0, rr)) + off; return C(rr * Math.Sin(a), yy, rr * Math.Cos(a)); }
                m.Stick(new[] { On(0, -.010), On(.5, .030), On(1, .020 + .05 * e) }, new[] { .0085, .0095, .0045 }, Hayes(d), t => .84 + .34 * t, 4);
            }
        }
        // the pole in the middle, its top
        internal static void Mwpole(Sculpt m) => Timber(m, C(0, 0, 0), C(.004, .660, -.003), .0120, .0090, 12683);

        internal static void Toyhay(Sculpt m)
        {
            Toylawn(m, 43); var at = C(-.070, .004, -.060); int f = m.Count; Mwstack(m); for (int k = f; k < m.Count; k++) { m.Pos[k * 3] = at[0] + m.Pos[k * 3] * .205; m.Pos[k * 3 + 1] = at[1] + m.Pos[k * 3 + 1] * .390; m.Pos[k * 3 + 2] = at[2] + m.Pos[k * 3 + 2] * .205; } Toy(m, "own_mw_pole", at, .74);
            Ornaments.Put(m, q => { int n = q.Count; Mwrake(q); for (int k = n; k < q.Count; k++) { double y = q.Pos[k * 3 + 1], z = q.Pos[k * 3 + 2], a = q.Nor[k * 3 + 1], b = q.Nor[k * 3 + 2], c = Math.Cos(1.20), s = Math.Sin(1.20); q.Pos[k * 3 + 1] = y * c - z * s; q.Pos[k * 3 + 2] = y * s + z * c; q.Nor[k * 3 + 1] = a * c - b * s; q.Nor[k * 3 + 2] = a * s + b * c; } }, C(.155, .020, .130), .80, -.55);
            for (int k = 0; k < 17; k++) { double a = -.55 + 2.5 * k / 16.0 + .9, r = .225 + .040 * Sculpt.Dice(k, 12684); if (k is > 5 and < 9) continue; var o = C(r * Math.Cos(a), .006, r * Math.Sin(a)); double y = 6.28 * Sculpt.Dice(k, 12685); Toy(m, k % 2 == 0 ? "own_mw_grass0" : "own_mw_grass1", o, .62, y, 0, 0, Mix(C(.170, .360, .060), C(.330, .520, .120), Sculpt.Dice(k, 12686))); if (k % 3 != 1) Toy(m, "own_mw_bloom" + k % 4, o, .72, y); }
        }
    }
}
