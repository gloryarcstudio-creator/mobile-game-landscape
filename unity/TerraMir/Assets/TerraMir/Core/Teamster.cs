// Step U990: the stable's horses, the cart and who drives it. On the page: boxes for the horses, a box of a cart, two flat straps for reins and a driver of three boxes. Here: the horses of the herd in coats
// of their own (a chestnut with white socks and a blaze, a dark bay in harness), whose legs walk (Core/Gait), a cart of boards with painted sides, shafts with a painted bow and its bell, wheels with an iron
// tyre, a driver who holds the reins, logs with a sack and stones, a heap of hay. Everything stands where it stood on the page: the head turns at Stable.HEAD, the wheels at Cart.WHEEL, the horse Cart.HORSE before
// the axle.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] DARKBAY = { .200, .082, .034 }, SORREL = { .420, .165, .052 }, SOCKS = { .84, .80, .74 }, CARTWOOD = { .430, .230, .088 }, BIRCHEN = { .580, .385, .175 }, BOWRED = { .600, .075, .045 }, CARTTEAL = { .045, .250, .235 }, HAYGOLD = { .640, .530, .190 }, HAYGREEN = { .400, .410, .120 };
        // half of how far apart a horse's feet are, across and along; how wide its leg is and how high its hip (Gait.Four)
        public const double FEET_X = .053, FEET_Z = .15, FEET_WIDE = .024, FEET_HIP = .275;

        // a horse without its head, in this coat; its shins as dark or as white as sock
        static void HorseOf(Sculpt m, double[] coat, double[] mane, double[] sock)
        {
            int from = m.Count; HorseSkin(m, true, COAT, BELLY); HorseTail(m, C(0, .414, -.200), .260, MANE, 1.7); Dyed(m, from, coat, mane); HorseShanks(m, y => Mix(sock, coat, Ease(.07, .15, y)), HOOF);
        }
        static void HeadOf(Sculpt m, double[] coat, double[] mane, double blaze)
        {
            int from = m.Count; HorseHead(m); Dyed(m, from, coat, mane); for (int k = from; k < m.Count; k++) if (Math.Abs(m.Pos[k * 3]) < .013 && m.Pos[k * 3 + 1] > .13 && m.Pos[k * 3 + 2] > .10 && m.Nor[k * 3 + 1] > .4 && m.Col[k * 3] > coat[0] * .5) { double on = Ease(.0125, .0065, Math.Abs(m.Pos[k * 3])) * Ease(.10, .112, m.Pos[k * 3 + 2]) * Ease(blaze + .010, blaze - .020, m.Pos[k * 3 + 2]); for (int i = 0; i < 3; i++) m.Col[k * 3 + i] += (SOCKS[i] - m.Col[k * 3 + i]) * on; }
        }
        static void PaddockHorse(Sculpt m) => HorseOf(m, SORREL, C(.150, .060, .022), SOCKS);
        static void PaddockHead(Sculpt m) => HeadOf(m, SORREL, C(.150, .060, .022), .212);

        // the horse in the shafts: its collar, the pad with its girth, the straps round its flanks
        static void CartHorse(Sculpt m)
        {
            HorseOf(m, DARKBAY, C(.026, .018, .014), C(.040, .026, .020)); var ring = new List<double[]>(); for (int k = 0; k <= 22; k++) { double a = 2 * Math.PI * (k % 22) / 22; ring.Add(C(.0700 * Math.Cos(a), .4050 + .0880 * Math.Sin(a), .1900 - .0200 * Math.Sin(a))); }
            m.Stick(ring, Even(23, .0140), LEATHER, t => 1.35, 8); var body = Barrel(true);
            foreach (int s in new[] { -1, 1 })
            {
                m.Stick(new[] { C(.0320 * s, .3260, .2140), C(.0800 * s, .3900, .2010), C(.0530 * s, .4740, .1840), C(.0180 * s, .5120, .1780) }, new[] { .0065, .0085, .0080, .0055 }, BIRCHEN, t => 1, 7); Orb(m, C(.0830 * s, .3900, .2010), .0070, .0070, .0070, y => BRASSY, 8, 5); Orb(m, C(.0700 * s, .4550, .1880), .0055, .0055, .0055, y => BRASSY, 7, 5);
                m.Stick(new[] { C(.0800 * s, .3850, .1950), C(.1000 * s, .3560, .1830), C(.1130 * s, .3400, .1800) }, Even(3, .0062), LEATHER, t => 1.1, 5);      // from the collar to its shaft
                // the trace along the flank and round the haunches, a strap over the croup that carries it, one down from the pad: they lie on the hide
                double[] On(double y, double z, double over = .0036) { var p = Skin(body, C(0, y, z), C(s, 0, 0)); p[0] += over * s; return p; } double[] Over(double x, double z) { var p = Skin(body, C(x * s, .36, z), C(0, 1, 0)); p[1] += .0030; return p; }
                m.Stick(new[] { On(.3800, .1700), On(.3660, .1300), On(.3620, .0900), On(.3600, .0350), On(.3580, -.0200), On(.3580, -.0700), On(.3580, -.1100), On(.3600, -.1500), On(.3620, -.1850), C(.0360 * s, .3620, -.2160), C(.0040 * s, .3620, -.2230) }, Even(11, .0050), LEATHER, t => 1.2, 5);
                m.Stick(new[] { On(.3590, -.1050), On(.3850, -.1070), On(.4080, -.1100, .0030), Over(.0480, -.1120), Over(.0240, -.1130), Over(0, -.1140) }, Even(6, .0046), LEATHER, t => 1.1, 5); m.Stick(new[] { C(.0600 * s, .4180, .0220), C(.0980 * s, .3700, .0400), C(.1140 * s, .3300, .0620) }, Even(3, .0050), LEATHER, t => 1.1, 5);
                for (int k = 0; k < 4; k++) { var o = On(.3590, .0600 - .0450 * k, .0070); Orb(m, o, .0032, .0050, .0050, y => BRASSY, 6, 4); }
            }
            Plate(m, 10, 3, (s, t) => { double a = (s * 2 - 1) * 1.02; return C(.0860 * Math.Sin(a), .3480 + .0890 * Math.Cos(a), -.0150 + .0600 * t); }, (s, t) => .0045, (s, t, up) => Lit(t < .2 || t > .8 || s < .06 || s > .94 ? SAFFRON : BOWRED, 1)); var girth = new List<double[]>();
            for (int k = 0; k <= 18; k++) { double a = 2 * Math.PI * (k % 18) / 18; girth.Add(C(.0840 * Math.Cos(a), .3450 + .0940 * Math.Sin(a), .0150)); } m.Stick(girth, Even(19, .0050), LEATHER, t => 1.1, 5);
        }
        // its head in a bridle; the reins run to the rings of the collar, which stand still while it nods
        static void CartHead(Sculpt m)
        {
            HeadOf(m, DARKBAY, C(.026, .018, .014), .150); Sized(m, C(0, -.3800, -.1667), 1.1111, 0, 0, q => BridledHorse(q, LEATHER, null)); foreach (int s in new[] { -1, 1 }) m.Stick(new[] { C(.0310 * s, .1160, .2220), C(.0530 * s, .0900, .1080), C(.0705 * s, .0360, .0180) }, Even(3, .0030), LEATHER, t => 1, 4);
        }

        static void CartBody(Sculpt m)
        {
            for (int k = 0; k < 5; k++) Beam(m, C(-.1680 + .0840 * k, .3000, 0), C(.0408, .0110, .2820), Lit(CARTWOOD, .80 + .26 * Sculpt.Dice(k, 9901)), 9903 + k, 3); Beam(m, C(0, .1700, 0), C(.2300, .0145, .0145), DARKWOOD, 9911, 2);
            foreach (int s in new[] { -1, 1 })
            {
                Beam(m, C(.1350 * s, .2770, -.0250), C(.0130, .0125, .2500), DARKWOOD, 9913 + s, 2); Beam(m, C(.1350 * s, .2250, 0), C(.0180, .0420, .0210), DARKWOOD, 9917 + s, 2); foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C(.1350 * s, .1800, .0170 * e), C(.1350 * s, .2650, .1300 * e) }, Even(2, .0065), WROUGHT, t => 1.4, 5);
                // the sides: a board, a painted one over it, a rail, four stakes with iron heads
                Beam(m, C(.2130 * s, .3460, 0), C(.0080, .0330, .2850), Lit(CARTWOOD, .92), 9921 + s, 2); Beam(m, C(.2130 * s, .4120, 0), C(.0080, .0300, .2850), CARTTEAL, 9925 + s, 2, .2); Beam(m, C(.2130 * s, .4500, 0), C(.0125, .0085, .2980), BIRCHEN, 9929 + s, 1);
                for (int k = 0; k < 4; k++) { double z = -.2500 + .1667 * k; Beam(m, C(.2265 * s, .3820, z), C(.0062, .0980, .0110), Lit(CARTWOOD, .74), 9933 + k * 2 + s, 1); Orb(m, C(.2330 * s, .3460, z), .0030, .0045, .0045, y => WROUGHT, 6, 4); if (k < 3) Posy(m, C(.2215 * s, .4120, z + .0833), C(s, 0, 0), .0200, k == 1 ? BOWRED : C(.92, .86, .72), BRASSY, 6); }
            }
            foreach (int e in new[] { -1, 1 }) { Beam(m, C(0, .3460, .2760 * e), C(.2040, .0330, .0080), Lit(CARTWOOD, .96), 9945 + e, 2); Beam(m, C(0, .4120, .2760 * e), C(.2040, .0300, .0080), CARTTEAL, 9949 + e, 2, .2); for (int k = -2; k <= 2; k++) Posy(m, C(.0750 * k, .4120, .2845 * e), C(0, 0, e), k == 0 ? .0230 : .0180, k % 2 == 0 ? C(.92, .86, .72) : BOWRED, BRASSY, 6); }
            // the seat with a cloth over it, and who drives
            Beam(m, C(0, .4680, .1900), C(.2180, .0095, .0520), Lit(CARTWOOD, 1.1), 9957, 3); Beam(m, C(0, .4830, .1900), C(.0900, .0065, .0530), BOWRED, 9959, 1); foreach (int e in new[] { -1, 1 }) Beam(m, C(.0700 * e, .4830, .1900), C(.0080, .0070, .0535), SAFFRON, 9961, 1);
            Sized(m, C(0, .4520, .1850), .80, 0, 0, q => { Somebody(q, 3, FigureShape.BEARD, C(.12, .27, .52), C(.17, .150, .140), C(.36, .20, .085), new Manner { ArmL = 1.00, ArmR = 1.00, OutL = -.12, OutR = -.12, LegL = 1.36, LegR = 1.30, Hip = -.030, Apart = .10 }); PeakedCap(q, .4340, .0800, C(.25, .125, .050)); });
        }
        // the bow over the horse's neck, on the horse and not on the cart, or it runs ahead of its head on a slope: red, with bands of yellow, posies at its top and a bell under it
        static void CartBow(Sculpt m)
        {
            const int PARTS = 13; double[] At(double t) { double a = Math.PI * (1 - t); return C(.1160 * Math.Cos(a) * (1 + .10 * Math.Sin(a)), .3300 + .3650 * Math.Pow(Math.Sin(a), .82), .1780); }
            for (int k = 0; k < PARTS; k++) { double a = (double)k / PARTS, b = (k + 1.0) / PARTS; bool band = k % 3 == 0; double r = band ? .0142 : .0128; m.Stick(new[] { At(a), At(a + (b - a) / 3), At(a + (b - a) * 2 / 3), At(b) }, Even(4, r), band ? GOLDEN : BOWRED, t => 1, 8); }
            foreach (int e in new[] { -1, 1 }) { foreach (double t in new[] { .33, .50, .67 }) { var p = At(t); Posy(m, C(p[0], p[1], p[2] + .0140 * e), C(0, 0, e), t == .50 ? .0200 : .0150, C(.92, .86, .72), BRASSY, 6); } m.Stick(new[] { C(.1080 * e, .3560, .1700), C(.1240 * e, .3420, .1800), C(.1080 * e, .3280, .1780) }, Even(3, .0070), LEATHER, t => 1.2, 5); }
            m.Stick(new[] { C(0, .6860, .1780), C(0, .6640, .1780) }, Even(2, .0026), LEATHER, t => 1, 4); Jingle(m, C(0, .6300, .1780));
        }
        // what goes from the cart to the horse, one long towards z: it is laid from End to End each frame (Runtime/StableView). A shaft, bent a little, and a rein that hangs
        static void CartShaft(Sculpt m) => m.Stick(new[] { C(0, 0, 0), C(0, -.0040, .2500), C(0, -.0060, .5000), C(0, -.0020, .7800), C(0, 0, 1) }, new[] { .0138, .0134, .0124, .0112, .0100 }, BIRCHEN, t => .92 + .10 * Math.Sin(t * 17), 8);
        static void CartRein(Sculpt m) => m.Stick(new[] { C(0, 0, 0), C(0, -.0180, .2000), C(0, -.0300, .5000), C(0, -.0220, .8000), C(0, 0, 1) }, Even(5, .0030), LEATHER, t => 1, 4);
        // where they are fixed on the cart and on the horse, on the right side (x is mirrored for the left one)
        public static readonly double[] SHAFT_FROM = { .1350, .2830, .1400 }, SHAFT_TO = { .1130, .3420, .2150 }, REIN_FROM = { .0510, .6100, .2560 }, REIN_TO = { .0705, .4560, .1880 };

        static void Jingle(Sculpt m, double[] o) => Posed(m, o, C(0, 1, 0), null, q => { Turn(q, new[,] { { .0170, .0030 }, { .0205, 0 }, { .0205, .0030 }, { .0160, .0120 }, { .0135, .0230 }, { .0100, .0310 }, { 0, .0350 } }, 14, (k, w) => Lit(BRASSY, k < 1 ? .5 : k < 3 ? 1.25 : .95 + .3 * Math.Pow(Math.Max(0, Math.Cos(w - .8)), 6))); Orb(q, C(0, -.0010, 0), .0050, .0060, .0050, y => WROUGHT, 7, 5); });

        // a wheel round x: felloes with an iron tyre, eight turned spokes, a red nave
        static void CartWheel(Sculpt m)
        {
            Posed(m, C(0, 0, 0), C(1, 0, 0), C(0, 1, 0), q =>
            {
                double[] felloe = C(.500, .290, .115); Turn(q, new[,] { { .1440, .0150 }, { .1440, -.0150 }, { .1440, -.0150 }, { .1680, -.0170 }, { .1680, -.0170 }, { .1680, .0170 }, { .1680, .0170 }, { .1440, .0150 } }, 32, (k, w) => Lit(felloe, (k < 2 ? .74 : 1) * ((int)Math.Floor(w / (2 * Math.PI) * 32 + .01) % 4 == 0 ? .72 : 1.02)));
                Turn(q, new[,] { { .1672, .0185 }, { .1672, -.0185 }, { .1672, -.0185 }, { .1750, -.0175 }, { .1750, -.0175 }, { .1750, .0175 }, { .1750, .0175 }, { .1672, .0185 } }, 32, (k, w) => Lit(WROUGHT, k > 3 && k < 6 ? 1.9 : 1.2));
                Turn(q, new[,] { { 0, -.0330 }, { .0140, -.0330 }, { .0160, -.0300 }, { .0160, -.0260 }, { .0270, -.0240 }, { .0320, -.0140 }, { .0340, 0 }, { .0320, .0140 }, { .0270, .0240 }, { .0160, .0260 }, { .0160, .0300 }, { .0140, .0330 }, { 0, .0330 } }, 16, (k, w) => k < 4 || k > 8 ? Lit(WROUGHT, 1.8) : k == 4 || k == 8 ? GOLDEN : BOWRED);
                for (int k = 0; k < 8; k++) { double a = Math.PI * k / 4, c = Math.Cos(a), s = Math.Sin(a); double[] P(double r) => C(r * c, 0, r * s); q.Stick(new[] { P(.0280), P(.0600), P(.1000), P(.1480) }, new[] { .0088, .0072, .0078, .0066 }, BOWRED, t => .95 + .1 * t, 7); }
            });
        }
        static void CartLogs(Sculpt m)
        {
            for (int k = 0; k < 4; k++) Timber(m, C(-.1520 + .1013 * k, .3580, -.2480 + .0120 * (k % 2)), C(-.1510 + .1013 * k, .3570, .1080 + .0100 * (k % 3)), .0470, .0430, 9971 + k); for (int k = 0; k < 3; k++) Timber(m, C(-.1010 + .1010 * k, .4370, -.2400 + .0140 * k), C(-.1000 + .1010 * k, .4350, .1000), .0440, .0410, 9977 + k);
            Sack(m, C(-.0750, .4720, -.1500), .0560, .1300, 3, C(.72, .56, .33)); Cobble(m, C(.0560, .5060, -.1500), .0430, .0350, .0400, C(.33, .33, .32), 9983); Cobble(m, C(.0350, .5020, -.0550), .0350, .0290, .0370, C(.40, .37, .33), 9985); m.Stick(new[] { C(-.2050, .4600, .0500), C(-.1200, .4860, .0500), C(0, .4900, .0500), C(.1200, .4860, .0500), C(.2050, .4600, .0500) }, Even(5, .0045), C(.60, .47, .26), t => .8 + .3 * Math.Abs(Math.Sin(t * 60)), 5);
        }
        // a heap of hay on o: blades and stalks over a lump, from this part of its height up; below it they would stick through whatever holds it
        static void HayHeap(Sculpt m, double[] o, double rx, double rz, double high, double from, int stalks, int seed)
        {
            Posed(m, o, C(0, 1, 0), C(0, 0, 1), q =>
            {
                double[,] row = { { .94, 0 }, { .965, .22 }, { .98, .48 }, { .88, .70 }, { .64, .875 }, { .35, .97 }, { 0, 1 } }, real = new double[7, 2]; for (int k = 0; k < 7; k++) { real[k, 0] = row[k, 0] * rx; real[k, 1] = row[k, 1] * high; } double Lump(double w, double up) => 1 + .045 * Math.Sin(w * 5 + up * 3 + seed) + .03 * Math.Sin(w * 9 - up * 5);
                Turn(q, real, 24, (k, w) => Lit(Mix(HAYGREEN, HAYGOLD, k / 6.0), .46 + .04 * k), (k, w) => Lump(w, row[k, 1]), rz / rx);
                for (int k = 0; k < stalks; k++)
                {
                    double t = (k + .5) / stalks, a = k * 2.39996, up = from + (.995 - from) * Math.Pow(t, .8), r = 0; for (int e = 1; e < 7; e++) if (up <= row[e, 1]) { double u = (up - row[e - 1, 1]) / (row[e, 1] - row[e - 1, 1]); r = row[e - 1, 0] + (row[e, 0] - row[e - 1, 0]) * u; break; }
                    r *= Lump(a, up); double own = Sculpt.Dice(k, seed), steep = .55 * Ease(.89, .52, up), w = a + 2.6 * (Sculpt.Dice(k, seed + 2) - .5); var g = Sculpt.Unit(C(Math.Cos(a) * (.25 + steep), 1.1 - steep, Math.Sin(a) * (.25 + steep))); var d = Sculpt.Unit(C(Math.Cos(w), .25 - 1.0 * steep * own, Math.Sin(w)));
                    Lock(q, C(r * .985 * rx * Math.Cos(a), up * high, r * .985 * rz * Math.Sin(a)), d, g, .0520 + .0520 * own, .0046 + .0040 * Sculpt.Dice(k, seed + 4), Mix(HAYGREEN, HAYGOLD, .15 + Sculpt.Dice(k, seed + 6)), .80 + .50 * Sculpt.Dice(k, seed + 8), .30, true);
                }
            });
        }
        static void CartHay(Sculpt m)
        {
            int from = m.Count; HayHeap(m, C(0, .3120, -.0780), .2020, .1940, .2700, .52, 620, 9987);
            for (int k = from; k < m.Count; k++) m.Pos[k * 3 + 2] = Math.Min(.1280, m.Pos[k * 3 + 2]);      // not into the driver's back
            for (int k = from; k < m.Count; k++) if (m.Pos[k * 3 + 1] < .4700) { m.Pos[k * 3] = Math.Max(-.2020, Math.Min(.2020, m.Pos[k * 3])); m.Pos[k * 3 + 2] = Math.Max(-.2650, m.Pos[k * 3 + 2]); }      // behind the boards
            foreach (double z in new[] { -.0900, .0500 }) { var rope = new List<double[]>(); for (int e = 0; e <= 14; e++) { double u = -1 + e / 7.0; rope.Add(C(.2060 * u, .4570 + .1330 * Math.Pow(Math.Max(0, 1 - Math.Pow(Math.Abs(u), 2.6)), .75) * (1 - Math.Abs(z) * .9), z - .0780)); } m.Stick(rope, Even(15, .0042), C(.62, .48, .26), t => .8 + .3 * Math.Abs(Math.Sin(t * 60)), 5); }
        }

        // what lies about the stable itself (Core/Fittings): on the page a ball for the hay on the rack and one in the loft, a box for the saddle on the fence, a drum for the pail, six boxes for the weathervane
        internal static bool StableYard(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), y = q.Mid(1), z = q.Mid(2); bool At(double a, double b, double c) => Math.Abs(x - a) < .03 && Math.Abs(y - b) < .03 && Math.Abs(z - c) < .03;
            if (q.Faces == 80 && At(-1.4, .5, -.35)) { HayHeap(m, C(x, .4480, z), .1900, .1050, .1500, .06, 330, 9997); return true; }
            if (q.Faces == 80 && At(.7, .9, -.4)) { HayHeap(m, C(x, .8650, z), .1180, .1000, .1250, .04, 230, 10007); return true; }
            if (q.Faces == 80 && At(.7, .773, -.47)) { var shoe = new List<double[]>(); for (int k = 0; k <= 14; k++) { double a = Math.PI * (1.18 + .64 * 2 * k / 14.0) - .14 * Math.PI; shoe.Add(C(x + .0480 * Math.Cos(a), y + .0520 * Math.Sin(a), -.4620)); } m.Stick(shoe, Even(15, .0105), TIN, t => 1, 6); return true; }
            if (q.Faces == 32 && At(1.75, .05, .45)) { Posed(m, C(x, 0, z), C(0, 1, 0), C(.4, 0, 1), e => { Pail(e, .0480, .0640, .1080, C(.44, .47, .50), .0640, .1750, 9999); Pool(e, .0580, .0860, C(.10, .32, .48)); }); return true; }
            if (At(-.15, .41, 1)) { Saddle(m, C(x, .3800, z)); return true; } if (At(-.08, .33, 1)) return true;
            if (q.Faces == 12 && Math.Abs(x + 1.1) < .14 && y > 1.7 && Math.Abs(z + 1.15) < .02) { if (q.Half(1) > .1) Vane(m, C(x, 1.6400, z)); return true; }
            return false;
        }
        // a saddle on a rail that runs along z: a cloth, the seat with its pommel and cantle, the flaps, the stirrups
        static void Saddle(Sculpt m, double[] o)
        {
            double Over(double s, double w, double f) { double a = Math.Abs(s * 2 - 1); return a < .45 ? w * Math.Sin(a / .45 * 1.571) : w + f * (a - .45); } double Down(double s, double r, double f) { double a = Math.Abs(s * 2 - 1); return a < .45 ? -r * (1 - Math.Cos(a / .45 * 1.571)) : -r - f * (a - .45); }
            Plate(m, 14, 5, (s, t) => C(o[0] + Math.Sign(s - .5) * Over(s, .0440, .0100), o[1] + .0220 + Down(s, .0260, .1450), o[2] - .1050 + .2100 * t), (s, t) => .0030, (s, t, up) => Lit(t < .10 || t > .90 || s < .07 || s > .93 ? SAFFRON : BOWRED, 1));
            Plate(m, 14, 8, (s, t) => C(o[0] + Math.Sign(s - .5) * Over(s, .0480, .0120), o[1] + .0300 + .0300 * Math.Pow(Math.Abs(t * 2 - 1), 3) * Ease(.75, .2, Math.Abs(s * 2 - 1)) + Down(s, .0260, .1050 * (.55 + .45 * Math.Sin(Math.PI * t))), o[2] - .0850 + .1700 * t), (s, t) => .0052, (s, t, up) => Lit(LEATHER, (up < 0 ? .8 : 1.9) + .25 * Math.Pow(Math.Abs(t * 2 - 1), 3)));
            foreach (int e in new[] { -1, 1 }) { double x = o[0] + .0610 * e; m.Stick(new[] { C(x - .0060 * e, o[1] - .0100, o[2] + .0050), C(x + .0020 * e, o[1] - .0900, o[2] + .0060) }, Even(2, .0050), LEATHER, t => 1.2, 4); var ring = new List<double[]>(); for (int k = 0; k <= 12; k++) { double a = 2 * Math.PI * (k % 12) / 12; ring.Add(C(x + .0020 * e, o[1] - .1130 + .0220 * Math.Sin(a), o[2] + .0060 + .0190 * Math.Cos(a))); } m.Stick(ring, Even(13, .0038), TIN, t => 1.1, 5); }
        }
        // a weathervane: a galloping horse of sheet iron over an arrow
        static void Vane(Sculpt m, double[] o)
        {
            double[] iron = C(.070, .066, .070); double[] P(double x, double y) => C(o[0] + x, o[1] + y, o[2]); Orb(m, P(0, .1580), .0120, .0120, .0120, t => Lit(GOLDEN, 1), 9, 6); m.Stick(new[] { P(0, 0), P(0, .2350) }, new[] { .0110, .0080 }, iron, t => 1, 7); m.Stick(new[] { P(-.1650, .1580), P(.1350, .1580) }, Even(2, .0060), iron, t => 1.1, 6);
            Plate(m, 2, 2, (s, t) => P(.1300 + .0620 * s, .1580 + (t - .5) * .0560 * (1 - s)), (s, t) => .0030, (s, t, up) => Lit(iron, 1.2)); Plate(m, 2, 2, (s, t) => P(-.1950 + .0550 * s, .1580 + (t - .5) * (.0640 - .0200 * s)), (s, t) => .0030, (s, t, up) => Lit(iron, 1.2));
            Orb(m, P(0, .2700), .0850, .0300, .0110, t => Lit(iron, 1.15), 14, 7); m.Stick(new[] { P(.0560, .2800), P(.0900, .3200), P(.1150, .3450) }, new[] { .0260, .0190, .0150 }, iron, t => 1.15, 8); m.Stick(new[] { P(.1080, .3480), P(.1400, .3350), P(.1620, .3200) }, new[] { .0150, .0120, .0085 }, iron, t => 1.15, 7); m.Stick(new[] { P(.1080, .3500), P(.1060, .3760) }, new[] { .0070, .0010 }, iron, t => 1.2, 5);
            foreach (var (x, a, b, c, d) in new[] { (.0600, .0480, -.0280, .0900, -.0200), (.0480, .0340, -.0420, .0620, -.0640), (-.0600, -.0420, -.0400, -.0880, -.0300), (-.0660, -.0140, -.0440, -.0440, -.0720) }) m.Stick(new[] { P(x, .2600), P(x + a, .2600 + b), P(x + c, .2600 + d) }, new[] { .0140, .0085, .0060 }, iron, t => 1.1, 6);
            m.Stick(new[] { P(-.0780, .2800), P(-.1200, .3000), P(-.1650, .2850), P(-.1900, .2650) }, new[] { .0090, .0150, .0120, .0030 }, iron, t => 1.2, 6); for (int k = 0; k < 5; k++) m.Stick(new[] { P(.0600 + .0110 * k, .3060 + .0120 * k), P(.0320 + .0100 * k, .3200 + .0110 * k) }, new[] { .0080, .0010 }, iron, t => 1.3, 4);
        }
    }
}
