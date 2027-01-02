// Step U1274: a jar of the player's honey (Core/Honeying) as a treat. It goes to a household the way the jam does (Core/Jamtreat): the jar stands open on the tea table with a wooden dipper over its mouth, beside it a heap of painted
// gingerbreads, and both grow less. Here: how it is called, the gingerbreads in five shapes with their icing, the heap, one in the hands, the honey in the jar; the glass round it is drawn by Runtime/Treats.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public sealed partial class Treatloaf
    {
        public const string HONEY = "honey:"; public int Honey = -1; public bool Golden => Honey >= 0;      // which honey it is; −1: none
        public static readonly string[] HONEYED = { "Пряники с луговым мёдом", "Пряники с цветочным мёдом", "Пряники с подсолнечным мёдом", "Пряники с яблоневым мёдом", "Пряники с вишнёвым мёдом", "Пряники с розовым мёдом", "Пряники с рябиновым мёдом", "Пряники с лесным мёдом" };
        public static string OfHoney(int kind, long now) => kind < 0 || kind >= Honeying.KINDS ? null : HONEY + kind + "@" + now.ToString(System.Globalization.CultureInfo.InvariantCulture);
        static string Cakes(int n) => n + " " + (n == 1 ? "пряник" : n < 5 ? "пряника" : "пряников");
        static readonly string[] BUZZ = { "Золотой какой! Сейчас пряники распишем", "Пахнет летом! Спасибо вам и пчёлам", "К такому мёду чай заварим покрепче", "Ложку в баночку, и за стол! Садитесь с нами" };
        public static string Thanked(int which) => BUZZ[Math.Abs(which) % BUZZ.Length];
    }

    public static partial class Herds
    {
        const int GBN = 72; const double GBHIGH = .0074; public const int GBFORMS = 5;      const double GBWAIST = .44;      // points round a gingerbread; how thick it is; heart, sun, flower, house, fish; where the fish is narrow: from there all of its edge can be seen
        static double[] GbWhite() => C(.94, .91, .85); static double[] GbRose() => C(.74, .060, .075); static double[] GbTeal() => C(.030, .330, .350); static double[] GbSun() => C(.93, .60, .085);

        // a heart, its tip to the front
        static double[][] Gbheart() { var r = new double[44][]; for (int k = 0; k < 44; k++) { double t = 2 * Math.PI * k / 44, s = Math.Sin(t); r[k] = C(1.10 * s * s * s, 0, -(13 * Math.Cos(t) - 5 * Math.Cos(2 * t) - 2 * Math.Cos(3 * t) - Math.Cos(4 * t) + 2.2) / 14.6); } return r; }
        // the edge of such a form, seen from above: to the right, to the front; every form can be seen whole from its middle (the fish from before its tail)
        static double[][] Gbform(int form)
        {
            double R = .0230; var r = new double[GBN][]; double[][] of = form == 0 ? Gbheart() : form == 3 ? new[] { C(-.78, 0, .80), C(.78, 0, .80), C(.78, 0, -.10), C(.98, 0, -.16), C(0, 0, -1.02), C(-.98, 0, -.16), C(-.78, 0, -.10) } : form == 4 ? new[] { C(-1.12, 0, .05), C(-.90, 0, .38), C(-.42, 0, .62), C(.06, 0, .54), C(.44, 0, .26), C(.60, 0, .20), C(1.10, 0, .70), C(.92, 0, 0), C(1.10, 0, -.70), C(.60, 0, -.20), C(.44, 0, -.26), C(.10, 0, -.54), C(-.20, 0, -.78), C(-.46, 0, -.62), C(-.90, 0, -.34) } : null; if (form == 4) foreach (var p in of) p[0] -= GBWAIST;
            for (int k = 0; k < GBN; k++)
            {
                double a = 2 * Math.PI * k / GBN, s = Math.Sin(a), c = Math.Cos(a), far = 1; if (of != null)
                {
                    far = 0; for (int q = 0; q < of.Length; q++) { double[] p = of[q], n = of[(q + 1) % of.Length]; double ex = n[0] - p[0], ez = n[2] - p[2], d = s * ez - c * ex; if (Math.Abs(d) < 1e-9) continue; double t = (p[0] * ez - p[2] * ex) / d, w = (p[0] * c - p[2] * s) / d; if (t > 0 && w >= -1e-9 && w <= 1 + 1e-9) far = Math.Max(far, t); }
                }
                else if (form == 1) far = .93 + .050 * Math.Cos(12 * a); else far = .80 + .17 * Math.Abs(Math.Cos(2.5 * a)) + .03;
                r[k] = new[] { s * far * R, c * far * R };
            }
            if (of != null) for (int pass = 0; pass < 2; pass++) { var was = r; r = new double[GBN][]; for (int k = 0; k < GBN; k++) { var p = was[(k + GBN - 1) % GBN]; var q = was[k]; var n = was[(k + 1) % GBN]; r[k] = new[] { .25 * p[0] + .5 * q[0] + .25 * n[0], .25 * p[1] + .5 * q[1] + .25 * n[1] }; } }      // dough has no sharp corners
            return r;
        }

        // one of them, flat on what it lies on; painted: with its icing
        internal static void Gbcake(Sculpt m, int form, int seed, double wear = 1)
        {
            var edge = Gbform(form); double[] crust = C(.270, .098, .026), dough = C(.470, .205, .062), light = C(.600, .300, .105); double H = GBHIGH;
            double[,] rows = { { .90, 0, -1 }, { .985, .0012, -.5 }, { 1, .0034, 0 }, { .990, .0054, .45 }, { .950, .0068, .8 }, { .86, H, 1 }, { .55, H * 1.02, 1 }, { .25, H * 1.03, 1 } }; int first = m.Count, n = rows.GetLength(0); double mid = form == 4 ? GBWAIST * .0230 : 0;
            double Mottle(double x, double z) => .5 + .25 * Math.Sin(x * 520 + seed * 1.3) * Math.Sin(z * 470 + seed * 2.9) + .25 * Math.Sin(x * 260 - z * 310 + seed * 3.1);
            for (int i = 0; i < n; i++) for (int k = 0; k < GBN; k++) { double[] p = edge[(k + GBN - 1) % GBN], q = edge[(k + 1) % GBN]; double tx = q[0] - p[0], tz = q[1] - p[1], l = Math.Sqrt(tx * tx + tz * tz), up = rows[i, 2], side = Math.Sqrt(Math.Max(0, 1 - up * up)), x = edge[k][0] * rows[i, 0] + mid, z = edge[k][1] * rows[i, 0]; m.Corner(C(x, rows[i, 1], z), C(-tz / l * side, up, tx / l * side), i < 2 ? crust : i < 5 ? Mix(crust, dough, .25 + .14 * (i - 2)) : Mix(dough, light, (i - 4) * .22 * Mottle(x, z) + .12)); }
            for (int i = 0; i + 1 < n; i++) for (int k = 0; k < GBN; k++) { int a = first + i * GBN + k, b = first + i * GBN + (k + 1) % GBN; m.Face(a, b, b + GBN); m.Face(a, b + GBN, a + GBN); }
            int low = m.Count; m.Corner(C(mid, 0, 0), C(0, -1, 0), crust); int high = m.Count; m.Corner(C(mid, H * 1.035, 0), C(0, 1, 0), Mix(dough, light, .7)); for (int k = 0; k < GBN; k++) { m.Face(low, first + k, first + (k + 1) % GBN); m.Face(high, first + (n - 1) * GBN + k, first + (n - 1) * GBN + (k + 1) % GBN); }
            // ---- the icing: a round line inside the edge, and what belongs to the form
            double y = H * 1.03; double[] white = GbWhite(); void Line(double[] c, double thick, params double[][] at) { var w = new double[at.Length]; var p = new double[at.Length][]; for (int k = 0; k < at.Length; k++) { w[k] = thick; p[k] = C(at[k][0], y + thick * .35, at[k][1]); } m.Stick(p, w, c, t => 1, 6); } void Dot(double x, double z, double r, double[] c) => Orb(m, C(x, y, z), r, r * .62, r, v => Lit(c, .86 + .2 * v), 9, 5); double[] D(double x, double z) => new[] { x * .0230, z * .0230 };
            double[][] Ring(double k) { var r = new double[GBN / 2 + 1][]; for (int q = 0; q <= GBN / 2; q++) { var p = edge[q * 2 % GBN]; r[q] = new[] { p[0] * k + mid, p[1] * k }; } return r; }
            Line(white, .00095, Ring(form == 4 ? .80 : .82)); switch (form)
            {
                case 0: Line(GbRose(), .00085, Ring(.56)); for (int k = 0; k < 5; k++) { double a = k * 2 * Math.PI / 5; Dot(.0030 * Math.Sin(a), .0006 + .0030 * Math.Cos(a), .0015, white); } Dot(0, .0006, .0015, GbSun()); break;
                case 1: for (int k = 0; k < 8; k++) { double a = k * Math.PI / 4, s = Math.Sin(a), c = Math.Cos(a); Line(k % 2 == 0 ? GbSun() : white, .00085, D(s * .30, c * .30), D(s * .60, c * .60)); } Dot(0, 0, .0036, GbSun()); break;
                case 2: for (int k = 0; k < 5; k++) { double a = k * 2 * Math.PI / 5, s = Math.Sin(a), c = Math.Cos(a); Dot(s * .0112, c * .0112, .0028, k % 2 == 0 ? GbTeal() : GbRose()); } Dot(0, 0, .0034, white); for (int k = 0; k < 5; k++) { double a = (k + .5) * 2 * Math.PI / 5; Dot(Math.Sin(a) * .0066, Math.Cos(a) * .0066, .0011, GbSun()); } break;
                case 3: Line(GbTeal(), .00085, D(-.16, .60), D(-.16, .22), D(0, .08), D(.16, .22), D(.16, .60)); foreach (int s in new[] { -1, 1 }) { Line(white, .0007, D(s * .30, .04), D(s * .54, .04), D(s * .54, .28), D(s * .30, .28), D(s * .30, .04)); Line(white, .0006, D(s * .42, .04), D(s * .42, .28)); } for (int k = -2; k <= 2; k++) Dot(k * .0040, (-.16 - .0 * k) * .0230, .0012, k % 2 == 0 ? GbRose() : GbSun()); Dot(0, -.0120, .0022, GbRose()); break;
                default: Dot(-.0118, -.0030, .0019, white); m.Stick(new[] { C(-.0120, y + .0010, -.0030), C(-.0120, y + .0016, -.0030) }, new[] { .0010, .0008 }, C(.05, .03, .02), t => 1, 7); for (int k = 0; k < 3; k++) { double x = -.34 + k * .26, h = .30 - .05 * k; Line(k == 1 ? GbSun() : GbTeal(), .0008, D(x, -h), D(x + .10, -h * .5), D(x + .13, 0), D(x + .10, h * .5), D(x, h)); } foreach (double z in new[] { -.26, 0, .26 }) Line(white, .0007, D(.64, z * .35), D(.82, z * 1.15)); break;
            }
        }

        static readonly int[] GBHEAP = { 1, 3, 2, 4, 1, 4, 3, 0 };      // which form lies where: the last ones lie on top and go first
        static readonly double[] GBYAW = { .3, -.2, .9, .25, 1.7, -.3, .35, -.12 };
        // what stands on the table with so many of them gone: the plate with the heap, the honey in its jar with the dipper over it
        public static void Gbplate(Sculpt m, int kind, int gone)
        {
            double[] honey = Honeying.Dye(kind), china = C(.90, .87, .80), blue = C(.070, .330, .380);
            Ornaments.Put(m, q => Turn(q, new[,] { { 0, -.0022 }, { .0330, -.0022 }, { .0360, -.0006 }, { .0500, .0040 }, { .0540, .0062 }, { .0545, .0072 }, { .0532, .0078 }, { .0500, .0060 }, { .0480, .0051 }, { .0370, .0016 }, { 0, .0012 } }, 40, (k, w) => k is > 3 and < 8 ? blue : Lit(china, k < 4 ? .86 : 1)), C(JTU, 0, JTW), 1);
            var heap = Jtheap(); for (int k = 0; k < Treatloaf.PIECES - gone && k < heap.Length; k++) { var h = heap[k]; int at = m.Count; Ornaments.Put(m, q => Gbcake(q, GBHEAP[k], 31 + k), C(JTU + h[0], .0016 + h[2], JTW + h[1]), 1, GBYAW[k]); Gblean(m, at, JTU + h[0], JTW + h[1], h[3], h[4]); }
            for (int k = 0; k < 3 * gone; k++) { double a = k * 2.399963, r = .034 * Math.Sqrt(Sculpt.Dice(k, 941)), s = .0008 + .0011 * Sculpt.Dice(k, 942); Orb(m, C(JTU + r * Math.Sin(a), .0016 + s * .4, JTW + r * Math.Cos(a)), s, s * .8, s, y => k % 5 == 0 ? GbWhite() : C(.400, .165, .048), 6, 4); }
            double full = .0375 * (1 - .085 * gone); Ornaments.Put(m, q => Turn(q, new[,] { { 0, 0 }, { .0190, 0 }, { .0212, .0020 }, { .0213, full * .55 }, { .0212, full - .0004 }, { .0190, full }, { .0110, full - .0006 }, { 0, full - .0008 } }, 26, (k, w) => Lit(honey, k < 2 ? .72 : k > 4 ? 1.10 : .92 + .30 * Math.Pow(Math.Max(0, Math.Cos(w - .7)), 3))), C(JTJARU, .0016, JTJARW), 1);
            Gbdipper(m, honey, full);
        }
        // the whole thing leans a little, as it lies on others
        static void Gblean(Sculpt m, int first, double ox, double oz, double leanX, double leanZ) { for (int k = first; k < m.Count; k++) { double x = m.Pos[k * 3] - ox, z = m.Pos[k * 3 + 2] - oz, nx = m.Nor[k * 3], ny = m.Nor[k * 3 + 1], nz = m.Nor[k * 3 + 2]; m.Pos[k * 3 + 1] += leanX * x + leanZ * z; nx -= leanX * ny; nz -= leanZ * ny; double l = Math.Sqrt(nx * nx + ny * ny + nz * nz); m.Nor[k * 3] = nx / l; m.Nor[k * 3 + 1] = ny / l; m.Nor[k * 3 + 2] = nz / l; } }
        // a turned wooden dipper lies over the mouth of the jar, its grooved head full of honey, a thread of it runs down
        static void Gbdipper(Sculpt m, double[] honey, double full)
        {
            double[] wood = C(.560, .330, .140), dark = C(.400, .215, .080); double dx = -.55, dz = .835, hx = JTJARU - .0030 * dx, hz = JTJARW - .0030 * dz, y = .0562; var rows = new double[20, 2]; int r = 0; void Row(double w, double at) { rows[r, 0] = w; rows[r++, 1] = at; }
            Row(0, -.0110); Row(.0030, -.0106); Row(.0048, -.0092); for (int k = 0; k < 5; k++) { double at = -.0078 + k * .0036, w = .0066 - .0006 * Math.Abs(k - 2); Row(w, at); Row(w, at + .0016); if (k < 4) Row(w * .68, at + .0026); } Row(.0026, .0104); Row(.0017, .0125); Row(0, .0126); int n = r; var of = new double[n, 2]; for (int k = 0; k < n; k++) { of[k, 0] = rows[k, 0]; of[k, 1] = rows[k, 1]; }
            int first = m.Count; Posed(m, C(hx, y, hz), C(dx, 0, dz), C(0, 1, 0), q => Turn(q, of, 18, (k, w) => k is > 1 and < 17 ? Mix(wood, Lit(honey, 1.05), .55 + .35 * Math.Cos(w + Math.PI)) : wood)); m.Stick(new[] { C(hx + dx * .0118, y, hz + dz * .0118), C(hx + dx * .030, y + .0006, hz + dz * .030), C(hx + dx * .046, y + .0004, hz + dz * .046), C(hx + dx * .050, y + .0004, hz + dz * .050) }, new[] { .0017, .0015, .0022, .0014 }, dark, t => 1 + .3 * t, 8);
            double drop = y - .0060, low = full + .0010; m.Stick(new[] { C(hx, drop, hz), C(hx + .0003, drop - .0030, hz), C(hx, (drop + low) / 2, hz + .0002), C(hx, low, hz) }, new[] { .0026, .0013, .0008, .0012 }, Lit(honey, 1.1), t => 1, 8);
        }
        // one of them in the hands
        public static void Gbpiece(Sculpt m, int kind) => Ornaments.Put(m, q => Gbcake(q, 0, 7), C(0, -.0046, 0), 1);
    }
}
