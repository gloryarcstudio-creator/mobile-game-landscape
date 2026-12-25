// Step U841: the seven old places of Core/Mysteries, in the same parts as the monuments (Core/Monuments): the stones that always stand, those that have fallen and those that were raised again, and what
// is no stone, before and after. The page's own are stacked from boxes and balls. Camp: what the residents bring along while they work there.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Monuments
    {
        static readonly double[] OAK = { .32, .165, .060 }, PINE = { .58, .365, .155 }, TAR = { .13, .070, .032 }, SILVER = { .36, .31, .25 }, IRON = { .085, .092, .105 }, RUST = { .26, .105, .040 }, ICE = { .74, .90, 1 }, FROST = { .50, .74, .92 }, SNOW = { .90, .94, .97 }, GLOW = { .10, .66, .78 }, DULL = { .17, .27, .32 }, WHITE = { 1, .98, .90 }, CANVAS = { .84, .77, .60 }, RED = { .62, .085, .055 }, SEA = { .05, .36, .42 }, ROPE = { .60, .43, .21 }, DUNE = { .80, .60, .32 }, NIGHT = { .030, .026, .024 };

        static bool Old(Sculpt m, string key, Of part)
        {
            switch (key)
            {
                case "circle": Menhirs(m, part); return true; case "frost": Gate(m, part); return true; case "cedar": Shrine(m, part); return true; case "tower": Tower(m, part); return true;
                case "beacon": Beacon(m, part); return true; case "sun": Terraces(m, part); return true; case "ship": Wreck(m, part); return true; default: return false;
            }
        }

        // ---- what they are made with
        static double[] Mix(double[] a, double[] b, double t) => C(a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, a[2] + (b[2] - a[2]) * t);
        static double D(double a, double b) => Sculpt.Dice(a, b);
        // a board or a beam from a to b; side: the way of its width; half so wide and half so thick
        static void Board(Sculpt m, double[] a, double[] b, double[] side, double wide, double thick, double[] c, double seed)
        {
            var d = Sculpt.Unit(Sculpt.Less(b, a)); double q = Rounding.Dot(side, d); side = Sculpt.Unit(C(side[0] - d[0] * q, side[1] - d[1] * q, side[2] - d[2] * q)); var up = Rounding.Cross(d, side); double own = .80 + .40 * D(seed, 3);
            double[] P(int e, double s, double t) { var o = e == 0 ? a : b; return C(o[0] + side[0] * s * wide + up[0] * t * thick, o[1] + side[1] * s * wide + up[1] * t * thick, o[2] + side[2] * s * wide + up[2] * t * thick); }
            void Side(double[] n, double[] p0, double[] p1, double[] p2, double[] p3, double light) { int f = m.Corner(p0, n, c, own * light); m.Corner(p1, n, c, own * light * 1.06); m.Corner(p2, n, c, own * light * 1.02); m.Corner(p3, n, c, own * light * .96); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); }
            foreach (int s in new[] { -1, 1 }) { Side(C(up[0] * s, up[1] * s, up[2] * s), P(0, -1, s), P(1, -1, s), P(1, 1, s), P(0, 1, s), 1); Side(C(side[0] * s, side[1] * s, side[2] * s), P(0, s, -1), P(1, s, -1), P(1, s, 1), P(0, s, 1), 1.16); Side(C(d[0] * s, d[1] * s, d[2] * s), P(s < 0 ? 0 : 1, -1, -1), P(s < 0 ? 0 : 1, 1, -1), P(s < 0 ? 0 : 1, 1, 1), P(s < 0 ? 0 : 1, -1, 1), 1.30); }
        }
        static void Pole(Sculpt m, double[] a, double[] b, double r, double[] c, int sides = 8) => m.Stick(new[] { a, C((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, (a[2] + b[2]) / 2), b }, new[] { r * 1.08, r, r * .92 }, c, t => .92 + .14 * t, sides);
        // a roof of shingles in rows, round or nearly square (edge: 2 round, 8 square) about (x, z), from the eave (r0x, r0z, y0) up to the ridge (r1, y1), hollow in its middle; gone: how many of them are missing
        static void Shingles(Sculpt m, double x, double z, double r0x, double r0z, double y0, double r1, double y1, int rows, int n, double edge, double sag, double[] c, double[] other, double gone, double seed)
        {
            double[] On(double t, double w) { double co = Math.Cos(w), si = Math.Sin(w), box = 1 / Math.Pow(Math.Pow(Math.Abs(co), edge) + Math.Pow(Math.Abs(si), edge), 1 / edge), rx = r0x + (r1 - r0x) * t, rz = r0z + (r1 - r0z) * t; return C(x + co * box * rx, y0 + (y1 - y0) * (t - sag * Math.Sin(Math.PI * t)), z + si * box * rz); }
            if (gone <= 0)      // a whole roof has its boards beneath: no light comes through between the shingles
            {
                const int S = 48; int U = rows * 2, from = m.Count, first = m.Tri.Count; for (int u = 0; u <= U; u++) for (int k = 0; k < S; k++) { var p = On((double)u / U * .97 + .015, 2 * Math.PI * k / S); m.Corner(C(p[0], p[1] - .004, p[2]), C(0, 1, 0), c, .62); }
                for (int u = 0; u < U; u++) for (int k = 0; k < S; k++) { int a = from + u * S + k, b = from + u * S + (k + 1) % S; m.Face(a, a + S, b); m.Face(b, a + S, b + S); } m.Light(from, first);
            }
            for (int e = 0; e < rows; e++) for (int k = 0; k < n; k++)
            {
                if (D(k * 3 + e * 17, seed) < gone) continue; double w = 2 * Math.PI * (k + (e & 1) * .5) / n, t0 = (double)e / rows, t1 = Math.Min(1, (e + 1.45) / rows); var a = On(t0, w); var b = On(t1, w); double[] p = On(t0, w + .02), side = Sculpt.Less(p, a), g = Sculpt.Unit(Rounding.Cross(side, Sculpt.Less(b, a))); if (g[1] < 0) g = C(-g[0], -g[1], -g[2]);
                double l0 = Math.Sqrt(Rounding.Dot(Sculpt.Less(On(t0, w + Math.PI / n), On(t0, w - Math.PI / n)), Sculpt.Less(On(t0, w + Math.PI / n), On(t0, w - Math.PI / n)))) * .5, lift = .016 + .006 * D(k, e + seed), tone = .78 + .42 * D(k + e * 7, seed + 1); var paint = D(k + e * 5, seed + 2) < .22 ? other : c; side = Sculpt.Unit(side); double l1 = l0 * (1 - .85 / rows / Math.Max(.3, 1 - t0 * .8));
                double[] Q(double[] o, double s, double l, double h) => C(o[0] + side[0] * s * l + g[0] * h, o[1] + side[1] * s * l + g[1] * h, o[2] + side[2] * s * l + g[2] * h); int f = m.Corner(Q(a, -1, l0 * .96, lift), g, paint, tone * .92); m.Corner(Q(a, 1, l0 * .96, lift), g, paint, tone * .92); m.Corner(Q(b, 1, l1, .004), g, paint, tone * 1.08); m.Corner(Q(b, -1, l1, .004), g, paint, tone * 1.08); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3);
                var o1 = Sculpt.Unit(Sculpt.Less(a, b)); f = m.Corner(Q(a, -1, l0 * .96, lift), o1, paint, tone * 1.2); m.Corner(Q(a, 1, l0 * .96, lift), o1, paint, tone * 1.2); m.Corner(Q(a, 1, l0 * .96, -.012), o1, paint, tone * .7); m.Corner(Q(a, -1, l0 * .96, -.012), o1, paint, tone * .7); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3);
                var under = C(-g[0], -g[1], -g[2]); f = m.Corner(Q(a, -1, l0 * .96, -.012), under, OAK, .5); m.Corner(Q(a, 1, l0 * .96, -.012), under, OAK, .5); m.Corner(Q(b, 1, l1, -.012), under, OAK, .5); m.Corner(Q(b, -1, l1, -.012), under, OAK, .5); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3);
            }
        }
        // where a fire burns, and how large it is against one of a pit; 0: no fire here. On the land it is drawn alive (FireView), in a picture as it stands
        public static double Hearth(string key, out double y) { y = key == "circle" ? .29 : HIGH + .32; return key == "circle" ? 1.75 : key == "beacon" ? 2.35 : 0; }
        public static bool Fire(string key, List<double> pos, List<double> nor, List<double> col, List<int> tri) { double size = Hearth(key, out double y); if (size <= 0) return false; Blaze.Light(new Sculpt(pos, nor, col, tri), 0, y, 0, size); return true; }
        // small flags on a rope between two points
        static void Bunting(Sculpt m, double[] a, double[] b, double[] g, int n, double seed)
        {
            double[] On(double t) => C(a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t - .30 * t * (1 - t) * .6, a[2] + (b[2] - a[2]) * t); var at = new double[9][]; var thin = new double[9]; for (int k = 0; k < 9; k++) { at[k] = On(k / 8.0); thin[k] = .0065; } m.Stick(at, thin, ROPE, t => 1, 5);
            for (int k = 0; k < n; k++) { double t = (k + .5) / n, w = .34 / n; var p = On(t - w); var q = On(t + w); var c = (k + (int)seed) % 3 == 0 ? RED : (k + (int)seed) % 3 == 1 ? CREAM : SEA; foreach (int s in new[] { -1, 1 }) { var n1 = C(g[0] * s, g[1] * s + .1, g[2] * s); int f = m.Corner(p, n1, c); m.Corner(q, n1, c); m.Corner(C((p[0] + q[0]) / 2 + g[0] * .015, (p[1] + q[1]) / 2 - .105, (p[2] + q[2]) / 2 + g[2] * .015), n1, c, .86); m.Face(f, f + 1, f + 2); } }
        }
        // a stone lantern: foot, post, a chamber with a light, a hat
        static void StoneLantern(Sculpt m, double x, double z, double size, double seed) { double s = size; Block(m, x, z, 0, 1, .10 * s, .10 * s, -.15, .07 * s, ROCK, seed); Hewn(m, C(x, .05 * s, z), C(x, .34 * s, z), C(1, 0, 0), .045 * s, .045 * s, .040 * s, .040 * s, PALE, seed + 1); Block(m, x, z, 0, 1, .085 * s, .085 * s, .33 * s, .385 * s, ROCK, seed + 2); foreach (int i in new[] { -1, 1 }) foreach (int j in new[] { -1, 1 }) Hewn(m, C(x + i * .058 * s, .37 * s, z + j * .058 * s), C(x + i * .058 * s, .53 * s, z + j * .058 * s), C(1, 0, 0), .016 * s, .016 * s, .016 * s, .016 * s, PALE, seed + 3 + i + j * 2); Block(m, x, z, 0, 1, .120 * s, .120 * s, .52 * s, .585 * s, DARK, seed + 8); Block(m, x, z, 0, 1, .060 * s, .060 * s, .58 * s, .65 * s, ROCK, seed + 9); }
        static void Glim(Sculpt m, double x, double y, double z, double r) { int from = m.Count; const int S = 8, U = 5; for (int u = 0; u <= U; u++) for (int k = 0; k < S; k++) { double a = Math.PI * (.04 + .92 * u / U), w = 2 * Math.PI * k / S; var d = C(Math.Sin(a) * Math.Cos(w), Math.Cos(a), Math.Sin(a) * Math.Sin(w)); m.Corner(C(x + d[0] * r, y + d[1] * r * 1.25, z + d[2] * r), d, Festivities.PAPER); } for (int u = 0; u < U; u++) for (int k = 0; k < S; k++) { int a = from + u * S + k, b = from + u * S + (k + 1) % S; m.Face(a, b, a + S); m.Face(b, b + S, a + S); } }
        // a lantern of iron and glass that hangs from there
        static void HangLamp(Sculpt m, double x, double y, double z, double s) { Pole(m, C(x, y, z), C(x, y - .05 * s, z), .005, IRON, 5); Ornaments.Lathe(m, x, z, new[] { .052 * s, y - .080 * s, .012 * s, y - .040 * s }, IRON, 8); Glim(m, x, y - .125 * s, z, .034 * s); Ornaments.Lathe(m, x, z, new[] { 0, y - .185 * s, .044 * s, y - .183 * s, .046 * s, y - .168 * s, .036 * s, y - .164 * s }, IRON, 8); for (int k = 0; k < 4; k++) { double w = Math.PI / 4 + k * Math.PI / 2; Pole(m, C(x + Math.Cos(w) * .040 * s, y - .172 * s, z + Math.Sin(w) * .040 * s), C(x + Math.Cos(w) * .040 * s, y - .075 * s, z + Math.Sin(w) * .040 * s), .0045 * s, IRON, 4); } }
        static void Grass(Sculpt m, double r0, double r1, int n, double size, double seed, bool dry = false, double from = 0, double to = 6.2832) { for (int k = 0; k < n; k++) { double a = from + (to - from) * D(k, seed), r = r0 + (r1 - r0) * D(k, seed + 1); Courtyard.Tuft(m, Math.Cos(a) * r, -.012, Math.Sin(a) * r, size * (.75 + .55 * D(k, seed + 2)), 6, dry || k % 4 == 0 ? DRY : GRASS, k + seed); } }
        // a low heap: snow, sand
        static void Drift(Sculpt m, double x, double z, double rx, double rz, double h, double[] c, double seed, double turn = 0, double y = 0)
        {
            const int A = 20, U = 6; double co = Math.Cos(turn), si = Math.Sin(turn); int from = m.Count, first = m.Tri.Count; m.Corner(C(x, y + h, z), C(0, 1, 0), c, 1.04); for (int u = 1; u <= U; u++) for (int k = 0; k < A; k++) { double w = 2 * Math.PI * k / A, r = (double)u / U, e = 1 + .10 * Math.Sin(w * 3 + seed) + .06 * Math.Sin(w * 5 + seed * 2), a = Math.Cos(w) * r * rx * e, b = Math.Sin(w) * r * rz * e; m.Corner(C(x + a * co - b * si, y + h * (.5 + .5 * Math.Cos(Math.PI * r)) * (1 + .12 * Math.Sin(w * 2 + r * 4 + seed)) - .02 * r * r, z + a * si + b * co), C(0, 1, 0), c, 1 - .04 * r + .03 * Math.Sin(w * 4 + r * 9)); }
            for (int k = 0; k < A; k++) { int n = (k + 1) % A; m.Face(from, from + 1 + k, from + 1 + n); for (int u = 0; u + 1 < U; u++) { int a = from + 1 + u * A; m.Face(a + k, a + n, a + A + k); m.Face(a + n, a + A + n, a + A + k); } } m.Light(from, first);
        }
        static void Chest(Sculpt m, double[] o, double turn, double s, bool open)
        {
            Ornaments.Put(m, q =>
            {
                for (int k = 0; k < 3; k++) { double y = .045 + k * .080; foreach (int e in new[] { -1, 1 }) { Board(q, C(-.20, y, e * .125), C(.20, y, e * .125), C(0, 1, 0), .038, .012, OAK, k + e * 3 + 5); Board(q, C(e * .20, y, -.12), C(e * .20, y, .12), C(0, 1, 0), .038, .012, OAK, k + e * 5 + 11); } }
                foreach (int e in new[] { -1, 1 }) { Board(q, C(e * .13, .01, .139), C(e * .13, .25, .139), C(1, 0, 0), .016, .005, BRONZE, 20); Board(q, C(e * .13, .01, -.139), C(e * .13, .25, -.139), C(1, 0, 0), .016, .005, BRONZE, 21); } Board(q, C(-.19, .03, 0), C(.19, .03, 0), C(0, 0, 1), .118, .01, TAR, 22);
                double lid = open ? 1.15 : 0; for (int k = 0; k < 5; k++) { double w = Math.PI * (k + .5) / 5, y = Math.Sin(w) * .075, z = Math.Cos(w) * .13 + .13, yy = y * Math.Cos(lid) + z * Math.Sin(lid), zz = z * Math.Cos(lid) - y * Math.Sin(lid); double gy = Math.Cos(w) * 1.0, gz = -Math.Sin(w) * .6; Board(q, C(-.205, .25 + yy, -.13 + zz), C(.205, .25 + yy, -.13 + zz), C(0, -gy * Math.Cos(lid) + -gz * Math.Sin(lid) * -1, -gz * Math.Cos(lid) + gy * Math.Sin(lid)), .034, .012, k == 2 ? PINE : OAK, k + 30); }
                if (open) { for (int k = 0; k < 4; k++) { double x = -.12 + k * .08; Pole(q, C(x, .20, -.08), C(x + .02, .285, .07), .024, k % 2 == 0 ? CREAM : CANVAS, 9); Pole(q, C(x + .006, .235, -.018), C(x + .013, .262, .024), .0265, RED, 9); } } else Ornaments.Disc(q, C(0, .20, .146), .001, GOLD, GOLD, 4);
            }, o, s, turn);
        }

        // ---- the circle of the first settlers: seven standing stones in a half ring, a bowl for the fire
        static double Stand(int k) => (160 + k * 36.67) * Math.PI / 180; static double Tall(int k) => new[] { .52, .74, .98, 1.16, 1.02, .78, .56 }[k]; const double RING = 1.04;
        static void Menhir(Sculpt m, int k) { double a = Stand(k), h = Tall(k), b = a + .02 * (k % 3 - 1); Hewn(m, At(RING, a, -.26), At(RING - .03 + .05 * D(k, 5), b, h), C(-Math.Sin(a), 0, Math.Cos(a)), .150 + .02 * D(k, 1), .098, .092 + .03 * D(k, 2), .066, k % 3 == 0 ? PALE : ROCK, k * 11 + 700); }
        static void Boat(Sculpt m, double[] o, double[] side, double[] g, double s, double[] hull, double[] sail)      // a boat drawn on a stone
        {
            double[] P(double x, double y) => C(o[0] + side[0] * x * s + g[0] * .004, o[1] + y * s, o[2] + side[2] * x * s + g[2] * .004); void Tri(double[] c, double x0, double y0, double x1, double y1, double x2, double y2) { int f = m.Corner(P(x0, y0), g, c); m.Corner(P(x1, y1), g, c); m.Corner(P(x2, y2), g, c); m.Face(f, f + 1, f + 2); }
            for (int k = 0; k < 8; k++) { double x0 = -1 + k * .25, x1 = x0 + .25, y0 = .30 * x0 * x0, y1 = .30 * x1 * x1, d0 = -.34 * (1 - x0 * x0), d1 = -.34 * (1 - x1 * x1); Tri(hull, x0, y0, x1, y1, x0, d0); Tri(hull, x1, y1, x1, d1, x0, d0); } Tri(hull, -.05, .02, .05, .02, .05, 1.25); Tri(hull, -.05, .02, .05, 1.25, -.05, 1.25); Tri(sail, .10, .30, .78, .42, .10, 1.18); Tri(sail, -.10, .30, -.58, .42, -.10, 1.02);
        }
        static void Menhirs(Sculpt m, Of part)
        {
            if (part == Of.Stone)
            {
                for (int k = 0; k < 7; k++) if (k != 1 && k != 4 && k != 6) Menhir(m, k); Round(m, .27, .47, 10, -.20, .050, ROCK, 5); Ornaments.Lathe(m, 0, 0, new[] { .17, .02, .15, .10, .20, .17, .29, .26, .325, .345, .315, .368, .285, .355, .22, .27, 0, .235 }, PALE, 24, 0, .14);
                for (int e = 0; e < 4; e++) Block(m, .04 * (e % 2 * 2 - 1), .62 + e * .185, 0, 1, .135 + .03 * D(e, 3), .075, -.18, .026 + .01 * D(e, 4), PALE, 720 + e); for (int k = 0; k < 7; k++) { double a = Stand(k) + .31, r = .72 + .16 * D(k, 9); Block(m, Math.Cos(a) * r, Math.Sin(a) * r, Math.Cos(a * 2), Math.Sin(a * 2), .075, .055, -.18, .018 + .015 * D(k, 6), DARK, 730 + k); }
            }
            else if (part == Of.Fallen) { double a = Stand(1); Hewn(m, At(1.12, a - .06, .02), At(.46, a + .30, .10), C(0, 1, .1), .10, .155, .070, .100, ROCK, 741); a = Stand(4); Hewn(m, At(.98, a, .03), At(1.32, a + .72, .07), C(0, 1, 0), .100, .150, .066, .095, PALE, 742); a = Stand(6); Hewn(m, At(1.02, a, -.2), At(1.22, a + .10, .36), C(-Math.Sin(a), 0, Math.Cos(a)), .150, .095, .100, .070, ROCK, 743); }
            else if (part == Of.Raised) { foreach (int k in new[] { 1, 4, 6 }) Menhir(m, k); }
            else if (part == Of.Wild)
            {
                Ornaments.Disc(m, C(0, .312, 0), .262, C(.17, .11, .05), C(.12, .075, .035), 18); for (int k = 0; k < 9; k++) { double w = k * 2.4, r = .05 + .17 * D(k, 3); Courtyard.Tuft(m, Math.Cos(w) * r, .30, Math.Sin(w) * r, .12, 5, k % 3 == 0 ? DRY : GRASS, k); } for (int k = 0; k < 5; k++) { double w = k * 1.3; Shrubs.Bloom(m, C(Math.Cos(w) * .15, .42 + .03 * D(k, 5), Math.Sin(w) * .15), C(0, 1, .3), .034, 5, C(.92, .88, .82), GOLD, .3, k); }
                foreach (int k in new[] { 0, 2, 3, 5 }) { double a = Stand(k); var g = C(-Math.Cos(a), 0, -Math.Sin(a)); if (g[2] < 0) g = C(-g[0], 0, -g[2]); double r = Math.Sin(a) < 0 ? RING - .10 : RING + .10; Ivy(m, At(r, a, .02), At(r - .015, a, Tall(k) * (.62 + .25 * D(k, 1))), g, .22, 34, k * 3); } Grass(m, .55, 1.30, 26, .15, 31);
            }
            else
            {
                for (int k = 1; k < 6; k++) { double a = Stand(k); var g = C(-Math.Cos(a), 0, -Math.Sin(a)); Boat(m, At(RING - .098 + .006 * (k == 3 ? 1 : 0), a, Tall(k) * .50), C(-g[2], 0, g[0]), g, .070 + .012 * (k % 2), k % 2 == 1 ? BLUE : RED, k % 2 == 1 ? WHITE : CREAM); }
                for (int k = 0; k < 6; k++) { double a = k * 1.05 + .3; Ornaments.Log(m, C(Math.Cos(a) * .17, .30, Math.Sin(a) * .17), C(-Math.Cos(a) * .05, .42, -Math.Sin(a) * .05), .026, k); }
                foreach (int s in new[] { -1, 1 }) { double x = s * .66, z = .74; Ornaments.Log(m, C(x - s * .20, .03, z + .17), C(x - s * .20, .10, z + .17), .055, 3 + s); Ornaments.Log(m, C(x + s * .10, .03, z - .15), C(x + s * .10, .10, z - .15), .055, 5 + s); Board(m, C(x - s * .27, .128, z + .25), C(x + s * .15, .128, z - .21), C(.6 * s, 0, .8), .075, .020, PINE, 9 + s); }
                for (int k = 1; k < 5; k++) { double a = Stand(k), b = Stand(k + 1); Bunting(m, At(RING - .05, a, Tall(k) - .05), At(RING - .05, b, Tall(k + 1) - .05), C(-Math.Cos((a + b) / 2), 0, -Math.Sin((a + b) / 2)), 5, k); } foreach (int k in new[] { 0, 6 }) { double a = Stand(k); Lamp(m, Math.Cos(a) * (RING - .22), .0, Math.Sin(a) * (RING - .22), .052); } Grass(m, 1.12, 1.32, 14, .11, 41);
            }
        }

        // ---- the gates of frost: an arch of pale blue stone over a paved way
        const double LEG = .73, SPRING = .94;
        static void Vault(Sculpt m, int k) { double a = Math.PI * (k + .5) / 9; bool key = k == 4; Hewn(m, C(Math.Cos(a) * (LEG - .19), SPRING + Math.Sin(a) * (LEG - .19), 0), C(Math.Cos(a) * (LEG + (key ? .26 : .19)), SPRING + Math.Sin(a) * (LEG + (key ? .26 : .19)), 0), C(-Math.Sin(a), Math.Cos(a), 0), .090, key ? .235 : .205, .152, key ? .245 : .210, key ? WHITE : D(k, 3) < .4 ? FROST : ICE, 760 + k); }
        static void Gate(Sculpt m, Of part)
        {
            if (part == Of.Stone)
            {
                foreach (int s in new[] { -1, 1 }) { Block(m, s * LEG, 0, 0, 1, .245, .285, -.25, .10, FROST, 750 + s); for (int e = 0; e < 5; e++) for (int j = 0; j < 2; j++) Block(m, s * LEG + (e % 2 == 0 ? (j - .5) * .185 : 0), e % 2 == 0 ? 0 : (j - .5) * .205, 0, 1, e % 2 == 0 ? .088 : .182, e % 2 == 0 ? .205 : .100, .09 + e * .17, .09 + (e + 1) * .17, D(e * 3 + j, s + 5) < .3 ? FROST : ICE, 770 + e * 5 + j + s * 40); }
                foreach (int s in new[] { -1, 1 }) for (int e = 0; e < 3; e++) Block(m, s * (LEG + .30 + e * .175), -.02, 0, 1, .084, .120, -.2, .46 - e * .15 + .04 * D(e, s), e == 1 ? FROST : ICE, 790 + e + s * 4);
                for (int e = 0; e < 6; e++) for (int s = -1; s <= 1; s += 2) Block(m, s * .15 + .02 * D(e, s), -.92 + e * .37, 0, 1, .140, .165, -.2, .020 + .010 * D(e, s + 3), ICE, 800 + e * 2 + s); foreach (int k in new[] { 0, 1, 7, 8 }) Vault(m, k);
            }
            else if (part == Of.Fallen) { Hewn(m, C(-.36, .06, .42), C(-.06, .08, .60), C(0, 1, .2), .11, .16, .13, .17, ICE, 811); Hewn(m, C(.30, .05, .86), C(.62, .09, .70), C(0, 1, 0), .10, .15, .13, .17, FROST, 812); Hewn(m, C(.16, .07, -.40), C(.40, .05, -.62), C(0, 1, 0), .11, .16, .12, .17, ICE, 813); Hewn(m, C(-.98, .04, .52), C(-.74, .10, .74), C(0, 1, .3), .10, .15, .12, .16, ICE, 814); }
            else if (part == Of.Raised) { for (int k = 2; k <= 6; k++) Vault(m, k); }
            else if (part == Of.Wild)
            {
                foreach (int s in new[] { -1, 1 }) Drift(m, s * .82, .10, .42, .50, .13, SNOW, 3 + s, .3 * s, .0); Drift(m, .25, .62, .55, .30, .12, SNOW, 7, .4); Drift(m, -.22, -.52, .46, .30, .10, SNOW, 9, -.3); foreach (int s in new[] { -1, 1 }) Drift(m, s * .80, SPRING + .52, .13, .20, .055, SNOW, 12 + s, 0, 0);
                Gem(m, C(-.02, .13, .30), C(.7, .5, .3), .15, DULL); Grass(m, .7, 1.25, 12, .13, 55, true);
            }
            else
            {
                for (int k = 0; k < 9; k++) { double a = Math.PI * (k + .5) / 9; if (k < 1 || k > 7) continue; double r = LEG + (k == 4 ? .265 : .195); Drift(m, Math.Cos(a) * r, 0, .105 * (.4 + .6 * Math.Sin(a)), .20, .050 * Math.Sin(a), SNOW, k, 0, SPRING + Math.Sin(a) * r - .012); }
                Pole(m, C(0, SPRING + .56, 0), C(0, SPRING + .32, 0), .010, BRONZE, 6); Hoop(m, C(0, SPRING + .315, 0), C(1, 0, 0), C(0, 1, 0), .024, .006, .006, GOLD); Gem(m, C(0, SPRING + .12, 0), C(0, 1, 0), .165, GLOW); Hoop(m, C(0, SPRING + .12, 0), C(1, 0, 0), C(0, 0, 1), .118, .010, .007, GOLD);
                foreach (int s in new[] { -1, 1 }) { Star(m, C(s * LEG, .60, .212), C(1, 0, 0), C(0, 1, 0), .085, .42, 6, GOLD); HangLamp(m, s * (LEG - .27), SPRING - .02, .10, 1.25); Pole(m, C(s * (LEG - .15), SPRING, .10), C(s * (LEG - .28), SPRING - .01, .10), .011, IRON, 6); } foreach (int s in new[] { -1, 1 }) Drift(m, s * 1.12, .16, .22, .26, .07, SNOW, 21 + s, 0);
            }
        }
        static void Gem(Sculpt m, double[] o, double[] up, double r, double[] c)
        {
            up = Sculpt.Unit(up); var u = Sculpt.Unit(Rounding.Cross(up, C(.1, .2, 1))); var v = Rounding.Cross(up, u); const int N = 6; double[] On(double w, double q, double h) => C(o[0] + (u[0] * Math.Cos(w) + v[0] * Math.Sin(w)) * q + up[0] * h, o[1] + (u[1] * Math.Cos(w) + v[1] * Math.Sin(w)) * q + up[1] * h, o[2] + (u[2] * Math.Cos(w) + v[2] * Math.Sin(w)) * q + up[2] * h);
            for (int k = 0; k < N; k++)
            {
                double a = k * 2 * Math.PI / N, b = a + 2 * Math.PI / N, l = .72 + .55 * D(k, 3); void F(double light, params double[][] p) { var g = Sculpt.Unit(Rounding.Cross(Sculpt.Less(p[1], p[0]), Sculpt.Less(p[2], p[0]))); if (Rounding.Dot(g, Sculpt.Less(p[0], o)) < 0) g = C(-g[0], -g[1], -g[2]); int f = m.Count; foreach (var q in p) m.Corner(q, g, c, light); for (int e = 2; e < p.Length; e++) m.Face(f, f + e - 1, f + e); }
                F(l * 1.25, On(a, r * .56, r * .25), On(b, r * .56, r * .25), On(0, 0, r * 1.05)); F(l, On(a, r * .56, r * .25), On(b, r * .56, r * .25), On(b, r * .50, -r * .35), On(a, r * .50, -r * .35)); F(l * .8, On(a, r * .50, -r * .35), On(b, r * .50, -r * .35), On(0, 0, -r * 1.15));
            }
        }

        // ---- the shrine of cedar: a wooden shelter with two roofs on a base of stone
        const double FLOOR = .17;
        static void Shrine(Sculpt m, Of part)
        {
            if (part == Of.Stone) { for (int j = 0; j < 4; j++) for (int i = 0; i < 4; i++) { bool rim = i == 0 || i == 3 || j == 0 || j == 3; Block(m, (i - 1.5) * .40 + .02 * (j % 2), (j - 1.5) * .345 - .08, 0, 1, .194, .168, -.22, FLOOR - (rim ? .012 * D(i, j) : 0), D(i * 5, j) < .3 ? PALE : ROCK, 830 + i * 4 + j); } for (int e = 0; e < 2; e++) for (int i = 0; i < 2; i++) Block(m, (i - .5) * .37, .72 + e * .17, 0, 1, .180, .082, -.2, FLOOR * (e == 0 ? .66 : .33), PALE, 850 + e * 2 + i); }
            else if (part == Of.Fallen) { Hewn(m, C(-1.02, .05, .86), C(-.66, .07, 1.02), C(0, 1, 0), .050, .050, .045, .045, PALE, 861); Block(m, -1.12, .62, .5, .8, .11, .10, -.05, .07, ROCK, 862); Block(m, 1.02, .92, .2, 1, .10, .10, -.15, .06, ROCK, 863); Block(m, 1.18, .60, .9, .4, .12, .11, -.04, .05, DARK, 864); }
            else if (part == Of.Raised) { StoneLantern(m, -.98, .92, 1.05, 870); StoneLantern(m, .98, .92, 1.05, 880); }
            else
            {
                bool whole = part == Of.Restored; double[] wood = whole ? OAK : SILVER, plank = whole ? PINE : Mix(SILVER, OAK, .4), roof = whole ? SEA : C(.20, .27, .22), roof2 = whole ? C(.07, .27, .33) : C(.30, .26, .20); double top = 1.02;
                foreach (int i in new[] { -1, 1 }) foreach (int j in new[] { -1, 1 }) { bool lean = !whole && i == 1 && j == 1; Pole(m, C(i * .58, FLOOR - .02, j * .46 - .08), C(i * .58 + (lean ? .10 : 0), top, j * .46 - .08 + (lean ? .07 : 0)), .050, wood, 10); if (!lean) foreach (int s in new[] { 0, 1 }) Pole(m, C(i * .58, top - .20, j * .46 - .08), C(i * (.58 - (s == 0 ? .20 : 0)), top - .01, j * (.46 - (s == 1 ? .18 : 0)) - .08), .022, wood, 6); }
                foreach (int j in new[] { -1, 1 }) Board(m, C(-.74, top, j * .46 - .08), C(.74, top, j * .46 - .08), C(0, 1, 0), .040, .036, wood, j + 3); foreach (int i in new[] { -1, 1 }) Board(m, C(i * .58, top + .05, -.72), C(i * .58, top + .05, .56), C(0, 1, 0), .034, .032, wood, i + 8);
                for (int k = 0; k < 9; k++) { if (!whole && (k == 2 || k == 5 || k == 6)) continue; double x = -.50 + k * .125, h = whole ? top - .05 : top - .05 - .30 * D(k, 3); Board(m, C(x, FLOOR, -.53), C(x + (whole ? 0 : .03 * (D(k, 5) - .5)), h, -.53), C(1, 0, 0), .056, .012, plank, k); } Board(m, C(-.56, .62, -.505), C(.56, .62, -.505), C(0, 1, 0), .030, .014, wood, 31);
                foreach (int i in new[] { -1, 1 }) for (int k = 0; k < (whole ? 5 : 3); k++) Board(m, C(i * .58, FLOOR, -.44 + k * .10), C(i * .58, whole ? .56 : .30 + .3 * D(k, i + 4), -.44 + k * .10), C(0, 0, 1), .044, .012, plank, 40 + k + i);
                Shingles(m, 0, -.08, 1.02, .88, top + .02, .36, top + .40, 6, 34, 7, .16, roof, roof2, whole ? 0 : .34, 4); foreach (int i in new[] { -1, 1 }) foreach (int j in new[] { -1, 1 }) Pole(m, C(i * .22, top + .30, j * .20 - .08), C(i * .22, top + .60, j * .20 - .08), .024, wood, 6);
                if (whole)
                {
                    Shingles(m, 0, -.08, .50, .44, top + .56, .03, top + .92, 5, 22, 6, .14, roof, roof2, 0, 9); Ornaments.Lathe(m, 0, -.08, new[] { .030, top + .90, .046, top + .925, .020, top + .95, .034, top + .985, .012, top + 1.02, 0, top + 1.08 }, GOLD, 12, .3);
                    for (int k = 0; k < 6; k++) { double t = k / 6.0; Pole(m, C(-.52 + t * 1.04, top - .10 - .05 * Math.Sin(Math.PI * t), .40), C(-.52 + (t + 1 / 6.0) * 1.04, top - .10 - .05 * Math.Sin(Math.PI * (t + 1 / 6.0)), .40), .020, ROPE, 7); } for (int k = 0; k < 4; k++) { double x = -.36 + k * .24; Board(m, C(x, top - .15, .405), C(x + .008, top - .29, .41), C(1, 0, 0), .030, .003, WHITE, 60); }
                    Ornaments.Lathe(m, 0, .22, new[] { .070, top - .285, .074, top - .27, .058, top - .20, .050, top - .135, .026, top - .105, 0, top - .10 }, BRONZE, 14, .3); Pole(m, C(0, top - .11, .22), C(0, top - .01, .22), .008, IRON, 5);
                    Board(m, C(-.40, FLOOR + .15, -.40), C(.40, FLOOR + .15, -.40), C(0, 0, 1), .095, .016, PINE, 70); foreach (int i in new[] { -1, 1 }) Board(m, C(i * .32, FLOOR, -.40), C(i * .32, FLOOR + .14, -.40), C(0, 0, 1), .075, .016, OAK, 71); Ornaments.Lathe(m, -.24, -.40, new[] { .045, FLOOR + .166, .062, FLOOR + .21, .056, FLOOR + .26, .034, FLOOR + .285, .038, FLOOR + .30 }, CLAY, 12, .2); Ornaments.Egg(m, C(.02, FLOOR + .22, -.40), C(.085, .062, .070), C(.70, .43, .16)); Ornaments.Egg(m, C(.24, FLOOR + .235, -.40), C(.066, .075, .062), CANVAS); Hoop(m, C(.24, FLOOR + .285, -.40), C(1, 0, 0), C(0, 0, 1), .026, .008, .006, ROPE);
                    foreach (int i in new[] { -1, 1 }) { Glim(m, i * .98, .475, .92, .048); HangLamp(m, i * .72, top - .02, .38, 1.15); }
                }
                else
                {
                    Shingles(m, .34, .62, .40, .34, .05, .08, .21, 3, 16, 6, 0, roof, roof2, .25, 13); Board(m, C(-.70, .02, 1.12), C(-.16, .05, 1.20), C(0, 0, 1), .052, .012, SILVER, 80); Board(m, C(.52, .03, 1.16), C(.98, .02, 1.28), C(0, 0, 1), .050, .012, SILVER, 81); Drift(m, -.50, .30, .30, .26, .10, SNOW, 5, 0, FLOOR - .01); Drift(m, .55, -.62, .46, .26, .22, SNOW, 6, 0, .02); Drift(m, -.95, -.30, .34, .50, .17, SNOW, 8, 0, 0); Grass(m, 1.0, 1.35, 10, .13, 65, true);
                }
            }
        }

        // ---- the overgrown tower of the woodmen
        const double WALL = .60, DRUM = .165; const int ROWS = 8;
        static void Course(Sculpt m, int e, Func<double, bool> has) { const int N = 13; for (int k = 0; k < N; k++) { double w = 2 * Math.PI * (k + .5 * (e & 1)) / N, mid = WALL - .012 * e; if (!has(w)) continue; Block(m, Math.Cos(w) * mid, Math.Sin(w) * mid, Math.Cos(w), Math.Sin(w), Math.PI * mid / N * 1.06, .105, e == 0 ? -.25 : e * DRUM - .004, (e + 1) * DRUM, D(k, e) < .25 ? DARK : D(k, e + 9) < .3 ? PALE : ROCK, 900 + e * 20 + k); } }
        static double Off(double w, double from) { double d = Math.Abs(w - from) % (2 * Math.PI); return Math.Min(d, 2 * Math.PI - d); }
        static bool Wall(int e, double w) => !(e < 4 && Off(w, Math.PI / 2) < .36) && !(e == 4 && (Off(w, .62) < .24 || Off(w, 2.52) < .24)); static bool Ragged(int e, double w) => e < 5 || Off(w, 3.9) < (e == 5 ? 2.2 : e == 6 ? 1.35 : .72);
        static void Tower(Sculpt m, Of part)
        {
            if (part == Of.Stone) { for (int e = 0; e < ROWS; e++) { int row = e; Course(m, e, w => Wall(row, w) && Ragged(row, w)); } Hewn(m, C(-.27, 4 * DRUM + .005, WALL - .03), C(.27, 4 * DRUM + .005, WALL - .03), C(0, 1, 0), .062, .125, .062, .125, PALE, 881); Block(m, 0, .80, 0, 1, .22, .10, -.2, .06, PALE, 882); Block(m, 0, .99, 0, 1, .17, .09, -.2, .03, ROCK, 883); Ornaments.Lathe(m, 0, 0, new[] { .54, -.1, .54, .02, 0, .025 }, DARK, 20); }
            else if (part == Of.Fallen) { for (int k = 0; k < 8; k++) { double a = new[] { .1, .75, 1.95, 2.35, 2.8, 5.6, 6.0, 5.1 }[k], r = .92 + .26 * D(k, 3); Block(m, Math.Cos(a) * r, Math.Sin(a) * r, Math.Cos(a * 5), Math.Sin(a * 5), .13, .10, -.06, .085 + .05 * D(k, 5), k % 3 == 0 ? DARK : ROCK, 890 + k); } }
            else if (part == Of.Raised) { for (int e = 5; e < ROWS; e++) { int row = e; Course(m, e, w => Wall(row, w) && !Ragged(row, w)); } }
            else if (part == Of.Wild)
            {
                for (int k = 0; k < 11; k++) { double a = k * .571 + .3; if (Off(a, Math.PI / 2) < .2) continue; double r = WALL + .118, h = Ragged(6, a) ? 1.05 : .80; Ivy(m, At(r, a, .0), At(r - .06, a + .12, h * (.75 + .4 * D(k, 1))), C(Math.Cos(a), 0, Math.Sin(a)), .36, 44, k * 7 + 2); }
                m.Stick(new[] { C(-.10, .1, -.10), C(-.12, .9, -.12), C(-.04, 1.45, -.06), C(-.02, 1.85, -.04) }, new[] { .050, .042, .030, .012 }, C(.62, .58, .50), t => 1, 8); foreach (var q in new[] { C(-.02, 1.80, -.04, .34), C(-.26, 1.58, .02, .25), C(.20, 1.56, -.14, .26), C(.02, 1.52, .20, .23) }) for (int k = 0; k < 60; k++) { double y = 1 - 2 * (k + .5) / 60, w = k * 2.39996, s = Math.Sqrt(1 - y * y); var d = C(s * Math.Cos(w), y, s * Math.Sin(w)); Crowns.Blade(m, C(q[0] + d[0] * q[3], q[1] + d[1] * q[3] * .8, q[2] + d[2] * q[3]), Sculpt.Unit(C(d[0] + .4 * Math.Sin(k), d[1] - .5, d[2] + .4 * Math.Cos(k))), d, .115, C(.22, .46, .06), .78 + .5 * D(k, q[3])); }
                Board(m, C(-.20, .01, .70), C(.10, .46, .62), C(1, 0, 0), .05, .012, SILVER, 5); Grass(m, .85, 1.30, 30, .17, 71);
            }
            else
            {
                double y = ROWS * DRUM; for (int k = 0; k < 26; k++) { double a = 2 * Math.PI * k / 26; Board(m, At(.36, a, y + .025), At(.97, a, y + .025), C(-Math.Sin(a), 0, Math.Cos(a)), .100, .016, k % 3 == 0 ? OAK : PINE, k); } for (int k = 0; k < 9; k++) { double a = 2 * Math.PI * (k + .5) / 9; Pole(m, At(WALL + .02, a, y - .34), At(.88, a, y + .01), .026, OAK, 6); }
                const int P = 9; for (int k = 0; k < P; k++) { double a = 2 * Math.PI * (k + .5) / P, b = 2 * Math.PI * (k + 1.5) / P; Pole(m, At(.90, a, y), At(.86, a, y + .60), .026, OAK, 7); foreach (double h in new[] { .13, .25 }) Pole(m, At(.895, a, y + h), At(.895, b, y + h), .016, PINE, 5); for (int e = 1; e < 4; e++) { var p = At(.895, a, 0); var q = At(.895, b, 0); double t = e / 4.0; Pole(m, C(p[0] + (q[0] - p[0]) * t, y + .02, p[2] + (q[2] - p[2]) * t), C(p[0] + (q[0] - p[0]) * t, y + .25, p[2] + (q[2] - p[2]) * t), .010, PINE, 4); } }
                Shingles(m, 0, 0, 1.12, 1.12, y + .56, .02, y + 1.22, 8, 30, 2, .10, C(.17, .34, .10), C(.30, .40, .10), 0, 15); Pole(m, C(0, y + 1.15, 0), C(0, y + 1.60, 0), .016, OAK, 6); Ornaments.Lathe(m, 0, 0, new[] { .05, y + 1.19, .02, y + 1.27 }, GOLD, 10, .3); { double[][] flag = new double[7][]; for (int k = 0; k <= 5; k++) { double t = k / 5.0, f0 = .03 * Math.Sin(t * 5); foreach (int s in new[] { -1, 1 }) { m.Corner(C(.016 + t * .34, y + 1.58 - .02 * t, f0), C(.2, 0, s), RED); m.Corner(C(.016 + t * .34, y + 1.40 + .035 * t, f0), C(.2, 0, s), RED, .9); } } int from = m.Count - 24; for (int k = 0; k < 5; k++) for (int s = 0; s < 2; s++) { int a = from + k * 4 + s * 2; m.Face(a, a + 4, a + 1); m.Face(a + 1, a + 4, a + 5); } }
                for (int k = 0; k < 5; k++) Board(m, C(-.18 + k * .09, .02, WALL + .055), C(-.18 + k * .09, .60, WALL + .055), C(1, 0, 0), .043, .014, k % 2 == 0 ? OAK : PINE, 50 + k); foreach (double h in new[] { .16, .46 }) Board(m, C(-.20, h, WALL + .074), C(.16, h, WALL + .074), C(0, 1, 0), .020, .006, IRON, 60); Hoop(m, C(.13, .31, WALL + .082), C(1, 0, 0), C(0, 1, 0), .026, .005, .005, IRON);
                foreach (double a in new[] { .62, 2.52 }) { var g = C(Math.Cos(a), 0, Math.Sin(a)); var side = C(-g[2], 0, g[0]); var o = At(WALL - .02, a, 4.5 * DRUM); int f = m.Count; foreach (var q in new[] { (-1, -1), (1, -1), (1, 1), (-1, 1) }) m.Corner(C(o[0] + side[0] * q.Item1 * .10, o[1] + q.Item2 * .078, o[2] + side[2] * q.Item1 * .10), g, Festivities.PAPER); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); foreach (int s in new[] { -1, 0, 1 }) Board(m, C(o[0] + side[0] * s * .10 + g[0] * .02, o[1] - .085, o[2] + side[2] * s * .10 + g[2] * .02), C(o[0] + side[0] * s * .10 + g[0] * .02, o[1] + .085, o[2] + side[2] * s * .10 + g[2] * .02), side, s == 0 ? .008 : .016, .012, OAK, 65); foreach (int s in new[] { -1, 1 }) Board(m, C(o[0] - side[0] * .11 + g[0] * .02, o[1] + s * .085, o[2] - side[2] * .11 + g[2] * .02), C(o[0] + side[0] * .11 + g[0] * .02, o[1] + s * .085, o[2] + side[2] * .11 + g[2] * .02), C(0, 1, 0), .014, .014, OAK, 66); }
                // an oak leaf over the door, a lamp beside it, wood stacked by the wall
                Crowns.Blade(m, C(0, .70, WALL + .12), C(0, 1, 0), C(0, 0, 1), .15, C(.20, .46, .06), 1.2); foreach (int s in new[] { -1, 1 }) Crowns.Blade(m, C(s * .01, .72, WALL + .12), Sculpt.Unit(C(s, .5, 0)), C(0, 0, 1), .11, C(.20, .46, .06), 1.05); Pole(m, C(.32, .70, WALL - .02), C(.32, .74, WALL + .17), .012, IRON, 5); HangLamp(m, .32, .735, WALL + .16, 1.35);
                for (int e = 0; e < 3; e++) for (int k = 0; k < 4 - e; k++) { double a = 2.65; var o = At(WALL + .30, a, .05 + e * .085); double t = (k - (3 - e) / 2.0) * .10; Ornaments.Log(m, C(o[0] - Math.Sin(a) * t - Math.Cos(a) * .15, o[1], o[2] + Math.Cos(a) * t - Math.Sin(a) * .15), C(o[0] - Math.Sin(a) * t + Math.Cos(a) * .15, o[1], o[2] + Math.Cos(a) * t + Math.Sin(a) * .15), .046, e * 5 + k); }
                foreach (double a in new[] { 3.6, 4.4, 5.6 }) Ivy(m, At(WALL + .118, a, .0), At(WALL + .06, a + .10, .95), C(Math.Cos(a), 0, Math.Sin(a)), .26, 30, a * 9); Grass(m, .85, 1.25, 14, .12, 75);
            }
        }

        // ---- the fire by the shore: a round of stones that grows narrower, steps about it, an iron basket on top
        const double HIGH = 1.02; static double Broad(double y) => .60 - .20 * y / HIGH;
        static void Ringed(Sculpt m, int e, Func<double, bool> has) { const int N = 11; double r = Broad(e * .17 + .08) - .10; for (int k = 0; k < N; k++) { double w = 2 * Math.PI * (k + .5 * (e & 1)) / N; if (!has(w)) continue; Block(m, Math.Cos(w) * r, Math.Sin(w) * r, Math.Cos(w), Math.Sin(w), Math.PI * (r + .05) / N, .115, e == 0 ? -.25 : e * .17 - .004, (e + 1) * .17, D(k, e + 3) < .3 ? DARK : D(k, e + 5) < .35 ? PALE : ROCK, 1000 + e * 20 + k); } }
        static double Climb(int k) => .95 - k * .52; static bool Left(int e, double w) => e < 4 || Off(w, 4.2) < (e == 4 ? 1.6 : .8);
        static void Beacon(Sculpt m, Of part)
        {
            void Steps(int from, int to) { for (int k = from; k < to; k++) { double a = Climb(k), h = .10 + k * .112, r = Broad(h) + .115; Block(m, Math.Cos(a) * r, Math.Sin(a) * r, Math.Cos(a), Math.Sin(a), .165, .125, k < 3 ? -.2 : h - .10, h, k % 3 == 1 ? PALE : ROCK, 1130 + k); } }
            void Basket(double[] o, double[] up, double[] c)
            {
                up = Sculpt.Unit(up); var u = Sculpt.Unit(Rounding.Cross(up, C(.2, .1, 1))); var v = Rounding.Cross(up, u); double[] On(double w, double r, double h) => C(o[0] + (u[0] * Math.Cos(w) + v[0] * Math.Sin(w)) * r + up[0] * h, o[1] + (u[1] * Math.Cos(w) + v[1] * Math.Sin(w)) * r + up[1] * h, o[2] + (u[2] * Math.Cos(w) + v[2] * Math.Sin(w)) * r + up[2] * h);
                foreach (var q in new[] { (.13, .0), (.215, .17), (.262, .34) }) Hoop(m, On(0, 0, q.Item2), u, v, q.Item1, .015, .010, c); for (int k = 0; k < 10; k++) { double w = 2 * Math.PI * k / 10; m.Stick(new[] { On(w, .13, 0), On(w, .19, .10), On(w, .235, .22), On(w, .266, .36), On(w, .300, .41) }, new[] { .011, .011, .011, .011, .006 }, c, t => 1, 5); } for (int k = 0; k < 4; k++) { double w = k * Math.PI / 4; Pole(m, On(w, .13, .005), On(w + Math.PI, .13, .005), .010, c, 5); }
            }
            if (part == Of.Stone) { for (int e = 0; e < 6; e++) { int row = e; Ringed(m, e, w => Left(row, w)); } Ornaments.Lathe(m, 0, 0, new[] { .40, -.1, .40, .60, 0, .64 }, DARK, 18); Steps(0, 6); }
            else if (part == Of.Fallen) { for (int k = 0; k < 6; k++) { double a = new[] { .35, 1.25, 1.75, 2.5, 3.0, 5.9 }[k], r = .98 + .22 * D(k, 13); Block(m, Math.Cos(a) * r, Math.Sin(a) * r, Math.Cos(a * 4), Math.Sin(a * 4), .13, .105, -.06, .075 + .05 * D(k, 15), k % 2 == 0 ? ROCK : DARK, 1150 + k); } }
            else if (part == Of.Raised) { for (int e = 4; e < 6; e++) { int row = e; Ringed(m, e, w => !Left(row, w)); } Steps(6, 9); Round(m, .30, .53, 12, HIGH - .01, HIGH + .065, PALE, 1160); Ornaments.Lathe(m, 0, 0, new[] { .32, HIGH, .32, HIGH + .06, 0, HIGH + .062 }, ROCK, 18); }
            else if (part == Of.Wild)
            {
                Basket(C(.52, .19, .78), C(.75, .55, .25), RUST); { var o = C(.60, .28, .81); for (int k = 0; k < 40; k++) { double w = k * 2.4, r = .10 + .07 * D(k, 3); m.Stick(new[] { C(o[0] + Math.Cos(w) * r, o[1] - .03 + .09 * D(k, 5), o[2] + Math.Sin(w) * r), C(o[0] + Math.Cos(w + .8) * r * 1.1, o[1] - .01 + .08 * D(k, 6), o[2] + Math.Sin(w + .8) * r * 1.1) }, new[] { .008, .004 }, k % 2 == 0 ? DRY : C(.38, .25, .11), t => 1, 4); } for (int k = 0; k < 3; k++) Ornaments.Egg(m, C(o[0] - .03 + k * .045, o[1] + .035, o[2] + .02 * (k % 2)), C(.026, .021, .021), C(.66, .72, .60)); }
                for (int k = 0; k < 12; k++) { double a = k * .55, r = Broad(.1) + .03; Weed(m, At(r, a, .02 + .10 * D(k, 1)), a, .17, k); } for (int k = 0; k < 10; k++) { double a = 3.2 + k * .22, r = .28 + .12 * D(k, 9); Courtyard.Tuft(m, Math.Cos(a) * r, .66 + (k > 3 && k < 8 ? .33 : 0), Math.Sin(a) * r, .13, 5, k % 2 == 0 ? DRY : GRASS, k); } Grass(m, .80, 1.30, 20, .14, 81, true);
            }
            else
            {
                double y = HIGH + .06; for (int k = 0; k < 3; k++) { double a = k * 2.094 + .5; Pole(m, At(.24, a, y), At(.12, a, y + .20), .018, IRON, 6); } Basket(C(0, y + .17, 0), C(0, 1, 0), IRON); for (int k = 0; k < 7; k++) { double a = k * .9; Ornaments.Log(m, C(Math.Cos(a) * .16, y + .24, Math.Sin(a) * .16), C(-Math.Cos(a) * .06, y + .46, -Math.Sin(a) * .06), .030, k); }
                for (int e = 0; e < 3; e++) for (int k = 0; k < 5 - e; k++) { double a = 2.35, t = (k - (4 - e) / 2.0) * .098; var o = At(.93, a, .05 + e * .084); Ornaments.Log(m, C(o[0] - Math.Sin(a) * t - Math.Cos(a) * .16, o[1], o[2] + Math.Cos(a) * t - Math.Sin(a) * .16), C(o[0] - Math.Sin(a) * t + Math.Cos(a) * .16, o[1], o[2] + Math.Cos(a) * t + Math.Sin(a) * .16), .045, e * 7 + k); }
                // a rope along the steps, a bell for the fog, a lamp at the foot
                for (int k = 0; k < 8; k += 1) { double a = Climb(k), h = .10 + k * .112, r = Broad(h) + .22, b = Climb(k + 1), h1 = h + .112, r1 = Broad(h1) + .22; Pole(m, At(r, a, h - .02), At(r, a, h + .24), .013, OAK, 5); Pole(m, At(r, a, h + .22), At((r + r1) / 2, (a + b) / 2, (h + h1) / 2 + .19), .008, ROPE, 5); Pole(m, At((r + r1) / 2, (a + b) / 2, (h + h1) / 2 + .19), At(r1, b, h1 + .22), .008, ROPE, 5); if (k == 7) Pole(m, At(r1, b, h1 - .02), At(r1, b, h1 + .24), .013, OAK, 5); }
                Pole(m, C(-.62, -.05, .86), C(-.62, .78, .86), .030, OAK, 7); Pole(m, C(-.62, .74, .86), C(-.36, .74, .92), .020, OAK, 6); Pole(m, C(-.62, .56, .86), C(-.48, .74, .892), .014, OAK, 5); Ornaments.Lathe(m, -.42, .905, new[] { .078, .52, .082, .535, .064, .60, .054, .665, .028, .695, 0, .70 }, BRONZE, 14, .35); Pole(m, C(-.42, .69, .905), C(-.42, .74, .905), .007, IRON, 5); Pole(m, C(-.42, .53, .905), C(-.42, .42, .905), .006, ROPE, 5); Lamp(m, .30, .0, 1.05, .055); Grass(m, .95, 1.28, 10, .11, 85, true);
            }
        }

        // ---- the terraces of the sun: three white rounds, a great dial on top
        static readonly double[] TIER = { 1.24, .96, .69 }; static double Step(int t) => .13 * (t + 1);
        static void Terraces(Sculpt m, Of part)
        {
            double y = Step(2); if (part == Of.Stone)
            {
                for (int t = 0; t < 3; t++) { int n = 20 - t * 4; double r1 = TIER[t], r0 = t < 2 ? TIER[t + 1] - .06 : .36; for (int k = 0; k < n; k++) { double w = 2 * Math.PI * (k + .5 + .25 * t) / n, r = (r0 + r1) / 2; if (t < 2 && (t == 0 ? k == 3 || k == 12 : k == 9)) continue; Block(m, Math.Cos(w) * r, Math.Sin(w) * r, Math.Cos(w), Math.Sin(w), Math.PI * r1 / n * .985, (r1 - r0) / 2 - .003, t == 0 ? -.25 : Step(t - 1) - .03, Step(t) + .006 * (D(k, t) - .5), D(k, t + 4) < .2 ? PALE : WHITE, 1200 + t * 30 + k); } }
                Ornaments.Lathe(m, 0, 0, new[] { .39, y - .05, .39, y + .10, .355, y + .13, .34, y + .15 }, WHITE, 32, 0, .08); Ornaments.Disc(m, C(0, y + .15, 0), .342, PALE, WHITE, 32); for (int t = 0; t < 3; t++) Block(m, 0, TIER[t] + .045, 0, 1, .20, .055, t == 0 ? -.2 : Step(t - 1) - .02, Step(t) - .062, PALE, 1290 + t);
            }
            else if (part == Of.Fallen) { double w = 2 * Math.PI * 3.5 / 20; Block(m, Math.Cos(w) * 1.30, Math.Sin(w) * 1.24, .5, .8, .16, .12, -.05, .075, WHITE, 1300); w = 2 * Math.PI * 12.5 / 20; Block(m, Math.Cos(w) * 1.30, Math.Sin(w) * 1.30, .9, .3, .15, .12, -.06, .06, PALE, 1301); Hewn(m, C(-.10, Step(1) + .04, .82), C(.34, Step(0) + .06, 1.02), C(0, 1, .4), .040, .070, .022, .030, WHITE, 1302); foreach (var q in new[] { C(.80, .52), C(-.86, .36), C(-.62, -.80) }) Hewn(m, C(q[0], Step(0) + .035, q[1]), C(q[0] + .15, Step(0) + .045, q[1] + .06), C(0, 1, 0), .036, .046, .030, .040, WHITE, 1303 + q[0]); }
            else if (part == Of.Raised) { foreach (var q in new[] { (0, 3), (0, 12), (1, 9) }) { int t = q.Item1, n = 20 - t * 4; double r1 = TIER[t], r0 = TIER[t + 1] - .06, w = 2 * Math.PI * (q.Item2 + .5 + .25 * t) / n, r = (r0 + r1) / 2; Block(m, Math.Cos(w) * r, Math.Sin(w) * r, Math.Cos(w), Math.Sin(w), Math.PI * r1 / n * .985, (r1 - r0) / 2 - .003, t == 0 ? -.25 : Step(t - 1) - .03, Step(t), WHITE, 1310 + t); } for (int k = 0; k < 12; k++) { double a = k * Math.PI / 6 + Math.PI / 12; Hewn(m, At(1.08, a, Step(0) - .03), At(1.08, a, Step(0) + (k % 3 == 1 ? .25 : .17)), C(-Math.Sin(a), 0, Math.Cos(a)), .048, .040, .036, .030, k % 3 == 1 ? WHITE : PALE, 1320 + k); } }
            else if (part == Of.Wild)
            {
                Drift(m, -.78, -.42, .62, .58, .34, DUNE, 3, .5); Drift(m, .70, -.72, .56, .40, .26, DUNE, 4, -.4); Drift(m, .88, .62, .40, .34, .15, DUNE, 6, .2); Drift(m, -.10, .04, .30, .24, .045, DUNE, 5, 0, y + .142); Hoop(m, C(0, y + .152, 0), C(1, 0, 0), C(0, 0, 1), .30, .008, .004, C(.25, .36, .28)); for (int k = 0; k < 9; k++) { double a = k * Math.PI / 6 - .4; int f = m.Count; foreach (var q in new[] { (.23, -.05), (.23, .05), (.28, .04), (.28, -.04) }) m.Corner(At(q.Item1, a + q.Item2, y + .154), C(0, 1, 0), C(.25, .36, .28)); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); }
                Grass(m, 1.05, 1.36, 18, .16, 91, true); foreach (var q in new[] { C(-.55, .60), C(.42, -.50), C(.60, .30) }) Courtyard.Tuft(m, q[0], Step(1) - .02, q[1], .15, 6, DRY, q[0] * 7);
            }
            else
            {
                double e = y + .152; Ornaments.Lathe(m, 0, 0, new[] { .335, e - .004, .335, e + .018, .30, e + .022 }, GOLD, 36, .3); Ornaments.Disc(m, C(0, e + .020, 0), .302, C(.94, .80, .46), BRONZE, 36); Hoop(m, C(0, e + .026, 0), C(1, 0, 0), C(0, 0, 1), .205, .007, .004, BLUE); for (int k = 0; k < 12; k++) { double a = k * Math.PI / 6, w = k % 3 == 0 ? .050 : .026; int f = m.Count; foreach (var q in new[] { (.225, -w), (.225, w), (.285, w * .8), (.285, -w * .8) }) m.Corner(At(q.Item1, a + q.Item2, e + .025), C(0, 1, 0), k % 3 == 0 ? RED : BLUE); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); }
                Star(m, C(0, e + .024, 0), C(1, 0, 0), C(0, 0, 1), .17, .45, 12, GOLD); { double[][] p = { C(0, e + .02, .24), C(0, e + .02, -.17), C(0, e + .50, -.21), C(0, e + .42, -.10) }; foreach (int s in new[] { -1, 1 }) { int f = m.Count; foreach (var q in p) m.Corner(C(s * .014, q[1], q[2]), C(s, 0, 0), BRONZE, 1.1); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); } for (int k = 0; k < 4; k++) { var a = p[k]; var b = p[(k + 1) % 4]; var d = Sculpt.Less(b, a); var n = C(0, d[2], -d[1]); if (n[1] * ((a[1] + b[1]) / 2 - e - .2) + n[2] * ((a[2] + b[2]) / 2 + .05) < 0) n = C(0, -n[1], -n[2]); int f = m.Count; m.Corner(C(-.014, a[1], a[2]), n, GOLD); m.Corner(C(.014, a[1], a[2]), n, GOLD); m.Corner(C(.014, b[1], b[2]), n, GOLD); m.Corner(C(-.014, b[1], b[2]), n, GOLD); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); } }
                for (int k = 0; k < 12; k++) { double a = k * Math.PI / 6 + Math.PI / 12, h = Step(0) + (k % 3 == 1 ? .25 : .17); if (k % 3 == 1) Ornaments.Egg(m, At(1.08, a, h + .035), C(.036, .036, .036), GOLD); else Ornaments.Disc(m, At(1.08, a, h + .008), .024, BLUE, BLUE, 8); } foreach (double a in new[] { .55, 2.59, 3.7, 5.7 }) Lamp(m, Math.Cos(a) * .80, Step(1), Math.Sin(a) * .80, .050);
                foreach (int s in new[] { -1, 1 }) { double x = s * .40, z = 1.20; Ornaments.Lathe(m, x, z, new[] { .060, .0, .088, .07, .092, .13, .074, .165, .080, .185, .062, .175 }, CLAY, 14, .2); for (int k = 0; k < 14; k++) { double w = k * 2.4, l = .16 + .06 * D(k, s); Crowns.Blade(m, C(x + Math.Cos(w) * .03, .17, z + Math.Sin(w) * .03), Sculpt.Unit(C(Math.Cos(w) * .7, 1, Math.Sin(w) * .7)), C(Math.Cos(w), .4, Math.Sin(w)), l, GRASS, .9 + .3 * D(k, 5)); } for (int k = 0; k < 6; k++) { double w = k * 1.05 + s; Shrubs.Bloom(m, C(x + Math.Cos(w) * .075, .29 + .05 * D(k, 7), z + Math.Sin(w) * .075), C(Math.Cos(w) * .4, 1, Math.Sin(w) * .4 + .3), .042, 6, k % 2 == 0 ? C(.86, .12, .16) : C(.95, .72, .14), GOLD, .3, k); } } Grass(m, 1.27, 1.40, 10, .10, 95, true);
            }
        }

        // ---- the hull of the Swallow; u: from stern (−1) to bow (1), v: from the keel up to the rail
        static double Beam(double u) => .46 * Math.Pow(Math.Max(0, 1 - Math.Pow(Math.Abs(u + (u < 0 ? -.02 : 0)), u < 0 ? 3.4 : 2.2)), .62) * (u < 0 ? .94 : 1); static double Sheer(double u) => .60 + .20 * u * u + (u > .6 ? .28 * (u - .6) : 0);
        static double[] Hull(double u, double v, int s) { double b = Beam(u) * Math.Pow(Math.Sin(Math.PI / 2 * Math.Min(1, .10 + .95 * v)), .72), y = .05 + (Sheer(u) - .05) * v + .10 * u * u * (1 - v), tip = u > .5 ? .22 * (u - .5) * v : u < -.8 ? .10 * (u + .8) * v : 0; return C(s * b, y, u * 1.12 + tip); }
        static void Wreck(Sculpt m, Of part)
        {
            const int ST = 7, N = 14; if (part == Of.Stone) { for (int k = 0; k < 9; k++) { double a = k * .70 + .2, r = .70 + .10 * D(k, 5); Block(m, Math.Cos(a) * r * .86, Math.Sin(a) * r * 1.42, Math.Cos(a), Math.Sin(a), .10 + .05 * D(k, 7), .085, -.2, .055 + .06 * D(k, 9), k % 3 == 0 ? DARK : ROCK, 1400 + k); } return; }
            if (part == Of.Fallen) { Block(m, .78, .10, .6, .8, .16, .12, -.12, .13, ROCK, 1420); Block(m, .92, .36, .2, 1, .11, .09, -.12, .07, DARK, 1421); Block(m, -.80, -.44, .8, .4, .14, .11, -.12, .11, ROCK, 1422); return; }
            if (part == Of.Raised) { foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 3; k++) { double z = -.62 + k * .60; Hewn(m, C(s * .72, -.2, z), C(s * .70, .26, z), C(0, 0, 1), .060, .060, .046, .046, PALE, 1430 + k + s * 4); } return; }
            bool whole = part == Of.Restored; const double TILT = .16, SUNK = -.06; int from = m.Count; double[] wood = whole ? C(.42, .215, .075) : C(.27, .215, .155), rib = whole ? OAK : C(.20, .150, .100);
            // the keel and the posts at both ends
            { var at = new List<double[]>(); var thick = new List<double>(); for (int k = 0; k <= 12; k++) { double u = -1 + k / 6.0; var p = Hull(u, 0, 1); at.Add(C(0, p[1] - .035, p[2])); thick.Add(.045); } for (int k = 1; k <= 4; k++) { var p = Hull(1, k / 4.0, 1); at.Add(C(0, p[1] + (k == 4 ? .16 : 0), p[2] + .02 + (k == 4 ? .05 : 0))); thick.Add(.042 - .004 * k); } m.Stick(at, thick, rib, t => .95 + .1 * t, 6); Pole(m, C(0, .10, -1.10), C(0, .86, -1.20), .040, rib, 6); }
            for (int k = 0; k < 10; k++) { double u = -.86 + k * .19; foreach (int s in new[] { -1, 1 }) { var at = new double[6][]; var thin = new double[6]; double end = whole ? 1.02 : .55 + .55 * D(k, s + 4); for (int e = 0; e < 6; e++) { var p = Hull(u, end * e / 5.0, s); at[e] = C(p[0] * .965, p[1], p[2]); thin[e] = .024; } m.Stick(at, thin, rib, t => .9 + .2 * t, 5); } }
            for (int e = 0; e < ST; e++) for (int k = 0; k < N; k++) foreach (int s in new[] { -1, 1 })
                    {
                        bool gone = whole ? s > 0 && e >= 2 && e <= 4 && k >= 5 && k <= 7 : D(k / 2 + e * 5, s + 12) < .16 + .42 * e / ST; if (gone) continue; double u0 = -1 + 2.0 * k / N, u1 = u0 + 2.0 / N, v0 = (double)e / ST, v1 = v0 + 1.14 / ST; var c = e == ST - 1 && whole ? SEA : e == ST - 2 && whole ? CREAM : wood; double tone = .82 + .36 * D(e * 7 + k / 3, s + 2);
                        double[] a = Hull(u0, v0, s), b = Hull(u1, v0, s), d = Hull(u1, v1, s), f0 = Hull(u0, v1, s); var g = Sculpt.Unit(Rounding.Cross(Sculpt.Less(b, a), Sculpt.Less(f0, a))); if (g[0] * s < 0) g = C(-g[0], -g[1], -g[2]);
                        double[] O(double[] p, double h) => C(p[0] + g[0] * h, p[1] + g[1] * h, p[2] + g[2] * h); foreach (int side in new[] { 1, -1 }) { var n = C(g[0] * side, g[1] * side, g[2] * side); double lo = side > 0 ? .022 : .002, hi = side > 0 ? .008 : -.012; int f = m.Corner(O(a, lo), n, side > 0 ? c : wood, tone * (side > 0 ? .86 : .62)); m.Corner(O(b, lo), n, side > 0 ? c : wood, tone * (side > 0 ? .86 : .62)); m.Corner(O(d, hi), n, side > 0 ? c : wood, tone * (side > 0 ? 1.10 : .70)); m.Corner(O(f0, hi), n, side > 0 ? c : wood, tone * (side > 0 ? 1.10 : .70)); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); }
                        var low = C(0, -1, 0); { int f = m.Corner(O(a, .022), low, wood, .5); m.Corner(O(b, .022), low, wood, .5); m.Corner(O(b, .0), low, wood, .5); m.Corner(O(a, .0), low, wood, .5); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); }
                    }
            // the rail, the deck, the mast
            foreach (int s in new[] { -1, 1 }) for (int k = 0; k < N; k++) { if (!whole && D(k, s + 31) < .5) continue; double u0 = -1 + 2.0 * k / N; var a = Hull(u0, 1.02, s); var b = Hull(u0 + 2.0 / N, 1.02, s); Pole(m, a, b, .024, whole ? OAK : rib, 6); }
            for (int k = 0; k < 13; k++) { double u = -.80 + k * .125; if (!whole && D(k, 41) < .55) continue; var a = Hull(u, .62, 1); Board(m, C(-a[0] * .96, a[1], a[2]), C(a[0] * .96, a[1], a[2]), C(0, 0, 1), .060, .012, whole ? PINE : SILVER, k); }
            if (whole)
            {
                Pole(m, C(0, .10, .12), C(0, 1.72, .08), .036, OAK, 9); Pole(m, C(-.46, 1.42, .10), C(.46, 1.46, .10), .018, OAK, 6); int f = m.Count; const int A = 8, B = 6; for (int side = 0; side < 2; side++) for (int e = 0; e <= B; e++) for (int k = 0; k <= A; k++) { double x = -.42 + .84 * k / A, t = (double)e / B, belly = .20 * Math.Sin(Math.PI * t * .9) * (1 - .5 * x * x * 5.6 * .5); bool patch = (k / 2 + e / 2) % 5 == 0; m.Corner(C(x * (1 - .06 * t), 1.42 + .04 * k / A - .62 * t, .12 + belly + (side == 0 ? .003 : -.003)), C(0, .1, side == 0 ? 1 : -1), e % 3 == 1 ? RED : WHITE, .92 + .12 * Math.Sin(k * 1.3 + e) * .5); }
                for (int side = 0; side < 2; side++) for (int e = 0; e < B; e++) for (int k = 0; k < A; k++) { int a = f + side * (A + 1) * (B + 1) + e * (A + 1) + k; m.Face(a, a + 1, a + A + 1); m.Face(a + 1, a + A + 2, a + A + 1); }
                foreach (int s in new[] { -1, 1 }) { var a = Hull(-.35, 1, s); Pole(m, C(0, 1.66, .08), a, .006, ROPE, 4); a = Hull(.45, 1, s); Pole(m, C(0, 1.66, .08), a, .006, ROPE, 4); } { var a = Hull(1, 1, 1); Pole(m, C(0, 1.68, .08), C(0, a[1] + .14, a[2] + .05), .006, ROPE, 4); }
                foreach (int s in new[] { -1, 1 }) { int q = m.Count; foreach (int side in new[] { -1, 1 }) { m.Corner(C(0, 1.84, .08), C(side, 0, 0), SEA); m.Corner(C(0, 1.72, .08), C(side, 0, 0), SEA); m.Corner(C(0, 1.77, -.20), C(side, 0, 0), SEA, .9); } if (s > 0) { m.Face(q, q + 1, q + 2); m.Face(q + 3, q + 4, q + 5); } } Pole(m, C(0, 1.70, .08), C(0, 1.86, .08), .012, OAK, 5);
                HangLamp(m, 0, .92, -1.22, 1.5); Pole(m, C(0, .85, -1.19), C(0, .925, -1.23), .012, IRON, 5); Chest(m, C(0, .435, -.42), 0, .95, true); for (int k = 0; k < 6; k++) { double y = .06 + k * .115; Pole(m, C(.62 - k * .036, y, -.16), C(.62 - k * .036, y, .16), .014, PINE, 5); } foreach (int s in new[] { -1, 1 }) Pole(m, C(.66, -.02, s * .16), C(.42, .72, s * .16), .018, OAK, 6);
                foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 2; k++) { double z = -.55 + k * 1.0; Pole(m, C(s * .66, -.05, z), C(s * .38, .40, z), .030, OAK, 6); } foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 2; k++) { double z = -.62 + k * .60; for (int e = 0; e < 4; e++) { double t = e / 4.0, t1 = (e + 1) / 4.0; Pole(m, C(s * .705, .22 - .28 * t * (1 - t), z + .60 * t), C(s * .705, .22 - .28 * t1 * (1 - t1), z + .60 * t1), .011, ROPE, 5); } }
            }
            else { Pole(m, C(0, .10, .12), C(.06, .78, .06), .038, SILVER, 8); Pole(m, C(.34, .60, .46), C(-.62, .10, 1.06), .034, SILVER, 8); }
            if (!whole) for (int k = from; k < m.Count; k++)      // it lies on its side in the sand
                { double x = m.Pos[k * 3], y = m.Pos[k * 3 + 1], co = Math.Cos(TILT), si = Math.Sin(TILT); m.Pos[k * 3] = x * co - y * si; m.Pos[k * 3 + 1] = x * si + y * co + SUNK; x = m.Nor[k * 3]; y = m.Nor[k * 3 + 1]; m.Nor[k * 3] = x * co - y * si; m.Nor[k * 3 + 1] = x * si + y * co; }
            if (!whole) { Drift(m, .42, .10, .34, .80, .20, DUNE, 2, 0); Drift(m, -.48, -.34, .30, .62, .17, DUNE, 4, .1); Drift(m, .0, -.30, .24, .55, .22, DUNE, 6); Drift(m, .1, .95, .40, .28, .10, DUNE, 8); Chest(m, C(.80, -.06, .72), -.5, 1.0, false); for (int k = 0; k < 10; k++) { double a = k * .63; Weed(m, C(Math.Cos(a) * .52, .10, Math.Sin(a) * .95), a, .20, k); } for (int k = 0; k < 5; k++) Shell(m, C(-.62 - .1 * D(k, 3), .03, .3 + .16 * k), C(.2, 1, .3), .040, C(.90, .62, .46), k); Grass(m, 1.0, 1.35, 12, .15, 101, true); }
        }

        // ---- what is brought along while the residents work: a scaffold with a ladder, boards, a crate, a barrel, a trestle
        // step U843: what the residents have in their hands, from the hand (hammer, held across the arm) or from the middle of both; +z is before them
        public static readonly string[] TOOLS = { "hammer", "saw", "board", "stone" };
        public static bool Tool(string key, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            var m = new Sculpt(pos, nor, col, tri);
            if (key == "hammer") { Pole(m, C(0, 0, -.045), C(0, 0, .135), .0095, PINE, 7); Hewn(m, C(0, -.050, .130), C(0, .050, .130), C(1, 0, 0), .020, .023, .020, .023, C(.12, .13, .14), 5); }
            else if (key == "saw") { double[] a = C(0, .030, -.02), b = C(0, .018, .36), c = C(0, -.012, .36), d = C(0, -.052, -.02), steel = C(.42, .46, .48); foreach (int s in new[] { -1, 1 }) { var g = C(s, 0, 0); int f = m.Corner(C(s * .002, a[1], a[2]), g, steel); m.Corner(C(s * .002, b[1], b[2]), g, steel); m.Corner(C(s * .002, c[1], c[2]), g, steel, .8); m.Corner(C(s * .002, d[1], d[2]), g, steel, .8); if (s > 0) { m.Face(f, f + 2, f + 1); m.Face(f, f + 3, f + 2); } else { m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); } } Pole(m, C(0, .042, -.035), C(0, -.058, -.050), .015, OAK, 7); }
            else if (key == "board") { Board(m, C(-.27, .018, 0), C(.27, .018, 0), C(0, 0, 1), .052, .014, PINE, 3); Board(m, C(-.25, -.014, .006), C(.28, -.014, .006), C(0, 0, 1), .050, .013, C(.66, .44, .20), 8); }
            else if (key == "stone") Hewn(m, C(-.085, 0, 0), C(.085, .004, 0), C(0, 1, 0), .062, .070, .058, .066, C(.52, .49, .44), 21);
            else return false; return true;
        }

        public static bool Camp(List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            var m = new Sculpt(pos, nor, col, tri); foreach (double x in new[] { -1.18, -.42 }) foreach (double z in new[] { -1.22, -.92 }) Pole(m, C(x, -.1, z), C(x, 1.42, z), .024, PINE, 6); foreach (double y in new[] { .62, 1.22 }) { foreach (double z in new[] { -1.22, -.92 }) Pole(m, C(-1.26, y - .03, z), C(-.34, y - .03, z), .018, OAK, 6); for (int k = 0; k < 3; k++) Board(m, C(-1.24, y, -1.17 + k * .10), C(-.36, y, -1.17 + k * .10), C(0, 0, 1), .046, .012, PINE, k + y); } Pole(m, C(-1.18, .05, -.90), C(-.42, .60, -.90), .014, OAK, 5); Pole(m, C(-.42, .66, -.90), C(-1.18, 1.20, -.90), .014, OAK, 5);
            foreach (int s in new[] { -1, 1 }) Pole(m, C(-.80 + s * .10, -.02, -.62), C(-.80 + s * .09, 1.34, -.90), .016, PINE, 6); for (int k = 0; k < 8; k++) { double t = (k + .7) / 8.5; Pole(m, C(-.90, t * 1.34, -.62 - .28 * t), C(-.70, t * 1.34, -.62 - .28 * t), .011, OAK, 5); }
            for (int e = 0; e < 3; e++) for (int k = 0; k < 3 - e % 2; k++) Board(m, C(.72 + .03 * e, .025 + e * .036, 1.06 + k * .11), C(1.30 - .02 * e, .025 + e * .036, 1.04 + k * .11), C(0, 0, 1), .048, .015, e % 2 == 0 ? PINE : C(.66, .44, .20), e * 4 + k); Ornaments.Put(m, q => { for (int k = 0; k < 3; k++) foreach (int s in new[] { -1, 1 }) { Board(q, C(-.13, .045 + k * .085, s * .13), C(.13, .045 + k * .085, s * .13), C(0, 1, 0), .037, .010, PINE, k + s); Board(q, C(s * .13, .045 + k * .085, -.13), C(s * .13, .045 + k * .085, .13), C(0, 1, 0), .037, .010, PINE, k + s + 7); } for (int k = 0; k < 4; k++) { Hewn(q, C(-.08 + .05 * k, .06, -.04 + .04 * (k % 2)), C(-.07 + .05 * k, .27, .02), C(1, 0, 0), .045, .045, .040, .040, C(.44, .42, .38), k); } }, C(-1.16, 0, .82), 1, .4);
            foreach (int s in new[] { -1, 1 }) { foreach (int e in new[] { -1, 1 }) Pole(m, C(1.16 + e * .11, -.01, .22 + s * .20), C(1.16, .30, .22 + s * .20), .014, OAK, 5); } Ornaments.Log(m, C(1.16, .33, -.10), C(1.16, .33, .56), .050, 3); Ornaments.Lathe(m, 1.10, -.86, new[] { .088, .0, .110, .10, .112, .17, .094, .28, .082, .28, .080, .255, 0, .25 }, OAK, 14, 0, .2); foreach (double y in new[] { .05, .22 }) Hoop(m, C(1.10, y, -.86), C(1, 0, 0), C(0, 0, 1), y < .1 ? .102 : .107, .012, .004, IRON);
            return true;
        }
    }
}
