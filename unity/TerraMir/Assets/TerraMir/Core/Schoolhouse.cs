// Step U1053: the school and the shipyard's hall. The page had wedges for both roofs, a porch like a box lid, a gallows for the school's bell, two dark boards for the gate of the hall and a crane of bare sticks. Walls,
// windows, the door, the flowers, the ship on its slip and the logs stay. Here come tiles, gables with round windows, a porch with an open book in its gable, a blackboard by the door, a bench, a gate of two leaves
// and a crane with a winch, wheels and a load of planks. In the model's own space (y up, the doors look to +z).
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const int SCHOOLTILE = 0xB0603E, SHIPTILE = 0x9A4B38;

        // a round window in a gable; at: its middle on the boards, n: outwards
        static void Oculus(Sculpt m, double[] at, double[] n, double r) => Posed(m, at, n, C(0, 1, 0), q =>
        {
            Turn(q, new[,] { { r * 1.34, -.0100 }, { r * 1.34, .0140 }, { r * 1.26, .0200 }, { r * 1.04, .0200 }, { r, .0140 }, { r, .0080 }, { 0, .0080 } }, 20, (k, w) => k < 5 ? LACEWOOD : C(.070, .210, .270)); foreach (var (a, b) in new[] { (1.0, 0.0), (0.0, 1.0) }) Slat(q, C(-r * a, .0085, -r * b), C(r * a, .0085, r * b), C(0, 1, 0), .0055, .0050, LACEWOOD, 9401);
        });
        // an open book on a round teal ground; at: its middle, n: outwards
        static void Openbook(Sculpt m, double[] at, double[] n, double r) => Posed(m, at, n, C(0, 1, 0), q =>
        {
            Turn(q, new[,] { { r, -.0060 }, { r, .0060 }, { r * .93, .0100 }, { r * .88, .0070 }, { 0, .0070 } }, 22, (k, w) => k < 3 ? LEAFGOLD : CURTAINTEAL); var up = C(0, 1, 0); double[] P(double x, double y, double o) => C(x * r, .0074 + o, y * r);
            foreach (int s in new[] { -1, 1 }) { Inlay(q, up, C(.62, .20, .07), 1, P(s * .02, -.44, 0), P(s * .70, -.36, 0), P(s * .70, .34, 0), P(s * .02, .30, 0)); Inlay(q, C(s * .16, 1, 0), SAILWHITE, s > 0 ? 1 : .92, P(s * .01, -.36, .0030), P(s * .34, -.24, .0050), P(s * .63, -.30, .0030), P(s * .63, .34, .0030), P(s * .34, .40, .0050), P(s * .01, .30, .0030)); for (int k = 0; k < 4; k++) q.Stick(new[] { P(s * .12, .20 - .14 * k, .0062), P(s * .52, .23 - .14 * k, .0062) }, Even(2, r * .018), DARKWOOD, t => 1.3, 3); }
        });

        // ---- what comes in the place of this part of the school; false: it stays
        internal static bool Schoolhouse(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), y = q.Mid(1), z = q.Mid(2); int side = Math.Sign(x); bool At(double ax, double ay, double az, double e = .02) => Math.Abs(x - ax) < e && Math.Abs(y - ay) < e && Math.Abs(z - az) < e;
            if (q.Faces == 24 && At(1.62, .5, .45)) { Birchtrunk(m, x, z); return true; } if (q.Faces != 12) return false; if (x > 1.5 && z > .3) return true;      // the page's marks and boughs
            if (At(0, 1.242, -1))
            {
                var r = new Roofing { AlongX = true, U0 = -1.650, U1 = 1.650, Mid = -1.000, Wide = .7800, Over = .095, End = .135, Eave = .9640, Top = 1.5400, Rgb = SCHOOLTILE, Bend = .17 }; Roofed(m, r, Laid.Point, 8, .130, LACEWOOD, 9411); foreach (int s in new[] { -1, 1 }) { Gablewall(m, r, s, .9740, C(.80, .74, .60), LACEWOOD, 9415 + s); Oculus(m, C(s * 1.6780, 1.1700, -1.000), C(s, 0, 0), .0700); }
                foreach (int w in new[] { -1, 1 }) Lace(m, C(w > 0 ? .500 : -1.770, .9540, -.1260), C(w > 0 ? 1.770 : -.500, .9540, -.1260), 14, .052, LACEWOOD); Lace(m, C(-1.770, .9540, -1.8740), C(1.770, .9540, -1.8740), 39, .052, LACEWOOD); return true;
            }
            if (At(0, 1.52, -1) || At(0, 1.085, .04) || At(.95, 1.64, -1.3)) return true;      // the page's ridges, the chimney's lid
            if (At(.95, 1.42, -1.3)) { Chimney(m, x, z, .0700, 1.140, 1.700, 9421); return true; }
            // the porch: a gable with a book, turned posts, rails, a floor of boards, a step
            if (At(0, .93, .04)) { var r = new Roofing { AlongX = false, U0 = -.560, U1 = .3300, Mid = 0, Wide = .4050, Over = .070, End = .0520, Eave = .8000, Top = 1.1150, Rgb = SCHOOLTILE, Bend = .13, Inner = true }; Roofed(m, r, Laid.Point, 4, .110, LACEWOOD, 9431); Gablewall(m, r, 1, .8080, C(.80, .74, .60), LACEWOOD, 9435); Openbook(m, C(0, .9200, .3640), C(0, 0, 1), .0800); return true; }
            if (At(0, .78, .31)) { Beam(m, C(0, .7800, z), C(.4080, .0220, .0260), LACEWOOD, 9441, 2, .3); foreach (int s in new[] { -1, 1 }) Beam(m, C(s * .3600, .7800, .0400), C(.0230, .0210, .2550), LACEWOOD, 9443 + s, 2, .3); return true; }
            if (At(side * .36, .47, .31))
            {
                Beam(m, C(x, .4600, z), C(.0245, .3040, .0245), LACEWOOD, 9445 + side, 2, .3); foreach (var (h, w) in new[] { (.1780, .0360), (.2100, .0310), (.6700, .0310), (.7420, .0350) }) Beam(m, C(x, h, z), C(w, .0110, w), LACEWOOD, 9447 + side, 1, .3); m.Stick(new[] { C(x, .6600, z), C(x - side * .0400, .7200, z), C(x - side * .1100, .7620, z) }, new[] { .0110, .0115, .0090 }, LACEWOOD, t => 1, 6);
                foreach (double h in new[] { .2150, .4300 }) Slat(m, C(x, h, -.2050), C(x, h, z - .024), C(side, 0, 0), .0125, .0140, LACEWOOD, 9449 + side); for (int k = 0; k < 6; k++) Turned(m, x, -.1500 + .0750 * k, .2260, .4180, .0115, LACEWOOD, 6); return true;
            }
            if (At(0, .12, .07)) { for (int k = 0; k < 6; k++) Beam(m, C(0, .1450, -.1660 + .0940 * k), C(.4320 + .006 * Sculpt.Dice(k, 9451), .0150, .0455), Lit(PINEWOOD, .86 + .26 * Sculpt.Dice(k, 9452)), 9452 + k, 2, .4); Slat(m, C(-.4250, .1030, .3400), C(.4250, .1030, .3400), C(0, 0, 1), .0280, .0100, OAKEN, 9458); foreach (int s in new[] { -1, 1 }) { Slat(m, C(s * .4150, .1030, -.2100), C(s * .4150, .1030, .3500), C(s, 0, 0), .0280, .0100, OAKEN, 9459 + s); Beam(m, C(s * .3700, .0400, .3000), C(.0480, .0420, .0400), FIELDSTONE, 9461 + s, 1, .4); } return true; }
            if (At(0, .05, .45)) { Beam(m, C(0, .0420, .4500), C(.3000, .0330, .0950), Lit(FIELDSTONE, .88), 9465, 2, .5); return true; }
            // the blackboard by the door: the first letters and a sum
            if (At(0, .72, -.2))
            {
                double[] P(double u, double v) => C(.4350 + u, .6050 + v, -.1945); Beam(m, C(.4350, .6050, -.2100), C(.1050, .0800, .0120), C(.030, .075, .060), 9471, 1, .1); foreach (int s in new[] { -1, 1 }) { Beam(m, C(.4350 + s * .1090, .6050, -.2060), C(.0090, .0920, .0170), OAKEN, 9473 + s, 1, .3); Beam(m, C(.4350, .6050 + s * .0840, -.2060), C(.1160, .0090, .0170), OAKEN, 9475 + s, 1, .3); }
                void Chalk(params double[][] at) => m.Stick(at, Even(at.Length, .0026), SAILWHITE, t => 1.1, 4); Chalk(P(-.080, .008), P(-.062, .060), P(-.044, .008)); Chalk(P(-.074, .026), P(-.050, .026)); Chalk(P(.016, .058), P(-.016, .058), P(-.016, .008), P(.006, .008), P(.017, .020), P(.006, .032), P(-.016, .032)); Chalk(P(.044, .034), P(.064, .036), P(.072, .046), P(.064, .058), P(.044, .058), P(.044, .008), P(.066, .008), P(.076, .021), P(.064, .034));
                Chalk(P(-.080, -.026), P(-.072, -.018), P(-.072, -.056)); Chalk(P(-.050, -.037), P(-.030, -.037)); Chalk(P(-.040, -.027), P(-.040, -.047)); Chalk(P(-.010, -.018), P(-.010, -.056)); Chalk(P(.012, -.032), P(.032, -.032)); Chalk(P(.012, -.043), P(.032, -.043)); Chalk(P(.050, -.024), P(.060, -.018), P(.070, -.026), P(.052, -.056), P(.074, -.056)); return false;
            }
            // the bell's frame (the bell itself swings: Core/School)
            if (At(.85, .5, .55)) { Beam(m, C(x, .5200, z), C(.0280, .4900, .0280), OAKEN, 9481, 2, .3); Beam(m, C(x, .0300, z), C(.0580, .0380, .0580), FIELDSTONE, 9482, 1, .4); Slat(m, C(x - .010, .8250, z), C(x - .0850, .9720, z), C(0, 0, 1), .0125, .0120, OAKEN, 9483); return true; }
            if (At(.72, .98, .55)) { Beam(m, C(.7100, .9880, z), C(.2050, .0190, .0210), OAKEN, 9484, 2, .3); return true; }
            if (At(.72, 1.065, .55)) { var r = new Roofing { AlongX = true, U0 = .5250, U1 = .9050, Mid = z, Wide = .0800, Over = .030, End = .0320, Eave = 1.0100, Top = 1.1250, Rgb = SCHOOLTILE, Bend = .10 }; Roofed(m, r, Laid.Point, 2, .075, LACEWOOD, 9485); foreach (int s in new[] { -1, 1 }) Gablewall(m, r, s, 1.0060, C(.80, .74, .60), LACEWOOD, 9487 + s); return true; }
            if (At(-1.2, .22, .42)) { Ornaments.Put(m, VillageBench, C(-1.2000, 0, .4300), 1.13); return true; } return At(-1.2, .37, .34) || Math.Abs(y - .1) < .01 && Math.Abs(z - .42) < .01 && x < -.8;
        }

        // the birch in the school's yard, up to its crown (a mesh of its own: sch_crown): white bark with dark marks, a rough foot, four boughs
        static void Birchtrunk(Sculpt m, double x, double z)
        {
            double[] bark = C(.840, .810, .730), dark = C(.055, .048, .042); double Thick(double h) => .0560 - .0240 * h; double[] Mid(double h) => C(x + .012 * Math.Sin(h * 5), h, z + .010 * Math.Sin(h * 4 + 1)); var at = new double[9][]; var wide = new double[9]; for (int k = 0; k < 9; k++) { double h = .0200 + 1.0400 * k / 8; at[k] = Mid(h); wide[k] = Thick(h) + (k == 0 ? .0180 : k == 1 ? .0030 : 0); } m.Stick(at, wide, bark, t => .92 + .10 * t, 11);
            for (int k = 0; k < 30; k++) { double h = .05 + .95 * Math.Pow(Sculpt.Dice(k, 9491), .8), a = 6.283 * Sculpt.Dice(k, 9492), broad = (.25 + .55 * Sculpt.Dice(k, 9493)) * (h < .25 ? 1.5 : 1); var c = Mid(h); var arc = new double[5][]; for (int i = 0; i < 5; i++) { double w = a + broad * (i / 4.0 - .5) * 2; arc[i] = C(c[0] + Math.Sin(w) * Thick(h) * .97, h + .004 * Math.Sin(i * 1.9 + k), c[2] + Math.Cos(w) * Thick(h) * .97); } double r = .0035 + .0045 * Sculpt.Dice(k, 9494) + (h < .25 ? .0030 : 0); m.Stick(arc, new[] { .0010, r * .8, r, r * .7, .0010 }, dark, t => 1.1, 5); }
            foreach (var (h, dx, high, dz) in new[] { (.880, -.200, 1.330, .010), (.940, .185, 1.310, .040), (.960, .010, 1.300, .190), (1.040, .020, 1.420, -.030) }) { var o = Mid(h); m.Stick(new[] { o, C(o[0] + dx * .35, h + (high - h) * .30, o[2] + dz * .35), C(o[0] + dx, high, o[2] + dz) }, new[] { .0230, .0170, .0070 }, bark, t => .86, 7); }
        }
        // the school's bell, which swings about its yoke (its own space: it hangs from y 0)
        internal static bool Schoolbell(Sculpt m, Sculpt.Part q)
        {
            if (q.Faces == 32) { Turn(m, new[,] { { .0560, -.1360 }, { .0720, -.1420 }, { .0755, -.1330 }, { .0620, -.1080 }, { .0520, -.0740 }, { .0460, -.0440 }, { .0300, -.0240 }, { .0120, -.0190 }, { .0110, -.0040 }, { 0, -.0040 } }, 20, (k, w) => Lit(LEAFGOLD, k == 1 ? .70 : k == 4 ? .84 : 1)); return true; }
            if (q.Faces == 20) { m.Stick(new[] { C(0, -.0500, 0), C(0, -.1480, 0) }, Even(2, .0055), WROUGHT, t => 1.2, 5); Orb(m, C(0, -.1530, 0), .0160, .0160, .0160, t => Lit(WROUGHT, 1.4), 9, 6); return true; }
            return false;
        }

        // ---- what comes in the place of this part of the shipyard (the ship and the logs: Core/Boathouse)
        internal static bool Shiphall(Sculpt m, Sculpt.Part q)
        {
            if (q.Faces != 12) return false; double x = q.Mid(0), y = q.Mid(1), z = q.Mid(2); int side = Math.Sign(x); bool At(double ax, double ay, double az, double e = .02) => Math.Abs(x - ax) < e && Math.Abs(y - ay) < e && Math.Abs(z - az) < e;
            if (At(0, 1.305, -1.15))
            {
                var r = new Roofing { AlongX = true, U0 = -1.560, U1 = 1.560, Mid = -1.150, Wide = .8050, Over = .075, End = .175, Eave = .9900, Top = 1.6450, Rgb = SHIPTILE, Bend = .12 }; Roofed(m, r, Laid.Beaver, 9, .155, LACEWOOD, 9501); foreach (int s in new[] { -1, 1 }) { Gablewall(m, r, s, 1.0000, Lit(PINEWOOD, .95), LACEWOOD, 9505 + s); Oculus(m, C(s * 1.5880, 1.2350, -1.1500), C(s, 0, 0), .0800); } return true;
            }
            if (At(0, 1.62, -1.15)) return true; if (Math.Abs(y - .51) < .01 && Math.Abs(Math.Abs(x) - 1.55) < .01) { Beam(m, C(x, .5200, z), C(.0480, .4700, .0480), LACEWOOD, 9511 + side * 2 + (z > -1 ? 1 : 0), 2, .25); return true; }
            // the gate: two leaves of boards in a frame with braces, straps and rings; they roll on a rail
            if (At(0, .43, -.33))
            {
                foreach (int s in new[] { -1, 1 })
                {
                    for (int k = 0; k < 5; k++) Beam(m, C(s * (.0720 + .1290 * k), .4550, -.3200), C(.0630, .3950, .0150), Lit(CURTAINTEAL, .90 + .22 * Sculpt.Dice(k + s * 7, 9521)), 9521 + k + s * 6, 1, .15); double a = s * .0120, b = s * .6480; double[] W(double u, double v) => C(u, v, -.3030); foreach (double h in new[] { .0860, .4500, .8200 }) Slat(m, W(a, h), W(b, h), C(0, 0, 1), .0230, .0110, LACEWOOD, 9535); foreach (double u in new[] { a + s * .022, b - s * .022 }) Slat(m, W(u, .0620), W(u, .8440), C(0, 0, 1), .0220, .0095, LACEWOOD, 9537);
                    Slat(m, W(b - s * .050, .1120), W(a + s * .050, .4260), C(0, 0, 1), .0170, .0080, LACEWOOD, 9539); Slat(m, W(b - s * .050, .7950), W(a + s * .050, .4760), C(0, 0, 1), .0170, .0080, LACEWOOD, 9540); m.Stick(new[] { C(s * .0480, .3900, -.2880), C(s * .0480, .3950, -.2700), C(s * .0480, .4800, -.2700), C(s * .0480, .4850, -.2880) }, Even(4, .0070), WROUGHT, t => 1.4, 6);
                    foreach (double u in new[] { .1600, .5000 }) { Slat(m, C(s * u, .7600, -.2900), C(s * u, .9000, -.2900), C(0, 0, 1), .0130, .0050, WROUGHT, 9541); Posed(m, C(s * u, .9080, -.2920), C(0, 0, 1), C(0, 1, 0), e => Turn(e, new[,] { { 0, -.0080 }, { .0330, -.0080 }, { .0330, .0080 }, { .0120, .0110 }, { 0, .0110 } }, 12, (k, w) => Lit(WROUGHT, 1.4))); }
                }
                return true;
            }
            if (At(0, .9, -.32)) { m.Stick(new[] { C(-.9000, .8720, -.2960), C(.9000, .8720, -.2960) }, Even(2, .0090), WROUGHT, t => 1.4, 6); Beam(m, C(0, .9560, -.3220), C(.8800, .0230, .0330), LACEWOOD, 9545, 3, .3); return true; }
            // the crane: a post in a stone foot, a jib with two wheels, a winch, a rope and its load of planks
            if (At(1.5, 1.15, .95))
            {
                Beam(m, C(x, 1.1800, z), C(.0500, 1.1200, .0500), OAKEN, 9551, 4, .3); foreach (double h in new[] { .4600, 1.5400, 2.0700 }) Beam(m, C(x, h, z), C(.0560, .0130, .0560), WROUGHT, 9552, 1, .2); Coping(m, C(x, 2.3000, z), .0620, .0620, .0120, .0450, OAKEN); for (int k = 0; k < 4; k++) { double a = k * Math.PI / 2 + Math.PI / 4; Slat(m, C(x + Math.Sin(a) * .2400, .1000, z + Math.Cos(a) * .2400), C(x + Math.Sin(a) * .0560, .4400, z + Math.Cos(a) * .0560), C(Math.Sin(a), .4, Math.Cos(a)), .0190, .0170, OAKEN, 9553 + k); }
                // the winch
                foreach (int s in new[] { -1, 1 }) Slat(m, C(x + s * .0620, .5600, z), C(x + s * .0620, .6000, z + .1350), C(s, 0, 0), .0180, .0110, OAKEN, 9557 + s); var axle = C(x, .6020, z + .1150); Ornaments.Bar(m, C(x - .0520, axle[1], axle[2]), C(x + .0520, axle[1], axle[2]), .0260, HONEYWOOD, 11); Ornaments.Bar(m, C(x - .0850, axle[1], axle[2]), C(x + .1050, axle[1], axle[2]), .0080, WROUGHT, 7); for (int k = 0; k < 5; k++) { var coil = new double[9][]; for (int i = 0; i < 9; i++) { double a = 2 * Math.PI * i / 8; coil[i] = C(x - .0300 + k * .0140, axle[1] + Math.Sin(a) * .0300, axle[2] + Math.Cos(a) * .0300); } m.Stick(coil, Even(9, .0070), HEMPEN, t => .9 + .1 * (k % 2), 4); }
                m.Stick(new[] { C(x + .1050, axle[1], axle[2]), C(x + .1050, axle[1] + .0700, axle[2] + .0500) }, Even(2, .0085), WROUGHT, t => 1.2, 6); Ornaments.Bar(m, C(x + .1000, axle[1] + .0700, axle[2] + .0500), C(x + .1650, axle[1] + .0700, axle[2] + .0500), .0110, HONEYWOOD, 8); m.Stick(new[] { C(x, axle[1] + .0200, axle[2] + .0280), C(x, 2.1500, 1.1000), C(x, 2.2100, 1.0750) }, Even(3, .0070), HEMPEN, t => 1, 5); return true;
            }
            if (At(1.5, 2.24, .42)) { Slat(m, C(x - .0260, 2.2200, 1.1500), C(x - .0260, 2.2200, -.2150), C(-1, 0, 0), .0330, .0130, OAKEN, 9561); Slat(m, C(x + .0260, 2.2200, 1.1500), C(x + .0260, 2.2200, -.2150), C(1, 0, 0), .0330, .0130, OAKEN, 9562); foreach (double at in new[] { 1.0750, -.1350 }) Posed(m, C(x, 2.2100, at), C(1, 0, 0), C(0, 1, 0), e => { Turn(e, new[,] { { 0, -.0110 }, { .0480, -.0110 }, { .0480, -.0060 }, { .0400, 0 }, { .0480, .0060 }, { .0480, .0110 }, { 0, .0110 } }, 16, (k, w) => Lit(PINEWOOD, .9)); Ornaments.Bar(e, C(0, -.0450, 0), C(0, .0450, 0), .0085, WROUGHT, 7); }); m.Stick(new[] { C(x, 2.2560, 1.0750), C(x, 2.2560, -.1350) }, Even(2, .0070), HEMPEN, t => 1, 5); return true; }
            if (At(1.5, 1.86, .6)) { Slat(m, C(x, 1.5700, .9200), C(x, 2.1950, .2900), C(1, 0, 0), .0270, .0250, OAKEN, 9565); return true; }
            if (At(1.5, 1.8, -.1)) { m.Stick(new[] { C(x, 2.2100, -.1000 - .0850), C(x, 1.5700, -.1850) }, Even(2, .0070), HEMPEN, t => 1, 5); Orb(m, C(x, 1.5600, -.1850), .0220, .0260, .0180, t => Lit(WROUGHT, 1.4), 9, 6); m.Stick(new[] { C(x, 1.5400, -.1850), C(x, 1.5100, -.1850), C(x + .0200, 1.4850, -.1850), C(x, 1.4680, -.1850), C(x - .0180, 1.4860, -.1850) }, new[] { .0075, .0080, .0080, .0075, .0040 }, WROUGHT, t => 1.4, 6); return true; }
            if (At(1.5, 1.36, -.1)) { for (int k = 0; k < 4; k++) Beam(m, C(x + .012 * (k % 3 - 1), 1.3250 + .0290 * (k / 2), -.1850 + (k % 2 == 0 ? -.0480 : .0480)), C(.2900 + .010 * k, .0130, .0450), Lit(PINEWOOD, .92 + .20 * Sculpt.Dice(k, 9571)), 9571 + k, 2, .4); foreach (int s in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) m.Stick(new[] { C(x, 1.4720, -.1850), C(x + s * .1500, 1.3720, -.1850 + b * .0960), C(x + s * .1500, 1.3090, -.1850 + b * .0980), C(x + s * .1500, 1.3070, -.1850) }, Even(4, .0050), HEMPEN, t => 1, 5); return true; }
            if (At(1.5, .06, .95)) { Beam(m, C(x, .0850, z), C(.2650, .0350, .2650), FIELDSTONE, 9581, 2, .5); Beam(m, C(x, .1350, z), C(.1250, .0350, .1250), Lit(FIELDSTONE, 1.08), 9582, 1, .4); return true; }
            // a stack of planks with laths between its layers, the lantern's post
            if (At(-1.45, .13, 1.72)) { for (int row = 0; row < 4; row++) { for (int k = 0; k < 3; k++) { int id = row * 3 + k; Beam(m, C(x + .024 * (Sculpt.Dice(id, 9591) - .5), .0920 + .0530 * row, z - .1480 + .1480 * k), C(.3150, .0165, .0680), Lit(PINEWOOD, .88 + .30 * Sculpt.Dice(id, 9592)), 9592 + id, 2, .4); } foreach (int s in new[] { -1, 1 }) Beam(m, C(x + s * .2000, .0660 + .0530 * row, z), C(.0140, .0095, .2100), OAKEN, 9605, 1, .2); } return true; }
            if (At(-1.45, .245, 1.72)) return true; if (At(-1, .2, .42)) { Beam(m, C(x, .2250, z), C(.0270, .1700, .0270), OAKEN, 9611, 2, .3); Beam(m, C(x, .0750, z), C(.0560, .0250, .0560), FIELDSTONE, 9612, 1, .4); return true; }
            return false;
        }
    }
}
