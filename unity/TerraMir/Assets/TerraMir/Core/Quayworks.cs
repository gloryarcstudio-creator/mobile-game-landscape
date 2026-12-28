// Step U1046: what stands on the harbour's quay. The page had a pillar in three colours for a small lighthouse, a box on a stick for a lantern and two closed boxes; here the lighthouse has a door, a balcony with
// a rail and a lamp behind glass, the lantern hangs in an iron cage over a basket of flowers, and the boxes are a crate of fish and a lobster pot. The quay itself, its posts and stairs stay the page's own.
// It also gives the harbour's houses real windows: curtains and bars before the pane, which is the evening's light (Core/Quayside).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Quayworks
    {
        public static bool Has(string type) => type == "harbour3";
        // where they stand on the island: x, y, z, the turn
        public static readonly double[] LIGHTHOUSE = { 30.650, 1.270, 18.223, -1.05 }, LANTERN = { 30.955, 1.240, 17.873, -.35 }, CRATE = { 30.372, 1.284, 17.865, .06 }, POT = { 30.622, 1.284, 17.850, -.10 };
        public const double SMALL = .85;          // the lighthouse is drawn a little larger than it stands: its foot has to pass between two posts
        // the posts that boats are tied to: x, z of three of them, how high the rope lies, which way its loose end hangs
        public static readonly double[][] TIED = { new[] { 25.868, 16.846, 1.440, 0 }, new[] { 28.404, 17.598, 1.500, 1.9 }, new[] { 30.774, 18.409, 1.300, .15 } };

        static bool Page(Sculpt.Part q) => q.Mid(0) > 30.2 && q.Lo[1] > 1.22 && (q.Faces == 108 || q.Faces == 72 || q.Faces == 63 || q.Faces == 12 && q.Half(2) < .125 && q.Mid(2) > 17.8 && Math.Max(q.Half(0), q.Half(1)) < .4);
        public static bool Strip(BuildingMesh b, List<int> rest, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            if (!Has(b.Type)) return false; foreach (var q in Sculpt.Split(b.Pos, b.Col)) if (!Page(q)) rest.AddRange(q.At); var m = new Sculpt(pos, nor, col, tri); void Put(Action<Sculpt> draw, double[] at, double size = 1) => Ornaments.Put(m, draw, new[] { at[0], at[1], at[2] }, size, at[3]);
            Put(Herds.Quaylight, LIGHTHOUSE, SMALL); Put(Herds.Quaylamp, LANTERN); Put(Herds.Fishcrate, CRATE); Put(Herds.Lobsterpot, POT); for (int k = 0; k < TIED.Length; k++) { int n = k; Ornaments.Put(m, q => Herds.Moored(q, n), new[] { TIED[k][0], TIED[k][2], TIED[k][1] }, 1, TIED[k][3]); }
            return true;
        }
    }

    public static partial class Herds
    {
        const int QUAYGLASS = 0xffc05e, CAGEGLASS = 0xf8cf79, PORTHOLE = 0xffcf78;            // colours that Core/Quayside knows: a lantern's, a lantern's, a pane's
        static readonly double[] QUAYRED = { .560, .100, .050 }, LOBSTERY = { .700, .130, .050 };

        // how wide the small lighthouse is at the height y
        static double Shaft(double y) => .150 - .048 * Math.Min(1, Math.Max(0, (y - .060) / 1.240)) + .012 * Math.Pow(Math.Max(0, 1 - (y - .060) / .240), 2);
        internal static void Quaylight(Sculpt m)
        {
            Turn(m, new[,] { { .184, -.020 }, { .190, .003 }, { .190, .046 }, { .182, .058 }, { .140, .061 } }, 30, (k, w) => Lit(HEWNSTONES[((int)Math.Floor(w / (2 * Math.PI) * 10 + .01) * 3) % 4], k > 2 ? 1.06 : .94));
            // the shaft in five bands
            double[] edge = { .040, .370, .700, 1.010, 1.300 }; var rows = new double[(edge.Length - 1) * 4, 2]; for (int b = 0; b + 1 < edge.Length; b++) for (int k = 0; k < 4; k++) { double y = edge[b] + (edge[b + 1] - edge[b]) * k / 3; rows[b * 4 + k, 0] = Shaft(y); rows[b * 4 + k, 1] = y; } Turn(m, rows, 26, (k, w) => Lit(k / 4 % 2 == 0 ? SAILWHITE : QUAYRED, .93 + .05 * Math.Sin(w * 7 + k) + .06 * (k % 4) / 3));
            // the door: boards under a round arch, a step before it
            for (int k = 0; k < 5; k++) { double x = -.0400 + .0200 * k, high = .0880 + .0240 * Math.Sqrt(1 - Math.Pow(x / .056, 2)); Beam(m, C(x, .068 + high, .1520), C(.0096, high, .0070), CURTAINTEAL, 7050 + k, 1, .3); }
            foreach (double y in new[] { .1200, .2250 }) Beam(m, C(-.0080, y, .1600), C(.0380, .0060, .0020), WROUGHT, 7056, 1, .3); Orb(m, C(.0340, .1700, .1640), .0065, .0065, .0055, y => LEAFGOLD, 8, 6);
            var arch = new List<double[]> { C(-.0580, .062, .1500) }; for (int k = 0; k <= 10; k++) { double w = Math.PI * k / 10; arch.Add(C(-.0580 * Math.Cos(w), .2400 + .0560 * Math.Sin(w), .1520 - .0060 * Math.Sin(w))); } arch.Add(C(.0580, .062, .1500)); m.Stick(arch, Even(arch.Count, .0110), MARBLE, t => .98, 6); Beam(m, C(0, .0230, .2130), C(.0700, .0220, .0400), HEWNSTONES[2], 7060, 1, .10);
            // two round windows, one over the door and one to the sea
            foreach (var (y, turn) in new[] { (.5300, 0.0), (.8600, 2.5) }) Ornaments.Put(m, q =>
            {
                double z = Shaft(y) + .0030; Posed(q, C(0, y, z), C(0, 0, 1), C(0, 1, 0), p => { Turn(p, new[,] { { .0500, -.0140 }, { .0500, .0040 }, { .0450, .0110 }, { .0360, .0100 }, { .0340, .0020 } }, 16, (k, w) => Lit(DARKWOOD, k == 2 ? 1.7 : 1.3)); foreach (bool up in new[] { true, false }) Beam(p, C(0, .0040, 0), up ? C(.0038, .0032, .0360) : C(.0360, .0032, .0038), DARKWOOD, 7062, 1, .3); });
                var disc = new double[14][]; for (int k = 0; k < 14; k++) disc[k] = C(Math.Cos(2 * Math.PI * k / 14) * .0360, y + Math.Sin(2 * Math.PI * k / 14) * .0360, z + .0015); Inlay(q, C(0, 0, 1), Evening.Lin(PORTHOLE), 1, disc);
            }, C(0, 0, 0), 1, turn);
            Ornaments.Put(m, Lampfloor, C(0, .2000, 0), 1, 0);
        }
        // the balcony of the small lighthouse, on its brackets, and what is over it
        static void Lampfloor(Sculpt m)
        {
            for (int k = 0; k < 9; k++) { double w = 2 * Math.PI * k / 9; m.Stick(new[] { C(Math.Sin(w) * .100, 1.030, Math.Cos(w) * .100), C(Math.Sin(w) * .122, 1.076, Math.Cos(w) * .122), C(Math.Sin(w) * .164, 1.104, Math.Cos(w) * .164) }, Even(3, .0070), DARKWOOD, t => 1.3, 5); }
            Turn(m, new[,] { { .096, 1.100 }, { .176, 1.100 }, { .182, 1.106 }, { .182, 1.118 }, { .176, 1.124 }, { .070, 1.126 } }, 26, (k, w) => Lit(OAKEN, k == 0 || k == 1 ? .7 : 1.15 + .10 * Math.Sin(w * 13)));
            for (int k = 0; k < 14; k++) { double w = 2 * Math.PI * k / 14; m.Stick(new[] { C(Math.Sin(w) * .171, 1.118, Math.Cos(w) * .171), C(Math.Sin(w) * .171, 1.214, Math.Cos(w) * .171) }, Even(2, .0042), WROUGHT, t => 1.6, 5); } m.Stick(Ring(.171, .171, 1.216, 26), Even(27, .0062), WROUGHT, t => 1.9, 6); m.Stick(Ring(.171, .171, 1.166, 26), Even(27, .0030), WROUGHT, t => 1.6, 4);
            // the lamp behind its glass
            Turn(m, new[,] { { .080, 1.122 }, { .080, 1.168 }, { .087, 1.172 }, { .087, 1.180 }, { .060, 1.183 } }, 20, (k, w) => Lit(QUAYRED, k > 1 ? 1.1 : .95)); int o = m.Count; var glow = Evening.Lin(QUAYGLASS); for (int k = 0; k <= 16; k++) { double w = 2 * Math.PI * k / 16; foreach (double y in new[] { 1.180, 1.314 }) m.Corner(C(Math.Sin(w) * .070, y, Math.Cos(w) * .070), C(Math.Sin(w), 0, Math.Cos(w)), glow, 1); } for (int k = 0; k < 16; k++) { int a = o + k * 2; m.Face(a, a + 2, a + 3); m.Face(a, a + 3, a + 1); }
            for (int k = 0; k < 8; k++) { double w = 2 * Math.PI * (k + .5) / 8; m.Stick(new[] { C(Math.Sin(w) * .074, 1.180, Math.Cos(w) * .074), C(Math.Sin(w) * .074, 1.316, Math.Cos(w) * .074) }, Even(2, .0046), WROUGHT, t => 1.6, 5); } m.Stick(Ring(.074, .074, 1.247, 20), Even(21, .0034), WROUGHT, t => 1.6, 4);
            // its roof of copper, ribs, a ball and a point
            var green = Evening.Lin(PATINATED); double Hood(double t) => .108 * Math.Pow(1 - t, .82) + .010; Turn(m, new[,] { { .062, 1.312 }, { .108, 1.308 }, { .118, 1.312 }, { Hood(0), 1.322 }, { Hood(.25), 1.352 }, { Hood(.5), 1.382 }, { Hood(.75), 1.410 }, { Hood(1), 1.440 }, { 0, 1.442 } }, 24, (k, w) => k < 2 ? Lit(WROUGHT, 1.4) : Lit(green, .92 + .16 * Math.Pow(Math.Sin(w * 4), 4) + .02 * k));
            for (int k = 0; k < 8; k++) { double w = 2 * Math.PI * k / 8; var rib = new double[6][]; for (int i = 0; i < 6; i++) { double t = i / 5.0; rib[i] = C(Math.Sin(w) * (Hood(t) + .001), 1.322 + .118 * t, Math.Cos(w) * (Hood(t) + .001)); } m.Stick(rib, Even(6, .0042), green, t => 1.12, 4); } Orb(m, C(0, 1.4560, 0), .0190, .0190, .0190, y => LEAFGOLD, 12, 8); m.Stick(new[] { C(0, 1.4700, 0), C(0, 1.5500, 0) }, new[] { .0050, .0012 }, LEAFGOLD, t => 1, 5);
        }

        // the lantern on its post: a cage of iron with four panes, a hood, and a basket of flowers on an arm
        internal static void Quaylamp(Sculpt m)
        {
            Beam(m, C(0, .0150, 0), C(.0560, .0320, .0560), HEWNSTONES[1], 7101, 1, .10); Beam(m, C(0, .3700, 0), C(.0250, .3400, .0250), HARBOURWOOD, 7102, 2, .2); foreach (double y in new[] { .0900, .6700 }) Beam(m, C(0, y, 0), C(.0285, .0110, .0285), WROUGHT, 7103, 1, .2);
            foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) { m.Stick(new[] { C(x * .020, .690, z * .020), C(x * .046, .715, z * .046), C(x * .056, .748, z * .056) }, Even(3, .0050), WROUGHT, t => 1.6, 5); m.Stick(new[] { C(x * .052, .760, z * .052), C(x * .060, .905, z * .060) }, Even(2, .0056), WROUGHT, t => 1.7, 5); }
            Beam(m, C(0, .7540, 0), C(.0640, .0080, .0640), WROUGHT, 7104, 1, .2); var glow = Evening.Lin(CAGEGLASS); for (int k = 0; k < 4; k++) { double w = k * Math.PI / 2, s = Math.Sin(w), c = Math.Cos(w); double[] P(double u, double y, double n) => C(s * n + c * u, y, c * n - s * u); Inlay(m, C(s, 0, c), glow, 1, P(-.0480, .762, .0480), P(.0480, .762, .0480), P(.0550, .905, .0550), P(-.0550, .905, .0550)); m.Stick(new[] { P(-.0520, .834, .0545), P(.0520, .834, .0545) }, Even(2, .0030), WROUGHT, t => 1.6, 4); m.Stick(new[] { P(0, .762, .0500), P(0, .905, .0570) }, Even(2, .0030), WROUGHT, t => 1.6, 4); }
            Posed(m, C(0, .9000, 0), C(0, 1, 0), Sculpt.Unit(C(1, 0, 1)), q => Turn(q, new[,] { { 0, .0040 }, { .1080, .0000 }, { .1160, .0080 }, { .0780, .0360 }, { .0420, .0580 }, { .0300, .0640 }, { .0300, .0780 }, { .0380, .0820 }, { .0060, .0980 }, { 0, .0990 } }, 4, (k, w) => Lit(WROUGHT, k < 2 ? 1 : 2.1))); Orb(m, C(0, 1.0040, 0), .0110, .0120, .0110, y => LEAFGOLD, 8, 6);
            m.Stick(new[] { C(0, .560, .020), C(0, .625, .050), C(0, .640, .095), C(0, .620, .125), C(0, .600, .118) }, Even(5, .0052), WROUGHT, t => 1.6, 5); m.Stick(new[] { C(0, .470, .020), C(0, .540, .060), C(0, .632, .078) }, Even(3, .0040), WROUGHT, t => 1.6, 5); var at = C(0, .4800, .1200);
            for (int k = 0; k < 3; k++) { double w = 2.094 * k + .5; m.Stick(new[] { C(at[0], .606, at[2]), C(at[0] + Math.Sin(w) * .044, .486, at[2] + Math.Cos(w) * .044) }, Even(2, .0016), WROUGHT, t => 1.6, 3); } Ornaments.Put(m, q => Turn(q, new[,] { { 0, -.0420 }, { .0240, -.0400 }, { .0400, -.0220 }, { .0470, 0 }, { .0500, .0040 }, { .0440, .0060 }, { 0, .0040 } }, 14, (k, w) => Lit(WITHY, k == 4 ? 1.25 : .9 + .2 * Math.Abs(Math.Sin(w * 7 + k)))), at, 1, 0);
            Crowns.Clump(m, C(at[0], at[1] + .0200, at[2]), C(.0600, .0360, .0560), IVYGREEN, 7110); for (int k = 0; k < 7; k++) { double w = 2 * Math.PI * k / 7, r = k == 6 ? 0 : .0400; var d = Sculpt.Unit(C(Math.Sin(w) * r * 20, .8, Math.Cos(w) * r * 20)); Shrubs.Bloom(m, C(at[0] + Math.Sin(w) * r * 1.2, at[1] + .044 + (k == 6 ? .016 : 0), at[2] + Math.Cos(w) * r * 1.2), d, .0250, 5, k % 3 == 0 ? CORALINK : k % 3 == 1 ? ROSECREAM : ROSEPINK, LEAFGOLD, .5, w); }
        }

        // a fish as it lies in a crate: along x, on its side
        static void Herring(Sculpt m, int seed)
        {
            double[] back = C(.120, .230, .290), belly = C(.640, .700, .720); const int N = 9; var at = new double[N][]; var r = new double[N]; for (int k = 0; k < N; k++) { double t = k / (N - 1.0); at[k] = C(-.0560 + .1050 * t, 0, .0060 * Math.Sin(t * 3 + seed)); r[k] = .0175 * Math.Pow(Math.Sin(Math.PI * Math.Min(1, .10 + t * .84)), .7); }
            int from = m.Count; m.Stick(at, r, belly, t => 1, 9); for (int k = from; k < m.Count; k++) { m.Pos[k * 3 + 1] *= .62; double z = m.Pos[k * 3 + 2]; if (z > .0045) for (int i = 0; i < 3; i++) m.Col[k * 3 + i] = back[i]; } foreach (int s in new[] { -1, 1 }) Plate(m, 4, 3, (u, v) => C(.0460 + .0260 * u, .0010 * s, (.0030 + .0150 * u) * (2 * v - 1) + s * .0060 * u), (u, v) => .0012, (u, v, up) => back); Orb(m, C(-.0440, .0085, .0030), .0036, .0024, .0036, y => C(.02, .02, .02), 6, 4);
        }
        internal static void Fishcrate(Sculpt m)
        {
            foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) Beam(m, C(.1080 * x, .0720, .0900 * z), C(.0090, .0720, .0090), HONEYWOOD, 7201 + x + z * 2, 1, .3); for (int k = 0; k < 4; k++) Beam(m, C(0, .0100, -.0660 + .0440 * k), C(.1120, .0060, .0190), HONEYWOOD, 7205 + k, 2, .3);
            for (int row = 0; row < 3; row++) { double y = .0320 + .0440 * row; foreach (int s in new[] { -1, 1 }) { Beam(m, C(0, y, .1030 * s), C(.1230, .0170, .0048), HONEYWOOD, 7211 + row * 4 + s, 2, .3); Beam(m, C(.1215 * s, y, 0), C(.0048, .0170, .0985), HONEYWOOD, 7231 + row * 4 + s, 2, .3); } }
            // ice, and the catch on it
            Plate(m, 9, 8, (s, t) => C(-.1150 + .2300 * s, .0860 + .0070 * Sculpt.Dice((int)Math.Round(s * 9), 7250 + (int)Math.Round(t * 8)), -.0970 + .1940 * t), (s, t) => .0040, (s, t, up) => Lit(C(.620, .760, .800), .92 + .16 * Sculpt.Dice((int)Math.Round(s * 9) + 11, 7251 + (int)Math.Round(t * 8))));
            for (int k = 0; k < 8; k++) { int n = k; Ornaments.Put(m, q => Herring(q, n), C((k % 2 == 0 ? -.0480 : .0480) + .006 * Math.Sin(k * 5), .1060 + .0060 * (k / 2 % 2), -.0660 + .0440 * (k / 2)), 1, (k % 2 == 0 ? .12 : Math.PI - .10) + .16 * Math.Sin(k * 3)); }
        }

        // a pot for lobsters: boards, hoops, laths, a net at either end, and somebody in it who looks out
        internal static void Lobsterpot(Sculpt m)
        {
            foreach (int s in new[] { -1, 1 }) Beam(m, C(0, .0080, .0600 * s), C(.1160, .0070, .0110), OAKEN, 7301 + s, 2, .3); for (int k = 0; k < 7; k++) Beam(m, C(-.1020 + .0340 * k, .0195, 0), C(.0100, .0040, .0880), NETWOOD, 7303 + k, 1, .3); double[] Arc(double x, double w, double r) => C(x, .0230 + Math.Sin(w) * r * 1.42, Math.Cos(w) * r);
            foreach (double x in new[] { -.1050, 0, .1050 }) { var hoop = new double[11][]; for (int k = 0; k <= 10; k++) hoop[k] = Arc(x, Math.PI * k / 10, .0820); m.Stick(hoop, Even(11, .0062), OAKEN, t => 1.05, 6); } for (int k = 0; k <= 8; k++) { var p = Arc(0, Math.PI * (k + .15) / 8.3, .0895); m.Stick(new[] { C(-.1180, p[1], p[2]), C(0, p[1] + .0015, p[2]), C(.1180, p[1], p[2]) }, Even(3, .0052), NETWOOD, t => 1.1 - .1 * Math.Sin(t * 9 + k), 5); }
            foreach (int s in new[] { -1, 1 }) { for (int k = 0; k < 6; k++) { double z = -.0650 + .0260 * k, top = .0230 + 1.42 * Math.Sqrt(Math.Max(0, .0820 * .0820 - z * z)); foreach (int lean in new[] { -1, 1 }) { double z1 = Math.Max(-.0700, Math.Min(.0700, z + lean * .030)), top1 = .0230 + 1.42 * Math.Sqrt(Math.Max(0, .0820 * .0820 - z1 * z1)); m.Stick(new[] { C(.1060 * s, .0230, z), C(.1000 * s, (.0230 + top1) / 2, (z + z1) / 2), C(.1060 * s, top1, z1) }, Even(3, .0014), HEMPEN, t => 1, 3); } } Posed(m, C(.1040 * s, .0720, 0), C(s, 0, 0), C(0, 1, 0), q => Turn(q, new[,] { { .0270, 0 }, { .0320, .0040 }, { .0270, .0080 }, { .0230, .0040 }, { .0270, 0 } }, 12, (k, w) => HEMPEN)); }
            // the lobster: a tail in rings, two claws and feelers
            Ornaments.Put(m, q => { Orb(q, C(0, .0300, .0100), .0200, .0165, .0340, y => Lit(LOBSTERY, .95 + .25 * y), 12, 8); for (int k = 0; k < 4; k++) Orb(q, C(0, .0270 - .0030 * k, -.0260 - .0130 * k), .0165 - .0020 * k, .0120 - .0014 * k, .0100, y => Lit(LOBSTERY, .85 + .3 * y + .1 * (k % 2)), 9, 6); foreach (int s in new[] { -1, 1 }) { q.Stick(new[] { C(.0130 * s, .0270, .0320), C(.0260 * s, .0280, .0480), C(.0230 * s, .0290, .0600) }, Even(3, .0048), LOBSTERY, t => 1, 5); Orb(q, C(.0210 * s, .0300, .0740), .0105, .0085, .0180, y => Lit(LOBSTERY, 1 + .2 * y), 9, 6); q.Stick(new[] { C(.0050 * s, .0400, .0400), C(.0130 * s, .0640, .0560), C(.0300 * s, .0820, .0400) }, Even(3, .0011), LOBSTERY, t => 1.2, 3); Orb(q, C(.0070 * s, .0430, .0400), .0034, .0034, .0034, y => C(.02, .02, .02), 6, 4); } }, C(-.0150, 0, 0), 1, 1.25);
            // a rope with two floats of cork over the laths
            m.Stick(new[] { C(-.0900, .1500, .0200), C(-.0650, .1520, .0500), C(-.0450, .1080, .0980), C(-.0250, .0500, .1080), C(-.0050, .0090, .1140), C(.0500, .0070, .1230) }, Even(6, .0044), HEMPEN, t => .95 + .1 * Math.Sin(t * 60), 5); foreach (double x in new[] { .0600, .0920 }) Orb(m, C(x, .0170, .1230 + (x - .06) * .3), .0165, .0165, .0190, y => x > .07 ? CORALINK : SAILWHITE, 10, 7);
        }

        // a rope laid round a post, its loose end on the boards; which: one hangs down in a loop, one lies in rings
        internal static void Moored(Sculpt m, int which)
        {
            const double R = .0640; var rope = new List<double[]>(); for (int k = 0; k <= 48; k++) { double w = 2 * Math.PI * k / 16, t = k / 48.0; rope.Add(C(Math.Sin(w) * R, .0240 - .0480 * t, Math.Cos(w) * R)); }
            if (which == 1) for (int k = 1; k <= 6; k++) { double t = k / 6.0; rope.Add(C(.0600 * t + .0300 * Math.Sin(t * 3), -.0240 - .0900 * t * t, R + .0220 * Math.Sin(t * Math.PI) + .010 * t)); } else for (int k = 1; k <= 5; k++) { double t = k / 5.0; rope.Add(C(.0400 * t, -.0240 - .1000 * t, R + .0100 + .0150 * Math.Sin(t * Math.PI))); }
            m.Stick(rope, Even(rope.Count, .0088), HEMPEN, t => .90 + .14 * Math.Sin(t * 150), 6);
        }
    }
}
