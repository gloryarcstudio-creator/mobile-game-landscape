// Step U1045: the three houses of the harbour. The page covered them with a wedge in the colour of the roof, so that their gables looked like roofs too, and laid big plates on it. Here they get tiles row by
// row, gables of boards with a round window, chimneys of bricks, awnings over the doors, flowers in place of green balls. Walls, doors, windows, stilts, balcony and stairs stay the page's own.
// The harbour's pieces come with a matrix: they are made in their own space (y up, the door looks to +z) and set down with it.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Fishhouses
    {
        public static readonly int[] ROOFS = { 0x437D99, 0xC46A45, 0x49826C }; public const int PANE = 0xffcf78;      // the pane's colour is known in the evening (Core/Quayside)
        public static int Which(string type) => type == "harbour0" ? 0 : type == "harbour1" ? 1 : type == "harbour2" ? 2 : -1;
        static readonly int[][] PLATES = { new[] { 0x437D99, 0x367C97, 0x3E829E, 0x5097AC, 0x448AA3 }, new[] { 0xC46A45, 0xC56B41, 0xC77047, 0xD58151, 0xCE784D }, new[] { 0x49826C, 0x446B61, 0x466F62, 0x59806C, 0x507968, 0x556F4F } };

        // how the two on the quay walk (Bay.FisherPose says where): which way they look (they turn round step by step), how far the left leg is ahead (radians; the right one as far behind) and how much they sink with it.
        // The legs keep pace with the way they make, so that no foot slides
        public const double TURNING = .16, STRIDE = .26, LEG = .098;
        public static void Stroll(int i, double t, out double rot, out double leg, out double sink)
        {
            double p = t * .16 + i, vx = Bay.CapeWalk[3] - Bay.CapeWalk[0], vz = Bay.CapeWalk[5] - Bay.CapeWalk[2], way = Math.Sqrt(vx * vx + vz * vz) * .09 * Math.Sin(p), s = Math.Min(1, Math.Max(0, (Math.Cos(p) + TURNING) / (2 * TURNING)));
            rot = Math.Atan2(vx, vz) + Math.PI * (1 - s * s * (3 - 2 * s)); double pace = Math.Max(.35, Math.Min(1, Math.Abs(Math.Cos(p)) * 2.5)); leg = .42 * pace * Math.Sin(way / STRIDE * 2 * Math.PI); sink = LEG * (1 - Math.Cos(leg));
        }

        // b: the piece; rest: the corners that stay; the new ones stand where the piece stands on the island
        public static bool Strip(BuildingMesh b, List<int> rest, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            int house = Which(b.Type); if (house < 0) return false; var m = new Sculpt(pos, nor, col, tri); int from = m.Count; foreach (var q in Sculpt.Split(b.Pos, b.Col)) if (!Instead(m, house, q)) rest.AddRange(q.At); Herds.Fishhouse(m, house);
            var t = b.Matrix; double size = Math.Sqrt(t[0] * t[0] + t[1] * t[1] + t[2] * t[2]); for (int k = from; k < m.Count; k++)
            {
                double x = pos[k * 3], y = pos[k * 3 + 1], z = pos[k * 3 + 2], u = nor[k * 3], v = nor[k * 3 + 1], w = nor[k * 3 + 2]; for (int i = 0; i < 3; i++) { pos[k * 3 + i] = t[i] * x + t[4 + i] * y + t[8 + i] * z + t[12 + i]; nor[k * 3 + i] = (t[i] * u + t[4 + i] * v + t[8 + i] * w) / size; }
            }
            return true;
        }

        static bool Instead(Sculpt m, int house, Sculpt.Part q)
        {
            int rgb = 0; for (int i = 0; i < 3; i++) rgb = rgb << 8 | (int)Math.Round(Evening.ToSrgb(q.Col[i]) * 255); bool Is(int h) { for (int i = 0; i < 3; i++) if (Math.Abs((rgb >> 8 * i & 255) - (h >> 8 * i & 255)) > 1) return false; return true; }
            if (Array.Exists(PLATES[house], Is) && (q.Faces == 8 || q.Faces == 12)) return true;
            if (q.Faces == 12 && (Is(0x754E3C) || Is(0x855E4B) || Is(PANE)) && q.Hi[1] > .85) return true;                                                          // the boards under the eaves, the chimney, the pane of the little gable
            if (q.Faces == 12 && q.Mid(0) < -.25 && q.Mid(0) > -.45 && q.Mid(2) < 0 && q.Half(1) < .06 && q.Lo[1] > 1.3 && q.Half(0) < .15) return true;               // the chimney's cap
            if (house == 1 && q.Faces == 12 && Is(0xF3DFAB) && q.Half(0) < .3) return true;                                                                          // the wall of the little gable
            if (q.Faces == 80 && (Is(0x759761) || Is(0x528F37))) { Herds.Tuft(m, q); return true; } if (q.Faces == 20 && Is(0xF0DCB2) || q.Faces == 80 && (Is(0xF5BA38) || Is(0xFFE8BD))) { Herds.Blossoms(m, q); return true; }
            if (q.Faces == 12 && (Is(0xFFDB86) || Is(0xFFDF97)) && Math.Min(q.Half(0), q.Half(2)) < .04) Herds.Curtained(m, q, house);      // step U1046
            return false;
        }
    }

    public static partial class Herds
    {
        static readonly double[] HARBOURWOOD = { .175, .085, .040 }, LIMEBOARD = { .780, .620, .370 }, NETWOOD = { .440, .225, .090 };

        // a window: curtains and bars before the page's pane, which stays the evening's light (step U1046)
        internal static void Curtained(Sculpt m, Sculpt.Part q, int house)
        {
            bool side = q.Half(0) < q.Half(2); double nx = side ? Math.Sign(q.Mid(0)) : 0, nz = side ? 0 : Math.Sign(q.Mid(2)), wide = side ? q.Half(2) : q.Half(0), high = q.Half(1); var o = C(side ? (nx > 0 ? q.Hi[0] : q.Lo[0]) : q.Mid(0), q.Mid(1), side ? q.Mid(2) : nz > 0 ? q.Hi[2] : q.Lo[2]);
            Joinery.Veil(m, new[] { o[0], o[1], o[2], nx, nz, wide, high }, house * 5 + (int)Math.Abs(q.Mid(0) * 40)); foreach (bool up in new[] { true, false }) Beam(m, C(o[0] + nx * .0080, o[1], o[2] + nz * .0080), up ? C(side ? .0040 : .0060, high, side ? .0060 : .0040) : C(side ? .0040 : wide, .0060, side ? wide : .0040), HARBOURWOOD, 6790, 1, .3);
        }
        internal static void Tuft(Sculpt m, Sculpt.Part q) => Crowns.Clump(m, C(q.Mid(0), q.Lo[1] + q.Half(1) * .9, q.Mid(2)), C(q.Half(0) * 1.25, q.Half(1) * 1.35, q.Half(2) * 1.25), C(.085, .300, .050), (int)(q.Mid(0) * 300));
        internal static void Blossoms(Sculpt m, Sculpt.Part q)
        {
            int kind = (int)Math.Abs(q.Mid(0) * 47); for (int k = 0; k < 3; k++) { double w = 2.1 * k + kind; var at = C(q.Mid(0) + Math.Sin(w) * .030, q.Hi[1] + .012 + .010 * (k % 2), q.Mid(2) + Math.Cos(w) * .024 + .012); Shrubs.Bloom(m, at, Sculpt.Unit(C(Math.Sin(w) * .5, .75, .65 + Math.Cos(w) * .3)), .0360, 5, (kind + k) % 3 == 0 ? ROSECREAM : (kind + k) % 3 == 1 ? ROSEPINK : BUTTERCUP, LEAFGOLD, .5, w); }
        }

        // the two who walk up and down the quay: one in a straw hat with a rod on his shoulder and a basket of fish, one in a cap with a coil of rope and a pail. Their legs move by themselves (Runtime/BuildingView)
        static readonly double[][] JERSEYS = { new[] { .100, .330, .400 }, new[] { .760, .700, .560 } }, SLOPS = { new[] { .300, .215, .120 }, new[] { .070, .115, .200 } };
        internal static void Quayman(Sculpt m, int who)
        {
            const double L = .125; double[] Hand(int s, double f, double o) => C(s * (FigureShape.ARM_X + L * Math.Sin(o)), FigureShape.ARM_Y - L * Math.Cos(f) * Math.Cos(o), L * Math.Sin(f)); var how = who == 0 ? new Manner { NoLegs = true, ArmL = 1.55, OutL = -.10, ArmR = .20, OutR = .22 } : new Manner { NoLegs = true, ArmL = .10, OutL = .24, ArmR = -.05, OutR = .14 };
            Somebody(m, 3, who == 0 ? 0 : FigureShape.BEARD, JERSEYS[who], SLOPS[who], who == 0 ? C(.36, .20, .085) : C(.62, .58, .52), how); var left = Hand(-1, how.ArmL, how.OutL); var right = Hand(1, how.ArmR, how.OutR);
            if (who == 0)
            {
                Brimmed(m, .4480, .1290, .0850, .0780, .0740, C(.780, .600, .270), C(.640, .110, .060), 0, .97); m.Stick(new[] { C(left[0], left[1] - .055, left[2] + .070), C(left[0], left[1], left[2]), C(left[0] - .028, .368, -.060), C(left[0] - .085, .500, -.320), C(left[0] - .125, .590, -.560) }, new[] { .0085, .0082, .0070, .0045, .0020 }, HONEYWOOD, t => 1, 7); m.Stick(new[] { C(left[0] - .125, .590, -.560), C(left[0] - .124, .510, -.545), C(left[0] - .120, .405, -.515) }, Even(3, .0011), C(.80, .78, .72), t => 1, 3); Orb(m, C(left[0] - .120, .400, -.515), .0100, .0130, .0100, y => y > 0 ? CORALINK : SAILWHITE, 8, 6);
                var at = C(right[0] + .012, right[1] - .150, right[2]); Posed(m, at, C(0, 1, 0), C(1, 0, 0), q => { FishBasket(q); for (int k = 0; k < 4; k++) { double w = k * 1.7; var a = C(Math.Cos(w) * .030, .060, Math.Sin(w) * .030); Orb(q, C(a[0], a[1] + .020, a[2]), .0170, .0330, .0110, y => Lit(C(.42, .52, .56), .9 + .3 * y), 9, 7); Plate(q, 4, 2, (s, t) => C(a[0] + (s * 2 - 1) * (.004 + .020 * t), a[1] + .048 + .026 * t, a[2]), (s, t) => .0016, (s, t, up) => C(.30, .40, .45)); } }); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(at[0], at[1] + .080, at[2] + s * .066), C(at[0], at[1] + .126, at[2] + s * .036), C(at[0], at[1] + .148, at[2]) }, Even(3, .0046), WITHY, t => .9, 5);
            }
            else
            {
                PeakedCap(m, .4300, .0850, C(.060, .110, .220)); for (int turn = 0; turn < 4; turn++) { int which = turn; m.Stick(Circle(28, w => { double up = Math.Cos(w); return C(-.0700 - .0360 * (1 - up) - .0065 * which * (up > 0 ? 1 - up * .7 : 1), .2080 + (up > 0 ? .1080 + .0060 * which : .1040 + .0070 * ((which * 3) % 4)) * up, (.0640 + .0045 * ((which * 5) % 4)) * Math.Sin(w)); }), Even(29, .0080), HEMPEN, t => .88 + .14 * Math.Sin(t * 95), 5); }
                Posed(m, C(right[0] + .010, right[1] - .125, right[2]), C(0, 1, 0), C(1, 0, 0), q => { Pail(q, .0360, .0460, .0740, TINNED, .0460, .1300, 6811); Pool(q, .0420, .0560, RAINWATER); });
            }
        }
        static double[][] Circle(int n, Func<double, double[]> at) { var row = new double[n + 1][]; for (int k = 0; k <= n; k++) row[k] = at(2 * Math.PI * k / n); return row; }
        // one leg of the one or the other, hanging from its hip
        internal static void Quayleg(Sculpt m, int who) => Limb(m, Trouser(), SLOPS[who], C(0, 0, 0), 0, 0);

        internal static void Fishhouse(Sculpt m, int house)
        {
            var r = house == 0 ? new Roofing { U0 = -.560, U1 = .560, Mid = 0, Wide = .630, Over = .175, End = .150, Eave = 1.095, Top = 1.790, Bend = .28 } : house == 1 ? new Roofing { U0 = -.560, U1 = .560, Mid = 0, Wide = .630, Over = .175, End = .150, Eave = 1.150, Top = 1.845, Bend = .28 } : new Roofing { U0 = -.680, U1 = .680, Mid = 0, Wide = .550, Over = .175, End = .150, Eave = .760, Top = 1.680, Bend = .25 }; r.Rgb = Fishhouses.ROOFS[house];
            Roofed(m, r, house == 1 ? Laid.Beaver : house == 0 ? Laid.Point : Laid.Shake, house == 2 ? 11 : 10, .092, HARBOURWOOD, 6701 + house * 60); double foot = house == 0 ? 1.135 : house == 1 ? 1.185 : .800; foreach (int e in new[] { -1, 1 }) Gablewall(m, r, e, foot, house == 2 ? NETWOOD : LIMEBOARD, HARBOURWOOD, 6720 + house * 60 + e);
            // a round window in the gable over the door
            double y = foot + (house == 2 ? .400 : .270), z = r.U1 + .0240; Posed(m, C(0, y, z), C(0, 0, 1), C(0, 1, 0), q => { Turn(q, new[,] { { .1080, -.0200 }, { .1080, .0080 }, { .0980, .0170 }, { .0800, .0150 }, { .0760, .0040 } }, 22, (k, w) => Lit(HARBOURWOOD, 1.25)); foreach (bool up in new[] { true, false }) Beam(q, C(0, .0060, 0), up ? C(.0070, .0050, .0800) : C(.0800, .0050, .0070), HARBOURWOOD, 6740, 1, .3); }); var disc = new double[18][]; for (int k = 0; k < 18; k++) disc[k] = C(Math.Cos(2 * Math.PI * k / 18) * .0800, y + Math.Sin(2 * Math.PI * k / 18) * .0800, z + .0020); Inlay(m, C(0, 0, 1), Evening.Lin(Fishhouses.PANE), 1, disc);
            // the chimney: bricks, a course that stands out, a pot of clay
            double x = house == 2 ? -.310 : -.370, back = house == 2 ? -.250 : -.210, low = r.Y(x) - .150, top = r.Top + .100; Walled(m, C(x - .085, low, back - .085), C(x + .085, top, back + .085), (int)Math.Round((top - low) / .060), .0800, BRICKWORK, 6750 + house, .0040); Beam(m, C(x, top + .012, back), C(.1080, .0160, .1080), Lit(FIELDSTONE, 1.1), 6756, 1, .4); Ornaments.Put(m, q => Turn(q, new[,] { { .0480, 0 }, { .0520, .0200 }, { .0400, .0750 }, { .0460, .0860 }, { .0360, .0880 }, { .0320, .0500 } }, 14, (k, w) => Lit(CLAYWASH, k > 3 ? .6 : 1)), C(x, top + .024, back), 1);
            // an awning over the door: shingles on two brackets; on the house with a balcony the balcony does it
            if (house != 1)
            {
                double wall = house == 0 ? .585 : .690, half = house == 0 ? .270 : .350, high = house == 0 ? 1.075 : .690, reach = house == 0 ? .250 : .310, drop = .135; double l = Math.Sqrt(drop * drop + reach * reach); var up = C(0, reach / l, drop / l); double[] On(double u, double t, double h) => C(u, high - drop * (1 - t) + up[1] * h, wall + reach * (1 - t) + up[2] * h); double mid = house == 0 ? 0 : .060;
                Ornaments.Put(m, q => { Tiles(q, On, -half, half, 4, (int)Math.Round(half * 2 / .072), Fishhouses.ROOFS[house], Laid.Shake, 6760 + house); foreach (bool over in new[] { true, false }) { var n = over ? up : C(-up[0], -up[1], -up[2]); var c = over ? Workshops.Tint(Fishhouses.ROOFS[house], .5) : HARBOURWOOD; double h = over ? 0 : -.0130; int f = m.Count; f = q.Corner(On(-half, 0, h), n, c); q.Corner(On(half, 0, h), n, c); q.Corner(On(-half, 1, h), n, c); q.Corner(On(half, 1, h), n, c); q.Face(f, f + 1, f + 2); q.Face(f + 1, f + 3, f + 2); }
                    Slat(q, On(-half, .02, -.012), On(half, .02, -.012), C(0, 0, 1), .0120, .0090, HARBOURWOOD, 6770); foreach (int s in new[] { -1, 1 }) { Slat(q, On(s * half, 0, -.008), On(s * half, 1, -.008), C(s, 0, 0), .0170, .0080, HARBOURWOOD, 6771 + s); if (house == 0) Slat(q, C(s * (half - .030), high - .300, wall - .010), C(s * (half - .030), high - drop + .010, wall + reach * .86), C(s, 0, 0), .0120, .0110, HARBOURWOOD, 6775 + s); } }, C(mid, 0, 0), 1);
            }
            if (house == 2)
            {
                // the lean-to for the nets keeps its post: a small roof of its own beside the awning
                var net = new Roofing { U0 = .680, U1 = 1.040, Mid = -.500, Wide = .180, Over = .070, End = .050, Eave = .640, Top = .900, Rgb = Fishhouses.ROOFS[2], Bend = .22 }; Roofed(m, net, Laid.Shake, 4, .072, HARBOURWOOD, 6780); Gablewall(m, net, 1, .650, NETWOOD, HARBOURWOOD, 6790); foreach (double p in new[] { -.340, -.650 }) Beam(m, C(p, .330, .990), C(.0190, .3300, .0190), HARBOURWOOD, 6794, 1, .3); Slat(m, C(-.690, .645, .990), C(-.310, .645, .990), C(0, 0, 1), .0170, .0190, HARBOURWOOD, 6796);
            }
            // a fish of copper on the ridge shows where the wind comes from
            if (house == 0) { double fy = r.Top + .250, fz = .240; m.Stick(new[] { C(0, r.Top, fz), C(0, fy, fz) }, Even(2, .0080), WROUGHT, t => 1.3, 6); Orb(m, C(0, r.Top + .150, fz), .0180, .0180, .0180, e => LEAFGOLD, 9, 6); foreach (int s in new[] { -1, 1 }) { double[] F(double a, double b) => C(s * .0060, fy + b, fz + a); var n = C(s, 0, 0); Inlay(m, n, COPPER, 1.1, F(-.120, .004), F(-.085, .036), F(-.030, .050), F(.030, .034), F(.080, .008), F(.080, -.008), F(.030, -.030), F(-.030, -.044), F(-.085, -.030)); Inlay(m, n, COPPER, .9, F(.074, 0), F(.140, .048), F(.122, 0), F(.140, -.048)); Inlay(m, n, COPPER, .85, F(-.040, .046), F(.000, .080), F(.030, .036)); Orb(m, C(s * .0080, fy + .010, fz - .084), .0040, .0070, .0070, e => WROUGHT, 6, 4); } }
        }
    }
}
