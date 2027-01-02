// Step U1273: what stands about where honey is made (rules: Core/Honeying, scene: Core/Honeylife): the hive of straw in two parts, so that it can be lifted from its stool; the comb in its frame, with the wax that closes each cell and the honey under
// it; the knife, the roll of wax it takes off and what lies of it in the tray; the table; the drum with its crank; the little stand for the jar. The jar itself, its cloth and paper are those of the jam (Core/Jamware).
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const double HNTABLE = .196, HNMID = .312, HNTOP = .406, HNPIPE = .158, HNFOOT = .030, HNDRUM = .172, HNDEEP = .200, HNCRANK = .060;      // the table; the middle of the comb as it stands on it; how high the crank turns; the mouth of the pipe; the stand of the jar; the drum: how wide within, where its floor is; how long the crank is
        static readonly double[] HNWAX = { .86, .66, .34 }, HNCOMB = { .74, .44, .090 }, HNWOOD = { .47, .275, .115 };

        // ---- the stool of the hive: a round of planks on four legs, the board the bees land on
        internal static void Hnstool(Sculpt m)
        {
            foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) m.Stick(new[] { C(a * .150, 0, b * .150), C(a * .128, .10, b * .128), C(a * .112, .204, b * .112) }, new[] { .0150, .0165, .0175 }, Lit(HNWOOD, .80), t => .9 + .15 * t, 7);
            foreach (int b in new[] { -1, 1 }) { Beam(m, C(0, .096, b * .130), C(.124, .0095, .0080), Lit(HNWOOD, .86), 12730 + b, 1); Beam(m, C(b * .130, .070, 0), C(.0080, .0095, .124), Lit(HNWOOD, .82), 12733 + b, 1); }
            for (int k = 0; k < 6; k++) { double x = -.170 + .068 * k, half = Math.Sqrt(Math.Max(.004, .206 * .206 - x * x)) * .97; Beam(m, C(x, .2160, 0), C(.0325, .0125, half), Lit(HNWOOD, .98 + .16 * Sculpt.Dice(k, 12736)), 12737 + k, 2, .5); }
            Beam(m, C(0, .2235, .222), C(.060, .0062, .048), Lit(HNWOOD, 1.22), 12745, 2, .5);
        }
        // the hive as it is lifted: its rim at the origin, open below, with a dark hollow; a loop on top to lift it by
        internal static void Hnskep(Sculpt m)
        {
            const int COILS = 10, S = 36, E = 5; const double HIGH = .320, THICK = .014; double[] rope = C(.700, .430, .110); double Wide(double t) => .178 * Math.Sqrt(Math.Max(0, 1 - Math.Pow(Math.Min(1, t), 2.7))); int first = m.Tri.Count, from = m.Count, rows = COILS * E + 1; double[] On(double v, double w, out double round)
            {
                double c = v * COILS, f = c - Math.Floor(c); round = Math.Sin(Math.PI * f); double r = Wide(Math.Min(.992, v)) + .0100 * round; return C(r * Math.Cos(w), HIGH * v, r * Math.Sin(w));
            }
            for (int i = 0; i < rows; i++) for (int k = 0; k <= S; k++) { double v = i / (rows - 1.0), w = 2 * Math.PI * k / S; var p = On(v, w, out double round); double twist = Math.Sin(w * 24 + i * 1.25), slope = .25 + .75 * v * v; m.Corner(p, Sculpt.Unit(C(Math.Cos(w), slope, Math.Sin(w))), rope, (.52 + .56 * Math.Pow(round, .6)) * (1 + .13 * twist)); }
            for (int i = 0; i + 1 < rows; i++) for (int k = 0; k < S; k++) { int a = from + i * (S + 1) + k, b = a + S + 1; m.Face(a, b, a + 1); m.Face(a + 1, b, b + 1); } int top = m.Corner(C(0, HIGH + .004, 0), C(0, 1, 0), rope, 1.1); for (int k = 0; k < S; k++) { int a = from + (rows - 1) * (S + 1) + k; m.Face(a, top, a + 1); } m.Light(from, first);
            // within: the same hollow seen from below, and the rim between the two
            int f2 = m.Count; for (int i = 0; i <= 8; i++) for (int k = 0; k <= S; k++) { double v = i / 8.0, w = 2 * Math.PI * k / S, r = Math.Max(.001, Wide(v * .97) - THICK); m.Corner(C(r * Math.Cos(w), (HIGH - THICK) * v, r * Math.Sin(w)), Sculpt.Unit(C(-Math.Cos(w), -.25 - v, -Math.Sin(w))), rope, .42 - .22 * v); } for (int i = 0; i < 8; i++) for (int k = 0; k < S; k++) { int a = f2 + i * (S + 1) + k, b = a + S + 1; m.Face(a, b, a + 1); m.Face(a + 1, b, b + 1); }
            int f3 = m.Count; for (int k = 0; k <= S; k++) { double w = 2 * Math.PI * k / S; foreach (double r in new[] { Wide(0) + .0005, Wide(0) - THICK }) m.Corner(C(r * Math.Cos(w), 0, r * Math.Sin(w)), C(0, -1, 0), rope, .6); } for (int k = 0; k < S; k++) { int a = f3 + k * 2; m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); }
            var loop = new double[13][]; for (int k = 0; k <= 12; k++) { double w = Math.PI * k / 12; loop[k] = C(-.036 * Math.Cos(w), HIGH - .016 + .056 * Math.Pow(Math.Sin(w), .8), 0); } m.Stick(loop, Even(13, .0088), rope, t => .9 + .2 * Math.Sin(t * 30), 8);
            // the door: a ring of straw round a dark hole
            var ring = new double[21][]; for (int k = 0; k <= 20; k++) { double w = 2 * Math.PI * k / 20; ring[k] = C(.0350 * Math.Cos(w), .046 + .0300 * Math.Sin(w), .1860 - .0030 * Math.Sin(w)); } m.Stick(ring, Even(21, .0092), rope, t => 1.02 + .14 * Math.Sin(t * 60), 7); Orb(m, C(0, .046, .1835), .0320, .0270, .0070, y => C(.030, .018, .010), 18, 8);
        }

        // ---- the comb in its frame: the cells open to the front; the middle of it at the origin
        internal static void Hnframe(Sculpt m)
        {
            const double W = .1320, H = .0840, D = .0110; double[] wood = Lit(HNWOOD, 1.28); Beam(m, C(0, H + .0060, 0), C(W + .0200, .0062, D + .0015), wood, 12750, 3, .4); Beam(m, C(0, -H - .0045, 0), C(W + .0040, .0045, D), Lit(wood, .92), 12751, 2, .4); foreach (int s in new[] { -1, 1 }) Beam(m, C(s * (W + .0045), 0, 0), C(.0045, H, D), Lit(wood, .96), 12752 + s, 1, .4);
            // the middle wall, and behind it a closed side of wax
            Beam(m, C(0, 0, -.0042), C(W, H, .0038), Lit(HNCOMB, .46), 12755, 1, 0); int b0 = m.Count; const int NX = 22, NY = 14; for (int i = 0; i <= NX; i++) for (int k = 0; k <= NY; k++) m.Corner(C(-W + 2 * W * i / NX, -H + 2 * H * k / NY, -.0102 + .0016 * Sculpt.Dice(i * 31 + k, 12756)), C(0, 0, -1), HNWAX, .80 + .26 * Sculpt.Dice(i * 17 + k, 12757)); for (int i = 0; i < NX; i++) for (int k = 0; k < NY; k++) { int a = b0 + i * (NY + 1) + k, c = a + NY + 1; m.Face(a, a + 1, c); m.Face(a + 1, c + 1, c); }
            const double R = Honeying.PITCH / 1.7320508, IN = .86, RIM = .0078, LOW = .0004; for (int k = 0; k < Honeying.CELLS; k++)
            {
                Honeying.Cell(k, out double x, out double y); double tone = .90 + .22 * Sculpt.Dice(k, 12758); int f = m.Count; for (int q = 0; q < 6; q++) { double w = Math.PI / 3 * q + Math.PI / 6, c = Math.Cos(w), s = Math.Sin(w); m.Corner(C(x + R * c, y + R * s, RIM), C(0, 0, 1), HNCOMB, 1.28 * tone); m.Corner(C(x + R * IN * c, y + R * IN * s, RIM), C(-c * .5, -s * .5, .7), HNCOMB, 1.10 * tone); m.Corner(C(x + R * IN * c, y + R * IN * s, LOW), C(-c, -s, 0), HNCOMB, .46 * tone); }
                for (int q = 0; q < 6; q++) { int a = f + q * 3, b = f + (q + 1) % 6 * 3; m.Face(a, b, b + 1); m.Face(a, b + 1, a + 1); m.Face(a + 1, b + 1, b + 2); m.Face(a + 1, b + 2, a + 2); }
            }
        }
        // what is in a cell: honey, of the colour it is given, with a light on it; and its lid of wax
        internal static void Hncell(Sculpt m) { const double R = Honeying.PITCH / 1.7320508 * .87; int mid = m.Corner(C(0, 0, .0044), C(0, 0, 1), C(1, 1, 1), 1.06), f = m.Count; for (int q = 0; q < 6; q++) { double w = Math.PI / 3 * q + Math.PI / 6; m.Corner(C(R * Math.Cos(w), R * Math.Sin(w), .0060), Sculpt.Unit(C(-.3 * Math.Cos(w), -.3 * Math.Sin(w), 1)), C(1, 1, 1), .74 + .24 * Math.Sin(w + .6)); } for (int q = 0; q < 6; q++) m.Face(mid, f + q, f + (q + 1) % 6); Orb(m, C(-.0026, .0030, .0058), .0017, .0012, .0006, y => C(2.3, 2.2, 1.9), 6, 3); }
        internal static void Hnlid(Sculpt m)
        {
            const double R = Honeying.PITCH / 1.7320508 * 1.02; int mid = m.Corner(C(0, 0, .0108), C(0, 0, 1), HNWAX, 1.12), f = m.Count; foreach (var (r, z, l) in new[] { (.62, .0104, 1.06), (1.0, .0080, .84) }) for (int q = 0; q < 6; q++) { double w = Math.PI / 3 * q + Math.PI / 6; m.Corner(C(R * r * Math.Cos(w), R * r * Math.Sin(w), z), Sculpt.Unit(C(Math.Cos(w) * (r > .9 ? .9 : .35), Math.Sin(w) * (r > .9 ? .9 : .35), 1)), HNWAX, l); }
            for (int q = 0; q < 6; q++) { int a = f + q, b = f + (q + 1) % 6; m.Face(mid, a, b); m.Face(a, a + 6, b); m.Face(b, a + 6, b + 6); }
        }

        // ---- the knife: its blade lies along x, half of it to either side of the origin, its handle beyond it; z away from the comb. The roll of wax on it, of size 1 along x
        internal static void Hnknife(Sculpt m)
        {
            double[] steel = C(.74, .76, .78); const double L = .034, W = .0088; int f = m.Count; foreach (double z in new[] { .0012, -.0004 }) foreach (var (x, y) in new[] { (-L, -W * .2), (-L * .72, -W), (L, -W), (L, W), (-L * .72, W), (-L, W * .5) }) m.Corner(C(x, y, z), C(0, z > 0 ? y * 40 : 0, z > 0 ? 1 : -1), steel, z > 0 ? .86 + .40 * (y + W) / (2 * W) : .5);
            for (int k = 1; k < 5; k++) { m.Face(f, f + k, f + k + 1); m.Face(f + 6, f + 6 + k, f + 7 + k); } for (int k = 0; k < 6; k++) { int a = f + k, b = f + (k + 1) % 6; int g = m.Count; var n = Sculpt.Unit(C(m.Pos[a * 3] + m.Pos[b * 3], m.Pos[a * 3 + 1] + m.Pos[b * 3 + 1], 0)); foreach (int q in new[] { a, b, a + 6, b + 6 }) m.Corner(C(m.Pos[q * 3], m.Pos[q * 3 + 1], m.Pos[q * 3 + 2]), n, steel, 1.1); m.Face(g, g + 1, g + 2); m.Face(g + 1, g + 3, g + 2); }
            m.Stick(new[] { C(L - .002, 0, .0004), C(L + .012, 0, .0060), C(L + .020, 0, .0100) }, new[] { .0040, .0036, .0044 }, steel, t => .9, 7); m.Stick(new[] { C(L + .018, 0, .0095), C(L + .026, 0, .0120), C(L + .055, 0, .0175), C(L + .088, 0, .0225), C(L + .096, 0, .0236) }, new[] { .0060, .0084, .0078, .0094, .0060 }, C(.46, .190, .085), t => 1.0 + .1 * Math.Sin(t * 20), 9);
        }
        static void Hncurl(Sculpt m, double turns, double grows, double thick, double wide)
        {
            const int N = 26, K = 4; int f = m.Count; double[] On(int i, double e) { double w = turns * 2 * Math.PI * i / N, r = 1 - grows * (1 - i / (double)N) + e; return C(0, r * Math.Sin(w), r * Math.Cos(w)); } for (int side = 0; side < 2; side++) for (int i = 0; i <= N; i++) for (int k = 0; k <= K; k++) { double x = -1 + 2.0 * k / K; var p = On(i, side == 0 ? 0 : -thick); double w = turns * 2 * Math.PI * i / N, d = side == 0 ? 1 : -1, edge = .05 * Math.Sin(i * 1.1 + k) * (k is 0 or K ? 1 : 0); m.Corner(C((x + edge) * wide, p[1], p[2]), C(0, d * Math.Sin(w), d * Math.Cos(w)), HNWAX, side == 0 ? 1.02 + .18 * Math.Sin(i * .9 + k * .7) : .66); }
            int row = K + 1; for (int i = 0; i < N; i++) for (int k = 0; k < K; k++) for (int side = 0; side < 2; side++) { int a = f + side * (N + 1) * row + i * row + k, b = a + row; if (side == 0) { m.Face(a, a + 1, b); m.Face(a + 1, b + 1, b); } else { m.Face(a, b, a + 1); m.Face(a + 1, b, b + 1); } }
            for (int i = 0; i < N; i++) foreach (int k in new[] { 0, K }) { int a = f + i * row + k, b = a + row, c = a + (N + 1) * row, d = c + row, g = m.Count; foreach (int q in new[] { a, b, c, d }) m.Corner(C(m.Pos[q * 3], m.Pos[q * 3 + 1], m.Pos[q * 3 + 2]), C(k == 0 ? -1 : 1, 0, 0), HNWAX, .9); m.Face(g, g + 1, g + 2); m.Face(g + 1, g + 3, g + 2); } foreach (int i in new[] { 0, N }) for (int k = 0; k < K; k++) { int a = f + i * row + k, c = a + (N + 1) * row, g = m.Count; double w = turns * 2 * Math.PI * i / N, d = i == 0 ? -1 : 1; foreach (int q in new[] { a, a + 1, c, c + 1 }) m.Corner(C(m.Pos[q * 3], m.Pos[q * 3 + 1], m.Pos[q * 3 + 2]), C(0, d * Math.Cos(w), -d * Math.Sin(w)), HNWAX, .9); m.Face(g, g + 1, g + 2); m.Face(g + 1, g + 3, g + 2); }
        }
        internal static void Hnroll(Sculpt m) => Hncurl(m, 1.7, .62, .10, 1);
        // what has fallen: curls over each other, 1 wide
        internal static void Hnheap(Sculpt m)
        {
            for (int k = 0; k < 13; k++) { double w = k * 2.399963, r = .74 * Math.Sqrt((k + .3) / 13), s = .17 + .08 * Sculpt.Dice(k, 12760); Posed(m, C(r * Math.Cos(w), s * .7 + .34 * (1 - r), r * Math.Sin(w)), Sculpt.Unit(C(.5 * (Sculpt.Dice(k, 12761) - .5), 1, .5 * (Sculpt.Dice(k, 12762) - .5))), C(Math.Sin(w * 1.7), 0, Math.Cos(w * 1.7)), q => { int f = q.Count; Hncurl(q, 1.1 + .6 * Sculpt.Dice(k, 12763), .5, .12, 1.35); for (int i = f * 3; i < q.Count * 3; i++) q.Pos[i] *= s; }); }
        }

        // ---- the table: two planks, a tray of tin for the wax, two posts that hold the frame
        internal static void Hntable(Sculpt m)
        {
            const double T = HNTABLE; double[] wood = C(.52, .315, .145), tin = C(.56, .58, .58); foreach (int k in new[] { -1, 1 }) Beam(m, C(0, T - .0105, k * .0620), C(.202, .0105, .0600), Lit(wood, 1.06 + .05 * k), 12770 + k, 3, .5); foreach (int a in new[] { -1, 1 }) { Beam(m, C(a * .150, T - .0300, 0), C(.0120, .0095, .108), Lit(wood, .85), 12773 + a, 1); foreach (int b in new[] { -1, 1 }) m.Stick(new[] { C(a * .182, 0, b * .112), C(a * .150, T - .028, b * .084) }, new[] { .0115, .0125 }, Lit(wood, .85), t => 1, 7); }
            // the tray, before the frame
            Beam(m, C(0, T + .0016, .0580), C(.150, .0016, .0560), Lit(tin, .70), 12776, 1, .2); foreach (int s in new[] { -1, 1 }) { Beam(m, C(0, T + .0080, .0580 + s * .0560), C(.1515, .0080, .0018), Lit(tin, 1.05), 12777, 1, .2); Beam(m, C(s * .1500, T + .0080, .0580), C(.0018, .0080, .0560), Lit(tin, .95), 12778, 1, .2); }
            // the posts stand behind the frame and take its ears
            foreach (int s in new[] { -1, 1 }) { Beam(m, C(s * .1475, T + .0950, -.0270), C(.0085, .0950, .0085), Lit(wood, .92), 12780 + s, 1, .3); Beam(m, C(s * .1475, T + .1960, -.0160), C(.0095, .0070, .0210), Lit(wood, 1.1), 12783 + s, 1, .3); }
        }

        // ---- the drum: staves in hoops of brass on three legs, a bearing across its mouth, a pipe at the front
        internal static void Hndrum(Sculpt m)
        {
            const double R = HNDRUM, O = R + .012, LOW = HNDEEP - .014, TOP = .372; double[] oak = C(.50, .290, .120), brass = C(.80, .52, .150); const int STAVES = 26, EACH = 3; int S = STAVES * EACH; double Bulge(double t) => 1 + .030 * Math.Sin(Math.PI * t); double Joint(int k) => k % EACH == 0 ? .58 : 1; for (int side = 0; side < 2; side++)
            {
                int f = m.Count; for (int i = 0; i <= 8; i++) for (int k = 0; k <= S; k++) { double t = i / 8.0, w = 2 * Math.PI * k / S, r = (side == 0 ? O : R) * Bulge(t), n = side == 0 ? 1 : -1; m.Corner(C(r * Math.Cos(w), LOW + (TOP - LOW) * t, r * Math.Sin(w)), C(n * Math.Cos(w), 0, n * Math.Sin(w)), side == 0 ? oak : Lit(oak, .62), Joint(k) * (.90 + .26 * Sculpt.Dice(k / EACH, 12790)) * (side == 0 ? 1 : .55 + .5 * t)); }
                for (int i = 0; i < 8; i++) for (int k = 0; k < S; k++) { int a = f + i * (S + 1) + k, b = a + S + 1; m.Face(a, b, a + 1); m.Face(a + 1, b, b + 1); }
            }
            int g = m.Count; for (int k = 0; k <= S; k++) { double w = 2 * Math.PI * k / S; foreach (double r in new[] { O, R }) m.Corner(C(r * Math.Cos(w), TOP, r * Math.Sin(w)), C(0, 1, 0), oak, 1.35 * Joint(k)); } for (int k = 0; k < S; k++) { int a = g + k * 2; m.Face(a, a + 1, a + 2); m.Face(a + 1, a + 3, a + 2); }
            Turn(m, new[,] { { 0, LOW }, { O * .99, LOW } }, 40, (k, w) => Lit(oak, .5)); Turn(m, new[,] { { R, HNDEEP }, { 0, HNDEEP } }, 40, (k, w) => C(.36, .170, .040)); foreach (double y in new[] { LOW + .030, TOP - .028 }) { double b = O * Bulge((y - LOW) / (TOP - LOW)); Turn(m, new[,] { { b - .002, y - .0100 }, { b + .0030, y - .0094 }, { b + .0034, y + .0094 }, { b - .002, y + .0100 } }, 52, (k, w) => Lit(brass, .80 + .55 * Math.Pow(Math.Max(0, Math.Cos(w - 1.1)), 8))); }
            for (int k = 0; k < 3; k++) { double w = 2 * Math.PI * k / 3 - Math.PI / 2 + Math.PI / 3 * 0; m.Stick(new[] { C(.178 * Math.Cos(w), 0, .178 * Math.Sin(w)), C(.160 * Math.Cos(w), .10, .160 * Math.Sin(w)), C(.150 * Math.Cos(w), LOW + .004, .150 * Math.Sin(w)) }, new[] { .0125, .0145, .0155 }, Lit(oak, .88), t => 1, 7); }
            // the bearing, with an iron eye in its middle
            Beam(m, C(0, TOP + .0060, 0), C(O + .004, .0062, .0140), Lit(oak, 1.18), 12795, 3, .5); Turn(m, new[,] { { .0125, TOP + .0120 }, { .0125, TOP + .0170 }, { .0070, TOP + .0178 }, { 0, TOP + .0178 } }, 14, (k, w) => Lit(WROUGHT, 1.4));
            // the pipe: out of the wall, bent down, with a key on it
            m.Stick(new[] { C(0, .2110, R - .004), C(0, .2110, R + .030), C(0, .2050, R + .046), C(0, .1850, R + .0520), C(0, HNPIPE, R + .0520) }, new[] { .0150, .0135, .0135, .0130, .0125 }, brass, t => .95 + .25 * Math.Sin(t * 7), 11); m.Stick(new[] { C(0, .2110, R + .016), C(0, .2370, R + .016) }, new[] { .0060, .0050 }, brass, t => 1.1, 7); m.Stick(new[] { C(-.0180, .2400, R + .016), C(0, .2405, R + .016), C(.0180, .2400, R + .016) }, new[] { .0050, .0042, .0050 }, brass, t => 1.2, 7);
        }
        // what turns in it: the shaft, two crosses that hold the combs, the crank with its knob
        internal static void Hncross(Sculpt m)
        {
            double[] iron = Lit(WROUGHT, 1.7); m.Stick(new[] { C(0, HNDEEP, 0), C(0, .30, 0), C(0, HNTOP + .006, 0) }, new[] { .0065, .0065, .0075 }, iron, t => 1, 8); foreach (double y in new[] { HNDEEP + .012, .352 }) { foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(-.146, y, s * .062), C(.146, y, s * .062) }, Even(2, .0036), iron, t => 1, 6); m.Stick(new[] { C(-.146, y, s * .030), C(.146, y, s * .030) }, Even(2, .0030), iron, t => 1, 6); m.Stick(new[] { C(s * .140, y, -.064), C(s * .140, y, .064) }, Even(2, .0036), iron, t => 1, 6); } m.Stick(new[] { C(0, y, -.062), C(0, y, .062) }, Even(2, .0040), iron, t => 1, 6); }
            m.Stick(new[] { C(-.010, HNTOP, 0), C(.020, HNTOP + .002, 0), C(HNCRANK, HNTOP + .002, 0) }, new[] { .0080, .0066, .0070 }, iron, t => 1, 8); m.Stick(new[] { C(HNCRANK, HNTOP, 0), C(HNCRANK, HNTOP + .012, 0) }, new[] { .0050, .0050 }, iron, t => 1, 7); Turn(m, new[,] { { 0, HNTOP + .010 }, { .0095, HNTOP + .010 }, { .0108, HNTOP + .016 }, { .0092, HNTOP + .030 }, { .0116, HNTOP + .044 }, { .0092, HNTOP + .052 }, { 0, HNTOP + .0545 } }, 14, (k, w) => C(.56, .120, .065), C(HNCRANK, 0, 0));
        }
        internal static void Hnfoot(Sculpt m) => Turn(m, new[,] { { 0, 0 }, { .066, 0 }, { .070, .004 }, { .068, .022 }, { .072, .026 }, { .070, HNFOOT }, { .045, HNFOOT - .0004 }, { .020, HNFOOT }, { 0, HNFOOT } }, 26, (k, w) => k < 5 ? Lit(C(.240, .145, .075), .85 + .30 * Sculpt.Dice((int)(w * 26 / (2 * Math.PI) + .5) % 26, 12799)) : k % 2 == 0 ? C(.62, .420, .220) : C(.50, .310, .145));
        // honey as it flies and drips: of size 1, given its colour
        internal static void Hndrop(Sculpt m) { Orb(m, C(0, 0, 0), 1, 1, 1, y => Lit(C(1, 1, 1), .9 + .2 * y), 8, 6); }

        // ---- the small scene for the page «Занятия»
        internal static void Toyhoney(Sculpt m)
        {
            Toylawn(m, 12800); Ornaments.Put(m, q => { Hnstool(q); int f = q.Count; Hnskep(q); for (int k = f; k < q.Count; k++) q.Pos[k * 3 + 1] += .229; }, C(-.14, .004, -.06), .98, .25); Ornaments.Put(m, q => Cujar(q, 1, Honeying.Dye(0)), C(.235, .004, .150), 2.05, -.25); foreach (var (x, y, z, w) in new[] { (.12, .43, .12, .9), (-.36, .35, .16, -.7), (.20, .61, -.14, 2.4) }) Ornaments.Put(m, HoneyBee, C(x, y, z), .95, w);
        }
    }
}
