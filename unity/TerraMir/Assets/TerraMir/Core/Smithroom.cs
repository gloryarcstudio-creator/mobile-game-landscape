// Step U1226 (Core/Rooms, Core/Smiths): a look into the smithy. The boarded shop behind and the awning before it are one hall whose front is open: before the smith the brick forge with its bellows, in the middle the anvil and the tub of water,
// on the left under the window the bench with the vice, on the back wall the board on whose hooks the finished things hang. What moves is shaped by itself: the piece of iron in five stages for each of the three things that are forged, the
// tongs, the hammer, the file, the lid and the leather of the bellows, the glow of the coals. In the room's own frame: u to the right, w to the front.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Rooms
    {
        public const string IRONWORKS = "bld_tools"; public const double SMITHYARD = .06, BAYFROM = .226;      // what stands before the awning farther away than this stays: the anvil and the grindstone of the yard; as far as BAYFROM the side walls are boarded, before it they are open
        // how high the coals, the anvil, the vice, the water, the bench and the child's crate are; the hinge of the bellows, how long they are, how high the lever's pivot is
        public const double COALY = .190, ANVILY = .200, VICEY = .206, WATERY = .066, FORGEBENCH = .150, CRATEY = .092, BLASTLONG = .235, LEVERY = .292, LEVERLONG = .200, RODAT = .110;
        public static readonly double[] FORGEAT = { -.400, .325 }, ANVILAT = { .220, .190 }, QUENCHAT = { .372, .120 }, VICEAT = { -.466, -.200 }, BARSAT = { -.530, .105 }, CHESTAT = { -.500, -.392 }, IRONCAT = { -.500, .122, -.390 }, KIDCRATE = { -.215, -.398 }, BLASTAT = { -.226, .105, .325 }, LEVERAT = { -.012, .435 }, NAILCAN = { -.095, -.150 };
        public static readonly double[][] NAILSAT = { new[] { -.225, -.150 }, new[] { -.185, -.185 }, new[] { -.205, -.115 } };
        public const int HOOKS = 8; static readonly int[] HOOKORDER = { 1, 2, 5, 6, 0, 3, 4, 7 };
        // where the k-th finished thing hangs: two rows of four, the middle ones first
        public static double[] Hookspot(int k) { int h = HOOKORDER[k]; return new[] { -.010 + .105 * (h % 4), h < 4 ? .428 : .292, -.468 + .034 }; }
        // the forge, the anvil, the vice, the things on the wall: what can be touched
        public static readonly double[][] IRONSIGHTS = { new[] { FORGEAT[0] + .05, .230, FORGEAT[1] }, new[] { ANVILAT[0], .230, ANVILAT[1] }, new[] { VICEAT[0] + .02, .230, VICEAT[1] }, new[] { .150, .340, -.440 } };
        static Plan Smithhall() { var p = new Plan { Model = IRONWORKS, Irons = true, Floor = .030, U0 = -.750, U1 = .550, W0 = -.700, W1 = .320, Door = .520 }; foreach (int side in new[] { 0, 1 }) p.Windows.Add(new[] { side, -.350, .310, .090, .100 }); Lay(p); return p; }
    }

    public static partial class Herds
    {
        // ---- the hall: flags on the floor, dark with soot round the fire; walls of stone below and boards above; the front is a beam on two posts
        static void Smithfloor(Sculpt m, Rooms.Plan p)
        {
            double a = p.A + .004, b = p.B + .004; int f = m.Count; foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) m.Corner(C(a * s, -.0090, b * e), C(0, 1, 0), MORTARED, .45); m.Face(f, f + 1, f + 3); m.Face(f, f + 3, f + 2); const int ROWS = 8; double half = b / ROWS;
            double Soot(double u, double w) => 1 - .50 * Math.Exp(-Math.Pow(TerraMath.JsHypot(u - Rooms.FORGEAT[0], w - Rooms.FORGEAT[1]) / .230, 2)) - .24 * Math.Exp(-Math.Pow(TerraMath.JsHypot(u - Rooms.ANVILAT[0], w - Rooms.ANVILAT[1]) / .160, 2));
            for (int r = 0; r < ROWS; r++)
            {
                double z = -b + half * (2 * r + 1), at = -a; for (int k = 0; at < a - .001; k++) { double l = .115 + .085 * Sculpt.Dice(r * 9 + k, 13001); if (a - at - l < .075) l = a - at; double own = Sculpt.Dice(r * 9 + k, 13002), u = at + l / 2; var c = Mix(FIELDSTONE, own < .35 ? C(.430, .330, .235) : C(.330, .345, .350), .20 + .45 * Sculpt.Dice(r * 9 + k, 13003)); Beam(m, C(u, -.0090 - .0014 * own, z), C(l / 2 - .0017, .0085, half - .0017), Lit(c, (.86 + .26 * own) * Soot(u, z)), 13010 + r * 9 + k, 1, .5); at += l; }
            }
            // the sill of stones under the open front and at both sides of the awning
            void Sill(double u0, double w0, double u1, double w1, int n, int seed) { bool x = Math.Abs(u1 - u0) > Math.Abs(w1 - w0); for (int k = 0; k < n; k++) { double t0 = (double)k / n, t1 = (k + 1.0) / n, h = (x ? Math.Abs(u1 - u0) : Math.Abs(w1 - w0)) / n / 2 - .0016; Beam(m, C(u0 + (u1 - u0) * (t0 + t1) / 2, -.0260, w0 + (w1 - w0) * (t0 + t1) / 2), x ? C(h, .0245, .0250) : C(.0250, .0245, h), Lit(FIELDSTONE, .84 + .28 * Sculpt.Dice(k, seed)), seed + k, 1, .6); } }
            Sill(-a - .046, b + .027, a + .046, b + .027, 9, 13090); foreach (int e in new[] { -1, 1 }) Sill(e * (a + .023), Rooms.BAYFROM, e * (a + .023), b, 2, 13104 + e * 3);
        }
        static void Smithwall(Sculpt m, Rooms.Plan p, int side)
        {
            double half = side < 2 ? p.B : p.A, tall = Rooms.TALL, end = side < 2 ? Rooms.BAYFROM : half; int seed = 13200 + side * 220; const double PLINTH = .165;
            if (side == 2)
            {
                Wallbeam(m, p, 2, 0, tall - .024, -.0210, half + .036, .0230, .0190, Lit(OAKEN, 1.2), seed, 3, .3); foreach (int e in new[] { -1, 1 }) Slat(m, Onwall(p, 2, e * (half + .004), .440, -.0210), Onwall(p, 2, e * (half - .150), tall - .046, -.0210), C(0, 0, 1), .0120, .0110, Lit(OAKEN, 1.1), seed + 2 + e);
                for (int k = 0; k < 5; k++) Posed(m, Onwall(p, 2, -.36 + .18 * k, tall - .036, .0010), Inward(2), C(1, 0, 0), q => Horseshoe(q, Lit(BURNISH, .7 + .1 * (k % 3)))); return;
            }
            double Shade(double s, double y) { double soot = side == 1 ? .30 * Math.Exp(-Math.Pow((s - .300) / .24, 2)) : side == 3 ? .12 * Ease(.35, .64, y) : 0; return (.80 + .20 * Ease(0, .10, half - Math.Abs(s))) * (.86 + .14 * Ease(0, .16, y)) * (1 - soot); }
            void Clipped(double y0, double y1, Action<double, double, double, double> piece) => Roundholes(p, side, y0, y1, (s0, s1, a, b) => { s1 = Math.Min(s1, end); if (s1 - s0 > .001) piece(s0, s1, a, b); });
            Clipped(0, tall, (s0, s1, y0, y1) => Wallpiece(m, p, side, s0, s1, y0, y1, -.0030, (s, y) => Lit(y < PLINTH ? MORTARED : DARKWOOD, .6 * Shade(s, y)), .3));
            // three courses of field stones
            for (int r = 0; r < 3; r++) { double at = -half, high = PLINTH / 3, y = high * (r + .5); for (int k = 0; at < end - .001; k++) { double l = .070 + .070 * Sculpt.Dice(r * 23 + k, seed + 1); if (end - at - l < .045) l = end - at; double s = at + l / 2, own = Sculpt.Dice(r * 23 + k, seed + 2); Wallbeam(m, p, side, s, y, -.0010, l / 2 - .0018, high / 2 - .0018, .0085 + .0035 * own, Lit(Mix(FIELDSTONE, own < .3 ? C(.440, .320, .220) : C(.300, .320, .335), .25 + .40 * Sculpt.Dice(k, seed + 3 + r)), (.84 + .30 * own) * Shade(s, y)), seed + 10 + r * 23 + k, 1, .7); at += l; } }
            int n = (int)Math.Round((end + half) / .068); double wide = (end + half) / n / 2;
            for (int k = 0; k < n; k++)
            {
                double s = -half + wide * (2 * k + 1), light = .86 + .24 * Sculpt.Dice(seed + k, 4); void Board(double y0, double y1, int e) { if (y1 - y0 > .01) Wallbeam(m, p, side, s, (y0 + y1) / 2, .0010, wide - .0012, (y1 - y0) / 2, .0045, Lit(Mix(HONEYWOOD, PINEWOOD, .30 * Sculpt.Dice(k, seed + 5)), light * Shade(s, (y0 + y1) / 2)), seed + 90 + k * 3 + e, 2, .4); }
                double at = PLINTH; foreach (var h in p.Holes[side]) if (s + wide > h[0] && s - wide < h[1]) { Board(at, h[2] - .004, 0); at = h[3] + .004; } Board(at, tall, 1);
            }
            double mid = (end - half) / 2, long1 = (end + half) / 2; Wallbeam(m, p, side, mid, PLINTH + .003, .0080, long1, .0090, .0110, Lit(OAKEN, 1.15), seed + 170, 3, .3); Wallbeam(m, p, side, mid, tall - .018, .0100, long1, .0170, .0115, Lit(OAKEN, 1.15), seed + 171, 3, .3);
            foreach (double s in side < 2 ? new[] { -half + .018, end - .016 } : new[] { -half + .018, -.090, half - .018 }) Wallbeam(m, p, side, s, (PLINTH + tall) / 2, .0100, .0160, (tall - PLINTH) / 2, .0130, Lit(OAKEN, 1.2), seed + 172 + (int)(s * 40), 3, .35);
            foreach (var h in p.Holes[side]) Roomwindow(m, p, side, h, OAKEN, seed);
            if (side < 2)      // where the boards end stands a post; from there a beam goes on to the front
            {
                Wallbeam(m, p, side, end + .016, tall / 2, -.0180, .0180, tall / 2, .0200, Lit(OAKEN, 1.2), seed + 180, 3, .35); Wallbeam(m, p, side, (end + half) / 2 + .02, tall - .024, -.0210, (half - end) / 2, .0230, .0190, Lit(OAKEN, 1.2), seed + 181, 3, .3); Slat(m, Onwall(p, side, end + .030, .500, -.0210), Onwall(p, side, end + .130, tall - .046, -.0210), Inward(side), .0110, .0110, Lit(OAKEN, 1.1), seed + 182);
            }
            Smithhangings(m, p, side);
        }
        static void Smithcap(Sculpt m, Rooms.Plan p, int side)
        {
            double half = (side < 2 ? p.B : p.A) + Rooms.THICK + .012, t = Rooms.THICK / 2, end = side < 2 ? Rooms.BAYFROM + .036 : half; int n = side < 2 ? 2 : 3; double from = -half, wide = (end - from) / n; for (int k = 0; k < n; k++) Wallbeam(m, p, side, from + wide * (k + .5), 0, -t - .003, wide / 2 - .0004, .0070, t + .010, Lit(OAKEN, 1.35), p.Seed + side * 7 + k);
        }
        // what hangs on the walls: the board with its hooks and the lamp behind, tools over the bench, an apron, a wheel's rim on the right
        static void Smithhangings(Sculpt m, Rooms.Plan p, int side)
        {
            int seed = 13900 + side * 40; var n = Inward(side); void Hung(double s, double y, double d, double[] up, Action<Sculpt> draw, double size) => Ornaments.Put(m, q => Posed(q, C(0, 0, 0), up, n, draw), Onwall(p, side, s, y, d), size);
            if (side == 3)
            {
                const double S0 = -.066, S1 = .362; for (int k = 0; k < 4; k++) Wallbeam(m, p, 3, (S0 + S1) / 2, .216 + .0700 * k, .0190, (S1 - S0) / 2, .0340, .0050, Lit(k % 2 == 0 ? HONEYWOOD : OAKEN, 1.35 + .1 * (k % 3)), seed + k, 2, .35); foreach (double y in new[] { .176, .466 }) Wallbeam(m, p, 3, (S0 + S1) / 2, y, .0200, (S1 - S0) / 2 + .010, .0075, .0085, Lit(LAGOON, 1.35), seed + 5, 1, .3);
                foreach (double s in new[] { S0 - .002, S1 + .002 }) Wallbeam(m, p, 3, s, .321, .0200, .0080, .1450, .0085, Lit(LAGOON, 1.35), seed + 6, 1, .3); for (int k = 0; k < Rooms.HOOKS; k++) { var h = Rooms.Hookspot(k); m.Stick(new[] { C(h[0], h[1] + .0060, h[2] - .0150), C(h[0], h[1] + .0010, h[2] - .0020), C(h[0], h[1] - .0010, h[2] + .0040), C(h[0], h[1] + .0060, h[2] + .0085) }, new[] { .0026, .0024, .0022, .0014 }, BURNISH, t => .8, 6); Dab(m, C(h[0], h[1] + .0070, h[2] - .0092), C(0, 0, 1), .0062, Lit(WROUGHT, 1.4)); }
                // the lantern on its bracket, over the child's crate
                m.Stick(new[] { Onwall(p, 3, -.330, .430, .006), Onwall(p, 3, -.330, .446, .040), Onwall(p, 3, -.330, .436, .066) }, Even(3, .0034), WROUGHT, t => 1.5, 6); var at = Smithlamp(p); m.Stick(new[] { C(at[0], at[1] + .0480, at[2]), C(at[0], .4360, at[2]) }, Even(2, .0016), WROUGHT, t => 1.6, 5); Ornaments.Put(m, q => Forgedlantern(q, true), C(at[0], at[1] + .0500, at[2]), 1);
                // an anvil's emblem and crossed hammers over the board, in brass
                foreach (int e in new[] { -1, 1 }) { double s = (S0 + S1) / 2; m.Stick(new[] { Onwall(p, 3, s - e * .052, .506, .0200), Onwall(p, 3, s + e * .036, .574, .0200) }, new[] { .0044, .0040 }, HONEYWOOD, t => 1.3, 7); Posed(m, Onwall(p, 3, s + e * .036, .574, .0210), C(e * .088, .068, 0), C(0, 0, 1), q => Beam(q, C(0, .0020, 0), C(.0180, .0085, .0085), Lit(BURNISH, 1.1), seed + 12 + e, 1, .6)); } return;
            }
            if (side == 1)
            {
                // over the bench beside the window: tongs, hammers, a rasp on a rail; behind it the apron
                Wallbeam(m, p, 1, .080, .432, .0170, .100, .0095, .0060, Lit(OAKEN, 1.45), seed, 2, .3); for (int k = 0; k < 4; k++) { double s = .004 + .050 * k; m.Stick(new[] { Onwall(p, 1, s, .436, .020), Onwall(p, 1, s, .436, .034) }, Even(2, .0024), WROUGHT, t => 1.6, 5); }
                Hung(.004, .4360, .0300, C(0, 0, 0.0001), q => { }, 1); Posed(m, Onwall(p, 1, .004, .3260, .0280), C(1, 0, 0), C(0, 1, 0), Smithtongs); Posed(m, Onwall(p, 1, .054, .4380, .0290), C(0, 0, 1), C(0, -1, 0), Smithhammer); Posed(m, Onwall(p, 1, .104, .4380, .0290), C(0, 0, 1), C(0, -1, 0), q => Ornaments.Put(q, Smithfile, C(0, 0, .0300), 1)); Posed(m, Onwall(p, 1, .154, .3260, .0280), C(1, 0, 0), C(0, 1, 0), q => Ornaments.Put(q, Smithtongs, C(0, 0, 0), .92));
                m.Stick(new[] { Onwall(p, 1, -.360, .462, .004), Onwall(p, 1, -.360, .456, .024), Onwall(p, 1, -.360, .466, .030) }, Even(3, .0030), WROUGHT, t => 1.6, 5);
                Sail(m, 12, 10, (a, t) => { double x = 2 * a - 1, wide = t < .34 ? .026 + .030 * Ease(.18, .34, t) : .056 + .006 * t; return Onwall(p, 1, -.360 + x * wide, .456 - .210 * t - .010 * (1 - t) * x * x, .0200 + .0060 * Math.Cos(x * 5) * t + .004 * t); }, (a, t) => .0014, (a, t, up) => Lit(LEATHER, (1.25 + .20 * Math.Cos((2 * a - 1) * 5)) * (t > .46 && t < .49 && Math.Abs(a - .5) < .32 ? .6 : 1)));
                return;
            }
            // the right wall: the rim of a wheel that waits for its tyre, a shelf with tins, a horseshoe over it
            { double s = .066, r = .1080, d = .0260; var ring = new double[27][]; for (int k = 0; k < 27; k++) { double w = 2 * Math.PI * k / 26; ring[k] = Onwall(p, 0, s + r * Math.Cos(w), .1140 + r * Math.Sin(w), d + .0200 - .0330 * (.5 + .5 * Math.Sin(w))); } m.Stick(ring, Even(27, .0068), Lit(OAKEN, 1.5), t => 1, 8); var tyre = new double[27][]; for (int k = 0; k < 27; k++) { double w = 2 * Math.PI * k / 26, q = r + .0062; tyre[k] = Onwall(p, 0, s + q * Math.Cos(w), .1140 + q * Math.Sin(w), d + .0200 - .0330 * (.5 + .5 * Math.Sin(w))); } m.Stick(tyre, Even(27, .0036), Lit(BURNISH, .7), t => 1, 6);
                for (int k = 0; k < 8; k++) { double w = Math.PI * k / 4 + .2; m.Stick(new[] { Onwall(p, 0, s + .012 * Math.Cos(w), .1140 + .012 * Math.Sin(w), d + .0040), Onwall(p, 0, s + r * Math.Cos(w), .1140 + r * Math.Sin(w), d + .0200 - .0330 * (.5 + .5 * Math.Sin(w))) }, new[] { .0050, .0036 }, HONEYWOOD, t => 1.2, 6); } Orb(m, Onwall(p, 0, s, .1140, d + .0060), .0150, .0170, .0170, y => Lit(OAKEN, 1.4), 12, 7); Orb(m, Onwall(p, 0, s, .1140, d + .0190), .0070, .0070, .0070, y => Lit(BURNISH, 1.1), 9, 6); }
            Wallbeam(m, p, 0, .078, .3860, .0340, .0980, .0055, .0300, Lit(HONEYWOOD, 1.2), seed, 2, .3); foreach (double s in new[] { -.004, .160 }) Slat(m, Onwall(p, 0, s, .3320, .0080), Onwall(p, 0, s, .3800, .0480), C(0, 0, 1), .0060, .0050, Lit(OAKEN, 1.3), seed + 2); int tin = 0; foreach (double s in new[] { .010, .056, .098, .146 }) { var o = Onwall(p, 0, s, .3915, .0340); var c = new[] { LAGOON, BUTTERCUP, ROOMROSE, TINNED }[tin++]; double r = .0170 - .0020 * (tin % 2), h = .0400 - .0070 * (tin % 3); Turn(m, new[,] { { 0, 0 }, { r, 0 }, { r, h * .82 }, { r * 1.06, h * .82 }, { r * 1.06, h }, { r * .4, h * 1.06 }, { 0, h * 1.06 } }, 14, (k, w) => k < 3 ? Lit(c, 1.25) : Lit(TINNED, 1.1), o); }
            Posed(m, Onwall(p, 0, .078, .4980, .0160), n, C(0, -1, 0), q => Horseshoe(q, Lit(BURNISH, 1.1)));
        }
        // where the lantern's flame is
        static double[] Smithlamp(Rooms.Plan p) => C(-.330, .372, -p.B + .066);

        // ---- the things in it
        static void Smithbench1(Sculpt m, int seed)
        {
            double u0 = -.536, w0 = -.140, y = Rooms.FORGEBENCH; const double HU = .0680, HW = .1640; for (int k = 0; k < 3; k++) Beam(m, C(u0 - .0450 + .0450 * k, y - .0110, w0), C(.0221, .0110, HW), Lit(OAKEN, 1.35 + .12 * (k % 2)), seed + k, 3, .35); foreach (int e in new[] { -1, 1 }) { foreach (int s in new[] { -1, 1 }) Beam(m, C(u0 + s * (HU - .0150), (y - .022) / 2, w0 + e * (HW - .0260)), C(.0120, (y - .022) / 2, .0130), Lit(OAKEN, 1.1), seed + 5 + e + 2 * s, 3, .35); Beam(m, C(u0, .1130, w0 + e * (HW - .0260)), C(HU - .026, .0130, .0070), Lit(OAKEN, 1.1), seed + 11 + e, 2, .3); } Beam(m, C(u0, .0420, w0), C(HU - .0160, .0050, HW - .0260), Lit(HONEYWOOD, 1.0), seed + 14, 2, .3);
            // the leg vice at the front edge: two jaws, a screw with its bar, in it the hinge that is being filed
            double vu = Rooms.VICEAT[0], vw = Rooms.VICEAT[1], vy = Rooms.VICEY; Beam(m, C(vu + .0110, vy - .0530, vw), C(.0060, .0530, .0150), Lit(FORGED, 1.5), seed + 20, 1, .7); Beam(m, C(vu - .0090, vy - .0280, vw), C(.0070, .0280, .0160), Lit(FORGED, 1.3), seed + 21, 1, .7); foreach (int e in new[] { -1, 1 }) Beam(m, C(vu + e * .0060, vy - .0040, vw), C(.0040, .0050, .0190), Lit(BURNISH, 1.0), seed + 22 + e, 1, .5); Beam(m, C(vu + .0110, .0500, vw), C(.0050, .0490, .0070), Lit(FORGED, 1.3), seed + 25, 1, .5);
            m.Stick(new[] { C(vu - .0100, vy - .0320, vw), C(vu + .0360, vy - .0320, vw) }, Even(2, .0052), BURNISH, t => 1, 8); m.Stick(new[] { C(vu + .0330, vy - .0320, vw - .0280), C(vu + .0330, vy - .0320, vw + .0280) }, Even(2, .0024), BURNISH, t => 1.2, 6); foreach (int e in new[] { -1, 1 }) Orb(m, C(vu + .0330, vy - .0320, vw + e * .0290), .0040, .0040, .0040, t => BURNISH, 8, 5);
            Plate(m, 8, 3, (s, t) => C(vu + (t - .5) * .0002, vy - .0040 + .0160 * t * (1 - .5 * Math.Pow(2 * s - 1, 2)), vw - .0260 + .0520 * s), (s, t) => .0018, (s, t, up) => Lit(BURNISH, .8 + .5 * t));
            // on the bench: a box of nails, chisels in a block, two finished horseshoes, a pot of grease; under it bars and a bucket
            Crate(m, C(-.545, y, -.040), .0260, .0130, .0330, .1, seed + 30, true); for (int k = 0; k < 14; k++) { double t = 6.28 * Sculpt.Dice(k, 13951); Ornaments.Put(m, Smithnail, C(-.545 + .030 * (Sculpt.Dice(k, 13952) - .5), y + .0190 + .0040 * Sculpt.Dice(k, 13953), -.040 + .044 * (Sculpt.Dice(k, 13954) - .5)), 1, t); }
            Beam(m, C(-.572, y + .0130, -.1360), C(.0130, .0130, .0420), Lit(HONEYWOOD, 1.2), seed + 40, 2, .4); for (int k = 0; k < 4; k++) { double w = -.1660 + .0200 * k; m.Stick(new[] { C(-.572, y + .0200, w), C(-.572, y + .0560 + .006 * (k % 2), w) }, new[] { .0032, .0046 }, k % 2 == 0 ? BURNISH : HONEYWOOD, t => 1.2, 7); }
            foreach (var (u, w, t, h) in new[] { (-.520, -.2660, .4, .0036), (-.516, -.2600, 1.5, .0110) }) Ornaments.Put(m, q => Horseshoe(q, Lit(BURNISH, .8)), C(u, y + h, w), .86, t); Turn(m, new[,] { { 0, 0 }, { .0140, 0 }, { .0160, .0060 }, { .0150, .0200 }, { .0170, .0230 }, { .0140, .0230 }, { 0, .0200 } }, 14, (k, w) => k > 4 ? SOOTY : Lit(ROOMROSE, 1.15), C(-.572, y, -.0830 - .0060));
            for (int k = 0; k < 7; k++) m.Stick(new[] { C(-.566 + .0085 * k, .0510 + .0050 * (k % 2), -.262), C(-.562 + .0085 * k, .0510 + .0050 * (k % 2), -.020 - .02 * Sculpt.Dice(k, 13961)) }, Even(2, .0036), FORGED, t => 1.4, 5);
        }
        static void Smithhearth(Sculpt m, int seed)
        {
            double u = Rooms.FORGEAT[0], w = Rooms.FORGEAT[1]; const double HU = .1450, HW = .1000, TOP = .1560; Walled(m, C(u - HU, 0, w - HW), C(u + HU, TOP, w + HW), 5, .0720, BRICKWORK, seed, .0035);
            foreach (int e in new[] { -1, 1 }) { Beam(m, C(u, TOP + .0130, w + e * (HW - .0090)), C(HU + .0080, .0130, .0170), Lit(FIELDSTONE, .95), seed + 60 + e, 1, .6); Beam(m, C(u + e * (HU - .0090), TOP + .0125, w), C(.0170, .0125, HW - .0270), Lit(FIELDSTONE, .88), seed + 63 + e, 1, .6); } Beam(m, C(u, TOP + .0040, w), C(HU - .0240, .0060, HW - .0240), SOOTY, seed + 66, 1);
            // the arch for the ashes on the side to the yard
            Plate(m, 8, 5, (s, t) => { double x = (2 * s - 1) * .0460; return C(u + x, .0080 + t * (.0440 + Math.Sqrt(Math.Max(0, .0460 * .0460 - x * x))), w + HW + .0042); }, (s, t) => .0008, (s, t, up) => SOOTY); for (int k = 0; k < 9; k++) { double a = Math.PI * (k + .5) / 9; Posed(m, C(u + .0550 * Math.Cos(a), .0520 + .0550 * Math.Sin(a), w + HW + .0030), C(Math.Cos(a), Math.Sin(a), 0), C(0, 0, 1), q => Beam(q, C(0, 0, 0), C(.0098, .0098, .0075), Lit(BRICKWORK[k % 4], 1.15), seed + 70 + k, 1, .3)); }
            // black coal round the fire, the iron mouth of the bellows
            for (int k = 0; k < 46; k++) { double r = Math.Sqrt((k + .5) / 46), a = k * 2.39996, own = Sculpt.Dice(k, 13971), size = .0110 + .0060 * own; Lump(m, C(u + .1120 * r * Math.Cos(a), TOP + .0190 + .0110 * (1 - r) + .006 * own + .0060 * Ease(.55, 1, r), w + .0680 * r * Math.Sin(a)), size, size * .74, size * .92, Lit(C(.034, .030, .031), .7 + .7 * own)); }
            m.Stick(new[] { C(u + HU + .040, .1080, w), C(u + HU - .004, .1500, w), C(u + HU - .036, .1780, w) }, new[] { .0125, .0120, .0100 }, FORGED, t => 1.5, 10);
            // a shovel and a poker lean at its left end
            Timber(m, C(u - HU - .028, .0020, w + .060), C(u - HU - .010, .2500, w + .020), .0052, .0046, seed + 80); Posed(m, C(u - HU - .029, .0060, w + .062), C(.07, 1, -.16), C(-1, 0, 0), q => Plate(q, 6, 5, (s, t) => C((2 * s - 1) * (.0230 - .004 * t), .0040 + .0480 * t, .0050 * Math.Pow(2 * s - 1, 2)), (s, t) => .0018, (s, t, up) => Lit(TINNED, .8))); m.Stick(new[] { C(u - HU - .024, .0020, w - .014), C(u - HU - .010, .2300, w - .020), C(u - HU - .022, .2440, w - .020) }, new[] { .0030, .0034, .0030 }, FORGED, t => 1.7, 6);
        }
        static void Smithanvil(Sculpt m, int seed)
        {
            double u = Rooms.ANVILAT[0], w = Rooms.ANVILAT[1]; Ornaments.Put(m, q =>
            {
                Timber(q, C(0, 0, 0), C(0, .1300, 0), .0860, .0760, seed, null, .05, 18); foreach (var (y, r) in new[] { (.0280, .0850), (.0980, .0790) }) Turn(q, new[,] { { r, y - .0070 }, { r + .0045, y - .0070 }, { r + .0040, y + .0070 }, { r - .0010, y + .0070 } }, 24, (k, a) => Lit(WROUGHT, k == 1 || k == 2 ? 1.4 : .9));
                Forged(q, new[,] { { .1290, .0540, .0370, 0 }, { .1390, .0520, .0350, 0 }, { .1470, .0350, .0230, 0 }, { .1570, .0300, .0195, 0 }, { .1670, .0350, .0215, .0020 }, { .1760, .0720, .0255, .0050 }, { .1830, .0820, .0268, 0 }, { .1985, .0840, .0268, 0 }, { Rooms.ANVILY, .0825, .0255, 0 } }, FORGED, .4); q.Stick(new[] { C(.0750, .1830, 0), C(.1000, .1850, 0), C(.1360, .1910, 0), C(.1660, .1980, 0) }, new[] { .0158, .0150, .0098, .0022 }, FORGED, t => 1.2 + .3 * t, 12);
                // worn bright by the hammer; staples hold it on the wood
                { int f = q.Count; foreach (int ex in new[] { -1, 1 }) foreach (int ez in new[] { -1, 1 }) q.Corner(C(ex * .0700, Rooms.ANVILY + .0004, ez * .0190), C(0, 1, 0), Lit(BURNISH, .9)); q.Face(f, f + 1, f + 2); q.Face(f + 1, f + 3, f + 2); } foreach (int e in new[] { -1, 1 }) q.Stick(new[] { C(e * .0400, .1280, .0400), C(e * .0400, .1400, .0330), C(e * .0400, .1400, -.0330), C(e * .0400, .1280, -.0400) }, Even(4, .0030), WROUGHT, t => 1.7, 6);
            }, C(u, 0, w), 1);
        }
        static void Smiththings(Sculpt m, Rooms.Plan p)
        {
            int seed = 14000; Smithhearth(m, seed); Smithanvil(m, seed + 100); Smithbench1(m, seed + 130);
            // the bellows' stand: two trestles, the lower board, the post with the lever's pivot
            double bu = Rooms.BLASTAT[0], by = Rooms.BLASTAT[1], bw = Rooms.BLASTAT[2], LONG = Rooms.BLASTLONG; Blastboard(m, C(bu, by - .0050, bw), 0, Lit(HONEYWOOD, 1.05), .0050); foreach (double x in new[] { .085, .195 }) { foreach (int e in new[] { -1, 1 }) Slat(m, C(bu + x, 0, bw + e * .0580), C(bu + x, by - .012, bw + e * .0330), C(1, 0, 0), .0090, .0080, Lit(OAKEN, 1.3), seed + 190 + e + (int)(x * 100)); Beam(m, C(bu + x, by - .0170, bw), C(.0085, .0070, .0520), Lit(OAKEN, 1.4), seed + 193 + (int)(x * 100), 2, .3); }
            m.Stick(new[] { C(bu + .010, by + .002, bw), C(bu - .030, by + .004, bw), C(bu - .046, by + .010, bw) }, new[] { .0150, .0110, .0115 }, Lit(FORGED, 1.5), t => 1, 10);
            double lu = Rooms.LEVERAT[0], lw = Rooms.LEVERAT[1], ly = Rooms.LEVERY; Beam(m, C(lu, (ly + .024) / 2, lw + .0010), C(.0110, (ly + .024) / 2, .0110), Lit(OAKEN, 1.35), seed + 200, 3, .4); Beam(m, C(lu, .0070, lw), C(.0400, .0070, .0170), Lit(OAKEN, 1.2), seed + 201, 2, .4); foreach (int e in new[] { -1, 1 }) Beam(m, C(lu + e * .0150, ly, lw - .0060), C(.0030, .0200, .0140), Lit(FORGED, 1.6), seed + 202 + e, 1, .5); m.Stick(new[] { C(lu - .0210, ly, lw - .0120), C(lu + .0210, ly, lw - .0120) }, Even(2, .0036), BURNISH, t => 1, 7);
            // the tub of water; the barrel with bars
            Staved(m, C(Rooms.QUENCHAT[0], 0, Rooms.QUENCHAT[1]), .0420, .0500, .0860, OAKEN, seed + 210); Ornaments.Put(m, q => Pool(q, .0455, Rooms.WATERY, RAINWATER), C(Rooms.QUENCHAT[0], 0, Rooms.QUENCHAT[1]), 1);
            double su = Rooms.BARSAT[0], sw = Rooms.BARSAT[1]; Staved(m, C(su, 0, sw), .0330, .0380, .1000, HONEYWOOD, seed + 220); for (int k = 0; k < 8; k++) { double a = k * 2.4, r = .0065 + .0024 * k; m.Stick(new[] { C(su + r * Math.Cos(a), .0600, sw + r * Math.Sin(a)), C(su + 1.5 * r * Math.Cos(a), .1900 + .0500 * Sculpt.Dice(k, 14001), sw + 1.5 * r * Math.Sin(a)) }, Even(2, k % 3 == 0 ? .0034 : .0042), FORGED, t => 1.5 + .3 * t, 5); }
            // the chest on which the cat sleeps, a folded rug on it; the child's crate
            double cu = Rooms.CHESTAT[0], cw = Rooms.CHESTAT[1]; Beam(m, C(cu, .0420, cw), C(.0860, .0420, .0570), Lit(OAKEN, 1.4), seed + 230, 2, .3); Plate(m, 6, 8, (s, t) => { double a = Math.PI * (t - .5) * .92; return C(cu + (2 * s - 1) * .0880, .0840 + .0220 * Math.Cos(a), cw + .0590 * Math.Sin(a)); }, (s, t) => .0040, (s, t, up) => Lit(OAKEN, 1.35 + .25 * Sculpt.Dice(Math.Floor(t * 5), 14002)));
            foreach (double x in new[] { -.0560, .0560 }) { Beam(m, C(cu + x, .0430, cw + .0570), C(.0090, .0420, .0022), Lit(FORGED, 1.6), seed + 232, 1, .5); var strap = new double[9][]; for (int k = 0; k < 9; k++) { double a = Math.PI * (k / 8.0 - .5) * .92; strap[k] = C(cu + x, .0870 + .0225 * Math.Cos(a), cw + .0600 * Math.Sin(a)); } m.Stick(strap, Even(9, .0042), Lit(FORGED, 1.6), t => 1, 6); } Beam(m, C(cu, .0760, cw + .0590), C(.0110, .0120, .0030), GILDING, seed + 235, 1, .5);
            Plate(m, 10, 7, (s, t) => { double x = 2 * s - 1, z = 2 * t - 1; return C(cu + .0700 * x, .1140 + .0040 * (1 - z * z) - .0060 * z * z, cw + .0480 * z); }, (s, t) => .0040, (s, t, up) => (int)(s * 9.99) % 3 == 0 ? SHEETED : Lit(ROOMROSE, 1.1));
            Crate(m, C(Rooms.KIDCRATE[0], 0, Rooms.KIDCRATE[1]), .0480, Rooms.CRATEY / 2, .0440, .08, seed + 240, false);
            // the coal box and a sack in the back corner on the right, bars that lean there; the child's tin for nails
            Crate(m, C(.5320, 0, -.3900), .0640, .0440, .0600, 0, seed + 250, true); for (int k = 0; k < 26; k++) { double own = Sculpt.Dice(k, 14003), size = .0130 + .0060 * own; Lump(m, C(.5320 + .100 * (Sculpt.Dice(k, 14004) - .5), .0720 + .0200 * own, -.3900 + .092 * (Sculpt.Dice(k, 14005) - .5)), size, size * .76, size * .9, Lit(C(.036, .033, .034), .8 + .8 * own)); }
            for (int k = 0; k < 6; k++) m.Stick(new[] { C(.4460 - .0120 * k, .0020, -.4080 - .004 * (k % 2)), C(.4500 - .0130 * k, .3300 + .0700 * Sculpt.Dice(k, 14006), -.4450) }, Even(2, k % 2 == 0 ? .0044 : .0036), FORGED, t => 1.3 + .4 * t, 6);
            Turn(m, new[,] { { 0, .0010 }, { .0190, .0010 }, { .0200, .0030 }, { .0200, .0250 }, { .0212, .0262 }, { .0196, .0262 }, { .0190, .0060 }, { 0, .0050 } }, 16, (k, w) => k is 2 or 3 ? Lit(LAGOON, 1.5) : Lit(TINNED, 1.1), C(Rooms.NAILCAN[0], 0, Rooms.NAILCAN[1]));
            for (int k = 0; k < 5; k++) Ornaments.Put(m, Smithnail, C(Rooms.NAILCAN[0] + .012 * (Sculpt.Dice(k, 14007) - .5), .0080 + .0030 * k, Rooms.NAILCAN[1] + .012 * (Sculpt.Dice(k, 14008) - .5)), 1, k * 1.9);
            // cinders and scale round the anvil
            for (int k = 0; k < 26; k++) { double a = 6.28 * Sculpt.Dice(k, 14009), r = .100 + .070 * Sculpt.Dice(k, 14010), size = .0024 + .0026 * Sculpt.Dice(k, 14011); Lump(m, C(Rooms.ANVILAT[0] + r * Math.Cos(a), .0010 + size * .4, Rooms.ANVILAT[1] + r * .8 * Math.Sin(a)), size, size * .5, size, Lit(FORGED, 1 + .8 * Sculpt.Dice(k, 14012))); }
        }

        // ---- what moves
        // a board of the bellows: narrow at the nozzle, round behind; from the hinge along +x
        static double Blastwide(double t) => .0150 + .0520 * Math.Sin(Math.PI * Math.Min(1, .06 + .60 * t)) * Math.Sqrt(Math.Max(0, 1 - Math.Pow(Math.Max(0, (t - .72) / .28), 2.4)));
        static void Blastboard(Sculpt m, double[] o, double lift, double[] c, double half) => Plate(m, 14, 8, (s, t) => C(o[0] + Rooms.BLASTLONG * s, o[1] + lift * s, o[2] + (2 * t - 1) * Blastwide(s)), (s, t) => half, (s, t, up) => Lit(c, .86 + .28 * Sculpt.Dice(Math.Floor(t * 5), 14020)));
        // the upper board with the eye for the rod and a row of brass nails; the leather between the boards, one high at the far end: the view stretches it
        public static void Blastlid(Sculpt m) { Blastboard(m, C(0, .0050, 0), 0, Lit(HONEYWOOD, 1.2), .0050); for (int k = 1; k < 12; k++) foreach (int e in new[] { -1, 1 }) { double t = k / 12.0; Dab(m, C(Rooms.BLASTLONG * t, .0104, e * (Blastwide(t) - .0050)), C(0, 1, 0), .0026, GILDING); } m.Stick(new[] { C(Rooms.BLASTLONG * .91, .0080, -.0080), C(Rooms.BLASTLONG * .91, .0200, 0), C(Rooms.BLASTLONG * .91, .0080, .0080) }, Even(3, .0024), WROUGHT, t => 1.8, 6); foreach (double t in new[] { .30, .66 }) Beam(m, C(Rooms.BLASTLONG * t, .0120, 0), C(.0070, .0026, Blastwide(t) * .82), Lit(OAKEN, 1.4), 14021, 2, .4); }
        public static void Blastskin(Sculpt m)
        {
            const int N = 34, H = 9; int from = m.Count, first = m.Tri.Count; for (int k = 0; k <= N; k++)
            {
                double a = (double)k / N, side = a < .5 ? 1 : -1, t = 1 - Math.Abs(2 * a - 1); t = Math.Pow(t, .85); double wide = Blastwide(t); var outer = C(side * 0 + (t > .9 ? .5 : 0), 0, t > .985 ? 0 : side); for (int h = 0; h <= H; h++) { double y = (double)h / H, fold = h % 2 == 0 ? -.0085 : .0010; m.Corner(C(Rooms.BLASTLONG * t + (t > .9 ? fold : 0), y * t, side * Math.Max(0, wide + fold) * (t > .985 ? 0.0 : 1)), outer, h % 2 == 0 ? Lit(COWHIDE, .95) : Lit(COWHIDE, 1.9)); }
            }
            for (int k = 0; k < N; k++) for (int h = 0; h < H; h++) { int a = from + k * (H + 1) + h, b = a + H + 1; m.Lay(a, b, a + 1); m.Lay(b, b + 1, a + 1); } m.Settle(first);
        }
        // the lever from its pivot along -z, a bar for both hands at its end; the rod, one high, from its foot up
        public static void Blastlever(Sculpt m) { m.Stick(new[] { C(0, 0, .0260), C(0, 0, 0), C(0, 0, -.1000), C(0, 0, -Rooms.LEVERLONG) }, new[] { .0070, .0082, .0074, .0060 }, HONEYWOOD, t => 1.25, 8); m.Stick(new[] { C(-.0420, 0, -Rooms.LEVERLONG), C(0, 0, -Rooms.LEVERLONG), C(.0420, 0, -Rooms.LEVERLONG) }, new[] { .0052, .0058, .0052 }, HONEYWOOD, t => 1.4, 8); m.Stick(Circle1(C(0, 0, -Rooms.RODAT), .0094), Even(13, .0018), WROUGHT, t => 1.9, 5); }
        static double[][] Circle1(double[] o, double r) { var p = new double[13][]; for (int k = 0; k < 13; k++) p[k] = C(o[0] + r * Math.Cos(Math.PI * k / 6), o[1] + r * Math.Sin(Math.PI * k / 6), o[2]); return p; }
        public static void Blastrod(Sculpt m) => m.Stick(new[] { C(0, 0, 0), C(0, .5, 0), C(0, 1, 0) }, Even(3, .0026), BURNISH, t => .8, 6);
        // the coals that glow: round the middle of the fire, white; the view gives them their light
        public static void Hearthcoals(Sculpt m)
        {
            for (int k = 0; k < 34; k++) { double r = Math.Sqrt((k + .5) / 34), a = k * 2.39996 + .6, own = Sculpt.Dice(k, 13972), size = .0108 + .0052 * own, v = (1 - .62 * r) * (.55 + .45 * own); int from = m.Count; Lump(m, C(.0880 * r * Math.Cos(a), .0060 * (1 - r) + .0040 * own - .0040 * r, .0540 * r * Math.Sin(a)), size, size * .74, size * .92, C(v, v, v)); for (int q = from; q < m.Count; q++) { double low = Ease(.0110, -.0060, m.Pos[q * 3 + 1]); for (int i = 0; i < 3; i++) m.Col[q * 3 + i] *= .25 + .95 * low; } }
        }

        // a pair of tongs whose jaws close at 0 and whose handles go back along -z, open in x
        public const double TONGHOLD = .088;
        public static void Smithtongs(Sculpt m)
        {
            foreach (int e in new[] { -1, 1 }) { m.Stick(new[] { C(e * .0050, 0, .0090), C(e * .0062, 0, -.0060), C(e * .0074, 0, -.0180), C(0, e * .0022, -.0330), C(-e * .0062, 0, -.0500), C(-e * .0072, 0, -.0900), C(-e * .0100, 0, -.1240) }, new[] { .0024, .0030, .0034, .0040, .0030, .0028, .0026 }, Lit(BURNISH, .55), t => 1 + .2 * t, 6); Orb(m, C(-e * .0101, 0, -.1250), .0036, .0036, .0036, t => Lit(BURNISH, .7), 7, 5); } m.Stick(new[] { C(0, -.0062, -.0330), C(0, .0062, -.0330) }, Even(2, .0034), BURNISH, t => 1.2, 7);
        }
        // the hammer: the hand holds it at 0, its head is at z HAMMERLONG and strikes downwards
        public const double HAMMERLONG = .098, HAMMERFACE = .0185;
        public static void Smithhammer(Sculpt m) { m.Stick(new[] { C(0, 0, -.0240), C(0, 0, -.0160), C(0, 0, .0300), C(0, 0, .0860), C(0, 0, .1080) }, new[] { .0050, .0064, .0050, .0054, .0050 }, HONEYWOOD, t => 1.1 + .15 * t, 8); Beam(m, C(0, -.0060, Rooms1()), C(.0098, .0125, .0100), Lit(FORGED, 1.7), 14030, 1, .6); m.Stick(new[] { C(0, .0040, Rooms1()), C(0, .0140, Rooms1()), C(0, .0215, Rooms1()) }, new[] { .0110, .0080, .0030 }, Lit(FORGED, 1.7), t => 1, 8); Beam(m, C(0, -.0170, Rooms1()), C(.0088, .0015, .0090), BURNISH, 14031, 1, .8); }
        static double Rooms1() => HAMMERLONG;
        // the file: its handle from -.034 to 0, the blade before it
        public static void Smithfile(Sculpt m) { m.Stick(new[] { C(0, 0, -.0340), C(0, 0, -.0260), C(0, 0, -.0100), C(0, 0, 0) }, new[] { .0044, .0062, .0054, .0036 }, ROOMROSE, t => 1.2, 8); Beam(m, C(0, 0, .0440), C(.0064, .0020, .0440), Lit(BURNISH, .95), 14032, 1, .5); }
        public static void Smithnail(Sculpt m) { m.Stick(new[] { C(0, 0, -.0070), C(0, 0, .0040), C(0, 0, .0085) }, new[] { .0013, .0011, .0003 }, BURNISH, t => 1.1, 5); Orb(m, C(0, 0, -.0074), .0030, .0030, .0010, t => BURNISH, 7, 4); }
        // a magnet on its thread: red, its ends bright, open downwards; the thread is held at 0
        public const double MAGNETLOW = .0300;
        public static void Smithmagnet(Sculpt m) { var bow = new double[13][]; for (int k = 0; k < 13; k++) { double a = Math.PI * k / 12; bow[k] = C(.0095 * Math.Cos(a), -.0140 + .0095 * Math.Sin(a), 0); } var all = new List<double[]> { C(.0095, -.0210, 0) }; all.AddRange(bow); all.Add(C(-.0095, -.0210, 0)); m.Stick(all, Even(all.Count, .0038), C(.720, .070, .045), t => 1.1, 7); foreach (int e in new[] { -1, 1 }) Beam(m, C(e * .0095, -.0250, 0), C(.0040, .0045, .0040), KEEN, 14040, 1, .5); m.Stick(new[] { C(0, -.0030, 0), C(0, 0, 0) }, Even(2, .0016), HEMPEN, t => 1, 4); }
        public static void Smiththread(Sculpt m) => m.Stick(new[] { C(0, 0, 0), C(0, 1, 0) }, Even(2, .0009), HEMPEN, t => 1.1, 4);
        // the wand on which it hangs: from the hand along +z
        public static void Smithwand(Sculpt m) => m.Stick(new[] { C(0, 0, -.0200), C(0, 0, .0300), C(0, 0, .1000) }, new[] { .0036, .0034, .0022 }, WITHY, t => 1.1, 6);
        public static void Smithrag(Sculpt m) => Orb(m, C(0, 0, 0), .0150, .0060, .0120, y => Lit(BUTTERCUP, .95 + .2 * y), 11, 6);
        public static void Smithspark(Sculpt m) => Orb(m, C(0, 0, 0), .0016, .0016, .0052, y => C(1, 1, 1), 6, 4);

        // ---- what is forged: held at 0, it goes away along +z, thick in y. Kinds: 0 a horseshoe, 1 a weather vane with a cockerel, 2 a lantern. Stages: 0 the bar … 4 all but done
        public const int IRONKINDS = 3, IRONSTAGES = 5;
        // where the middle of a piece is that lies on the anvil, and how high its middle is over the face
        public static double[] Ironmiddle(int kind, int stage)
        {
            if (stage == 0) return C(0, .0045, .046); if (kind == 0) { double turn = Shoeturn(stage), r = Shoelong(stage) / turn; return C(-r * (1 - Math.Sin(turn) / turn), .0036, r * (1 - Math.Cos(turn)) / turn); } if (kind == 1) return stage < 3 ? C(0, .0040, .050) : C(-.012, .0040, .050); return stage == 1 ? C(0, .0040, .050) : stage == 2 ? C(0, .0040, .046) : C(0, .0235, .046);
        }
        static double Shoeturn(int stage) => 4.40 * stage / 4; static double Shoelong(int stage) => .092 + .034 * stage / 4;
        // glow: white, hotter at the far end; else the grey of iron
        public static void Ironstage(Sculpt m, int kind, int stage, bool glow)
        {
            int from = m.Count; var iron = Lit(FORGED, 1.5); if (stage == 0) Beam(m, C(0, 0, .0450), C(.0042, .0042, .0470), iron, 14050, 1, .5);
            else if (kind == 0) Shoebow(m, stage, iron);
            else if (kind == 1)
            {
                if (stage == 1) Plate(m, 3, 12, (s, t) => C((2 * s - 1) * .0062 * (t > .7 ? 1 - .96 * (t - .7) / .3 : 1), 0, -.004 + .1080 * t), (s, t) => .0030, (s, t, up) => iron); else Vanearrow(m, iron, stage < 3); if (stage == 3) Posed(m, C(0, 0, .0500), C(0, 1, 0), C(-1, 0, 0), q => Ornaments.Put(q, x => Plate(x, 7, 7, (s, t) => { double a = 2 * Math.PI * s; return C(.0230 * t * Math.Cos(a), 0, .0140 + .0150 * t * Math.Sin(a)); }, (s, t) => .0026, (s, t, up) => iron), C(0, 0, 0), 1)); if (stage == 4) Posed(m, C(0, 0, .0500), C(0, 1, 0), C(-1, 0, 0), q => Vanecock(q, iron, iron));
            }
            else if (stage == 1) { var bow = new List<double[]> { C(0, 0, 0), C(0, 0, .040), C(0, 0, .070) }; for (int k = 1; k < 8; k++) { double a = .55 * k; bow.Add(C(-.0120 + .0120 * Math.Cos(a), 0, .070 + .0120 * Math.Sin(a))); } m.Stick(bow, Even(bow.Count, .0032), iron, t => 1, 6); }
            else if (stage == 2) { m.Stick(new[] { C(0, 0, 0), C(0, 0, .024) }, Even(2, .0034), iron, t => 1, 6); var ring = new double[17][]; for (int k = 0; k < 17; k++) { double a = Math.PI * k / 8; ring[k] = C(.0220 * Math.Sin(a), 0, .0460 - .0220 * Math.Cos(a)); } m.Stick(ring, Even(17, .0032), iron, t => 1, 6); }
            else Posed(m, C(0, 0, 0), C(0, 0, -1), C(0, 1, 0), q => Lanternframe(q, iron, iron, stage == 4));
            if (glow) for (int k = from; k < m.Count; k++) { double z = m.Pos[k * 3 + 2], v = .22 + .78 * Ease(-.004, .034, z) + .10 * Sculpt.Dice(k, 14051) - .10; for (int i = 0; i < 3; i++) m.Col[k * 3 + i] = Math.Max(0, v); }
        }
        // a bar that is bent into a bow, wider and thinner the longer it is worked
        static void Shoebow(Sculpt m, int stage, double[] c)
        {
            double turn = Shoeturn(stage), l = Shoelong(stage), wide = .0042 + .0032 * stage / 4, r = l / turn; Plate(m, 2, 20, (s, t) => { double a = turn * t, q = (2 * s - 1) * wide * (t < .06 ? .7 + 5 * t : t > .94 ? .7 + 5 * (1 - t) : 1); return C(-r * (1 - Math.Cos(a)) + q * Math.Cos(a), 0, r * Math.Sin(a) + q * Math.Sin(a)); }, (s, t) => .0042 - .0012 * stage / 4, (s, t, up) => c); if (stage > 3) for (int k = 0; k < 6; k++) { double a = turn * (.12 + (k < 3 ? .10 * k : .56 + .10 * (k - 3))); Orb(m, C(-r * (1 - Math.Cos(a)), .0030, r * Math.Sin(a)), .0015, .0006, .0015, y => Lit(c, .3), 6, 4); }
        }
        // an arrow from z -.006 to .106
        static void Vanearrow(Sculpt m, double[] c, bool heavy)
        {
            m.Stick(new[] { C(0, 0, -.0060), C(0, 0, .0500), C(0, 0, .0900) }, Even(3, heavy ? .0034 : .0026), c, t => 1, 6); Plate(m, 4, 6, (s, t) => C((2 * s - 1) * .0125 * (1 - t), 0, .0840 + .0230 * t), (s, t) => .0022, (s, t, up) => c); foreach (int e in new[] { -1, 1 }) Plate(m, 5, 3, (s, t) => C(e * .0125 * t, 0, -.0100 + .0190 * s - .0080 * t), (s, t) => .0019, (s, t, up) => c);
        }
        // a cockerel cut from a plate, seen from its side: x along the arrow, z up from the arrow
        static void Vanecock(Sculpt m, double[] body, double[] comb)
        {
            Plate(m, 14, 6, (s, t) => { double a = 2 * Math.PI * s; return C(-.0010 + .0205 * t * Math.Cos(a) * (1 + .12 * Math.Cos(a)), 0, .0200 + t * (.0135 * Math.Sin(a) + .0040 * Math.Cos(a))); }, (s, t) => .0025, (s, t, up) => body); m.Stick(new[] { C(.0120, 0, .0230), C(.0185, 0, .0340), C(.0180, 0, .0420) }, new[] { .0105, .0068, .0050 }, body, t => 1, 8); Orb(m, C(.0190, 0, .0445), .0068, .0040, .0062, y => body, 9, 6);
            Plate(m, 3, 2, (s, t) => C(.0240 + .0085 * t, 0, .0440 + (2 * s - 1) * .0028 * (1 - t)), (s, t) => .0016, (s, t, up) => comb); for (int k = 0; k < 3; k++) Orb(m, C(.0140 + .0050 * k, 0, .0510 + .0014 * (k == 1 ? 1 : 0)), .0032, .0022, .0044, y => comb, 7, 5); Orb(m, C(.0225, 0, .0375), .0026, .0020, .0042, y => comb, 7, 5);
            for (int k = 0; k < 4; k++) { double up = .52 + .36 * k; m.Stick(new[] { C(-.0130, 0, .0210 + .0016 * k), C(-.0130 - .0170 * Math.Cos(up), 0, .0220 + .0200 * Math.Sin(up)), C(-.0130 - .0275 * Math.Cos(up * .92), 0, .0190 + .0250 * Math.Sin(up)), C(-.0150 - .0330 * Math.Cos(up * .80), 0, .0110 + .0230 * Math.Sin(up)) }, new[] { .0050, .0046, .0036, .0016 }, body, t => 1.05 - .1 * t, 6); } foreach (double x in new[] { -.0030, .0050 }) m.Stick(new[] { C(x, 0, .0090), C(x, 0, .0010) }, Even(2, .0017), body, t => .9, 5);
        }
        // the frame of a lantern that hangs at 0 and goes down along -y: ring, roof, four posts, foot
        static void Lanternframe(Sculpt m, double[] c, double[] roof, bool whole)
        {
            const double R = .0165; foreach (double y in new[] { -.0350, -.0760 }) for (int k = 0; k < 4; k++) { double a = Math.PI / 2 * k, b = a + Math.PI / 2, q = R * 1.414; m.Stick(new[] { C(q * Math.Cos(a), y, q * Math.Sin(a)), C(q * Math.Cos(b), y, q * Math.Sin(b)) }, Even(2, .0028), c, t => 1, 6); } for (int k = 0; k < 4; k++) { double a = Math.PI / 2 * k, q = R * 1.414; m.Stick(new[] { C(q * Math.Cos(a), -.0350, q * Math.Sin(a)), C(q * Math.Cos(a), -.0760, q * Math.Sin(a)) }, Even(2, .0026), c, t => 1, 6); }
            m.Stick(new[] { C(0, whole ? -.0060 : 0, 0), C(0, -.0340, 0) }, Even(2, .0028), c, t => 1, 6); if (!whole) return; m.Stick(Circle1(C(0, -.0040, 0), .0058), Even(13, .0018), c, t => 1.2, 5); Turn(m, new[,] { { .0285, -.0345 }, { .0310, -.0335 }, { .0285, -.0310 }, { .0105, -.0170 }, { .0085, -.0140 }, { .0100, -.0125 }, { 0, -.0090 } }, 4, (k, w) => Lit(roof, k == 1 ? 1.3 : 1.05)); Turn(m, new[,] { { 0, -.0820 }, { .0280, -.0820 }, { .0295, -.0800 }, { .0280, -.0765 }, { 0, -.0765 } }, 4, (k, w) => Lit(c, k == 2 ? 1.4 : 1.1));
        }
        // the finished things as they hang on a hook: from the hook along +z down, y to the front
        public static void Ironware(Sculpt m, int kind)
        {
            if (kind == 0) { const double R = .0275; Plate(m, 2, 20, (s, t) => { double w = (2 * t - 1) * 2.40, r = R + (2 * s - 1) * .0070 * (1 - .22 * Math.Abs(2 * t - 1)); return C(r * Math.Sin(w), 0, R - .0075 - r * Math.Cos(w)); }, (s, t) => .0032, (s, t, up) => Lit(BURNISH, .92)); foreach (int e in new[] { -1, 1 }) for (int k = 0; k < 3; k++) { double w = e * (.62 + .52 * k); Orb(m, C(R * Math.Sin(w), .0032, R - .0075 - R * Math.Cos(w)), .0018, .0007, .0018, y => SOOTY, 6, 4); } return; }
            if (kind == 1) { Posed(m, C(-.0500, 0, 0), C(0, 1, 0), C(1, 0, 0), q => Vanearrow(q, Lit(FORGED, 1.9), false)); Posed(m, C(0, 0, 0), C(0, 1, 0), C(0, 0, -1), q => Vanecock(q, LEAFGOLD, C(.700, .110, .060))); m.Stick(new[] { C(0, 0, .0010), C(0, 0, .0340) }, new[] { .0030, .0024 }, Lit(FORGED, 1.9), t => 1, 6); foreach (int e in new[] { -1, 1 }) m.Stick(new[] { C(e * .0030, 0, .0060), C(e * .0110, 0, .0110), C(e * .0120, 0, .0190), C(e * .0050, 0, .0200) }, new[] { .0018, .0020, .0018, .0012 }, Lit(FORGED, 1.9), t => 1, 5); return; }
            Posed(m, C(0, 0, 0), C(0, 0, -1), C(0, 1, 0), q => Forgedlantern(q, true));
        }
        // a lantern that hangs at 0 with its glass and its flame
        public static void Forgedlantern(Sculpt m, bool glass) { Lanternframe(m, Lit(FORGED, 1.7), Lit(LAGOON, 1.5), true); if (!glass) return; Turn(m, new[,] { { 0, -.0755 }, { .0205, -.0755 }, { .0205, -.0360 }, { 0, -.0360 } }, 4, (k, w) => LAMPGLASS); }
    }
}
