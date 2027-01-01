// Step U1260: the ship on the shipyard's slip, piece by piece (until then: Skiffs.OnTheSlip, a picture of a ship half built that never changed). Keel, stem and the board behind; seven pairs of frames; ten strakes of three
// planks on each side, their joints never one above the other; the deck in three pieces, the rail with the rudder; paint, strake by strake; mast and yard, a square sail, a pennant; the props and the blocks they stand on.
// All of it lies as it will stand, the bow toward +z, the slip's ground at .06.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Skiffs
    {
        public const int FRAMES = 7, STRAKES = 10, LENGTHS = 3, DECKS = 3, PROPS = 6, TARRED = 4; public const double MASTAT = .47, MASTTOP = 1.93, YARDAT = 1.70, CLOTHLOW = .90;      // TARRED: so many strakes from below are black
        static double[] Fresh => C(.62, .400, .185);

        // where the planks of a strake meet: on a frame, and two strakes further up again on the same one
        static double Frameat(int k) => .035 + .905 * k / 13;
        static double Joint(int strake, int k) => k <= 0 ? 0 : k >= LENGTHS ? 1 : Frameat(k == 1 ? new[] { 4, 6, 5 }[strake % 3] : new[] { 9, 10, 8 }[strake % 3]);
        // the middle of a plank on the side (1: +x)
        public static double[] Plankat(int strake, int k, int side) => SHIP.Skin((Joint(strake, k) + Joint(strake, k + 1)) / 2, (strake + .5) / STRAKES, side);
        public static double[] Strakeat(int strake, double t, int side) => SHIP.Skin(t, (strake + .5) / STRAKES, side);
        // the keel under a pair of frames: they are raised round it
        public static double[] Frameheel(int k) { double t = (Frameat(2 * k) + Frameat(2 * k + 1)) / 2; return C(0, SHIP.Keel(t) - .014, SHIP.Z(t, 0)); }
        public static double Deckat(double t) => SHIP.Sheer(t) - .055; public static double Along(double t) => SHIP.Z(t, 1);
        public static double[] Propfoot(int k) { int side = k % 2 == 0 ? -1 : 1; double t = new[] { .16, .46, .72 }[k / 2]; var top = Prophead(k); return C(top[0] + side * (.250 + .04 * Sculpt.Dice(t, 7)), .068, top[2] + .02); }
        public static double[] Prophead(int k) => SHIP.Skin(new[] { .16, .46, .72 }[k / 2], .62, k % 2 == 0 ? -1 : 1, -.012);

        internal static void Shipkeel(Sculpt m)
        {
            var line = new double[13][]; var thick = new double[13]; for (int k = 0; k < 13; k++) { double t = k / 12.0; line[k] = C(0, SHIP.Keel(t) - .014, SHIP.Z(t, 0)); thick[k] = .0300; } m.Stick(line, thick, OAK, t => 1.1, 6);
            m.Stick(new[] { C(0, SHIP.Keel(1) - .020, SHIP.Z(1, 0) - .02), SHIP.Skin(1, .35, 0), SHIP.Skin(1, .7, 0), Up(SHIP.Skin(1, 1, 0), .075) }, new[] { .0300, .0300, .0280, .0240 }, OAK, t => 1.25, 6); Stern(m, SHIP, OAK);
        }
        internal static void Shipframe(Sculpt m, int pair)
        {
            for (int k = 2 * pair; k < 2 * pair + 2; k++) foreach (int side in new[] { -1, 1 }) { double t = Frameat(k); var rib = new double[8][]; var wide = new double[8]; for (int i = 0; i < 8; i++) { double s = .02 + 1.03 * i / 7; rib[i] = SHIP.Skin(t, Math.Min(1, s), side, .016); if (s > 1) rib[i][1] += .035; wide[i] = .0165 - .004 * i / 7; } m.Stick(rib, wide, PALE, x => .92 + .20 * x, 5); }
        }

        // one plank on both sides, as thick as a board; nails where it lies on a frame
        static double[] Outer(double t, double a, double b, double v, int side, double more = 0) { var p = SHIP.Skin(t, a + (b - a) * v, side); double o = .0095 * (1 - v) + .0045 + more; p[0] += side * o; p[1] -= .4 * o; return p; }
        static double[] Inner(double t, double a, double b, double v, int side) { var p = SHIP.Skin(t, a + (b - a) * v, side); p[0] -= side * .0045; return p; }
        internal static void Shipplank(Sculpt m, int strake, int k)
        {
            double a = strake / (double)STRAKES, b = (strake + 1.0) / STRAKES, t0 = Joint(strake, k), t1 = Joint(strake, k + 1) - (k < LENGTHS - 1 ? .0022 : 0); int n = 5; double T(double u) => t0 + (t1 - t0) * u; foreach (int side in new[] { -1, 1 })
            {
                int dice = strake * 7 + k * 3 + side; double tone = .84 + .28 * Sculpt.Dice(dice, 10401); var c = Mixed(OAK, Fresh, .30 + .55 * Sculpt.Dice(dice, 10403));
                Patch(m, n, 2, (u, v) => Outer(T(u), a, b, Seam(v), side), C(side, -.15, .05), (u, v) => c, (u, v) => tone * (v < .1 ? .46 : 1.02)); Patch(m, n, 1, (u, v) => Inner(T(u), a, b, v, side), C(-side, .15, .05), (u, v) => c, (u, v) => tone * .72);
                foreach (int e in new[] { 0, 1 }) { Patch(m, n, 1, (u, v) => { var p = Outer(T(u), a, b, e, side); var q = Inner(T(u), a, b, e, side); return C(p[0] + (q[0] - p[0]) * v, p[1] + (q[1] - p[1]) * v, p[2]); }, C(0, e * 2 - 1, 0), (u, v) => c, (u, v) => tone * (e == 0 ? .6 : 1.1)); Patch(m, 2, 1, (u, v) => { var p = Outer(T(e), a, b, u, side); var q = Inner(T(e), a, b, u, side); return C(p[0] + (q[0] - p[0]) * v, p[1] + (q[1] - p[1]) * v, p[2]); }, C(0, 0, e * 2 - 1), (u, v) => PALE, (u, v) => 1.15, true); }
                for (int r = 0; r < 14; r++) { double t = Frameat(r); if (t < t0 - .004 || t > t1 + .004) continue; foreach (double v in new[] { .30, .76 }) { double at = Math.Max(t0 + .006, Math.Min(t1 - .006, t)); Nailhead(m, Outer(at, a, b, v, side, .0012), side); } }
            }
        }
        static void Nailhead(Sculpt m, double[] o, int side) { int from = m.Count; const double R = .0042; foreach (var q in new[] { C(0, R), C(R, 0), C(0, -R), C(-R, 0) }) m.Corner(C(o[0], o[1] + q[0], o[2] + q[1]), C(side, .2, 0), C(.16, .095, .045), 1); m.Face(from, from + 1, from + 2); m.Face(from, from + 2, from + 3); }

        // the paint of a strake over its planks: white for whoever gives it a colour, or in that colour; the uppermost takes the board behind along
        internal static void Shipcoat(Sculpt m, int strake, double[] paint = null)
        {
            var c = paint ?? C(1, 1, 1); double a = strake / (double)STRAKES, b = (strake + 1.0) / STRAKES, tone = .95 + .08 * Sculpt.Dice(strake, 10407); foreach (int side in new[] { -1, 1 }) for (int k = 0; k < LENGTHS; k++)
            {
                double t0 = Joint(strake, k), t1 = Joint(strake, k + 1); double T(double u) => t0 + (t1 - t0) * u;      // the same corners as those of the planks: it lies close on them
                Patch(m, 5, 2, (u, v) => Outer(T(u), a, b, Seam(v), side, .0017), C(side, -.15, .05), (u, v) => c, (u, v) => tone * (v < .1 ? .50 : 1)); Patch(m, 5, 1, (u, v) => { var p = Outer(T(u), a, b, 0, side, .0017); var q = Inner(T(u), a, b, 0, side); return C(p[0] + (q[0] - p[0]) * v, p[1] + (q[1] - p[1]) * v, p[2]); }, C(0, -1, 0), (u, v) => c, (u, v) => .55);
            }
            Patch(m, 2, 1, (u, v) => { var p = SHIP.Skin(0, a + (b - a) * v, 1); return C((p[0] + .010) * (u * 2 - 1), p[1], p[2] - .0062); }, C(0, 0, -1), (u, v) => c, (u, v) => .90, true);
        }

        internal static void Shipdeck(Sculpt m, int k) { double[] at = { 0, .285, .62, .985 }; Deck(m, SHIP, at[k], at[k + 1] - .002, .055, 9, Fresh); if (k != 1) return; double y = Deckat(.56) + .006, z = Along(.56) + .07; Slab(m, C(-.105, y, z - .080), C(.105, y + .034, z + .080), OAK); Slab(m, C(-.090, y + .032, z - .066), C(.090, y + .042, z + .066), PALE); foreach (int s in new[] { -1, 1 }) Slab(m, C(s * .045 - .006, y + .040, z - .066), C(s * .045 + .006, y + .047, z + .066), IRON); }
        // the rail, a post between every two frames, the rudder with its tiller
        internal static void Shiprail(Sculpt m, double[] paint = null)
        {
            Rail(m, SHIP, OAK, .0175); double z = SHIP.Stern; Slab(m, C(-.0110, .235, z - .100), C(.0110, .740, z - .018), OAK); foreach (double y in new[] { .34, .58 }) Slab(m, C(-.0150, y - .010, z - .100), C(.0150, y + .010, z + .004), IRON); m.Stick(new[] { C(0, .728, z - .060), C(0, .775, z + .030), C(0, .772, z + .190) }, new[] { .0125, .0115, .0090 }, PALE, t => 1.05, 6);
            foreach (int s in new[] { -1, 1 }) foreach (double t in new[] { .30, .66 }) { var p = SHIP.Skin(t, 1, s, .02); Slab(m, C(p[0] - .010, p[1], p[2] - .030), C(p[0] + .010, p[1] + .040, p[2] + .030), PALE); }
        }

        // mast and yard; shrouds and stays
        internal static void Shipmast(Sculpt m)
        {
            double z = Along(MASTAT), foot = Deckat(MASTAT) - .01; m.Stick(new[] { C(0, foot, z), C(0, (foot + MASTTOP) / 2, z), C(0, MASTTOP, z) }, new[] { .0290, .0250, .0135 }, PALE, t => .92 + .2 * t, 9); Fittings.Drum(m, C(0, foot + .030, z), C(0, 1, 0), .045, .046, .036, OAK, 10); Ornaments.Egg(m, C(0, MASTTOP + .012, z), C(.020, .020, .020), C(.80, .55, .12), 9, 6);
            foreach (double y in new[] { 1.05, 1.40 }) Fittings.Drum(m, C(0, y, z), C(0, 1, 0), .020, .0285, .0285, IRON, 9);
            m.Stick(new[] { C(-.53, YARDAT + .006, z + .038), C(-.25, YARDAT + .018, z + .040), C(.25, YARDAT + .018, z + .040), C(.53, YARDAT + .006, z + .038) }, new[] { .0095, .0165, .0165, .0095 }, OAK, t => 1.25, 7);
        }
        internal static void Shipropes(Sculpt m)
        {
            double z = Along(MASTAT); foreach (int s in new[] { -1, 1 }) { foreach (double d in new[] { -.16, 0, .16 }) { double t = MASTAT + d * .8 - .05; var p = SHIP.Skin(t, 1, s, .004); Rope(m, C(s * .012, 1.60, z - .012), Up(p, .016)); } for (int k = 1; k < 7; k++) { double e = k / 8.5; var p = SHIP.Skin(MASTAT - .05 - .128, 1, s, .004); var q = SHIP.Skin(MASTAT - .05 + .128, 1, s, .004); double[] On(double[] w) => C(w[0] + (s * .012 - w[0]) * e, w[1] + .016 + (1.60 - w[1] - .016) * e, w[2] + (z - .012 - w[2]) * e); Rope(m, On(p), On(q)); } }
            Rope(m, C(0, 1.80, z), Up(SHIP.Skin(1, 1, 0), .070)); Rope(m, C(0, 1.80, z), C(0, SHIP.Sheer(0) + .01, SHIP.Stern));
        }
        // the sail as it hangs from its yard, which is at 0: cloth and stripes, each from both sides; half: 0 the cloth, 1 its stripes
        internal static void Shipsail(Sculpt m, int half)
        {
            const int N = 9; double low = CLOTHLOW - YARDAT; double[] At(double u, double v) { double x = -1 + 2 * u, b = Math.Sin(Math.PI * Math.Min(1, v * .96 + .02)) * (1 - .55 * x * x); return C(x * (.470 + .030 * v), low * v - .010 * Math.Sin(Math.PI * u) * (1 - v) + .035 * v * (1 - x * x), .135 * b + .050 * v); }
            for (int k = half; k < N; k += 2) { double a = k / (double)N, b = (k + 1.0) / N; Trinkets.Sheet(m, 2, 8, (u, v) => At(a + (b - a) * u, v), (u, v) => Dim(C(1, 1, 1), (.90 + .10 * v) * (half == 0 && Math.Abs(u - .5) < .1 ? 1 : .985)), .80); }
        }
        // from the top of the mast, toward +x: the view turns it into the wind
        internal static void Shippennant(Sculpt m) => Trinkets.Sheet(m, 10, 2, (u, v) => { double wide = .042 * (1 - .85 * u); return C(.012 + .40 * u, .016 * Math.Sin(u * 5) * u + wide * (1 - 2 * v), .022 * Math.Sin(u * 7.5) * u); }, (u, v) => Dim(C(1, 1, 1), .92 + .12 * Math.Cos(u * 7.5)), .80);

        // a prop one unit long that stands on 0, the wedge under it, the stool the shipwrights stand on, the block that lies between slip and keel
        internal static void Shipprop(Sculpt m) => m.Stick(new[] { C(0, 0, 0), C(0, .5, 0), C(0, 1, 0) }, new[] { .0195, .0180, .0155 }, OAK, x => 1.0 + .15 * x, 7);
        internal static void Shipwedge(Sculpt m) => Slab(m, C(-.045, 0, -.030), C(.045, .022, .030), PALE);
        public const double STOOL = .150;
        internal static void Shipstool(Sculpt m)
        {
            foreach (int k in new[] { -1, 0, 1 }) Slab(m, C(k * .052 - .0245, STOOL - .018, -.170), C(k * .052 + .0245, STOOL, .170), k == 0 ? PALE : Dim(PALE, .9)); foreach (int a in new[] { -1, 1 }) { Slab(m, C(-.072, STOOL - .034, a * .125 - .012), C(.072, STOOL - .018, a * .125 + .012), OAK); foreach (int b in new[] { -1, 1 }) m.Stick(new[] { C(b * .078, 0, a * .138), C(b * .058, STOOL - .030, a * .125) }, new[] { .0110, .0120 }, OAK, t => 1.1, 5); m.Stick(new[] { C(-.070, .052, a * .134), C(.070, .052, a * .134) }, new[] { .0070, .0070 }, OAK, t => 1, 4); }
        }
        // a plank on two trestles, half of it smooth already, curls of wood under it
        internal static void Shiptrestle(Sculpt m)
        {
            foreach (int a in new[] { -1, 1 }) { double z = a * .215; Slab(m, C(-.075, .188, z - .017), C(.075, .214, z + .017), OAK); foreach (int b in new[] { -1, 1 }) m.Stick(new[] { C(b * .088, 0, z + a * .022), C(b * .048, .192, z) }, new[] { .0110, .0120 }, OAK, t => 1.1, 5); m.Stick(new[] { C(-.072, .070, z + a * .014), C(.072, .070, z + a * .014) }, new[] { .0070, .0070 }, OAK, t => 1, 4); }
            Slab(m, C(-.046, .214, -.400), C(.046, .234, .030), Mixed(OAK, Fresh, .95)); Slab(m, C(-.046, .214, .030), C(.046, .236, .400), Mixed(OAK, Fresh, .55));
        }

        // as it stands when nobody has done anything yet, on its props: for the pictures of the shipyard
        internal static void Shipshow(Sculpt m) { Shipwhole(m, new Shipbook()); for (int k = 0; k < PROPS; k++) { var o = Propfoot(k); m.Stick(new[] { o, Prophead(k) }, new[] { .0195, .0155 }, OAK, x => 1.0 + .15 * x, 6); Slab(m, C(o[0] - .045, .060, o[2] - .030), C(o[0] + .045, .082, o[2] + .030), PALE); } }
        // all that stands after so many steps, in one piece, for whoever sees it from afar (Core/Shipbook: what is done in which order)
        internal static void Shipwhole(Sculpt m, Shipbook ship)
        {
            Shipkeel(m); for (int k = 0; k < Shipbook.Of(ship.Step, Shipbook.FRAME); k++) Shipframe(m, k); for (int k = 0; k < Shipbook.Of(ship.Step, Shipbook.PLANK); k++) Shipplank(m, Shipbook.Order[k] / LENGTHS, Shipbook.Order[k] % LENGTHS); for (int k = 0; k < Shipbook.Of(ship.Step, Shipbook.DECK); k++) if (k < DECKS) Shipdeck(m, k); else Shiprail(m);
            for (int k = 0; k < Shipbook.Of(ship.Step, Shipbook.PAINT); k++) Shipcoat(m, k, ship.Paint(k));
        }
    }

    public static partial class Herds
    {
        // for the page «Занятия»: the ship half built on its slip, a mallet and curls of wood before it
        static void Toyship(Sculpt m)
        {
            Toyplanks(m, 29); const double S = .385, YAW = .92; double sy = Math.Sin(YAW), cy = Math.Cos(YAW); double[] On(double x, double y, double z) { z -= .72; return C((x * cy + z * sy) * S, .032 + (y - .06) * S, (-x * sy + z * cy) * S - .02); }
            Posed(m, On(0, .06, 0), C(0, 1, 0), C(sy, 0, cy), q => { foreach (int s in new[] { -1, 1 }) Beam(q, C(s * .36 * S, .028, .72 * S), C(.045 * S, .026, 1.04 * S), C(.30, .165, .070), 10461 + s, 3); for (int k = 0; k < 5; k++) Beam(q, C(0, .012, (-.05 + .42 * k) * S), C(.52 * S, .012, .05 * S), C(.24, .13, .055), 10465 + k, 2); });
            Toy(m, "own_sy_show", On(0, .10, 0), S, YAW); Toy(m, "rs_wt_mallet", C(.155, .050, .255), 1.15, .5, 1.45); Toy(m, "own_sy_stool", C(-.205, .032, .215), .52, YAW + .4);
            for (int k = 0; k < 9; k++) { double a = k * 2.4, r = .020 + .050 * Sculpt.Dice(k, 10471); var curl = new List<double[]>(); for (int i = 0; i <= 7; i++) { double w = i * .95; curl.Add(C(-.010 + Math.Cos(a) * r + Math.Cos(w) * .009 + i * .0016, .042 + .009 * Math.Sin(w), .285 + Math.Sin(a) * r * .6 + i * .0012)); } m.Stick(curl.ToArray(), Even(curl.Count, .0026), C(.78, .58, .32), t => 1.05, 4); }
        }
    }
}
