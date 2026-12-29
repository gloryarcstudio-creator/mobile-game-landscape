// Step U788: the things to play and to sit at on the island's own squares, which were cut out of a few faces: the drums of the storytellers' court (skin, hoops, lacing, sticks) and cushions on its benches,
// the posts of the ring toss with rings of rope, the round tables of the tea house with a pot and cups on them, and its stools. In the model's own space; the boards, posts and awnings stay.
using System;

namespace TerraMir.Core
{
    static class Pleasures
    {
        static double[] C(params double[] c) => c;
        static readonly double[] WOOD = { .34, .17, .07 }, PALE = { .56, .36, .17 }, SKIN = { .86, .78, .60 }, ROPE = { .74, .56, .28 }, RED = { .66, .10, .05 }, TEAL = { .02, .36, .34 }, OCHRE = { .84, .48, .06 }, CHINA = { .86, .84, .78 }, BLUE = { .10, .24, .52 }, TEA = { .30, .10, .02 }, BRASS = { .74, .46, .10 }, FLAG = { .90, .20, .07 };

        // the second level of the court and of the ring toss: a pennant on either pole (it was one triangle, seen from one side only) and flowers in the tubs the poles stand in
        internal static bool Poles(Sculpt m, Sculpt.Part q)
        {
            if (q.Faces == 1 && Math.Abs(q.Half(1) - .1) < .01 && Math.Abs(q.Half(0) - .12) < .01)
            {
                double x0 = q.Hi[0], y0 = q.Mid(1), z0 = q.Mid(2), way = x0 < 0 ? 0 : 2; double[] At(double u, double v) => C(x0 - .26 * u, y0 + (v - .5) * .2 * (1 - .92 * u) - .022 * u * u, z0 + .020 * Math.Sin(u * 7.5 + way) * u + .004);
                Trinkets.Sheet(m, 12, 4, At, (u, v) => { double k = .96 + .10 * Math.Cos(u * 7.5 + way); var c = u < .12 ? SKIN : FLAG; return C(c[0] * k, c[1] * k, c[2] * k); }, .90); return true;
            }
            if (q.Faces == 24 && Math.Abs(q.Half(0) - .055) < .004 && Math.Abs(q.Half(1) - .485) < .01) { Mast(m, q.Mid(0), q.Mid(2), q.Hi[1]); return true; }      // step U789
            if (q.Faces != 24 || Math.Abs(q.Half(0) - .125) > .004 || q.Lo[1] > .08) return false; double x = q.Mid(0), z = q.Mid(2), y = q.Lo[1], top = q.Hi[1];
            Ornaments.Lathe(m, x, z, new[] { .098, y, .102, y + .004, .124, top - .022, .132, top - .020, .133, top, .118, top + .001, .114, top - .014 }, TEAL, 22, .14, .05); Ornaments.Disc(m, C(x, top - .012, z), .116, C(.12, .06, .025), C(.10, .05, .02), 18);
            for (int k = 0; k < 30; k++) { double w = k * 2.4, r = .050 + .040 * Sculpt.Dice(k, x), l = .050 + .022 * Sculpt.Dice(k, 5); Crowns.Blade(m, C(x + Math.Cos(w) * r, top - .010, z + Math.Sin(w) * r), Sculpt.Unit(C(Math.Cos(w) * 1.1, .62, Math.Sin(w) * 1.1)), C(-Math.Cos(w) * .3, 1, -Math.Sin(w) * .3), l * 1.5, C(.16, .44, .06), .8 + .4 * Sculpt.Dice(k, 7)); }
            for (int k = 0; k < 11; k++) { double w = k * 2.4 + .7, r = .062 + .040 * Sculpt.Dice(k, 11); Shrubs.Bloom(m, C(x + Math.Cos(w) * r, top + .036 + .014 * Sculpt.Dice(k, 13), z + Math.Sin(w) * r), Sculpt.Unit(C(Math.Cos(w) * .5, 1, Math.Sin(w) * .5)), .038, 6, k % 3 == 0 ? C(.88, .74, .56) : k % 3 == 1 ? C(.78, .03, .07) : C(.92, .30, .01), C(.95, .75, .2), .3, k); }
            return true;
        }

        // a round pole with a ribbon wound round it and a ball of brass on top (it had six flat sides)
        internal static void Mast(Sculpt m, double x, double z, double top, double LOW = .12)
        {
            const int S = 14, U = 22; for (int k = 0; k < S; k++)      // every strip winds round the pole, five of them are the ribbon
            {
                bool band = k < 5; double o = band ? .0022 : 0; int from = m.Count; for (int u = 0; u <= U; u++) for (int e = 0; e < 2; e++) { double t = (double)u / U, w = 2 * Math.PI * ((double)(k + e) / S + t * 3.6), r = .044 - .012 * t + o; m.Corner(C(x + Math.Cos(w) * r, LOW + (top - LOW) * t, z + Math.Sin(w) * r), C(Math.Cos(w), 0, Math.Sin(w)), band ? CHINA : FLAG, .92 + .14 * Math.Cos(w - 1)); }
                for (int u = 0; u < U; u++) { int a = from + u * 2; m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); }
            }
            Ornaments.Lathe(m, x, z, new[] { .030, top - .004, .040, top + .002, .040, top + .010, .020, top + .014, .020, top + .020, .034, top + .032, .038, top + .048, .032, top + .064, .016, top + .076, 0, top + .079 }, BRASS, 16, .5);
        }

        // songcourt: two drums, six benches
        internal static bool Court(Sculpt m, Sculpt.Part q)
        {
            if (Poles(m, q)) return true;
            if (q.Faces == 30) { if (q.Half(1) > .05) Drum(m, q.Mid(0), q.Lo[1], q.Mid(2), q.Half(0), q.Hi[1] + .022, q.Mid(0) < 0 ? RED : TEAL, q.Mid(0) < 0); return true; }
            if (q.Faces == 12 && Math.Abs(q.Half(0) - .295) < .01 && q.Half(2) < .06) for (int s = -1; s <= 1; s += 2) Cushion(m, q.Mid(0) + s * .135, q.Hi[1], q.Mid(2), .105, .050, new[] { RED, OCHRE, TEAL }[((int)Math.Round((q.Mid(2) + 1) / .23) + (s > 0 ? 1 : 0) + (q.Mid(0) > 0 ? 2 : 0)) % 3], q.Mid(0) * 9 + q.Mid(2) * 5 + s);
            return false;
        }

        static void Drum(Sculpt m, double x, double low, double z, double r, double top, double[] c, bool sticks)
        {
            double h = top - low, wide = r * .97, foot = r * .80; double At(double u) => foot + (wide - foot) * u + .010 * Math.Sin(Math.PI * u); double[] P(double w, double u, double o) => C(x + Math.Cos(w) * (At(u) + o), low + h * u, z + Math.Sin(w) * (At(u) + o));
            Ornaments.Lathe(m, x, z, new[] { foot * .9, low, At(0), low + .002, At(.25), low + h * .25, At(.5), low + h * .5, At(.75), low + h * .75, At(.94), low + h * .94 }, c, 22, .10, .06);
            foreach (double u in new[] { .07, .91 }) Ornaments.Lathe(m, x, z, new[] { At(u) - .004, low + h * u - .013, At(u) + .008, low + h * u - .012, At(u) + .008, low + h * u + .012, At(u) - .004, low + h * u + .013 }, PALE, 22, .08, .05);
            // the skin over the rim, a little darker where it is struck
            Ornaments.Lathe(m, x, z, new[] { At(.96) + .006, low + h * .955, At(1) + .006, top - .004, At(1) - .004, top + .002, At(1) * .72, top + .001 }, SKIN, 22); Ornaments.Disc(m, C(x, top + .0012, z), At(1) * .72, C(SKIN[0] * .90, SKIN[1] * .86, SKIN[2] * .80), SKIN, 22);
            for (int k = 0; k < 20; k++) { double w0 = 2 * Math.PI * k / 20, w1 = 2 * Math.PI * (k + 1) / 20; bool up = (k & 1) == 0; m.Stick(new[] { P(w0, up ? .11 : .87, .0045), P((w0 + w1) / 2, .49, .0065), P(w1, up ? .87 : .11, .0045) }, new[] { .0035, .0035, .0035 }, ROPE, t => 1, 4); }
            if (!sticks) return; for (int s = -1; s <= 1; s += 2) { var a = C(x - .085, top + .009, z + s * .022 + .03); var b = C(x + .070, top + .010, z - s * .030 + .01); m.Stick(new[] { a, b }, new[] { .0055, .0042 }, PALE, t => 1, 6); Ornaments.Egg(m, b, C(.011, .010, .010), PALE, 8, 5); }
        }

        // a flat pillow with a seam round it
        internal static void Cushion(Sculpt m, double x, double y, double z, double wide, double deep, double[] c, double seed)
        {
            const int N = 20; int from = m.Count, first = m.Tri.Count; double turn = (Sculpt.Dice(seed, 3) - .5) * .16, cs = Math.Cos(turn), sn = Math.Sin(turn); double[] r = { .93, 1, .90, .55 }, h = { 0, .011, .021, .026 };
            for (int u = 0; u < 4; u++) for (int k = 0; k < N; k++) { double w = 2 * Math.PI * (k + .5) / N, co = Math.Cos(w), si = Math.Sin(w), box = 1 / Math.Pow(Math.Pow(Math.Abs(co), 5) + Math.Pow(Math.Abs(si), 5), .2) * r[u], a = co * box * wide, d = si * box * deep; m.Corner(C(x + a * cs + d * sn, y + h[u], z - a * sn + d * cs), C(co, u, si), c, u == 1 ? 1.22 : .92 + .05 * u + .06 * Sculpt.Dice(seed + k, u)); }
            for (int u = 0; u < 3; u++) for (int k = 0; k < N; k++) { int a = from + u * N + k, b = from + u * N + (k + 1) % N; m.Face(a, b, a + N); m.Face(b, b + N, a + N); } int mid = m.Corner(C(x, y + .024, z), C(0, 1, 0), c, .88); for (int k = 0; k < N; k++) m.Face(mid, from + 3 * N + k, from + 3 * N + (k + 1) % N); m.Light(from, first);
        }

        // ringyard: three posts, each with a ring of sixteen little boards round its foot
        internal static bool Rings(Sculpt m, Sculpt.Part q)
        {
            if (Poles(m, q)) return true; double x = q.Mid(0), z = q.Mid(2);
            if (q.Faces == 36 && q.Half(0) > .08) { Herds.Ringfoot(m, x, z); if (Math.Abs(x) < .1) Herds.Throwline(m, -.42, .42, .076, .235); return true; } if (q.Faces == 12 && q.Half(0) < .04 && q.Half(2) > .6) { Herds.Paling(m, q); return true; }      // step U1069 (Core/Ringyards)
            if (q.Faces == 36)
            {
                double t = q.Hi[1]; Ornaments.Lathe(m, x, z, new[] { .024, .200, .023, .30, .021, t - .06, .019, t - .035, .013, t - .028, .013, t - .020, .024, t - .008, .029, t + .012, .024, t + .032, .010, t + .043, .0, t + .045 }, RED, 16, .22); foreach (double y in new[] { .245, .315 }) Ornaments.Lathe(m, x, z, new[] { .0245, y, .0250, y + .002, .0244, y + .026, .0236, y + .028 }, CHINA, 16, .1);
                if (Math.Abs(x) < .1) { Ring(m, C(x + .012, .212, z - .006), .055, .28, .7, TEAL); Pile(m, .43, .076, .43); } return true;
            }
            if (q.Faces != 12 || Math.Abs(q.Half(1) - .0125) > .002 || Math.Abs(q.Mid(1) - .095) > .01) return false;
            foreach (double px in new[] { -.36, 0, .36 }) if (Math.Abs(x - px - .15) < .004) Ring(m, C(px + .01, .088, z + .006), .146, 0, 0, px == 0 ? OCHRE : ROPE); return true;
        }
        static void Pile(Sculpt m, double x, double y, double z) { Ring(m, C(x, y + .012, z), .085, 0, 0, RED); Ring(m, C(x + .010, y + .036, z - .008), .085, 0, 0, OCHRE); Ring(m, C(x - .030, y + .064, z + .022), .085, .30, 2.4, TEAL); }

        // a ring of twisted rope; tilt: how far it leans, way: to which side
        static void Ring(Sculpt m, double[] at, double r, double tilt, double way, double[] c)
        {
            const int N = 30, S = 6; int from = m.Count; double thick = Math.Min(.0145, r * .16), ct = Math.Cos(tilt), st = Math.Sin(tilt), cw = Math.Cos(way), sw = Math.Sin(way); double[] Lean(double x, double y, double z) { double a = x * cw + z * sw, b = -x * sw + z * cw, a1 = a * ct - y * st, y1 = a * st + y * ct; return C(a1 * cw - b * sw, y1, a1 * sw + b * cw); }
            for (int k = 0; k < N; k++) for (int s = 0; s < S; s++) { double w = 2 * Math.PI * k / N, a = 2 * Math.PI * s / S, o = Math.Cos(a), u = Math.Sin(a), twist = .5 + .5 * Math.Cos(a * 1 + k * 2 * Math.PI / 3), t = thick * (.93 + .12 * twist); var p = Lean(Math.Cos(w) * (r + o * t), u * t, Math.Sin(w) * (r + o * t)); m.Corner(C(at[0] + p[0], at[1] + p[1], at[2] + p[2]), Lean(Math.Cos(w) * o, u, Math.Sin(w) * o), c, .78 + .36 * twist); }
            for (int k = 0; k < N; k++) for (int s = 0; s < S; s++) { int a = from + k * S + s, b = from + (k + 1) % N * S + s, a1 = from + k * S + (s + 1) % S, b1 = from + (k + 1) % N * S + (s + 1) % S; m.Face(a, b, a1); m.Face(b, b1, a1); }
        }

        // teahouse: three tables on one leg, six stools
        internal static bool Tea(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), z = q.Mid(2);
            if (q.Faces == 36 && Math.Abs(q.Half(0) - .1215) < .004 && q.Half(1) < .02) { Table(m, x, q.Hi[1], z, x * 7 + z * 11); return true; }
            if ((q.Faces == 24 && Math.Abs(q.Half(1) - .09) < .004 || q.Faces == 48) && q.Half(0) < .03 && Math.Abs(q.Lo[1] - .11) < .01)      // one leg and a parasol's pole are one part at the second level: it stays
            {
                double y = q.Lo[1] - .012; Ornaments.Lathe(m, x, z, new[] { .066, y, .068, y + .010, .050, y + .020, .024, y + .036, .019, y + .060, .026, y + .085, .019, y + .110, .021, y + .165, .040, y + .188 }, WOOD, 16, .14); return q.Faces == 24;
            }
            if (q.Faces == 12 && Math.Abs(q.Half(1) - .0525) < .004 && q.Half(0) < .05 && q.Half(2) < .05)
            {
                double y = q.Lo[1]; for (int k = 0; k < 4; k++) { double w = Math.PI * (k + .5) / 2 + x; m.Stick(new[] { C(x + Math.Cos(w) * .040, y - .010, z + Math.Sin(w) * .040), C(x + Math.Cos(w) * .024, y + .082, z + Math.Sin(w) * .024) }, new[] { .0070, .0075 }, WOOD, t => .9 + .15 * t, 6); }
                Ornaments.Lathe(m, x, z, new[] { .030, y + .072, .043, y + .076, .045, y + .086, .041, y + .092 }, PALE, 18, .1); Ornaments.Lathe(m, x, z, new[] { .038, y + .090, .045, y + .098, .042, y + .110, .024, y + .116, 0, y + .117 }, TEAL, 18, .06); return true;
            }
            return false;
        }
        static void Table(Sculpt m, double x, double top, double z, double s)
        {
            Ornaments.Lathe(m, x, z, new[] { .060, top - .030, .116, top - .026, .124, top - .018, .124, top - .008, .119, top - .001 }, PALE, 28, .12, .05); Ornaments.Disc(m, C(x, top, z), .120, C(PALE[0] * 1.12, PALE[1] * 1.12, PALE[2] * 1.12), PALE, 28);
            // a round cloth, a pot, two cups on saucers
            Ornaments.Disc(m, C(x, top + .0022, z), .082, CHINA, C(.80, .76, .68), 24); Ornaments.Hoop(m, C(x, top + .0030, z), .066, .073, RED, 24); double y = top + .003, w0 = s, px = x, pz = z; x += Math.Cos(s) * .047; z += Math.Sin(s) * .047;      // beside the middle: a parasol may stand there
            Ornaments.Lathe(m, x, z, new[] { .012, y, .020, y + .003, .028, y + .014, .029, y + .024, .022, y + .036, .013, y + .041 }, BLUE, 16, .35); Ornaments.Lathe(m, x, z, new[] { .015, y + .040, .012, y + .045, .004, y + .048, .0055, y + .053, .003, y + .057, 0, y + .058 }, CHINA, 12, .2);
            double c0 = Math.Cos(w0 + 1.4), s0 = Math.Sin(w0 + 1.4); m.Stick(new[] { C(x + c0 * .024, y + .016, z + s0 * .024), C(x + c0 * .038, y + .024, z + s0 * .038), C(x + c0 * .047, y + .037, z + s0 * .047) }, new[] { .0065, .0048, .0034 }, BLUE, t => 1.05, 7); m.Stick(new[] { C(x - c0 * .020, y + .035, z - s0 * .020), C(x - c0 * .040, y + .033, z - s0 * .040), C(x - c0 * .041, y + .019, z - s0 * .041), C(x - c0 * .026, y + .013, z - s0 * .026) }, new[] { .0032, .0036, .0036, .0030 }, BLUE, t => 1, 5);
            foreach (int e in new[] { -1, 1 }) { double w = w0 + Math.PI + e * .95, cx = px + Math.Cos(w) * .076, cz = pz + Math.Sin(w) * .076; Ornaments.Lathe(m, cx, cz, new[] { .008, y, .021, y + .003, .022, y + .0045, .010, y + .004 }, CHINA, 14); Ornaments.Lathe(m, cx, cz, new[] { .007, y + .003, .011, y + .010, .0145, y + .021, .0130, y + .021, .0110, y + .016 }, e > 0 ? CHINA : BRASS, 14, .15); Ornaments.Disc(m, C(cx, y + .0165, cz), .0115, TEA, TEA, 12); }
        }
    }
}
