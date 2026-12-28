// Step U1054: the houses of the boat station (what lies about them: Core/Boathouse). The page had a wedge for either roof, boxes for the bench, the trestles and the jetty, and a flat hole for the hatch
// where the boats are hired. Here come slates and tiles, gables with a round window and a hoist, corner boards on a course of stones, a weathervane with a sail, a shutter and a counter on brackets, a
// life ring, an old anchor under a lantern, a bench that one likes to sit on and planks on the jetty. The red walls, the doors, the windows, the deck, the boat and the awning stay.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        internal const int BOATSLATE = 0x5E6E7C, CABINTILE = 0x3F7FA6;

        // a ring of cork in white and red on its peg; at: its middle on the wall, n: outwards
        static void Lifebuoy(Sculpt m, double[] at, double[] n) => Posed(m, at, n, C(0, 1, 0), q => { for (int k = 0; k < 8; k++) { var arc = new double[5][]; for (int i = 0; i < 5; i++) { double w = 2 * Math.PI * (k + i / 4.0 + .25) / 8; arc[i] = C(Math.Cos(w) * .0780, 0, Math.Sin(w) * .0780); } q.Stick(arc, Even(5, k % 2 == 0 ? .0235 : .0245), k % 2 == 0 ? SAILWHITE : RINGRED, t => 1.05, 9); } q.Stick(new[] { C(0, -.020, .108), C(0, .018, .112) }, new[] { .0080, .0095 }, OAKEN, t => 1, 6); });
        // an anchor from an old ship that leans on something; G: across, how high, how far out
        static void Oldanchor(Sculpt m, Func<double, double, double, double[]> G, double size = 1)
        {
            double[] W(params double[] r) { for (int k = 0; k < r.Length; k++) r[k] *= size; return r; } var iron = Lit(WROUGHT, 1.35); m.Stick(new[] { G(0, .050, .06), G(0, .480, .06) }, W(.0210, .0160), iron, t => 1, 8); m.Stick(new[] { G(-.120, .420, .062), G(.120, .420, .062) }, W(.0140, .0140), OAKEN, t => 1, 7); var arm = new double[9][]; for (int k = 0; k <= 8; k++) { double w = Math.PI * (k / 8.0 - .5); arm[k] = G(Math.Sin(w) * .165, .200 - Math.Cos(w) * .150, .06); } m.Stick(arm, W(.0060, .0130, .0165, .0195, .0210, .0195, .0165, .0130, .0060), iron, t => 1, 7);
            foreach (int s in new[] { -1, 1 }) m.Stick(new[] { G(s * .120, .150, .06), G(s * .172, .222, .06) }, W(.0320, .0040), iron, t => 1.1, 4); var eye = new double[11][]; for (int k = 0; k <= 10; k++) { double w = 2 * Math.PI * k / 10; eye[k] = G(Math.Cos(w) * .034, .512 + Math.Sin(w) * .034, .06); } m.Stick(eye, Even(11, .0070 * size), iron, t => 1.1, 5);
        }
        // a rod with a boat under sail that turns with the wind; at: on the ridge, the boat sails along x
        static void Shipvane(Sculpt m, double[] at)
        {
            double x = at[0], y = at[1], z = at[2]; m.Stick(new[] { C(x, y - .0400, z), C(x, y + .3000, z) }, new[] { .0085, .0050 }, WROUGHT, t => 1.4, 6); Orb(m, C(x, y + .0700, z), .0190, .0190, .0190, h => LEAFGOLD, 10, 6); foreach (var (a, b) in new[] { (1.0, 0.0), (0.0, 1.0) }) { m.Stick(new[] { C(x - .0780 * a, y + .1080, z - .0780 * b), C(x + .0780 * a, y + .1080, z + .0780 * b) }, Even(2, .0042), WROUGHT, t => 1.4, 5); foreach (int s in new[] { -1, 1 }) Orb(m, C(x + s * .0780 * a, y + .1080, z + s * .0780 * b), .0085, .0085, .0085, h => LEAFGOLD, 7, 5); }
            double[] P(double u, double v, double o) => C(x + u, y + .1700 + v, z + o); foreach (int s in new[] { -1, 1 })
            {
                double o = s * .0050; var n = C(0, 0, s); Inlay(m, n, Lit(RINGRED, .9), 1, P(-.0900, .0220, o), P(-.0620, -.0100, o), P(.0580, -.0100, o), P(.1050, .0280, o), P(.0300, .0160, o)); Inlay(m, n, SAILWHITE, 1, P(.0060, .0260, o * 1.4), P(.0880, .0360, o * 1.4), P(.0060, .1420, o * 1.4)); Inlay(m, n, SAILWHITE, .95, P(-.0070, .0260, o * 1.4), P(-.0070, .1220, o * 1.4), P(-.0680, .0340, o * 1.4));
            }
            m.Stick(new[] { P(-.0900, .0220, 0), P(-.0620, -.0100, 0), P(.0580, -.0100, 0), P(.1050, .0280, 0) }, Even(4, .0052), Lit(RINGRED, .9), t => .9, 5);
        }

        // ---- what comes in the place of this part of the boat station; false: it stays
        internal static bool Boatshed(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), y = q.Mid(1), z = q.Mid(2); int side = Math.Sign(x); bool At(double ax, double ay, double az, double e = .02) => Math.Abs(x - ax) < e && Math.Abs(y - ay) < e && Math.Abs(z - az) < e;
            if (q.Faces == 40 && At(-1.05, 1.2, -.33)) return true;                                                                                                  // the page's round window
            if (Math.Abs(z + .93) < .01 && Math.Abs(x - .97) < .1 && Math.Abs(y - .42) < .1) { if (q.Faces == 100) Lifebuoy(m, C(.9450, .4350, -.9300), C(0, 0, 1)); return true; }
            if (q.Faces == 24 && Math.Abs(z - 1.9) < .01 && Math.Abs(y - .1) < .01) { Ornaments.Put(m, e => Turn(e, new[,] { { 0, 0 }, { .0320, 0 }, { .0320, .0080 }, { .0210, .0150 }, { .0195, .0520 }, { .0330, .0620 }, { .0345, .0720 }, { .0270, .0820 }, { 0, .0850 } }, 14, (k, w) => Lit(WROUGHT, k > 4 ? 1.9 : 1.4)), C(x, .0500, z), 1); return true; }
            if (q.Faces != 12) return false;
            // the red house: slates, boarded gables, the hoist, corners, stones
            if (At(-1.05, 1.255, -1.15))
            {
                var r = new Roofing { U0 = -1.8500, U1 = -.4500, Mid = -1.0500, Wide = .7500, Over = .1160, End = .1250, Eave = .9050, Top = 1.6000, Rgb = BOATSLATE, Bend = .12 }; Roofed(m, r, Laid.Beaver, 9, .130, SHED, 9901); foreach (int s in new[] { -1, 1 }) { Gablewall(m, r, s, .9150, BARN, SHED, 9905 + s); Oculus(m, C(-1.0500, 1.2000, s > 0 ? -.4300 : -1.8700), C(0, 0, s), .0850); }
                foreach (double a in new[] { -1.8000, -.3000 }) foreach (double b in new[] { -1.8500, -.4500 }) Beam(m, C(a, .4900, b), C(.0320, .3900, .0320), SHED, 9911 + (int)(a * 3 + b * 5), 2, .25); Walled(m, C(-1.8200, .0500, -1.8700), C(-.2800, .1300, -.4340), 1, .1700, FIELDSTONES, 9915, .0090);
                Beam(m, C(-1.0500, 1.4550, -.2900), C(.0230, .0260, .1700), OAKEN, 9921, 2, .3); Slat(m, C(-1.0500, 1.3300, -.4350), C(-1.0500, 1.4350, -.2700), C(1, 0, 0), .0130, .0130, OAKEN, 9922); Posed(m, C(-1.0500, 1.3850, -.1650), C(1, 0, 0), C(0, 1, 0), e => Turn(e, new[,] { { 0, -.0120 }, { .0360, -.0120 }, { .0360, -.0070 }, { .0270, 0 }, { .0360, .0070 }, { .0360, .0120 }, { 0, .0120 } }, 16, (k, w) => PINEWOOD)); m.Stick(new[] { C(-1.0500, 1.4350, -.1650), C(-1.0500, 1.3850, -.1650) }, Even(2, .0050), WROUGHT, t => 1.4, 5);
                foreach (var (a, low) in new[] { (-.1300, 1.0650), (-.2000, 1.2400) }) m.Stick(new[] { C(-1.0500, 1.3850, a), C(-1.0500, low, a) }, Even(2, .0055), HEMPEN, t => 1, 5); m.Stick(new[] { C(-1.0500, 1.0700, -.1300), C(-1.0500, 1.0450, -.1300), C(-1.0320, 1.0230, -.1300), C(-1.0500, 1.0060, -.1300), C(-1.0680, 1.0220, -.1300) }, new[] { .0080, .0085, .0085, .0075, .0040 }, WROUGHT, t => 1.4, 6);
                Shipvane(m, C(-1.0500, 1.6200, -1.1500)); double[] arm = C(-1.6620, .8250, -.3600); m.Stick(new[] { C(-1.6620, .8250, -.4550), arm }, new[] { .0085, .0070 }, WROUGHT, t => 1.3, 6); m.Stick(new[] { C(-1.6620, .7550, -.4550), C(-1.6620, .7950, -.4000), C(-1.6620, .8250, -.3800) }, Even(3, .0050), WROUGHT, t => 1.3, 5); Ornaments.Put(m, WatchLamp, C(arm[0], arm[1] - .0040 - HANGS * 1.4, arm[2]), 1.4);
                Oldanchor(m, (a, h, o) => C(-1.6620 + a * .82, .0750 + h * .82, -.3400 + o * .82 - h * .18), .82); return true;
            }
            if (At(-1.05, 1.23, -.345) || At(-1.05, 1.23, -1.955)) return true;
            // the house where boats are hired
            if (At(1.25, .885, -1.35))
            {
                var r = new Roofing { AlongX = true, U0 = .8000, U1 = 1.7000, Mid = -1.3500, Wide = .4000, Over = .0850, End = .0850, Eave = .6500, Top = 1.1000, Rgb = CABINTILE, Bend = .14 }; Roofed(m, r, Laid.Point, 6, .105, SHED, 9931); foreach (int s in new[] { -1, 1 }) { Gablewall(m, r, s, .6550, C(.80, .74, .60), SHED, 9935 + s); foreach (double b in new[] { -1.7500, -.9500 }) Beam(m, C(s > 0 ? 1.7000 : .8000, .3700, b), C(.0250, .2850, .0250), SHED, 9941 + s, 2, .25); }
                Walled(m, C(.7850, .0500, -1.7650), C(1.7150, .1150, -.9400), 1, .1500, FIELDSTONES, 9945, .0090); return true;
            }
            if (At(1.32, .44, -.94))
            {
                Tooth(m, C(x, y, z), q.Half(0), q.Half(1), q.Half(2), C(.045, .032, .022)); double a = q.Lo[0], b = q.Hi[0], low = q.Lo[1], high = q.Hi[1], face = q.Hi[2]; Slat(m, C(a - .012, high + .010, face), C(b + .012, high + .010, face), C(0, 0, 1), .0150, .0080, SHED, 9951); foreach (double u in new[] { a - .008, b + .008 }) Slat(m, C(u, low, face), C(u, high, face), C(0, 0, 1), .0120, .0075, SHED, 9952);
                for (int k = 0; k < 3; k++) Beam(m, C(b + .0480 + .0330 * k, y, face - .0010), C(.0155, .1180, .0070), Lit(CURTAINTEAL, .9 + .2 * Sculpt.Dice(k, 9953)), 9954 + k, 1, .2); foreach (double h in new[] { low + .045, high - .045 }) Slat(m, C(b + .0330, h, face + .0080), C(b + .1300, h, face + .0080), C(0, 0, 1), .0100, .0040, SHED, 9957);      // the shutter stands open
                foreach (double u in new[] { a + .06, b - .06 }) m.Stick(new[] { C(u, low + .12, face + .001), C(u, low + .050, face + .001) }, Even(2, .0040), C(.20, .14, .09), t => 1, 4); return true;
            }
            if (At(1.32, .31, -.89))
            {
                Beam(m, C(x, .3100, -.8850), C(.2850, .0130, .0750), HONEYWOOD, 9961, 2, .35); foreach (int s in new[] { -1, 1 }) Slat(m, C(x + s * .2100, .1900, -.9400), C(x + s * .2100, .2970, -.8350), C(s, 0, 0), .0120, .0110, SHED, 9962 + s);
                Ornaments.Put(m, e => Turn(e, new[,] { { 0, 0 }, { .0260, 0 }, { .0270, .0060 }, { .0230, .0080 }, { .0220, .0170 }, { .0150, .0270 }, { .0045, .0300 }, { .0045, .0350 }, { .0065, .0390 }, { 0, .0420 } }, 14, (k, w) => k < 3 ? OAKEN : Lit(LEAFGOLD, .92 + .4 * Math.Pow(Math.Max(0, Math.Cos(w - .9)), 6))), C(1.4900, .3230, -.8750), 1); for (int k = 0; k < 3; k++) Beam(m, C(1.1700 + .003 * k, .3250 + .0042 * k, -.8800), C(.0420, .0020, .0280), Lit(SAILWHITE, 1 - .08 * k), 9965 + k, 1, .1); return true;
            }
            // the bench, the trestles, the jetty
            if (z > .4 && z < .6 && x < -.9 && x > -1.5) { if (q.Half(1) < .03 && q.Half(0) > .25) Ornaments.Put(m, VillageBench, C(-1.2000, .0780, .5400), 1); return true; }
            if (Math.Abs(y - .14) < .01 && q.Half(0) < .02 && x > 0 && x < .4) return true; if (Math.Abs(y - .3) < .005 && Math.Abs(x - .2) < .01 && q.Half(0) > .16) { Beam(m, C(x, .3000, z), C(.1900, .0200, .0270), OAKEN, 9971, 2, .4); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) Slat(m, C(x + a * .1600, .0600, z + b * .0750), C(x + a * .1350, .2900, z + b * .0120), C(a, 0, 0), .0145, .0120, OAKEN, 9972 + a + b); return true; }
            if (At(.5, .025, 1.5)) { for (int k = 0; k < 9; k++) Beam(m, C(.5000 + .012 * (Sculpt.Dice(k, 9981) - .5), .0350, .9850 + .1170 * k + .0500), C(.2260, .0150, .0550), Lit(BOARD, .84 + .30 * Sculpt.Dice(k, 9982)), 9983 + k, 3, .4); foreach (int s in new[] { -1, 1 }) Slat(m, C(.5000 + s * .1700, .0050, .9700), C(.5000 + s * .1700, .0050, 2.0200), C(s, 0, 0), .0180, .0180, OAKEN, 9993 + s); return true; }
            if (Math.Abs(x - .5) < .01 && y > .05 && y < .06 && z > 1) return true;
            return false;
        }
    }
}
