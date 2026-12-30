// Step U782: the small boats, which the page puts together from a few boxes: the one of the catalogue (it also stands for voyages and expeditions in the menus), the three of the boat station, the two
// of the rowing race and the sailing boat with its sail; and their oars. A hull of lapped planks with a stem and a flat stern, ribs, a floor of boards, benches and a rail; each as large as before, in
// its old colours, its bow toward +z. The oars lie along x, the water's end at +x.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Skiffs
    {
        static double[] C(params double[] c) => c;
        static readonly double[] OAK = { .34, .175, .070 }, PALE = { .56, .345, .150 }, DARK = { .15, .075, .030 }, IRON = { .06, .07, .08 }, CREAM = { .90, .85, .74 }, CLOTH = { .95, .93, .86 }, RED = { .60, .06, .045 }, NAVY = { .035, .13, .38 }, SKIN = { .87, .58, .35 };
        static readonly HashSet<string> TYPES = new HashSet<string> { "dec_33", "rw_hull0", "rw_hull1", "rw_hull2", "rw_oar", "rgt_boat", "rgt_stripe", "rgt_oar", "sb_hull", "sb_sail" };
        public static bool Is(string type) => TYPES.Contains(type);

        // the lines of a hull. t: from the stern (0) to the bow (1), s: from the keel (0) to the rail (1)
        sealed class Form
        {
            public double Stern, Bow, Half, Low, High, Rise, Flat = .72;       // Flat: how broad the stern is, of the whole
            public double Long => Bow - Stern;
            public double W(double t) => Half * (t < .45 ? Flat + (1 - Flat) * Math.Sin(Math.PI / 2 * t / .45) : Math.Pow(Math.Max(0, 1 - Math.Pow((t - .45) / .55, 2.3)), .82)) + .004;
            public double Sheer(double t) => High + (t > .35 ? Rise * Math.Pow((t - .35) / .65, 2) : Rise * .35 * Math.Pow((.35 - t) / .35, 2));
            public double Keel(double t) => Low + (Sheer(1) * .55 - Low) * Math.Pow(Math.Max(0, (t - .70) / .30), 2.3);
            public double Z(double t, double s) => Stern + Long * t + .07 * Long * s * Math.Pow(t, 6) - .05 * Long * s * Math.Pow(1 - t, 8);
            public double[] Skin(double t, double s, double side, double less = 0) => C(side * Math.Max(.001, W(t) * Math.Pow(1 - Math.Pow(1 - s, 2.2), .72) - less), Keel(t) + (Sheer(t) - Keel(t)) * Math.Pow(s, 1.25), Z(t, s));
            // how far up the skin a height is
            public double At(double t, double y) => Math.Pow(Math.Max(0, Math.Min(1, (y - Keel(t)) / (Sheer(t) - Keel(t)))), .8);
        }

        public static bool Strip(string type, IReadOnlyList<float> p, IReadOnlyList<float> c, List<int> rest, List<double> pos, List<double> nor, List<double> col, List<int> tri) => Shape(type, pos, nor, col, tri);

        // false: no such boat
        public static bool Shape(string type, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            if (!TYPES.Contains(type)) return false; var m = new Sculpt(pos, nor, col, tri);
            switch (type)
            {
                case "dec_33": Drawn(m); break;
                case "rw_hull0": Hired(m, C(.075, .25, .11), CREAM); break;
                case "rw_hull1": Hired(m, C(.05, .15, .30), CREAM); break;
                case "rw_hull2": Hired(m, C(.50, .06, .05), C(.89, .79, .58)); break;
                case "rw_oar": Oar(m, -.135, .49, .34, .0105, .032, PALE, CREAM); break;
                case "rgt_boat": Racer(m); break;
                case "rgt_stripe": Planks(m, RACE, .70, .90, 1, .0035, k => C(1, 1, 1)); break;     // the view gives it the colour of its rower
                case "rgt_oar": Oar(m, -.11, .43, .30, .0085, .028, PALE, C(.80, .78, .70)); break;
                case "sb_hull": Sailer(m); break;
                case "sb_sail": Sail(m); break;
            }
            return true;
        }

        // ---- the boats
        static readonly Form BOAT = new Form { Stern = -.35, Bow = .425, Half = .165, Low = .012, High = .175, Rise = .060 }, HIRED = new Form { Stern = -.345, Bow = .350, Half = .152, Low = -.012, High = .152, Rise = .040 },
            RACE = new Form { Stern = -.30, Bow = .50, Half = .122, Low = -.006, High = .078, Rise = .034, Flat = .46 }, SAILER = new Form { Stern = -.30, Bow = .355, Half = .112, Low = -.006, High = .106, Rise = .036, Flat = .78 };

        // the one of the catalogue: brown, its uppermost plank blue; both oars lie on the benches
        static void Drawn(Sculpt m)
        {
            double[] blue = { .08, .24, .56 }; Planks(m, BOAT, 0, 1, 6, .006, k => k == 5 ? blue : k == 4 ? CREAM : OAK); Inside(m, BOAT, .055, 5); Rail(m, BOAT, blue, .0115); Stern(m, BOAT, OAK); Bench(m, BOAT, -.255, .142, .085); Bench(m, BOAT, -.115, .142, .075); Bench(m, BOAT, .155, .142, .070);
            foreach (int s in new[] { -1, 1 }) { Lock(m, BOAT, .42, s); Ornaments.Put(m, o => Oar(o, -.26, .33, .19, .010, .031, PALE, blue), C(s * .062, .160, .03), 1, s * .04 + Math.PI / 2); }
            var bow = BOAT.Skin(1, 1, 0); m.Stick(new[] { C(0, bow[1] - .005, bow[2] - .045), C(0, bow[1] - .075, bow[2] - .070), C(.02, .066, bow[2] - .12) }, new[] { .0055, .0055, .0055 }, PALE, t => 1.1, 5); Coil(m, C(.0, .064, bow[2] - .185), .040, .0065, PALE);
        }

        static void Hired(Sculpt m, double[] paint, double[] rim)
        {
            Planks(m, HIRED, 0, 1, 5, .005, k => k == 4 ? rim : paint); Inside(m, HIRED, .050, 5); Rail(m, HIRED, Dim(paint, 1.25), .010); Stern(m, HIRED, paint);
            Bench(m, HIRED, -.02, .1655, .062); Bench(m, HIRED, .195, .150, .055); Bench(m, HIRED, -.245, .150, .070); foreach (int s in new[] { -1, 1 }) Lock(m, HIRED, (-.12 - HIRED.Stern) / HIRED.Long, s);
        }

        // step U992: a hired boat that lies keel up on its trestles for a new coat of paint: half of it is done; a rib of wood along the keel
        internal static void Upturned(Sculpt m)
        {
            double[] fresh = C(.085, .33, .15), old = C(.165, .29, .185); Planks(m, HIRED, 0, 1, 5, .005, k => k == 4 ? CREAM : k > 1 ? fresh : old); Rail(m, HIRED, CREAM, .010); Stern(m, HIRED, fresh);
            var keel = new List<double[]>(); for (int k = 0; k <= 12; k++) { double t = .02 + .96 * k / 12; keel.Add(C(0, HIRED.Keel(t) - .006, HIRED.Z(t, 0))); } var wide = new double[13]; for (int k = 0; k < 13; k++) wide[k] = .0095; m.Stick(keel, wide, PALE, t => 1, 6);
        }

        // step U993: the ship on the shipyard's slip, half built: keel, stem and ribs stand, the planks have come so far, the lower ones farther; a deck behind, beams where the next boards go
        public static readonly double[] SHIP_ENDS = { .93, .885, .90, .80, .76, .64, .60, .45, .40, .30 };       // how far each strake has come, from the lowest
        static readonly Form SHIP = new Form { Stern = -.150, Bow = 1.560, Half = .400, Low = .262, High = .660, Rise = .150, Flat = .74 };
        internal static void OnTheSlip(Sculpt m)
        {
            int n = SHIP_ENDS.Length; double[] fresh = C(.62, .400, .185); foreach (int side in new[] { -1, 1 }) for (int k = 0; k < n; k++)
            {
                double a = k / (double)n, b = (k + 1.0) / n, end = SHIP_ENDS[side < 0 ? k : Math.Max(0, k - (k & 1))], tone = .84 + .28 * Sculpt.Dice(k, 10401 + side); var c = Mixed(OAK, fresh, .25 + .55 * Sculpt.Dice(k, 10403 + side)); foreach (int way in new[] { 1, -1 })
                    Patch(m, 12, 2, (u, v) => { v = Seam(v); var p = SHIP.Skin(u * end, a + (b - a) * v, side); double o = way > 0 ? .0095 * (1 - v) + .0045 : -.0045; p[0] += side * o; p[1] -= way > 0 ? o * .4 : 0; return p; }, C(side * way, -.15 * way, .05), (u, v) => c, (u, v) => way < 0 ? tone * .72 : tone * (v < .1 ? .46 : 1.02));
                // the end of a plank
                double[] p0 = SHIP.Skin(end, a, side), p1 = SHIP.Skin(end, b, side); m.Stick(new[] { p0, SHIP.Skin(end, (a + b) / 2, side), p1 }, new[] { .0070, .0080, .0070 }, PALE, t => 1.35, 4);
            }
            for (int k = 0; k < 14; k++) foreach (int side in new[] { -1, 1 }) { double t = .035 + .905 * k / 13; var rib = new double[8][]; var wide = new double[8]; for (int i = 0; i < 8; i++) { double s = .02 + 1.03 * i / 7; rib[i] = SHIP.Skin(t, Math.Min(1, s), side, .016); if (s > 1) rib[i][1] += .035; wide[i] = .0165 - .004 * i / 7; } m.Stick(rib, wide, PALE, x => .92 + .20 * x, 5); }
            // the keel, the stem that goes up from it, the board behind
            var line = new double[13][]; var thick = new double[13]; for (int k = 0; k < 13; k++) { double t = k / 12.0; line[k] = C(0, SHIP.Keel(t) - .014, SHIP.Z(t, 0)); thick[k] = .0300; } m.Stick(line, thick, OAK, t => 1.1, 6); m.Stick(new[] { C(0, SHIP.Keel(1) - .020, SHIP.Z(1, 0) - .02), SHIP.Skin(1, .35, 0), SHIP.Skin(1, .7, 0), Up(SHIP.Skin(1, 1, 0), .075) }, new[] { .0300, .0300, .0280, .0240 }, OAK, t => 1.25, 6);
            Stern(m, SHIP, OAK); Deck(m, SHIP, 0, .285, .055, 9, fresh); for (int k = 0; k < 5; k++) { double t = .36 + .125 * k; var l = SHIP.Skin(t, .86, -1, .020); var r = SHIP.Skin(t, .86, 1, .020); m.Stick(new[] { l, C(0, l[1] + .012, l[2]), r }, new[] { .0130, .0145, .0130 }, PALE, x => 1.05, 5); }
            // two long laths that hold the ribs together until the planks come
            foreach (int side in new[] { -1, 1 }) { var lath = new double[8][]; var w = new double[8]; for (int k = 0; k < 8; k++) { double t = .28 + .70 * k / 7; lath[k] = SHIP.Skin(t, .80, side, -.012); w[k] = .0085; } m.Stick(lath, w, fresh, t => 1.1, 4); }
            // props from the ground, with a wedge under each
            foreach (int side in new[] { -1, 1 }) foreach (double t in new[] { .16, .46, .72 }) { var top = SHIP.Skin(t, .62, side, -.012); var foot = C(top[0] + side * (.250 + .04 * Sculpt.Dice(t, 7)), .068, top[2] + .02); m.Stick(new[] { foot, top }, new[] { .0195, .0155 }, OAK, x => 1.0 + .15 * x, 6); Slab(m, C(foot[0] - .045, .060, foot[2] - .030), C(foot[0] + .045, .082, foot[2] + .030), PALE); }
        }
        static double[] Mixed(double[] a, double[] b, double t) => C(a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, a[2] + (b[2] - a[2]) * t);

        // long and low, covered fore and aft
        static void Racer(Sculpt m)
        {
            Planks(m, RACE, 0, 1, 4, .003, k => Dim(OAK, k == 3 ? 1.25 : 1)); Inside(m, RACE, .022, 3); Rail(m, RACE, DARK, .0065); Stern(m, RACE, OAK); Deck(m, RACE, 0, .16, .004, 4, OAK); Deck(m, RACE, .60, 1, .012, 4, OAK);
            Slab(m, C(-.115, .0665, BoatRace.BENCH - .045), C(.115, .0795, BoatRace.BENCH + .045), PALE); foreach (int s in new[] { -1, 1 }) { var o = C(s * .150, .087, .04); m.Stick(new[] { C(s * .108, .078, .000), o }, new[] { .0045, .004 }, IRON, t => 1.3, 4); m.Stick(new[] { C(s * .108, .078, .085), o }, new[] { .0045, .004 }, IRON, t => 1.3, 4); Ornaments.Egg(m, C(o[0], o[1] + .005, o[2]), C(.010, .010, .012), IRON, 6, 4); }
        }

        static void Sailer(Sculpt m)
        {
            Planks(m, SAILER, 0, 1, 5, .004, k => k == 3 ? NAVY : CREAM); Rail(m, SAILER, PALE, .0085); Stern(m, SAILER, CREAM); Deck(m, SAILER, 0, 1, .006, 7, PALE); double[] foot = { 0, .10, .10 }, top = { 0, .985, .10 };
            m.Stick(new[] { foot, C(0, .5, .10), top }, new[] { .0125, .011, .006 }, OAK, t => 1 + .3 * t, 7); Fittings.Drum(m, C(0, .100, .10), C(0, 1, 0), .022, .021, .018, OAK, 10);
            Rope(m, C(0, .885, .104), Up(SAILER.Skin(1, 1, 0), -.008)); foreach (int s in new[] { -1, 1 }) Rope(m, C(0, .885, .096), SAILER.Skin(.52, 1, s));
            Trinkets.Sheet(m, 5, 2, (u, v) => C(.012 + .075 * u, .972 - .034 * v * (1 - .75 * u) - .017 * .75 * u - .012 * u, .10 + .010 * Math.Sin(u * 6.5) * u), (u, v) => Dim(RED, .95 + .2 * Math.Cos(u * 6.5)));
            // the small sail before the mast
            double[] head = { 0, .845, .112 }, tack = { 0, .165, .345 }, clew = { .030, .185, .128 };
            Trinkets.Sheet(m, 4, 6, (u, v) => { double q = .030 * Math.Sin(Math.PI * u) * Math.Sin(Math.PI * Math.Pow(v, .8)), a = 1 - v, b = v * (1 - u), c = v * u; return C(head[0] * a + tack[0] * b + clew[0] * c + q, head[1] * a + tack[1] * b + clew[1] * c, head[2] * a + tack[2] * b + clew[2] * c); }, (u, v) => Dim(CLOTH, .93 + .07 * ((int)(v * 6 + .5) & 1)));
            // whoever steers, and the tiller
            Fittings.Drum(m, C(0, -.01, -.322), C(0, 1, 0), .15, .010, .010, OAK, 6); m.Stick(new[] { C(0, .146, -.322), C(.006, .156, -.27), C(.012, .150, -.238) }, new[] { .0065, .006, .005 }, PALE, t => 1.1, 5);
            Herds.Helmsman(m, C(0, .058, -.185), .56);
        }

        // the large sail behind the mast on its boom: cut full, sewn of cloths, with two blue ones
        static void Sail(Sculpt m)
        {
            Trinkets.Sheet(m, 6, 12, (u, v) => { double chord = .385 * Math.Pow(1 - v, .82) + .012; return C(.040 * Math.Sin(Math.PI * Math.Pow(u, .75)) * (1 - .55 * v) * Math.Min(1, .25 + 3 * v), .352 + .585 * v + .020 * u * (1 - v), -.006 - u * chord); },
                (u, v) => Dim(v > .56 && v < .72 ? NAVY : CLOTH, .90 + .10 * ((int)(v * 12 + .5) & 1)));
            m.Stick(new[] { C(0, .345, .012), C(0, .340, -.20), C(0, .345, -.415) }, new[] { .0095, .0105, .0075 }, OAK, t => 1.1, 6);
        }

        // an oar along x: a grip, a leather collar where it lies in its lock (x = 0), a blade a little hollow, its end painted
        internal static void Oar(Sculpt m, double from, double to, double blade, double r, double wide, double[] wood, double[] paint)
        {
            double Along(double x) => (x - from) / (to - from); m.Stick(new[] { C(from + .045, 0, 0), C(from + .10, 0, 0), C(blade - .02, 0, 0), C(blade + (to - blade) * .7, .001, 0) }, new[] { r * .9, r, r * .95, r * .45 }, wood, t => .95 + .1 * t, 6);
            Ornaments.Bar(m, C(from, 0, 0), C(from + .055, 0, 0), r * .72, DARK, 6); if (from < -.05 && Along(0) < .5) Ornaments.Bar(m, C(-.024, 0, 0), C(.024, 0, 0), r * 1.35, DARK, 7);
            Trinkets.Sheet(m, 6, 2, (u, v) => { double w = (v * 2 - 1) * wide * (u < .6 ? .30 + .70 * Math.Sin(Math.PI / 2 * u / .6) : Math.Pow(Math.Max(.02, 1 - Math.Pow((u - .6) / .40, 4)), .5)); return C(blade + (to - blade) * u, -.003 + 6 * w * w * .9, w); }, (u, v) => Dim(u > .62 ? paint : wood, Math.Abs(v - .5) < .1 ? .95 : 1.1));
        }

        // ---- the parts
        // the planks from s0 to s1 on both sides, each lower edge standing out over the one below
        static double Seam(double v) => v < .5 ? v * .36 : .18 + (v - .5) * 1.64;       // step U1145: the shade of the strake above is a line, not half a board
        static void Planks(Sculpt m, Form f, double s0, double s1, int n, double lap, Func<int, double[]> paint)
        {
            const int L = 12; foreach (int side in new[] { -1, 1 }) for (int k = 0; k < n; k++)
            {
                double a = s0 + (s1 - s0) * k / n, b = s0 + (s1 - s0) * (k + 1) / n; var c = paint(k); double tone = n == 1 ? 1 : .93 + .14 * Sculpt.Dice(k, 3);
                Patch(m, L, 2, (u, v) => { v = Seam(v); var p = f.Skin(u, a + (b - a) * v, side); double o = lap * (1 - v); p[0] += side * o; p[1] -= o * .4; return p; }, C(side, -.15, .05), (u, v) => c, (u, v) => tone * (v < .1 && n > 1 ? .52 : 1.02));
            }
            if (n > 1) { var line = new double[9][]; var thick = new double[9]; for (int k = 0; k < 9; k++) { double t = k / 8.0; line[k] = C(0, f.Keel(t) - .002, f.Z(t, 0)); thick[k] = .0085; } m.Stick(line, thick, DARK, t => 1.3, 5); m.Stick(new[] { C(0, f.Keel(1) - .004, f.Z(1, 0)), f.Skin(1, .5, 0), Up(f.Skin(1, 1, 0), .022) }, new[] { .009, .0095, .0085 }, DARK, t => 1.5, 5); }
        }

        // the wood of the inside, the ribs and the floor at that height
        static void Inside(Sculpt m, Form f, double floor, int ribs)
        {
            const double THICK = .011; foreach (int side in new[] { -1, 1 })
            {
                Patch(m, 12, 2, (u, v) => { double s = f.At(u, floor); return f.Skin(u, s + (1 - s) * v, side, THICK); }, C(-side, .2, 0), (u, v) => PALE, (u, v) => .62 + .28 * v);
                for (int k = 0; k < ribs; k++) { double t = .12 + .70 * k / (ribs - 1.0), s0 = f.At(t, floor); var line = new double[4][]; for (int i = 0; i < 4; i++) line[i] = f.Skin(t, s0 + (1 - s0) * i / 3.0, side, THICK + .003); m.Stick(line, C(.0065, .0065, .006, .006), OAK, x => .9 + .2 * x, 4); }
            }
            const int BOARDS = 5; for (int k = 0; k < BOARDS; k++) { int board = k; double tone = .74 + .20 * Sculpt.Dice(k, 17); Patch(m, 10, 1, (u, v) => { double t = .01 + .92 * u, x = f.Skin(t, f.At(t, floor), 1, THICK)[0] * (-1 + 2 * (board + v) / BOARDS); return C(x, Math.Max(floor, f.Keel(t) + .004), f.Z(t, 0)); }, C(0, 1, 0), (u, v) => PALE, (u, v) => tone * (v < .5 ? .84 : 1.02)); }
        }

        static void Rail(Sculpt m, Form f, double[] c, double r)
        {
            foreach (int side in new[] { -1, 1 }) { const int N = 13; var line = new double[N][]; var thick = new double[N]; for (int k = 0; k < N; k++) { line[k] = Up(f.Skin(k / (N - 1.0), 1, side, r * .3), .002); thick[k] = r; } m.Stick(line, thick, c, t => 1 + .06 * t, 6); }
        }

        // the flat board behind, seen from both sides, and its upper edge
        static void Stern(Sculpt m, Form f, double[] c)
        {
            const double OVER = .0085; foreach (int face in new[] { -1, 1 }) Patch(m, 2, 5, (v, u) => { var p = f.Skin(0, u, 1); return C((p[0] + OVER) * (v * 2 - 1), p[1], p[2] + (face > 0 ? .012 : -.004)); }, C(0, 0, face), (v, u) => c, (v, u) => face > 0 ? .75 : .86 + .16 * u, true);
            foreach (int side in new[] { -1, 1 }) Patch(m, 5, 1, (u, v) => { var p = f.Skin(0, u, 1); return C((p[0] + OVER) * side, p[1], p[2] - .004 + .016 * v); }, C(side, -.2, 0), (u, v) => c, (u, v) => .95);      // step U1145: over the ends of the strakes; one saw the water between them
            double[] Tip(int side) { var p = f.Skin(0, 1, side); return C(p[0] + side * OVER, p[1] + .002, p[2] + .003); } Ornaments.Bar(m, Tip(-1), Tip(1), .010, Dim(c, 1.15), 6);
        }

        // boards from t0 to t1 from rail to rail, so far under it
        static void Deck(Sculpt m, Form f, double t0, double t1, double under, int boards, double[] c)
        {
            for (int k = 0; k < boards; k++) { int board = k; double tone = .90 + .20 * Sculpt.Dice(k, 29); Patch(m, 8, 1, (u, v) => { double t = t0 + (t1 - t0) * u, x = -1 + 2 * (board + v) / boards; return C(x * (f.W(t) - .002), f.Sheer(t) - under + .010 * (1 - x * x), f.Z(t, 1)); }, C(0, 1, 0), (u, v) => c, (u, v) => tone * (v < .5 ? .84 : 1.04)); }
            foreach (double t in new[] { t0, t1 }) if (t > .02 && t < .98) { double s = t == t0 ? -1 : 1; Patch(m, 4, 1, (u, v) => { double x = -1 + 2 * u; return C(x * (f.W(t) - .004), f.Sheer(t) - under + .010 * (1 - x * x) - .040 * v, f.Z(t, 1)); }, C(0, 0, s), (u, v) => c, (u, v) => .7); }
        }

        // a bench from side to side: its middle at z, its top at y
        static void Bench(Sculpt m, Form f, double z, double y, double deep) { double t = Math.Max(.02, (z - f.Stern) / f.Long), x = f.Skin(t, Math.Min(1, f.At(t, y)), 1)[0] - .006; Slab(m, C(-x, y - .014, z - deep / 2), C(x, y, z + deep / 2), PALE); }
        static void Lock(Sculpt m, Form f, double t, int side) { var p = f.Skin(t, 1, side); foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C(p[0], p[1], p[2] + e * .004), C(p[0], p[1] + .016, p[2] + e * .012), C(p[0], p[1] + .034, p[2] + e * .012) }, new[] { .0045, .004, .0035 }, IRON, x => 1.4, 4); }
        static void Rope(Sculpt m, double[] a, double[] b) => m.Stick(new[] { a, b }, new[] { .0022, .0022 }, DARK, t => 1.4, 3);
        internal static void Coil(Sculpt m, double[] at, double r, double thick, double[] c) { const int N = 26; var line = new double[N][]; var wide = new double[N]; for (int k = 0; k < N; k++) { double q = k / (N - 1.0), w = q * 2.6 * 2 * Math.PI; line[k] = C(at[0] + Math.Cos(w) * r * (1 - .45 * q), at[1] + thick * (.8 + 1.5 * q), at[2] + Math.Sin(w) * r * (1 - .45 * q)); wide[k] = thick; } m.Stick(line, wide, c, t => .95 + .2 * t, 5); }

        static double[] Up(double[] p, double y) => C(p[0], p[1] + y, p[2]);
        static double[] Dim(double[] c, double k) => C(c[0] * k, c[1] * k, c[2] * k);

        // a board with six flat sides
        static void Slab(Sculpt m, double[] lo, double[] hi, double[] c)
        {
            int first = m.Count; for (int i = 0; i < 3; i++) for (int s = 0; s < 2; s++)
            {
                var g = new double[3]; g[i] = s * 2 - 1; int j = (i + 1) % 3, k = (i + 2) % 3, from = m.Count; for (int q = 0; q < 4; q++) { var p = new double[3]; p[i] = s == 0 ? lo[i] : hi[i]; p[j] = (q & 1) == 0 ? lo[j] : hi[j]; p[k] = q < 2 ? lo[k] : hi[k]; m.Corner(p, g, c, i == 1 ? s == 1 ? 1.05 : .6 : .82); }
                m.Face(from, from + 1, from + 2); m.Face(from + 1, from + 3, from + 2);
            }
            Core.Planks.Box(m, first, C((lo[0] + hi[0]) / 2, (lo[1] + hi[1]) / 2, (lo[2] + hi[2]) / 2), C((hi[0] - lo[0]) / 2, (hi[1] - lo[1]) / 2, (hi[2] - lo[2]) / 2), c);
        }

        // a curved piece seen from the side `way` points to
        static void Patch(Sculpt m, int nu, int nv, Func<double, double, double[]> at, double[] way, Func<double, double, double[]> paint, Func<double, double, double> light, bool across = false)
        {
            const double E = 1e-3; int from = m.Count; for (int i = 0; i <= nu; i++) for (int j = 0; j <= nv; j++)
            {
                double u = i / (double)nu, v = j / (double)nv; var g = Rounding.Cross(Sculpt.Less(at(Math.Min(1, u + E), v), at(Math.Max(0, u - E), v)), Sculpt.Less(at(u, Math.Min(1, v + E)), at(u, Math.Max(0, v - E)))); if (Rounding.Dot(g, g) < 1e-20) g = way; else if (Rounding.Dot(g, way) < 0) g = C(-g[0], -g[1], -g[2]); m.Corner(at(u, v), g, paint(u, v), light(u, v));
            }
            for (int i = 0; i < nu; i++) for (int j = 0; j < nv; j++) { int a = from + i * (nv + 1) + j; m.Face(a, a + 1, a + nv + 1); m.Face(a + 1, a + nv + 2, a + nv + 1); }
            var c = paint(.5, .5); if (!across) Core.Planks.Strake(m, from, nu, nv, c); else if (Core.Planks.Wood(c) || Core.Planks.Painted(c)) Core.Planks.Board(m, from, C(1, 0, 0), C(0, 1, 0), at(.5, .5), c[0] * 7 + way[2], !Core.Planks.Wood(c));
        }
    }
}
