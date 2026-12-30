// Step U819: the residents and the children drawn anew, for the animals round them had become finer than they were. The same measures as in step U690 (every hat, pack and tool of the scenes still fits): clothes cut from
// one surface, the body's (Dressed: belts, hems and blouses are painted on it; aprons, vests and shawls are pieces of it that lie a little higher: Piece), sleeves with a cuff, hands with fingers, boots with a sole, a
// face with a chin, ears, eyes that can shut, and hair in locks. A corner has a fourth number, Own: 0 takes the person's colour (cloth, skin, hair), 1 keeps the colour it has (Shaders/Person).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        internal sealed class Suit
        {
            public readonly Sculpt M = new Sculpt(new List<double>(), new List<double>(), new List<double>(), new List<int>()); readonly List<double> own = new List<double>();
            // what was drawn since the last mark takes the person's colour (0) or keeps its own (1)
            public int Marked => own.Count;
            public void Mark(double o) { while (own.Count < M.Count) own.Add(o); }
            public int Corner(double[] p, double[] n, double[] c) { int k = M.Corner(p, n, c); own.Add(c.Length > 3 ? c[3] : 0); return k; }
            public MeshData Done(string name) { Mark(0); float[] F(List<double> a) { var o = new float[a.Count]; for (int k = 0; k < o.Length; k++) o[k] = (float)a[k]; return o; } return new MeshData { name = name, n = M.Count, pos = F(M.Pos), nor = F(M.Nor), col = F(M.Col), own = F(own), idx = M.Tri.ToArray() }; }
        }
        static double[] Own(double[] c, double o = 1) => new[] { c[0], c[1], c[2], o };
        static double[] Dyed(double k) => new[] { k, k, k, 0 };

        // how wide the body is at a height: rows of height, half the width; smooth between them
        static double Girth(double[,] rows, double y)
        {
            int n = rows.GetLength(0), k = 0; while (k < n - 2 && y > rows[k + 1, 0]) k++; double h = rows[k + 1, 0] - rows[k, 0], t = Math.Max(0, Math.Min(1, (y - rows[k, 0]) / h)); double Way(int i) => i <= 0 || i >= n - 1 ? (rows[Math.Min(n - 1, i + 1), 1] - rows[Math.Max(0, i - 1), 1]) / (rows[Math.Min(n - 1, i + 1), 0] - rows[Math.Max(0, i - 1), 0]) : (rows[i + 1, 1] - rows[i - 1, 1]) / (rows[i + 1, 0] - rows[i - 1, 0]);
            double a = rows[k, 1], b = rows[k + 1, 1], u = t * t * (3 - 2 * t), p = t * (1 - t) * (1 - t), q = t * t * (t - 1); return a + (b - a) * u + h * (Way(k) * p + Way(k + 1) * q);
        }
        // a round body: the point at a height, a: the way round from the front, off: so much higher than the skin
        sealed class Cut
        {
            public double[,] Rows; public double Deep = .87, Pleat, PleatFrom, PleatTo; public int Pleats = 1;
            double Wide(double y, double a) => Girth(Rows, y) * (1 + (Pleat > 0 ? Pleat * Math.Cos(Pleats * a) * Ease(PleatFrom, PleatTo, y) : 0));
            public double[] At(double y, double a, double off = 0)
            {
                if (Arms && y > UNDER) { double w = Broad(y, a); var p = C(w * Math.Sin(a), y, w * Deep * Math.Cos(a)); return off == 0 ? p : Plus(p, Out(y, a), off); }
                double r = Wide(y, a) + off; return C(r * Math.Sin(a), y, (Wide(y, a) * Deep + off) * Math.Cos(a));
            }
            // step U1171: a body with shoulders. Before, it was an egg and the sleeves stood beside it, each with a cap of its own. From the neck the cloth goes down to a round shoulder about the point where the arm
            // turns, so the sleeve comes out of it however the arm is held
            public bool Arms; const double UNDER = .222, JOINT = .0226, STUB = .0100;
            double Broad(double y, double a)
            {
                double g = Wide(y, a), sin = Math.Sin(a), cos = Math.Cos(a) * Deep; if (Math.Abs(sin) < .25) return g; double slope = (Girth(Rows, y + .001) - Girth(Rows, y - .001)) / .002, lean = 1 / Math.Sqrt(1 + slope * slope);
                double F(double r)
                {
                    double x = Math.Abs(r * sin), z = r * cos, ax = .0300, ay = .2880, bx = FigureShape.ARM_X, by = FigureShape.ARM_Y, dx = bx - ax, dy = by - ay, t = Math.Max(0, Math.Min(1, ((x - ax) * dx + (y - ay) * dy) / (dx * dx + dy * dy))), ex = x - ax - dx * t, ey = y - ay - dy * t;
                    double far = Math.Sqrt(ex * ex + ey * ey + z * z) - (.0120 + (JOINT - .0120) * t); { double v = Math.Max(0, Math.Min(1, (by - y) / STUB)), gx = x - bx - .13 * STUB * v, gy = y - by + STUB * v; far = Math.Min(far, Math.Sqrt(gx * gx + gy * gy + z * z) - (JOINT - .0021 * v)); }      // and a little way down the arm, where it is no wider than the sleeve
                    double body = (r - g) * lean; const double k = .013; double h = Math.Max(0, k - Math.Abs(far - body)) / k; return Math.Min(far, body) - h * h * k * .25;
                }
                double hi = .125; while (hi > g && F(hi) > 0) hi -= .003; if (hi <= g) hi = g; double lo = hi, top = hi + .003; for (int i = 0; i < 12; i++) { double mid = (lo + top) * .5; if (F(mid) > 0) top = mid; else lo = mid; } return lo;
            }
            // how high the body is at a place seen from above
            public double Crest(double x, double z) { double a = Math.Atan2(x, z / Deep), r = Math.Sqrt(x * x + z * z / (Deep * Deep)), y = Rows[Rows.GetLength(0) - 1, 0]; while (y > UNDER + .001 && Broad(y, a) < r) y -= .0005; return y; }
            // the way round to the place of the front that lies so far to the side
            public double Abreast(double y, double x) { double lo = 0, hi = 1.4; for (int i = 0; i < 24; i++) { double a = (lo + hi) * .5; if (Broad(y, a) * Math.Sin(a) < x) lo = a; else hi = a; } return lo; }
            // the k-th of so many ways round: close to the shoulders there are more of them
            public double Way(int k, int around, double y) { double a = 2 * Math.PI * k / around; return Arms ? a + .22 * Math.Sin(2 * a) * Ease(.165, .235, y) : a; }
            // step U1143: how far it is up the cloth to a height; over the shoulders it is further than it is high
            public double Along(double y) { double h = Rows[0, 0], sum = 0; while (h < y - 1e-9) { double d = Math.Min(.002, y - h), r = Girth(Rows, h + d) - Girth(Rows, h); sum += Math.Sqrt(d * d + r * r); h += d; } return sum; }
            // step U1171: and how much of the cloth lies between a point of a shoulder and the body under it
            public double Aside(double x, double y, double z) => Arms && y > UNDER ? Math.Max(0, Math.Sqrt(x * x + z * z / (Deep * Deep)) - Girth(Rows, y)) : 0;
            public double[] Out(double y, double a) { var g = Sculpt.Unit(Rounding.Cross(Sculpt.Less(At(y, a + .04), At(y, a - .04)), Sculpt.Less(At(y + .003, a), At(y - .003, a)))); return g[0] * Math.Sin(a) + g[2] * Math.Cos(a) < 0 ? C(-g[0], -g[1], -g[2]) : g; }
        }
        // the whole body in rings at these heights; off(y): a belt lies a little higher; paint(y, a): colour and Own
        static void Dressed(Suit s, Cut b, double[] at, int around, Func<double, double> off, Func<double, double, double[]> paint)
        {
            int from = s.M.Count; foreach (double y in at) for (int k = 0; k < around; k++) { double a = b.Way(k, around, y); s.Corner(b.At(y, a, off(y)), b.Out(y, a), paint(y, a)); } for (int j = 0; j < at.Length - 1; j++) for (int k = 0; k < around; k++) { int e = from + j * around + k, f = from + j * around + (k + 1) % around; s.M.Face(e, f, e + around); s.M.Face(f, f + around, e + around); }
            int low = s.M.Count; for (int k = 0; k < around; k++) { double a = 2 * Math.PI * k / around; var p = b.At(at[0], a); s.Corner(C(p[0] * .5, p[1] + .006, p[2] * .5), C(0, -1, 0), Dyed(.35)); } for (int k = 0; k < around; k++) { int e = from + k, f = from + (k + 1) % around; s.M.Face(low + k, low + (k + 1) % around, e); s.M.Face(low + (k + 1) % around, f, e); }
        }
        static double Gap(Sculpt m, int e, int f) { double x = m.Pos[e * 3] - m.Pos[f * 3], y = m.Pos[e * 3 + 1] - m.Pos[f * 3 + 1], z = m.Pos[e * 3 + 2] - m.Pos[f * 3 + 2]; return x * x + y * y + z * z; }
        // step U1171: a hem looks away from its cloth. With the light of the skin under it half of its triangles were turned to the inside, and the edge of a vest looked torn
        static double[] Hemmed(Cut b, double y, double a, int round, int up)
        {
            var n = b.Out(y, a); var w = Sculpt.Unit(Sculpt.Less(b.At(y, a + .04), b.At(y, a - .04))); var h = Rounding.Cross(n, w); if (h[1] < 0) h = C(-h[0], -h[1], -h[2]); return Sculpt.Unit(Plus(Plus(C(n[0] * .5, n[1] * .5, n[2] * .5), w, round), h, up));
        }
        // a piece of cloth on that body between two angles, from low(a) to high(a); its rim goes down to the skin
        static void Piece(Suit s, Cut b, double a0, double a1, Func<double, double> low, Func<double, double> high, double off, int na, int ny, Func<double, double, double[]> paint, bool shoulders = false, double close = 1)
        {
            int from = s.M.Count; for (int i = -1; i <= na + 1; i++) for (int j = -1; j <= ny + 1; j++) { double u = Math.Max(0, Math.Min(1, (double)i / na)), t = Math.Max(0, Math.Min(1, (double)j / ny)), a = a0 + (a1 - a0) * u; if (shoulders) a += .22 * Math.Sin(2 * a); double y = low(a) + (high(a) - low(a)) * (1 - Math.Pow(1 - t, close)); bool rim = i < 0 || j < 0 || i > na || j > ny; var c = paint(u, t); s.Corner(b.At(y, a, rim ? 0 : off), rim ? Hemmed(b, y, a, i < 0 ? -1 : i > na ? 1 : 0, j < 0 ? -1 : j > ny ? 1 : 0) : b.Out(y, a), rim ? new[] { c[0] * .7, c[1] * .7, c[2] * .7, c[3] } : c); }
            int w = ny + 3; for (int i = 0; i < na + 2; i++) for (int j = 0; j < ny + 2; j++) { int e = from + i * w + j; if (Gap(s.M, e, e + w + 1) < Gap(s.M, e + 1, e + w)) { s.M.Face(e, e + 1, e + w + 1); s.M.Face(e, e + w + 1, e + w); } else { s.M.Face(e, e + 1, e + w); s.M.Face(e + 1, e + w + 1, e + w); } }
        }

        internal static readonly double[] HIDE = { .135, .065, .028 }, CLASP = { .74, .50, .13 }; static readonly double[] CREAM = { .86, .80, .66 }, POPPY = { .56, .050, .030 }, DENIM = { .061, .098, .195 }, SKYWEAR = { .42, .60, .74 }, SAFFRON = { .80, .43, .060 }, VEST = { .115, .062, .036 }, INKY = { .040, .024, .016 };

        static readonly double[,] SHIRT = { { .078, .0760 }, { .092, .0820 }, { .112, .0810 }, { .140, .0770 }, { .170, .0785 }, { .215, .0790 }, { .245, .0755 }, { .268, .0680 }, { .286, .0555 }, { .300, .0400 }, { .318, .0290 } };
        static readonly double[,] GOWN = { { .038, .0945 }, { .052, .0980 }, { .080, .0950 }, { .115, .0860 }, { .145, .0755 }, { .170, .0690 }, { .195, .0715 }, { .225, .0755 }, { .250, .0725 }, { .268, .0660 }, { .286, .0540 }, { .300, .0395 }, { .318, .0290 } };

        // the bodies: 0 an embroidered shirt with a sash, 1 a vest, 2 braces, 3 a neckerchief; 4 an apron, 5 a shawl, 6 a sarafan over a blouse, 7 an apron with a bib
        internal const int GARBS = 8, SARAFAN = 6, BRACES = 2;
        internal static MeshData Garb(int kind)
        {
            var s = new Suit(); var m = s.M;
            if (kind < 4)
            {
                var b = new Cut { Rows = SHIRT, Arms = true, Pleat = .022, Pleats = 12, PleatFrom = .135, PleatTo = .085 }; var belt = kind == 0 ? POPPY : HIDE; bool Belt(double y) => y > .1305 && y < .1495;
                Dressed(s, b, new[] { .078, .0855, .0860, .0965, .0970, .1130, .1300, .1310, .1400, .1490, .1500, .1700, .1950, .2200, .2360, .2430, .2500, .2580, .2670, .2760, .2850, .2910, .2980, .3180 }, 24, y => Belt(y) ? .0034 : 0, (y, a) => Belt(y) ? Own(belt) : kind == 0 && y > .0857 && y < .0967 ? Own(Math.Round(a * 24 / (2 * Math.PI)) % 2 == 0 ? POPPY : CREAM) : kind == BRACES && y < .131 ? Own(Lit(DENIM, y < .08 ? .6 : 1)) : Dyed(y < .08 ? .55 : y > .1495 && y < .16 ? .86 : 1 - .10 * Math.Pow(Math.Sin(a * 6), 2) * Ease(.20, .10, y)));
                m.Stick(Ringlet(b, .3040, .0035, 14), Even(15, .0052), C(1, 1, 1), t => .82, 6); s.Mark(0); if (kind == 0) { Piece(s, b, .10, .40, a => .196, a => .300, .0022, 4, 13, (u, t) => { int i = (int)Math.Round(u * 4), j = (int)Math.Round(t * 13); return Own(i == 0 || i == 4 ? POPPY : (i + j) % 4 == 0 || (i - j + 16) % 4 == 0 ? POPPY : CREAM); }); foreach (double y in new[] { .222, .252, .280 }) { var p = b.At(y, .25, .0040); Ball(m, p[0], p[1], p[2], .0036, .0036, .0030, CLASP); } foreach (int k in new[] { 0, 1 }) { var p = b.At(.139, -.52 - .16 * k, .0060); m.Stick(new[] { p, C(p[0] - .002, .112, p[2] + .003), C(p[0] - .004 - .004 * k, .086 + .010 * k, p[2] + .004) }, new[] { .0050, .0042, .0052 }, POPPY, t => 1 - .15 * t, 5); } Ball(m, b.At(.140, -.58, .0050)[0], .1400, b.At(.140, -.58, .0050)[2], .0085, .0075, .0065, Lit(POPPY, .85)); }
                else { var p = b.At(.140, 0, .0040); foreach (double dx in new[] { -.0085, .0085 }) m.Stick(new[] { C(dx, .1325, p[2] + .0005), C(dx, .1475, p[2] + .0005) }, new[] { .0018, .0018 }, CLASP, t => 1, 5); foreach (double dy in new[] { -.0075, .0075 }) m.Stick(new[] { C(-.0085, .1400 + dy, p[2] + .0005), C(.0085, .1400 + dy, p[2] + .0005) }, new[] { .0018, .0018 }, CLASP, t => 1, 5); m.Stick(new[] { C(-.0085, .1400, p[2] + .0010), C(.0040, .1400, p[2] + .0020) }, new[] { .0012, .0010 }, CLASP, t => 1, 4); }
                s.Mark(1);
                if (kind == 1) { Piece(s, b, .21, 2 * Math.PI - .21, a => .118, a => .296 - .055 * Math.Pow(Math.Max(0, Math.Cos(a)), 3), .0062, 28, 9, (u, t) => Own(u < .02 || u > .98 || t < .06 ? Lit(VEST, 1.9) : VEST), true, 1.6); foreach (double y in new[] { .165, .195, .225 }) { var p = b.At(y, .42, .0070); Ball(m, p[0], p[1], p[2], .0042, .0042, .0030, CLASP); } s.Mark(1); Piece(s, b, -.95, -.55, a => .176, a => .206, .0085, 3, 2, (u, t) => Own(Lit(VEST, t > .8 ? 1.9 : 1.35))); foreach (double y in new[] { .235, .262 }) { var p = b.At(y, 0, .0015); Ball(m, p[0], p[1], p[2], .0030, .0030, .0022, CREAM); } }
                if (kind == BRACES) { foreach (int q in new[] { -1, 1 }) { var at = new List<double[]>(); const double X = .0420, TOP = .284; for (int k = 0; k < 5; k++) { double y = .148 + (TOP - .148) * k / 5; at.Add(b.At(y, q * b.Abreast(y, X), .0020)); } Over(at, b, TOP, X, q, .0020); double turn = b.Abreast(TOP, X); for (int k = 1; k <= 6; k++) at.Add(b.At(TOP - (TOP - .148) * k / 6, Math.PI - q * (turn - (turn + .38) * k / 6), .0020)); m.Stick(at, Even(at.Count, .0058), HIDE, t => 1, 5); foreach (double y in new[] { .156 }) { var p = b.At(y, q * b.Abreast(y, .0420), .0080); Ball(m, p[0], p[1], p[2], .0050, .0050, .0030, CLASP); } } foreach (double y in new[] { .175, .210, .245 }) { var p = b.At(y, 0, .0015); Ball(m, p[0], p[1], p[2], .0030, .0030, .0022, CREAM); } s.Mark(1); }
                if (kind == 3) { Piece(s, b, -Math.PI, Math.PI, a => .286 + .015 * Math.Pow(Math.Sin(a), 2) - .046 * Math.Pow(Math.Max(0, Math.Cos(a)), 4), a => .313, .0065, 36, 6, (u, t) => Own((int)Math.Round(u * 36) % 4 < 2 && (int)Math.Round(t * 6) % 3 == 1 ? CREAM : POPPY)); var p = b.At(.262, 0, .0060); Ball(m, 0, .2880, .0480, .0090, .0085, .0080, Lit(POPPY, .8)); foreach (int q in new[] { -1, 1 }) m.Stick(new[] { C(0, .2860, .0500), C(.0130 * q, .2720, .0590), C(.0200 * q, .2520, .0650) }, new[] { .0050, .0072, .0030 }, POPPY, t => 1, 6); s.Mark(1); Piece(s, b, .40, .85, a => .196, a => .232, .0030, 3, 3, (u, t) => Dyed(t > .9 ? .62 : .80)); }
                return Homespun.Woven(s.Done("figure_garb" + kind), .080, b.Along, false, b.Aside);
            }
            var g = new Cut { Rows = GOWN, Arms = true, Deep = .89, Pleat = .045, Pleats = 14, PleatFrom = .160, PleatTo = .055 }; bool sash = kind == 4 || kind == 7; var tie = kind == 4 ? CREAM : SKYWEAR; bool Waist(double y) => y > .1625 && y < .1755; var top = kind == SARAFAN ? CREAM : null;
            Dressed(s, g, new[] { .0380, .0450, .0520, .0525, .0630, .0635, .0880, .1150, .1400, .1620, .1630, .1690, .1750, .1760, .2000, .2300, .2310, .2430, .2500, .2580, .2670, .2760, .2850, .2910, .2980, .3180 }, 28, y => Waist(y) ? .0026 : 0, (y, a) => Waist(y) ? sash ? Own(tie) : kind == SARAFAN ? Own(SAFFRON) : Dyed(.55) : top != null && y > .2305 ? Own(Lit(top, y > .300 ? .8 : 1)) : y > .0523 && y < .0632 ? kind == SARAFAN ? Own(SAFFRON) : kind == 5 ? Own(CREAM) : Dyed(.62) : Dyed(y < .040 ? .5 : (y > .300 ? .75 : 1) * (1 - .16 * (.5 - .5 * Math.Cos(14 * a)) * Ease(.160, .07, y))));
            s.Mark(0); m.Stick(Ringlet(g, .3040, .0030, 14), Even(15, .0048), CREAM, t => 1, 6); s.Mark(1);
            if (sash) { double far = .1755; foreach (int q in new[] { -1, 1 }) { m.Stick(new[] { C(0, .1690, -.0660), C(.0150 * q, .1800, -.0730), C(.0270 * q, .1720, -.0740), C(.0160 * q, .1630, -.0720), C(0, .1690, -.0670) }, new[] { .0035, .0055, .0060, .0055, .0035 }, tie, t => 1 - .15 * t, 5); m.Stick(new[] { C(0, .1690, -.0670), C(.0090 * q, .1400, -.0800), C(.0140 * q, far - .066, -.0880) }, new[] { .0040, .0050, .0060 }, tie, t => 1 - .1 * t, 5); } s.Mark(1); }
            if (kind == 4) { Piece(s, g, -1.0, 1.0, a => .060 + .012 * a * a, a => .168, .0050, 14, 8, (u, t) => Own(t > .09 && t < .16 || t > .24 && t < .26 ? POPPY : t > .16 && t < .30 && (int)Math.Round(u * 14) % 2 == 0 ? POPPY : CREAM)); foreach (double y in new[] { .195, .225, .255 }) { var p = g.At(y, 0, .0012); Ball(m, p[0], p[1], p[2], .0030, .0030, .0022, CREAM); } s.Mark(1); }
            if (kind == 7) { Piece(s, g, -.98, .98, a => .062 + .010 * a * a, a => .168, .0050, 12, 6, (u, t) => Own(t < .02 || u < .02 || u > .98 ? Lit(SKYWEAR, .72) : SKYWEAR)); Piece(s, g, -.46, .46, a => .170, a => .256, .0046, 6, 5, (u, t) => Own(t > .95 ? CREAM : SKYWEAR)); Piece(s, g, -.36, .36, a => .098 + .010 * a * a, a => .134, .0095, 5, 3, (u, t) => Own(t > .9 ? CREAM : Lit(SKYWEAR, .86))); foreach (int q in new[] { -1, 1 }) { var at = new List<double[]>(); const double X = .0400, TOP = .284; for (int k = 0; k < 3; k++) { double y = .252 + (TOP - .252) * k / 3; at.Add(g.At(y, q * g.Abreast(y, .0290 + (X - .0290) * k / 3), .0022)); } Over(at, g, TOP, X, q, .0022); double turn = g.Abreast(TOP, X); for (int k = 1; k <= 6; k++) at.Add(g.At(TOP - (TOP - .172) * k / 6, Math.PI - q * (turn - (turn + .37) * k / 6), .0022)); m.Stick(at, Even(at.Count, .0050), SKYWEAR, t => 1, 5); } s.Mark(1); }
            if (kind == SARAFAN) { Piece(s, g, -.105, .105, a => .064, a => .229, .0030, 2, 10, (u, t) => Own(u < .1 || u > .9 ? SAFFRON : POPPY)); for (int k = 0; k < 6; k++) { var p = g.At(.078 + .028 * k, 0, .0048); Ball(m, p[0], p[1], p[2], .0034, .0034, .0026, CLASP); } foreach (int q in new[] { -1, 1 }) { var at = new List<double[]>(); const double X = .0410, TOP = .282; for (int k = 0; k < 4; k++) { double y = .228 + (TOP - .228) * k / 4; at.Add(g.At(y, q * g.Abreast(y, X), .0022)); } Over(at, g, TOP, X, q, .0022); for (int k = 1; k <= 4; k++) { double y = TOP - (TOP - .228) * k / 4; at.Add(g.At(y, Math.PI - q * g.Abreast(y, X), .0022)); } s.Mark(1); m.Stick(at, Even(at.Count, .0072), C(1, 1, 1), t => .85, 5); s.Mark(0); } }
            if (kind == 5)
            {
                double Low(double a) => .236 - .072 * Math.Pow(Math.Max(0, -Math.Cos(a)), 2) - .020 * Math.Pow(Math.Max(0, Math.Cos(a)), 6); Piece(s, g, -Math.PI, Math.PI, Low, a => .309, .0088, 35, 8, (u, t) => { int i = (int)Math.Round(u * 35), j = (int)Math.Round(t * 8); return Own(t < .08 ? SAFFRON : (i + 2 * j) % 5 == 0 ? SAFFRON : (i + 2 * j) % 5 == 2 && j % 2 == 0 ? CREAM : POPPY); }, true);
                for (int k = 0; k < 24; k++) { double a = -Math.PI + 2 * Math.PI * (k + .5) / 24, y = Low(a); var p = g.At(y + .002, a, .0080); var q = g.At(y - .014, a, .0090); m.Stick(new[] { p, q }, new[] { .0022, .0012 }, SAFFRON, t => 1, 3); } Ball(m, 0, .2520, .0760, .0100, .0085, .0060, CLASP); s.Mark(1);
            }
            return Homespun.Woven(s.Done("figure_garb" + kind), .080, g.Along, false, g.Aside);
        }
        // step U1100: a strap goes over the shoulder: from a0 before it to a1 behind it. It went straight through the body, and its two ends stuck out of the blouse
        static void Over(List<double[]> at, Cut b, double y, double x, int q, double off)
        {
            double a = b.Abreast(y, x); var p = b.At(y, q * a, off); var g = b.At(y, Math.PI - q * a, off); for (int k = 0; k <= 5; k++) { double z = p[2] + (g[2] - p[2]) * k / 5; at.Add(k == 0 ? p : k == 5 ? g : C(p[0], b.Crest(p[0], z) + off, z)); }
        }
        // step U1171: the straps of a pack, each a loop: from the foot of the pack under the arm, up the chest, over the shoulder and down to its top. Before, they ended on the chest and on the shoulder
        static void PackStraps(Sculpt m, double wide, double[] c)
        {
            var g = new Cut { Rows = SHIRT, Arms = true }; const double X = .0450, TOP = .2840, OFF = .0070; foreach (int s in new[] { -1, 1 })
            {
                var at = new List<double[]> { C(.0360 * s, .1720, -.0860) }; for (int k = 1; k <= 5; k++) at.Add(g.At(.1720 + .0014 * k, s * (Math.PI - .55 - (Math.PI - 1.45) * k / 5), OFF)); for (int k = 0; k < 5; k++) { double y = .1880 + (TOP - .1880) * k / 5; at.Add(g.At(y, s * g.Abreast(y, .0570 + (X - .0570) * k / 5), OFF)); }
                Over(at, g, TOP, X, s, OFF); at.Add(C(.0400 * s, .2620, -.0800)); m.Stick(at, Even(at.Count, wide), c, t => 1.1, 5);
            }
        }
        // a ring of points round the body, closed; and as many equal widths
        static List<double[]> Ringlet(Cut b, double y, double off, int n) { var o = new List<double[]>(); for (int k = 0; k <= n; k++) o.Add(b.At(y, 2 * Math.PI * k / n, off)); return o; }
        static double[] Even(int n, double w) { var o = new double[n]; for (int k = 0; k < n; k++) o[k] = w; return o; }

        // it hangs from the hip, which is its own origin; the toe forward. The boot keeps its colour
        internal static MeshData Trouser()
        {
            var s = new Suit(); var b = new Cut { Deep = 1, Rows = new[,] { { -.066, .0225 }, { -.050, .0255 }, { -.030, .0250 }, { .000, .0285 }, { .020, .0200 } } }; Dressed(s, b, new[] { -.066, -.056, -.044, -.028, -.012, .004, .020 }, 9, y => y < -.05 ? .0012 : 0, (y, a) => Dyed(y < -.06 ? .62 : y < -.05 ? .80 : 1 - .10 * Math.Pow(Math.Sin(a * 2 + y * 90), 2)));
            double[] boot = C(.120, .055, .026), sole = C(.045, .026, .017); s.M.Stick(new[] { C(0, -.0560, -.001), C(0, -.0720, .000), C(0, -.0840, .001) }, new[] { .0215, .0205, .0190 }, boot, t => 1.1 - .2 * t, 9); int from = s.M.Count; const int A = 12, U = 6; for (int u = 0; u <= U; u++) for (int k = 0; k < A; k++) { double p = Math.PI * .5 * u / U, w = 2 * Math.PI * k / A, z = Math.Cos(w), x = Math.Sin(w), r = Math.Cos(p); s.M.Corner(C((.0205 + .0035 * Math.Max(0, z)) * x * r, -.0915 + (.0240 - .0070 * z) * Math.Sin(p), .0120 + .0390 * z * r - .0040 * Math.Sin(p)), C(x, .3 + Math.Sin(p) * 1.4, z), Lit(boot, .9 + .4 * Math.Sin(p))); } for (int u = 0; u < U; u++) for (int k = 0; k < A; k++) { int e = from + u * A + k, f = from + u * A + (k + 1) % A; s.M.Face(e, f, e + A); s.M.Face(f, f + A, e + A); }
            int low = s.M.Count; foreach (double y in new[] { -.0915, -.0970 }) for (int k = 0; k < A; k++) { double w = 2 * Math.PI * k / A, z = Math.Cos(w), x = Math.Sin(w); s.M.Corner(C((.0222 + .0035 * Math.Max(0, z)) * x, y, .0120 + .0410 * z), C(x, y < -.095 ? -.6 : .3, z), sole); } for (int k = 0; k < A; k++) { int e = low + k, f = low + (k + 1) % A; s.M.Face(e, f, e + A); s.M.Face(f, f + A, e + A); } int mid = s.M.Corner(C(0, -.0970, .0120), C(0, -1, 0), sole); for (int k = 0; k < A; k++) s.M.Face(mid, low + A + k, low + A + (k + 1) % A); s.Mark(1); return Homespun.Woven(s.Done("figure_leg"), .0255, null, true);
        }
        // it hangs from the shoulder: a sleeve with a cuff
        internal static MeshData Sleeve()
        {
            var s = new Suit(); var b = new Cut { Deep = 1, Rows = new[,] { { -.0980, .0170 }, { -.0900, .0228 }, { -.0780, .0210 }, { -.0500, .0222 }, { -.0260, .0222 }, { -.0100, .0202 }, { .0060, .0180 }, { .0140, .0120 }, { .0180, .0004 } } }; Dressed(s, b, new[] { -.0980, -.0960, -.0865, -.0860, -.0720, -.0500, -.0300, -.0130, .0040, .0130, .0180 }, 10, y => y < -.0862 && y > -.097 ? .0022 : 0, (y, a) => Dyed(y < -.0862 ? .70 : 1 - .10 * Math.Pow(Math.Sin(a + y * 70), 2))); return Homespun.Woven(s.Done("figure_arm"), .0225);
        }
        // the palm to the body, the thumb forward
        internal static MeshData Palm()
        {
            var s = new Suit(); var m = s.M; double[] skin = C(1, 1, 1), low = C(.90, .80, .76); Orb(m, C(0, -.1040, .0005), .0100, .0135, .0142, y => skin, 9, 6); for (int k = 0; k < 4; k++) { double z = -.0098 + .0064 * k; m.Stick(new[] { C(0, -.1090, z), C(.0004, -.1190, z * 1.02), C(-.0010, -.1265 + .0014 * Math.Abs(k - 1.6), z * .98) }, new[] { .0044, .0041, .0033 }, k % 2 == 0 ? skin : low, t => 1, 4); } m.Stick(new[] { C(0, -.0985, .0100), C(-.0010, -.1070, .0180), C(-.0020, -.1160, .0195) }, new[] { .0056, .0050, .0036 }, skin, t => 1, 5); return s.Done("figure_hand");
        }

        const double FACE_Y = .38, CROWN = .0815;
        static double[] Skull(double[] d) { double chin = Ease(0, 1, -d[1]), front = Math.Max(0, d[2]); return C(.0750 * d[0] * (1 - .17 * chin * chin + .015 * front), FACE_Y + .0750 * d[1], (.0720 + .0015 * front) * d[2] * (1 - .06 * chin) + .0060 * chin * front); }
        // the point of the face before (x, y), so much out of it
        static double[] Visage(double x, double y, double off) { double dx = x / .075, dy = (y - FACE_Y) / .075, dz = Math.Sqrt(Math.Max(.02, 1 - dx * dx - dy * dy)); var p = Skull(C(dx, dy, dz)); var g = Sculpt.Unit(C(dx, dy, dz)); return C(x + g[0] * off, y + g[1] * off, p[2] + g[2] * off); }
        internal static MeshData Visage(bool shut)
        {
            var s = new Suit(); var m = s.M; const int A = 20, U = 12; int from = m.Count; for (int u = 0; u <= U; u++) for (int k = 0; k < A; k++) { double p = Math.PI * u / U, w = 2 * Math.PI * k / A; var d = C(Math.Sin(p) * Math.Sin(w), Math.Cos(p), Math.Sin(p) * Math.Cos(w)); var o = Skull(d); double q = Math.Abs(o[0]) - .0430, r = o[1] - .3580, blush = o[2] > 0 ? Math.Exp(-(q * q + r * r) / .00022) : 0; m.Corner(o, C(d[0], d[1] - .12 * Math.Max(0, -d[1]), d[2]), C(1, 1 - .24 * blush, 1 - .30 * blush)); } for (int u = 0; u < U; u++) for (int k = 0; k < A; k++) { int e = from + u * A + k, f = from + u * A + (k + 1) % A; m.Face(e, f, e + A); m.Face(f, f + A, e + A); }
            foreach (int q in new[] { -1, 1 }) { Orb(m, C(.0745 * q, .3760, -.0020), .0085, .0165, .0125, y => C(1, .90, .86), 8, 5); Orb(m, C(.0800 * q, .3765, .0020), .0042, .0100, .0070, y => C(.84, .60, .52), 6, 4); } Orb(m, C(0, .3680, .0745), .0095, .0085, .0100, y => C(1, .84, .78), 9, 5); m.Stick(new[] { Visage(-.0090, .3375, -.0010), Visage(0, .3362, -.0006), Visage(.0090, .3375, -.0010) }, new[] { .0010, .0032, .0010 }, C(1, .72, .66), t => 1, 6); s.Mark(0);
            foreach (int q in new[] { -1, 1 })
                if (shut) { m.Stick(new[] { Visage(.0150 * q, .3835, .0008), Visage(.0210 * q, .3805, .0014), Visage(.0290 * q, .3802, .0014), Visage(.0370 * q, .3835, .0006) }, new[] { .0010, .0019, .0021, .0010 }, INKY, t => 1, 5); s.Mark(1); }
                else { var o = Visage(.0262 * q, .3850, -.0012); Orb(m, o, .0128, .0158, .0062, y => C(.93, .92, .88), 11, 5); var p = Visage(.0255 * q, .3842, .0020); Orb(m, p, .0095, .0132, .0044, y => y > .2 ? INKY : C(.120, .060, .026), 10, 5); Orb(m, C(p[0], p[1], p[2] + .0016), .0055, .0080, .0034, y => C(.012, .009, .008), 8, 4); Dab(m, C(p[0] + .0030, p[1] + .0055, p[2] + .0052), C(.10, .25, 1), .0036, C(1, 1, 1)); m.Stick(new[] { Visage(.0135 * q, .3940, .0010), Visage(.0200 * q, .4005, .0028), Visage(.0300 * q, .4000, .0028), Visage(.0400 * q, .3900, .0004) }, new[] { .0010, .0020, .0022, .0010 }, INKY, t => 1, 4); s.Mark(1); }
            m.Stick(new[] { Visage(-.0235, .3555, .0002), Visage(-.0130, .3492, .0014), Visage(0, .3468, .0018), Visage(.0130, .3492, .0014), Visage(.0235, .3555, .0002) }, new[] { .0011, .0026, .0033, .0026, .0011 }, C(.34, .065, .045), t => 1, 5); s.Mark(1); return s.Done(shut ? "figure_asleep" : "figure_head");
        }

        // hair in locks over the skull: from its edge (low(a): how far from the crown it reaches, a from the brow round) up to the crown or the bald patch; hang: below the ears it falls straight
        static void Mane(Suit s, Func<double, double> low, double bald, bool hang, int locks, int each, int rows, double swirl, double depth, Func<double, double, double[]> paint = null, double[] cols = null)
        {
            int around = locks * each, from = s.M.Count, first = s.M.Tri.Count; double[] P(double th, double a, double lift) { double r = CROWN * lift, y = Math.Cos(th) * r, q = Math.Sin(th) * r; if (hang && th > Math.PI / 2) { y = -CROWN * (th - Math.PI / 2); q = r * (1 - .10 * (th - Math.PI / 2)); } return C(q * Math.Sin(a), FACE_Y + .004 + y, q * Math.Cos(a) - .004); }
            for (int j = 0; j <= rows + 1; j++) for (int k = 0; k < around; k++)
                {
                    double a = cols != null ? cols[k] : 2 * Math.PI * k / around, v = (double)k / each % 1, bump = 1 - Math.Pow(Math.Abs(2 * v - 1), 1.6), edge = low(a) + (depth > 0 ? .15 : 0) * (bump - .55), t = Math.Max(0, (double)(j - 1) / rows), th = edge + (Math.Min(bald, edge) - edge) * t, fall = Ease(0, .55, th); double lift = j == 0 ? .90 : (bald > 0 && j == rows + 1 ? .92 : .985 + depth * (bump - .5) * fall + (j == 1 ? -.02 : 0)), turn = a + swirl * Math.Max(0, 1.2 - th) * .5;
                    var p = P(th, turn, lift); var u = Sculpt.Less(P(th - .05, turn, lift), P(th + .05, turn, lift)); double slope = depth * 2.4 * Math.Sign(1 - 2 * v) * Math.Pow(Math.Abs(2 * v - 1), .8) * fall * locks / 9.0; var side = C(Math.Cos(turn), 0, -Math.Sin(turn)); var g = Sculpt.Unit(Rounding.Cross(side, u)); if (g[0] * p[0] + g[1] * (p[1] - FACE_Y + (hang && th > 1.5 ? 1 : 0)) + g[2] * p[2] < 0 && !(hang && th > 1.5) || hang && th > 1.5 && g[0] * Math.Sin(turn) + g[2] * Math.Cos(turn) < 0) g = C(-g[0], -g[1], -g[2]);
                    g = Sculpt.Unit(C(g[0] - side[0] * slope, g[1], g[2] - side[2] * slope)); if (j == 0) g = Sculpt.Unit(Plus(g, Sculpt.Unit(u), -.9)); s.Corner(p, g, paint != null ? paint(t, a) : Dyed((j == 0 ? .5 : .66 + .34 * bump) * (.86 + .14 * Sculpt.Dice(k / each, 1961))));
                }
            for (int j = 0; j <= rows; j++) for (int k = 0; k < around; k++) { int e = from + j * around + k, f = from + j * around + (k + 1) % around; s.M.Lay(e, f, e + around); s.M.Lay(f, f + around, e + around); }
            s.M.Settle(first);
        }
        // a flat lock of hair through these points: a stick that is wider than thick would twist, so it is three of them side by side
        static void Lock3(Sculpt m, double[][] at, double wide, double[] side, double shade) { for (int k = -1; k <= 1; k++) { var p = new double[at.Length][]; var w = new double[at.Length]; for (int i = 0; i < at.Length; i++) { double t = (double)i / (at.Length - 1); p[i] = Plus(at[i], side, wide * .55 * k * (1 - .75 * t)); w[i] = wide * (k == 0 ? .52 : .42) * (1 - .82 * t * t); } m.Stick(p, w, C(shade, shade, shade), t => (k == 0 ? 1 : .82) * (.85 + .15 * t), 4); } }
        // Step U989: the game looks down at everybody, and on a round head the outer end of a brow is farther back, so from above it stood higher than the inner one: they all looked cross. The inner end is the higher one now, the
        // same with the line of the lashes; from above both are level, from before they look kind
        static void Brows(Suit s, double[] own) { foreach (int q in new[] { -1, 1 }) s.M.Stick(new[] { Visage(.0125 * q, .4120, .0014), Visage(.0225 * q, .4150, .0026), Visage(.0330 * q, .4120, .0026), Visage(.0415 * q, .4035, .0010) }, new[] { .0022, .0034, .0032, .0012 }, own ?? C(.72, .72, .72), t => 1, 5); s.Mark(own == null ? 0 : 1); }
        static void Whiskered(Suit s, double down)
        {
            // step U1171: it grows from ear to ear along the jaw, in two rows. Before, it was a bib of seven locks before the chin, with a smooth ball behind it
            var m = s.M; double[] Jaw(double a, double y, double off) { double v = (y - FACE_Y) / .075, w = Math.Sqrt(Math.Max(0, 1 - v * v)); var d = C(w * Math.Sin(a), v, w * Math.Cos(a)); return Plus(Skull(d), d, off); }
            Orb(m, C(0, .3330 - down * .30, .0300), .0480, .0190 + down * .40, .0370, y => C(.62, .62, .62), 11, 5);
            for (int row = 0; row < 2; row++) for (int k = -5; k <= 5; k++) { double a = row == 0 ? (k + .5) * .37 : k * .28, far = Math.Abs(a) / 1.41; if (far > 1.02) continue; double len = (down * 1.12 + .013) * (1 - .62 * far) * (.92 + .16 * Sculpt.Dice(k + 9 * row, 1171)), y = (row == 0 ? .3270 : .3420) + (row == 0 ? .026 : .034) * Math.Pow(far, 1.7); var o = Jaw(a, y, .0005); var lk = new[] { o, C(o[0] * 1.03 + .004 * Math.Sin(a), o[1] - len * .55, o[2] * 1.02 + .005 * Math.Cos(a)), C(o[0] * .84, o[1] - len * 1.15, o[2] * .93) }; double shade = (row == 0 ? .70 : .90) + .14 * Sculpt.Dice(k * 3 + row, 1172); if (row == 0) m.Stick(lk, new[] { .0135, .0120, .0025 }, C(shade, shade, shade), t => .85 + .15 * t, 5); else Lock3(m, lk, .0175 - .0035 * far, C(Math.Cos(a), 0, -Math.Sin(a)), shade); }
            foreach (int q in new[] { -1, 1 }) Lock3(m, new[] { C(.0020 * q, .3580, .0790), C(.0140 * q, .3575, .0785), C(.0270 * q, .3520, .0700), C(.0340 * q, .3480, .0620) }, .0080, C(0, 1, 0), 1); s.Mark(0);
        }
        // step U854: what is worn on the hair, of its own colours. A straw hat: rings of plait, a ribbon of this colour
        static void Straw(Suit s, double y, double brim, double[] band)
        {
            var row = new List<double[]>(); row.Add(C(.0600, y + .0010, 0)); for (int k = 0; k <= 4; k++) row.Add(C(.0700 + (brim - .0700) * k / 4, y - .0030 * Math.Sin(Math.PI * k / 4), k % 2)); for (int k = 4; k >= 0; k--) row.Add(C(.0715 + (brim - .0715) * k / 4, y + .0060 - .0030 * Math.Sin(Math.PI * k / 4), 1 - k % 2));
            double[] up = { .0090, .0180, .0270, .0360, .0430, .0465, .0470 }, r = { .0715, .0710, .0700, .0675, .0590, .0350, 0 }; for (int k = 0; k < up.Length; k++) row.Add(C(r[k], y + up[k], k % 2)); var t = new double[row.Count, 2]; for (int k = 0; k < row.Count; k++) { t[k, 0] = row[k][0]; t[k, 1] = row[k][1]; }
            Turn(s.M, t, 26, (k, w) => Lit(Mix(PLAITED, PLAITDARK, row[k][2] > .5 ? .70 : (int)Math.Round(w / (2 * Math.PI) * 26) % 2 == 0 ? .35 : 0), k < 6 ? .75 : 1.04)); Turn(s.M, new[,] { { .0700, y + .0070 }, { .0742, y + .0080 }, { .0735, y + .0215 }, { .0690, y + .0225 } }, 26, (k, w) => Lit(band, k == 1 ? .9 : 1.1)); s.Mark(1);
        }
        // a flower on the head at p, its face to g: five petals and a heart
        static void Bloom(Suit s, double[] p, double[] g, double r, double[] petal) { var a = Sculpt.Unit(Rounding.Cross(g, C(0, 1, 0))); var b = Rounding.Cross(g, a); for (int k = 0; k < 5; k++) { double w = 2 * Math.PI * k / 5 + p[0] * 40, cos = Math.Cos(w), sin = Math.Sin(w); var way = Plus(Plus(C(0, 0, 0), a, cos), b, sin); Dab(s.M, Plus(p, way, r * .62), Sculpt.Unit(Plus(g, way, -.35)), r * .52, Lit(petal, .92 + .08 * (k % 2))); } Orb(s.M, Plus(p, g, r * .12), r * .30, r * .30, r * .30, y => BRASSY, 7, 4); }
        // 0 short, 1 short with a beard, 2 a bald crown with a beard, 3 long, 4 a bun, 5 plaits, 6 a kerchief tied under the chin, 7 and 8 straw hats, 9 a wreath, 10 a cap
        internal static MeshData Locks(int kind)
        {
            var s = new Suit(); var m = s.M; double Edge(double a, double front, double back, double from, double to) => front + (back - front) * TerraMath.SStep(from, to, (1 - Math.Cos(a)) / 2);
            switch (kind)
            {
                case FigureShape.BALD: Mane(s, a => Edge(a, .62, 2.02, .24, .50), 1.08, false, 17, 3, 3, 0, .05); Whiskered(s, .050); Brows(s, null); break;
                case FigureShape.LONG: Mane(s, a => Edge(a, .80, 2.95, .32, .56), 0, true, 17, 3, 8, .30, .05); Fringe(s, .0800); Brows(s, null); break;
                case FigureShape.BUN:
                    Mane(s, a => Edge(a, .80, 2.02, .27, .54), 0, false, 17, 3, 6, 0, .04); Orb(m, C(0, .4330, -.0600), .0290, .0270, .0270, y => C(.70, .70, .70), 10, 7); var coil = new List<double[]>(); var fat = new List<double>(); for (int k = 0; k <= 30; k++) { double t = k / 30.0, a = 2 * Math.PI * 2.4 * t, r = .0260 * Math.Cos(1.35 * t); coil.Add(C(r * Math.Cos(a), .4330 + .0240 * Math.Sin(1.35 * t) - .004, -.0610 + r * Math.Sin(a))); fat.Add(.0088 * (1 - .35 * t)); } m.Stick(coil, fat, C(1, 1, 1), t => .84 + .16 * Math.Pow(Math.Sin(t * 40), 2), 6); s.Mark(0); Brows(s, null); break;
                case FigureShape.PLAITS:
                    Mane(s, a => Edge(a, .80, 2.02, .27, .54), 0, false, 17, 3, 5, 0, .04); foreach (int q in new[] { -1, 1 }) { for (int k = 0; k < 5; k++) { double t = k / 4.0, x = .0790 + .0090 * Math.Sin(t * 2), y = .3510 - .0162 * k, z = -.0240 + .0240 * t; foreach (int h in new[] { -1, 1 }) Orb(m, C((x + .0052 * h * (k % 2 * 2 - 1)) * q, y - (h > 0 ? .0060 : 0), z + .0040 * h), .0124 - .0009 * k, .0132, .0118 - .0009 * k, v => Lit(C(1, 1, 1), h > 0 ? .98 : .78), 6, 4); } s.Mark(0); var e = C(.0860 * q, .2700, .0010); Orb(m, e, .0080, .0045, .0080, v => POPPY, 8, 4); foreach (int h in new[] { -1, 1 }) Orb(m, C(e[0] + .0050 * h * q, e[1] + .0020, e[2] + .0100 * h), .0040, .0062, .0085, v => POPPY, 7, 5); s.Mark(1); m.Stick(new[] { C(e[0], e[1] - .002, e[2]), C(e[0] + .001 * q, e[1] - .0130, e[2] + .001), C(e[0], e[1] - .0230, e[2] + .002) }, new[] { .0062, .0068, .0016 }, C(.88, .88, .88), t => 1, 6); s.Mark(0); } Fringe(s, .0800); Brows(s, null); break;
                case FigureShape.KERCHIEF:
                    double[] Hem(double a, double lift) { double th = Edge(a, .74, 2.62, .15, .34), r = CROWN * lift; return C(r * Math.Sin(th) * Math.Sin(a), FACE_Y + .004 + r * Math.Cos(th), r * Math.Sin(th) * Math.Cos(a) - .004); }
                    var cols = Evenly(a => Hem(a, 1), 48);      // step U1100: at the cheeks the edge goes down steeply, and there were too few corners there: the skin looked out in splinters
                    Mane(s, a => Edge(a, .74, 2.62, .15, .34), 0, false, 16, 3, 6, 0, 0, (t, a) => Dyed(t < .02 ? .62 : 1 - .12 * Math.Pow(Math.Sin(a * 8), 2)), cols); s.Mark(0); for (int k = 0; k < 34; k++) { double y = 1 - 1.62 * (k + .5) / 34, a = k * 2.39996, r = Math.Sqrt(1 - y * y); var d = C(r * Math.Sin(a), y, r * Math.Cos(a)); if (Math.Acos(y) > Edge(a, .74, 2.62, .15, .34) - .22) continue; Dab(m, C(d[0] * (CROWN + .0004), FACE_Y + .004 + d[1] * (CROWN + .0004), d[2] * (CROWN + .0004) - .004), d, .0062, CREAM); }
                    var hem = new List<double[]>(); for (int k = 0; k <= 48; k++) hem.Add(Hem(cols[k % 48], .982)); m.Stick(hem, Even(49, .0040), CREAM, t => .97, 3); Overears(m); s.Mark(1);
                    Orb(m, C(0, .3130, .0500), .0110, .0095, .0090, y => C(.85, .85, .85), 9, 6); foreach (int q in new[] { -1, 1 }) { m.Stick(new[] { C(.0030 * q, .3110, .0540), C(.0130 * q, .2990, .0660), C(.0240 * q, .2800, .0730) }, new[] { .0055, .0085, .0040 }, C(.95, .95, .95), t => 1, 6); m.Stick(new[] { Hem(1.12 * q, .985), Visage(.0400 * q, .3205, .0030), Visage(.0220 * q, .3135, .0050), C(.0050 * q, .3115, .0500) }, new[] { .0052, .0080, .0082, .0060 }, C(.92, .92, .92), t => 1, 6); } s.Mark(0);
                    foreach (int q in new[] { -1, 1 }) Lock3(m, new[] { Visage(.0010 * q, .4400, .0005), Visage(.0190 * q, .4385, .0030), Visage(.0400 * q, .4270, .0025) }, .0085, C(0, 1, 0), 1); Repaint(s, C(.300, .150, .062)); Brows(s, C(.110, .052, .024)); break;
                case FigureShape.HAT: Mane(s, a => Edge(a, 1.02, 1.97, .27, .54), .80, false, 17, 3, 3, 0, .05); s.Mark(0); Brows(s, null); Straw(s, .4290, .1130, C(.065, .185, .330)); break;
                case FigureShape.SUNHAT:
                    Mane(s, a => Edge(a, .98, 2.95, .32, .56), .80, true, 17, 3, 7, 0, .05); s.Mark(0); Brows(s, null); Straw(s, .4290, .1200, POPPY);
                    foreach (int q in new[] { -1, 1 }) m.Stick(new[] { C(.0060 * q, .4430, -.0730), C(.0130 * q, .4330, -.1000), C(.0230 * q, .4170, -.1240), C(.0250 * q, .3900, -.1290) }, new[] { .0034, .0062, .0068, .0050 }, POPPY, t => 1.05 - .15 * t, 5); Bloom(s, C(.0270, .4450, .0730), Sculpt.Unit(C(.35, .30, .90)), .0175, C(.92, .90, .84)); s.Mark(1); break;
                case FigureShape.WREATH:
                    Mane(s, a => Edge(a, .80, 2.95, .32, .56), 0, true, 17, 3, 7, .30, .05); s.Mark(0); Brows(s, null); double Rim(double a) => .4230 - .0060 * Math.Cos(a); var ring = new List<double[]>(); for (int k = 0; k <= 22; k++) { double a = 2 * Math.PI * (k % 22) / 22; ring.Add(C(.0730 * Math.Sin(a), Rim(a), .0730 * Math.Cos(a) - .0030)); } m.Stick(ring, Even(23, .0070), C(.115, .300, .055), t => .85 + .25 * Math.Pow(Math.Sin(t * 40), 2), 5);
                    for (int k = 0; k < 18; k++) { double a = 2 * Math.PI * (k + .5) / 18; int e = k % 2 * 2 - 1; BirchLeaf(m, C(.0770 * Math.Sin(a), Rim(a) + .0020 * e, .0770 * Math.Cos(a) - .0030), C(Math.Sin(a) * .5 + Math.Cos(a) * e, .55 * e, Math.Cos(a) * .5 - Math.Sin(a) * e), C(Math.Sin(a), .3, Math.Cos(a)), .0200, Mix(LEAFGREEN, C(.36, .58, .160), Sculpt.Dice(k, 854))); }
                    var kinds = new[] { C(.93, .90, .82), POPPY, C(.90, .62, .12), C(.36, .34, .82) }; for (int k = 0; k < 8; k++) { double a = 2 * Math.PI * k / 8; Bloom(s, C(.0800 * Math.Sin(a), Rim(a) + .0030, .0800 * Math.Cos(a) - .0030), Sculpt.Unit(C(Math.Sin(a), .35, Math.Cos(a))), .0155, kinds[k * 3 % 4]); } s.Mark(1); break;
                case FigureShape.CAP:
                    Mane(s, a => Edge(a, 1.00, 1.97, .27, .54), .85, false, 17, 3, 3, .30, .05); s.Mark(0); Brows(s, null); double[] navy = C(.040, .062, .115), strap = C(.090, .046, .022);
                    Turn(m, new[,] { { .0660, .4240 }, { .0722, .4250 }, { .0726, .4380 }, { .0800, .4490 }, { .0820, .4560 }, { .0770, .4640 }, { .0560, .4690 }, { .0140, .4700 }, { .0100, .4730 }, { 0, .4740 } }, 26, (k, w) => k < 3 ? Lit(strap, k == 2 ? 1.4 : 1) : Lit(navy, 1 + .45 * Math.Pow(Math.Sin(w * 4), 8) + (k == 4 ? .35 : 0)));
                    Plate(m, 12, 3, (x, t) => { double a = (x - .5) * 2.1, r = .0700 + .0330 * t * Math.Sqrt(Math.Max(0, 1 - Math.Pow(2 * x - 1, 4))); return C(r * Math.Sin(a), .4270 - .0130 * t * Math.Cos(a), r * Math.Cos(a)); }, (x, t) => .0016, (x, t, k) => Lit(strap, .55 + .5 * t)); foreach (int q in new[] { -1, 1 }) Orb(m, C(.0700 * q, .4320, .0230), .0040, .0040, .0040, v => BRASSY, 6, 4); s.Mark(1); break;
                default: Mane(s, a => Edge(a, .80 + .10 * Math.Sin(a), 1.97, .27, .54), 0, false, 17, 3, 5, .55, .06); Fringe(s, .0800); if (kind == FigureShape.BEARD) Whiskered(s, .034); Brows(s, null); break;
            }
            return s.Done("figure_hair" + kind);
        }
        // n ways round the head from the brow on, so that the places on this closed line are equally far from each other
        static double[] Evenly(Func<double, double[]> line, int n)
        {
            const int MANY = 720; var sum = new double[MANY + 1]; var was = line(0); for (int k = 1; k <= MANY; k++) { var p = line(2 * Math.PI * k / MANY); var d = Sculpt.Less(p, was); sum[k] = sum[k - 1] + Math.Sqrt(d[0] * d[0] + d[1] * d[1] + d[2] * d[2]); was = p; }
            var o = new double[n]; int at = 0; for (int k = 0; k < n; k++) { double far = sum[MANY] * k / n; while (at < MANY - 1 && sum[at + 1] < far) at++; o[k] = 2 * Math.PI * (at + (far - sum[at]) / Math.Max(1e-9, sum[at + 1] - sum[at])) / MANY; } return o;
        }
        // step U1098: the cloth lies over the ears: it rises there a little, else their edges looked out through it
        static void Overears(Sculpt m)
        {
            for (int k = 0; k < m.Count; k++)
            {
                double x = m.Pos[k * 3], y = (m.Pos[k * 3 + 1] - .3760) / .0230, z = (m.Pos[k * 3 + 2] + .0010) / .0235, up = Math.Exp(-(y * y + z * z)) * TerraMath.SStep(.040, .070, Math.Abs(x)) * Math.Sign(x); if (Math.Abs(up) < .01) continue;
                m.Pos[k * 3] = x + .0098 * up; var g = Sculpt.Unit(C(m.Nor[k * 3], m.Nor[k * 3 + 1] + .0098 * Math.Abs(up) * 2 * y / .0230, m.Nor[k * 3 + 2] + .0098 * Math.Abs(up) * 2 * z / .0235)); for (int i = 0; i < 3; i++) m.Nor[k * 3 + i] = g[i];
            }
        }
        // the corners drawn since the last mark keep this colour, darker where they were darker
        static void Repaint(Suit s, double[] c) { int to = s.M.Count, from = s.Marked; for (int k = from; k < to; k++) { double w = s.M.Col[k * 3]; for (int i = 0; i < 3; i++) s.M.Col[k * 3 + i] = c[i] * w; } s.Mark(1); }
        // a round dab of colour on a skin
        static void Dab(Sculpt m, double[] p, double[] g, double r, double[] c) { var a = Sculpt.Unit(Rounding.Cross(g, Math.Abs(g[1]) < .9 ? C(0, 1, 0) : C(1, 0, 0))); var b = Rounding.Cross(g, a); int mid = m.Corner(Plus(p, g, r * .10), g, c); for (int k = 0; k < 8; k++) { double w = Math.PI * k / 4; m.Corner(Plus(Plus(p, a, r * Math.Cos(w)), b, r * Math.Sin(w)), g, c); } for (int k = 0; k < 8; k++) m.Face(mid, mid + 1 + k, mid + 1 + (k + 1) % 8); }

        // the swallows, always over the village and near to who looks: sickle wings of single feathers, a rusty throat, two long streamers
        static void VillageSwallow(Sculpt m)
        {
            double[] blue = C(.020, .036, .110), gloss = C(.034, .066, .175), cream = C(.86, .78, .66), rust = C(.36, .060, .018), ink = C(.020, .022, .034); Songbird(m, new Bird { Y = 0, W = .0225, H = .0205, Back = -.054, Front = .052, HeadY = .0045, HeadZ = .0560, HeadR = .0148, Top = blue, Under = cream, Breast = cream, Crown = blue, Cheek = blue, Throat = rust, Tail = ink, Bill = BLIND, BillLong = .0075, BillThick = .0034, Folded = false, Mark = (u, w, c) => { double s = Math.Sin(w); return s > .02 ? (Sculpt.Dice(Math.Round(u * 5), Math.Round(w * 5)) > .55 ? gloss : blue) : u > 3.6 && u < 4.2 ? blue : c; }, Face = (u, w, c) => Math.Sin(w) < .05 && u > 1.2 ? rust : u > 3.1 && Math.Sin(w) > .2 ? rust : Sculpt.Dice(Math.Round(u * 4), Math.Round(w * 5)) > .6 ? gloss : c });
            Outspread(m, C(.0120, .0090, .0080), .1450, .0620, 13, .0050, (t, u) => t < .5 && u < .3 ? gloss : u > .5 ? ink : blue, .05); foreach (int s in new[] { -1, 1 }) for (int k = 0; k < 4; k++) { double t = k / 3.0, l = .034 + .043 * t * t; Quill(m, new[] { C(.0035 * s * (1 + t), .0040 - .0005 * k, -.0480), C((.0060 + .0065 * t) * s, .0030 - .0005 * k, -.0480 - .5 * l), C((.0075 + .0175 * t) * s, .0020 - .0005 * k, -.0480 - l) }, C(1, 0, 0), .0072 - .0030 * t, u => k < 3 && u > .62 && u < .80 ? cream : ink, .4); }
        }
        // locks that fall over the brow, parted at one side
        static void Fringe(Suit s, double r) { var m = s.M; for (int k = 0; k < 5; k++) { double x0 = -.0260 + .0060 * k, x1 = -.0440 + .0215 * k, top = .4470; Lock3(m, new[] { Visage(x0, top, .0060), Visage(.5 * (x0 + x1), .4390 - .0010 * Math.Abs(k - 2), .0100), Visage(x1, .4235 - .0035 * Math.Abs(k - 2), .0070) }, .0125, Sculpt.Unit(C(1, .25 * (k - 2), 0)), k % 2 == 0 ? 1 : .88); } s.Mark(0); }
    }
}
