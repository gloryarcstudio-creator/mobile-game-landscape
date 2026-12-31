// Step U1220 (Core/Rooms, Core/Grooms): a look into the stable. Along the back three boxes with straw, each with a low door, a trough for hay and a painted sign: the daisy for the mare and her foal, the cornflower, the cloud; on the right the
// hayloft with its ladder, a stack and bales below it, saddles and bridles on the wall; on the left at the front the bales on which the cat sleeps. The horses are those of the paddock (Core/Teamster) in coats of their own.
// In the room's own frame: u to the right, w to the front.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Rooms
    {
        public const string HORSEBARN = "bld_stable"; public const double BARNYARD = .10;      // what stands before the barn farther away than this stays: the rack, the trough, the fence
        // the gate and half its width; where the fronts of the boxes stand and how high their doors are; the loft's floor, its front edge and its left end; how large the horses and the foal are beside those of the paddock's model
        public const double BARNGATE = .70, GATEHALF = .345, BOXFRONT = .055, BOXDOOR = .200, LOFTY = .345, LOFTW = -.130, LOFTU = .310, RIDESIZE = .95, FOALSIZE = .56;
        // the partitions: three boxes between them; the troughs on their doors; where the three horses stand and which way they look: the mare, the bay, the grey as she is brushed and the same in her box in the evening
        public static readonly double[] BOXES = { -1.545, -.835, -.385, .065 }, TROUGHS = { -1.020, -.520, -.160 }, MARE = { -1.020, -.240, 0 }, BAYHORSE = { -.620, -.240, 0 }, GREYOUT = { 1.180, .215, -1.25 }, GREYHOME = { -.160, -.240, 0 };
        // the leaves of the gate as the page has them, their boards and braces, and the dark between them: with the walls low only stumps would be left of them. y over the floor, w before the wall
        static bool Leaf(double y, double u, double w) => u > -.02 && u < 1.42 && w > -.01 && w < .056 && (y > .550 && y < .570 || w > .030 && y > .003 && y < .040);
        public static readonly double[] HAYSTACK = { .560, -.330 }, BALECAT = { -1.330, .127, .470 }, APPLESTOOL = { -.730, .298 }, MENDBENCH = { .880, -.040 }, BRUSHSTOOL = { 1.079, .070 }, FORKREST = { .345, -.080 }, OPENDOOR = { -.375, 1.85 }; public const double TROUGHY = .135, TROUGHW = BOXFRONT + .058, STOOLY = .070, MENDY = .112;
        // the mare with her foal, the bay, the grey, the hayloft, the saddles: what can be touched
        public static readonly double[][] BARNSIGHTS = { new[] { -1.180, .300, -.160 }, new[] { -.600, .320, -.120 }, new[] { 1.020, .300, .200 }, new[] { .930, .420, -.360 }, new[] { 1.500, .400, .380 } };
        static Plan Barnroom() { var p = new Plan { Model = HORSEBARN, Horses = true, Floor = .100, U0 = -1.600, U1 = 1.600, W0 = -1.800, W1 = -.500, Door = BARNGATE }; foreach (double u in new[] { -1.20, -.45 }) p.Windows.Add(new[] { 2, u, .400, .100, .100 }); foreach (double u in new[] { -.80, .80 }) p.Windows.Add(new[] { 3, u, .400, .100, .100 }); foreach (int side in new[] { 0, 1 }) p.Windows.Add(new[] { side, -1.150, .400, .100, .100 }); Lay(p); return p; }
        public static double Boxmid(int k) => (BOXES[k] + BOXES[k + 1]) / 2;
    }

    public static partial class Herds
    {
        static readonly double[] PALOMINO = { .640, .370, .115 }, FLAXEN = { .860, .770, .580 }, DAPPLED = { .400, .415, .450 }, CLOUDY = { .840, .850, .870 }, BARNTEAL = { .050, .250, .250 }, BARNROSE = { .600, .120, .070 }, CORNBLUE = { .080, .170, .620 }, BARNSTRAW = { .740, .540, .200 };

        // ---- the horses: a cream mare with a flaxen mane, a dark bay with a star, a dapple grey, a chestnut foal on long legs
        static void Marebody(Sculpt m) => HorseOf(m, PALOMINO, FLAXEN, SOCKS); static void Marehead(Sculpt m) => HeadOf(m, PALOMINO, FLAXEN, .200);
        static void Baybody(Sculpt m) => HorseOf(m, DARKBAY, C(.026, .018, .014), C(.040, .026, .020)); static void Bayhead(Sculpt m) => HeadOf(m, DARKBAY, C(.026, .018, .014), .150);
        static void Greybody(Sculpt m) { HorseOf(m, DAPPLED, C(.120, .125, .145), C(.085, .088, .100)); Dapples(m, .32); } static void Greyhead(Sculpt m) { HeadOf(m, DAPPLED, C(.120, .125, .145), .190); Dapples(m, .12); }
        // pale rounds on the grey coat, fainter towards the legs
        static void Dapples(Sculpt m, double much)
        {
            for (int k = 0; k < m.Count; k++)
            {
                double x = m.Pos[k * 3], y = m.Pos[k * 3 + 1], z = m.Pos[k * 3 + 2]; if (Math.Abs(m.Col[k * 3] - m.Col[k * 3 + 2]) > .10 || m.Col[k * 3] < .20) continue; double near = 9; const double CELL = .044; int a = (int)Math.Floor(y / CELL), b = (int)Math.Floor(z / CELL);
                for (int i = -1; i < 2; i++) for (int j = -1; j < 2; j++) { int seed = (a + i) * 71 + (b + j) * 13 + (x > 0 ? 7 : 0); near = Math.Min(near, TerraMath.JsHypot((a + i + .2 + .6 * Sculpt.Dice(seed, 12301)) * CELL - y, (b + j + .2 + .6 * Sculpt.Dice(seed, 12302)) * CELL - z)); }
                double on = Ease(.0210, .0090, near) * Ease(.24, .36, y) * much; for (int i = 0; i < 3; i++) m.Col[k * 3 + i] += (CLOUDY[i] - m.Col[k * 3 + i]) * on;
            }
        }
        // the foal: the same horse with longer legs, a slighter body and a short brush of a tail; where its head turns, where its feet are
        public static readonly double[] FOALHEAD = { 0, .437, .143 }; public const double FOALX = FEET_X * .84, FOALZ = FEET_Z * .84, FOALHIP = .308; static readonly double[] FOALCOAT = { .470, .190, .062 }, FOALMANE = { .200, .085, .034 };
        static void Foalbody(Sculpt m)
        {
            HorseSkin(m, true, COAT, BELLY); HorseTail(m, C(0, .410, -.200), .150, MANE, 1.5); Dyed(m, 0, FOALCOAT, FOALMANE); HorseShanks(m, y => Mix(SOCKS, FOALCOAT, Ease(.05, .11, y)), HOOF);
            for (int k = 0; k < m.Count; k++) { double y = m.Pos[k * 3 + 1]; m.Pos[k * 3] *= .84; m.Pos[k * 3 + 2] *= .84; m.Pos[k * 3 + 1] = y < .30 ? y * 1.12 : .336 + (y - .30) * .84; }
        }
        static void Foalheadless(Sculpt m) { HeadOf(m, FOALCOAT, FOALMANE, .212); for (int k = 0; k < m.Pos.Count; k++) m.Pos[k] *= 1.04; }

        // ---- the room
        static void Barnfloor(Sculpt m, Rooms.Plan p)
        {
            double a = p.A + .004, b = p.B + .004; int f = m.Count; foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) m.Corner(C(a * s, -.012, b * e), C(0, 1, 0), DARKWOOD, .5); m.Face(f, f + 1, f + 3); m.Face(f, f + 3, f + 2);
            // short thick boards across the way, worn pale by many hoofs
            int n = (int)Math.Round(2 * a / .074); double half = a / n; for (int k = 0; k < n; k++) { double u = -a + half * (2 * k + 1), cut = .14 + .22 * Sculpt.Dice(k, 12310); foreach (var (w0, w1, e) in new[] { (-b, cut, 0), (cut, b, 1) }) Beam(m, C(u, -.009, (w0 + w1) / 2), C(half - .0011, .009, (w1 - w0) / 2 - .0010), Lit(OAKEN, 1.15 + .50 * Sculpt.Dice(k, 12311 + e)), 12320 + k * 2 + e, 2, .25); }
            for (int k = 0; k < 3; k++) Barnlitter(m, Rooms.BOXES[k] + .016, Rooms.BOXES[k + 1] - .012, -p.B + .004, Rooms.BOXFRONT - .014, 12400 + 40 * k); Barnlitter(m, .330, 1.545, -p.B + .004, -.180, 12520, .5);
            for (int k = 0; k < 130; k++) { double u = -1.50 + 3.0 * Sculpt.Dice(k, 12540), w = .06 + .52 * Math.Pow(Sculpt.Dice(k, 12541), 1.4), t = 6.28 * Sculpt.Dice(k, 12542), l = .010 + .014 * Sculpt.Dice(k, 12543); m.Stick(new[] { C(u - l * Math.Cos(t), .0016, w - l * Math.Sin(t)), C(u + l * Math.Cos(t), .0016 + .002 * Sculpt.Dice(k, 12544), w + l * Math.Sin(t)) }, Even(2, .0010), Lit(BARNSTRAW, .8 + .5 * Sculpt.Dice(k, 12545)), t1 => 1, 3); }
        }
        // straw as deep as a hand, uneven, with stalks that stick out of it
        static void Barnlitter(Sculpt m, double u0, double u1, double w0, double w1, int seed, double deep = 1)
        {
            int nu = (int)Math.Ceiling((u1 - u0) / .026), nw = (int)Math.Ceiling((w1 - w0) / .026), f = m.Count, first = m.Tri.Count; double High(int i, int j) => i == 0 || j == 0 || i == nu || j == nw ? .0010 : deep * (.0060 + .0110 * Sculpt.Dice(i * 31 + j, seed) + .0070 * Math.Sin(i * .7 + seed) * Math.Sin(j * .6));
            for (int i = 0; i <= nu; i++) for (int j = 0; j <= nw; j++) m.Corner(C(u0 + (u1 - u0) * i / nu, Math.Max(.0010, High(i, j)), w0 + (w1 - w0) * j / nw), C(0, 1, 0), BARNSTRAW, .62 + .46 * Sculpt.Dice(i * 17 + j, seed + 1)); for (int i = 0; i < nu; i++) for (int j = 0; j < nw; j++) { int a = f + i * (nw + 1) + j, b = a + nw + 1; m.Face(a, b, a + 1); m.Face(b, b + 1, a + 1); } m.Settle(first);
            int n = (int)((u1 - u0) * (w1 - w0) * 330); for (int k = 0; k < n; k++) { double u = u0 + .02 + (u1 - u0 - .04) * Sculpt.Dice(k, seed + 2), w = w0 + .02 + (w1 - w0 - .04) * Sculpt.Dice(k, seed + 3), t = 6.28 * Sculpt.Dice(k, seed + 4), l = .014 + .018 * Sculpt.Dice(k, seed + 5), y = .0120 * deep; m.Stick(new[] { C(u - l * Math.Cos(t), y, w - l * Math.Sin(t)), C(u, y + .0055, w), C(u + l * Math.Cos(t), y + .001 + .009 * Sculpt.Dice(k, seed + 6), w + l * Math.Sin(t)) }, Even(3, .0012), Lit(BARNSTRAW, .85 + .55 * Sculpt.Dice(k, seed + 7)), t1 => 1, 3); }
        }

        // a wall of the barn from within: upright boards, whitewashed above, bare below, between posts with a rail
        static void Barnwall(Sculpt m, Rooms.Plan p, int side)
        {
            double half = side < 2 ? p.B : p.A, tall = Rooms.TALL; int seed = 12600 + side * 200; const double RAIL = .215; double Shade(double s, double y) => (.80 + .20 * Ease(0, .10, half - Math.Abs(s))) * (.84 + .16 * Ease(0, .16, y)); bool Gate(double s0, double s1) => side == 2 && s1 > Rooms.BARNGATE - Rooms.GATEHALF && s0 < Rooms.BARNGATE + Rooms.GATEHALF;
            Roundholes(p, side, 0, tall, (s0, s1, y0, y1) => Wallpiece(m, p, side, s0, s1, y0, y1, -.0030, (s, y) => Lit(y < RAIL ? OAKEN : LIMEWASH, .5), .3)); int n = (int)Math.Round(2 * half / .072); double wide = half / n;
            for (int k = 0; k < n; k++)
            {
                double s = -half + wide * (2 * k + 1), light = .88 + .16 * Sculpt.Dice(seed + k, 2); void Board(double y0, double y1, double[] c, int e) { if (y1 - y0 > .01) Wallbeam(m, p, side, s, (y0 + y1) / 2, .0010, wide - .0011, (y1 - y0) / 2, .0045, Lit(c, light * Shade(s, (y0 + y1) / 2)), seed + k * 3 + e, 2, .4); }
                Board(0, RAIL, Lit(HONEYWOOD, 1.02), 0); double at = RAIL; foreach (var h in p.Holes[side]) if (s + wide > h[0] && s - wide < h[1]) { Board(at, h[2] - .004, Lit(LIMEWASH, .98), 1); at = h[3] + .004; } Board(at, tall, Lit(LIMEWASH, .98), 2);
            }
            void Rail(double y, double hy) { double from = -half; if (side == 2) { Wallbeam(m, p, 2, (from + Rooms.BARNGATE - Rooms.GATEHALF) / 2, y, .0090, (Rooms.BARNGATE - Rooms.GATEHALF - from) / 2, hy, .0100, Lit(HONEYWOOD, .80), seed + 150, 2, .3); from = Rooms.BARNGATE + Rooms.GATEHALF; } Wallbeam(m, p, side, (from + half) / 2, y, .0090, (half - from) / 2, hy, .0100, Lit(HONEYWOOD, .80), seed + 151, 3, .3); } Rail(RAIL, .0120); Wallbeam(m, p, side, 0, tall - .018, .0100, half, .0170, .0115, Lit(HONEYWOOD, .76), seed + 153, 3, .3);
            int posts = side < 2 ? 2 : 5; for (int k = 0; k <= posts; k++) { double s = -half + 2 * half * k / posts; s = Math.Max(-half + .020, Math.Min(half - .020, s)); if (p.Holes[side].Exists(h => s > h[0] - .045 && s < h[1] + .045) || Gate(s - .03, s + .03)) continue; Wallbeam(m, p, side, s, tall / 2, .0120, .0170, tall / 2, .0140, Lit(HONEYWOOD, .74), seed + 160 + k, 3, .35); foreach (int e in new[] { -1, 1 }) { double q = s + e * .078; if (Math.Abs(q) > half - .01 || p.Holes[side].Exists(h => q > h[0] - .03 && q < h[1] + .03)) continue; Slat(m, Onwall(p, side, s + e * .012, tall - .130, .016), Onwall(p, side, s + e * .092, tall - .036, .016), Inward(side), .0110, .0080, Lit(HONEYWOOD, .72), seed + 170 + k * 2 + e); } }
            foreach (var h in p.Holes[side]) Roomwindow(m, p, side, h, BARNTEAL, seed); if (side == 2) Barngate(m, p); Barnhangings(m, p, side);
        }
        // the gate from within: two wings of boards with a crossed brace, long hinges, a bar across them, a horseshoe over it
        static void Barngate(Sculpt m, Rooms.Plan p)
        {
            const double HIGH = .545; double hw = Rooms.GATEHALF; Wallpiece(m, p, 2, Rooms.BARNGATE - hw, Rooms.BARNGATE + hw, 0, HIGH, .0065, (s, y) => Lit(DARKWOOD, .5), .3);
            foreach (int e in new[] { -1, 1 })
            {
                double mid = Rooms.BARNGATE + e * hw / 2, w = hw / 2 - .004; for (int k = 0; k < 5; k++) Wallbeam(m, p, 2, mid - w + w / 5 * (2 * k + 1), HIGH / 2, .0110, w / 5 - .0010, HIGH / 2 - .004, .0055, Lit(HONEYWOOD, 1.0 + .3 * Sculpt.Dice(k + e, 12810)), 12812 + k * 2 + e, 2, .4);
                Planks.White(() => { foreach (double y in new[] { .034, HIGH / 2, HIGH - .034 }) Wallbeam(m, p, 2, mid, y, .0190, w, .0150, .0050, TRIM, 12830 + e, 2, .3); foreach (int q in new[] { -1, 1 }) { Wallbeam(m, p, 2, mid + q * (w - .015), HIGH / 2, .0185, .0150, HIGH / 2 - .006, .0045, TRIM, 12834 + q, 2, .3); double y0 = q < 0 ? .050 : HIGH / 2 + .016, y1 = q < 0 ? HIGH / 2 - .016 : HIGH - .050; Slat(m, Onwall(p, 2, mid - (w - .030), y0, .0190), Onwall(p, 2, mid + (w - .030), y1, .0190), Inward(2), .0120, .0040, TRIM, 12840 + q); Slat(m, Onwall(p, 2, mid - (w - .030), y1, .0185), Onwall(p, 2, mid + (w - .030), y0, .0185), Inward(2), .0120, .0036, TRIM, 12844 + q); } });
                foreach (double y in new[] { .110, .430 }) Wallbeam(m, p, 2, Rooms.BARNGATE + e * (hw - .060), y, .0170, .0600, .0075, .0020, WROUGHT, 12850, 1); m.Stick(new[] { Onwall(p, 2, Rooms.BARNGATE + e * .030, .215, .020), Onwall(p, 2, Rooms.BARNGATE + e * .030, .220, .040), Onwall(p, 2, Rooms.BARNGATE + e * .030, .280, .040), Onwall(p, 2, Rooms.BARNGATE + e * .030, .285, .020) }, Even(4, .0042), WROUGHT, t => 1.6, 7);
                Wallbeam(m, p, 2, Rooms.BARNGATE + e * (hw + .016), HIGH / 2 + .010, .0130, .0160, HIGH / 2 + .010, .0150, Lit(HONEYWOOD, .78), 12854 + e, 3, .3);
            }
            Wallbeam(m, p, 2, Rooms.BARNGATE, HIGH + .024, .0130, hw + .040, .0170, .0160, Lit(HONEYWOOD, .78), 12857, 3, .3); Posed(m, Onwall(p, 2, Rooms.BARNGATE, HIGH + .036, .032), Inward(2), C(1, 0, 0), q => Horseshoe(q, Lit(BURNISH, 1.2)));
        }
        static void Barnhangings(Sculpt m, Rooms.Plan p, int side)
        {
            if (side == 3)
            {
                // racks from which hay hangs: uprights that lean out from the wall
                foreach (var (at, hs, seed) in new[] { (-1.240, .150, 12900), (-.560, .115, 12930), (-.130, .130, 12960) })
                {
                    double y0 = .300, y1 = .440; Wallbeam(m, p, 3, at, y0, .020, hs, .0100, .0100, Lit(HONEYWOOD, .80), seed, 2); Wallbeam(m, p, 3, at, y1, .092, hs, .0080, .0080, Lit(HONEYWOOD, .86), seed + 1, 2); int n = (int)(hs / .021); for (int k = 0; k <= n; k++) { double s = at - hs + .008 + (2 * hs - .016) * k / n; m.Stick(new[] { Onwall(p, 3, s, y0, .024), Onwall(p, 3, s, y1, .090) }, Even(2, .0036), HONEYWOOD, t => 1.1, 5); }
                    foreach (int e in new[] { -1, 1 }) m.Stick(new[] { Onwall(p, 3, at + e * hs * .92, y1, .004), Onwall(p, 3, at + e * hs * .92, y1, .090) }, Even(2, .0050), HONEYWOOD, t => .9, 6); double[] In(double s, double y) => Onwall(p, 3, s, y, .020 + .060 * (y - y0) / (y1 - y0)); Plate(m, 10, 3, (s, t) => { var q = In(at - hs * .94 + 1.88 * hs * s, y0 + .008 + (.142 + .020 * Math.Sin(s * 9 + seed)) * t); q[2] -= .016; return q; }, (s, t) => .0120, (s, t, up) => Lit(HAYGOLD, .55 + .35 * t));
                    for (int k = 0; k < 90; k++) { double s = at + hs * 1.8 * (Sculpt.Dice(k, seed + 2) - .5), y = y0 + .012 + .130 * Sculpt.Dice(k, seed + 3), a = 6.28 * Sculpt.Dice(k, seed + 4); bool top = k > 56; if (top) y = y1 + .008; var o = In(s, y); o[2] += .002; Crowns.Blade(m, o, Sculpt.Unit(top ? C(Math.Cos(a), .55, .6 * Math.Sin(a) + .3) : C(.5 * Math.Cos(a), -.55, .75)), C(0, .5, 1), .034 + .026 * Sculpt.Dice(k, seed + 5), k % 3 == 0 ? HAYGREEN : HAYGOLD, .8 + .4 * Sculpt.Dice(k, seed + 6)); }
                }
                return;
            }
            if (side == 0)
            {
                // saddles on arms, bridles on pegs
                foreach (var (s, k) in new[] { (.265, 0), (.480, 1) }) { Wallbeam(m, p, 0, s, .285, .060, .0120, .0120, .0600, Lit(HONEYWOOD, .85), 13000 + k, 2); Posed(m, Onwall(p, 0, s, .272, .082), C(0, 1, 0), C(-1, 0, 0), q => Sized(q, C(0, .010, 0), .92, 0, 0, r => Saddle(r, C(0, 0, 0)))); Wallbeam(m, p, 0, s, .500, .012, .0300, .0110, .0080, Lit(HONEYWOOD, .85), 13002 + k, 2); m.Stick(new[] { Onwall(p, 0, s, .500, .016), Onwall(p, 0, s, .508, .042) }, new[] { .0060, .0050 }, BIRCHEN, t => 1.1, 7); Bridleloop(m, p, s, k); }
                return;
            }
            if (side == 1)
            {
                // rosettes won at the fair on a board
                double at = .340; Wallbeam(m, p, 1, at, .420, .0100, .1450, .0420, .0060, Lit(BARNTEAL, 1.3), 13020, 2); for (int k = 0; k < 4; k++) { double s = at - .105 + .070 * k; var c = k % 2 == 0 ? BARNROSE : k == 1 ? CORNBLUE : LEAFGOLD; foreach (int e in new[] { -1, 1 }) Slat(m, Onwall(p, 1, s, .424, .0170), Onwall(p, 1, s + e * .011, .378, .0170), Inward(1), .0055, .0010, Lit(c, .9), 13022 + k); Posy(m, Onwall(p, 1, s, .432, .0170), Inward(1), .0220, c, SHEETED, 9); Dab(m, Onwall(p, 1, s, .432, .0205), Inward(1), .0072, LEAFGOLD); }
                return;
            }
            // the front wall between the windows: a shovel, a broom, a coil of rope on their pegs
            double front = -.830; foreach (var (s, k) in new[] { (front, 0), (front + .075, 1) }) { m.Stick(new[] { Onwall(p, 2, s, .060, .020), Onwall(p, 2, s, .480, .018) }, Even(2, .0058), HONEYWOOD, t => 1.1, 7); if (k == 0) Slat(m, Onwall(p, 2, s, .150, .024), Onwall(p, 2, s, .040, .026), Inward(2), .0380, .0030, Lit(TINNED, 1.1), 13040); else for (int q = 0; q < 11; q++) { double e = (q - 5) / 5.0; m.Stick(new[] { Onwall(p, 2, s + e * .010, .120, .020), Onwall(p, 2, s + e * .034, .030, .024 + .004 * (q % 2)) }, new[] { .0042, .0026 }, BARNSTRAW, t => .7 + .3 * t, 5); } }
            var coil = new List<double[]>(); for (int k = 0; k <= 60; k++) { double a = k * .42, r = .040 + .004 * Math.Sin(k * .9); coil.Add(Onwall(p, 2, front + .165 + r * .8 * Math.Sin(a), .400 + r * 1.25 * Math.Cos(a), .014 + .0004 * k)); } m.Stick(coil, Even(61, .0042), HEMPEN, t => .9, 5);
        }
        static void Bridleloop(Sculpt m, Rooms.Plan p, double s, int k)
        {
            double[] At(double a, double y) => Onwall(p, 0, s + a, y, .036); var strap = k == 0 ? LEATHER : BARNROSE; m.Stick(new[] { At(0, .506), At(-.018, .470), At(-.022, .430), At(-.014, .398), At(0, .392), At(.014, .398), At(.022, .430), At(.018, .470), At(0, .506) }, Even(9, .0036), strap, t => 1.5, 5); m.Stick(new[] { At(-.021, .432), At(0, .426), At(.021, .432) }, Even(3, .0034), strap, t => 1.5, 5);
            foreach (int e in new[] { -1, 1 }) { var ring = new List<double[]>(); for (int q = 0; q <= 10; q++) { double a = 2 * Math.PI * (q % 10) / 10; ring.Add(At(e * .016 + .0070 * Math.Cos(a), .396 + .0070 * Math.Sin(a))); } m.Stick(ring, Even(11, .0016), BRASSY, t => 1.2, 4); }
        }

        static void Barnthings(Sculpt m, Rooms.Plan p)
        {
            double F = Rooms.BOXFRONT; for (int k = 0; k < 4; k++)
            {
                // a partition: boards that rise towards the wall, a rail over them, a post at the front with a brass ball; the two in the middle carry the roof
                double u = Rooms.BOXES[k]; if (k > 0) { for (int q = 0; q < 4; q++) Beam(m, C(u, .034 + .066 * q, (F - p.B) / 2), C(.0075, .0320, (F + p.B) / 2 - .006), Lit(HONEYWOOD, .92 + .20 * Sculpt.Dice(q + k * 5, 13100)), 13101 + q + k * 5, 2, .3); m.Stick(new[] { C(u, .276, F - .010), C(u, .280, -.120), C(u, .300, -.330), C(u, .372, -.500), C(u, .400, -p.B + .010) }, Even(5, .0135), HONEYWOOD, t => .84, 8); for (int q = 0; q < 5; q++) { double w = -.200 - .080 * q; m.Stick(new[] { C(u, .262, w), C(u, .286 + .020 * q * q * .33, w) }, Even(2, .0040), WROUGHT, t => 1.4, 5); } }
                bool tall = k == 1 || k == 2; double high = tall ? .620 : .330; Beam(m, C(u, high / 2, F), C(.0190, high / 2, .0190), Lit(HONEYWOOD, .82), 13130 + k, 3, .35); if (!tall) { Turn(m, new[,] { { .0210, 0 }, { .0210, .0060 }, { .0090, .0100 }, { .0090, .0100 }, { .0165, .0200 }, { .0190, .0320 }, { .0140, .0450 }, { 0, .0500 } }, 14, (q, w) => q < 3 ? Lit(HONEYWOOD, 1.1) : BRASSY, C(u, high, F)); continue; }
                foreach (int e in new[] { -1, 1 }) Slat(m, C(u + e * .010, .500, F), C(u + e * .100, .606, F), C(0, 0, 1), .0110, .0100, Lit(HONEYWOOD, .80), 13136 + k * 2 + e); Beam(m, C(u, .622, F), C(.1200, .0120, .0190), Lit(HONEYWOOD, .80), 13144 + k, 3, .35);
            }
            for (int k = 0; k < 2; k++) Ornaments.Put(m, q => Stalldoor(q, k), C(Rooms.BOXES[k] + .021, 0, F), 1); for (int k = 0; k < 3; k++) { Barntrough(m, Rooms.TROUGHS[k], k == 2 ? .030 : 0); Boxsign(m, k); }
            Barnloft(m, p); double[] lamp = Rooms.Lamp(p); m.Stick(new[] { C(Rooms.BOXES[3], .510, F + .018), C(Rooms.BOXES[3], .520, F + .050), C(lamp[0], .512, lamp[2]), C(lamp[0], .496, lamp[2]) }, Even(4, .0040), WROUGHT, t => 1.5, 6); Barnlamp(m, C(lamp[0], lamp[1] - .034, lamp[2]));
            // on the left at the front: two bales and one on them, the cat's; before the bay's box the child's step and a basket of apples; by the gate a tub of water with a pail
            Strawbale(m, C(-1.420, .054, .520), C(.095, .054, .062), .06, 13200); Strawbale(m, C(-1.215, .054, .515), C(.095, .054, .062), -.08, 13210); Strawbale(m, C(-1.330, .054, .395), C(.095, .054, .060), .04, 13220);
            foreach (var st in new[] { Rooms.APPLESTOOL, Rooms.BRUSHSTOOL }) { Beam(m, C(st[0], Rooms.STOOLY - .0055, st[1]), C(.0520, .0055, .0400), Lit(HONEYWOOD, 1.1), 13230, 3, .3); foreach (int e in new[] { -1, 1 }) Beam(m, C(st[0] + e * .0410, (Rooms.STOOLY - .011) / 2, st[1]), C(.0050, (Rooms.STOOLY - .011) / 2, .0340), Lit(BARNROSE, 1.1), 13231 + e, 2, .3); }
            Ornaments.Put(m, q => { Basket(q, Bowed(.0300, .0400, 0, .038), 4, 14, WITHY, WITHYDARK, .0042, 0, 0, 0, 13240); for (int k = 0; k < 9; k++) { double a = k * 2.4, r = k == 0 ? 0 : k < 4 ? .013 : .026; Apple(q, C(r * Math.Cos(a), k < 4 ? .040 : .034, r * Math.Sin(a)), .0135, k % 3 == 1 ? C(.780, .600, .110) : C(.640, .060, .040), C(.860, .560, .140), 13250 + k); } }, C(Rooms.APPLESTOOL[0] - .115, .001, Rooms.APPLESTOOL[1] + .020), 1);
            Staved(m, C(-.250, 0, .535), .0500, .0560, .1150, OAKEN, 13260); Turn(m, new[,] { { .0480, .1000 }, { 0, .1002 } }, 20, (k, w) => C(.120, .330, .400), C(-.250, 0, .535)); Ornaments.Put(m, q => Pail(q, .0230, .0300, .0480, TINNED, .0310, .0850, 13265), C(-.150, 0, .545), 1);
            // the bench of whoever mends the harness, and what waits there
            double[] b = Rooms.MENDBENCH; Beam(m, C(b[0], Rooms.MENDY - .0070, b[1]), C(.1300, .0070, .0420), Lit(HONEYWOOD, 1.05), 13270, 3, .3); foreach (int e in new[] { -1, 1 }) Beam(m, C(b[0] + e * .1080, (Rooms.MENDY - .014) / 2, b[1]), C(.0080, (Rooms.MENDY - .014) / 2, .0360), Lit(HONEYWOOD, .85), 13272 + e, 2, .3);
        }
        // the low door of a box from its left hinge, one box wide: boards with a crossed brace; Stalldoor(2) is drawn by itself, for the grey goes out
        public static void Stalldoor(Sculpt m, int k)
        {
            double wide = Rooms.BOXES[k + 1] - Rooms.BOXES[k] - .042, high = Rooms.BOXDOOR; int n = (int)Math.Round(wide / .052); for (int q = 0; q < n; q++) Beam(m, C(wide * (q + .5) / n, .012 + (high - .012) / 2, 0), C(wide / n / 2 - .0009, (high - .012) / 2, .0070), Lit(BARNTEAL, 1.15 + .40 * Sculpt.Dice(q + k * 9, 13300)), 13301 + q, 2, .3);
            Planks.White(() => { foreach (double y in new[] { .034, high - .014 }) Beam(m, C(wide / 2, y, .0095), C(wide / 2, .0120, .0050), TRIM, 13320, 2, .3); foreach (int e in new[] { -1, 1 }) Beam(m, C(wide / 2 + e * (wide / 2 - .012), high / 2 + .010, .0090), C(.0120, high / 2 - .012, .0045), TRIM, 13322 + e, 2, .3); Slat(m, C(.024, .046, .0095), C(wide - .024, high - .026, .0095), C(0, 0, 1), .0100, .0040, TRIM, 13325); }); foreach (double y in new[] { .050, high - .030 }) Beam(m, C(.020, y, .0150), C(.0220, .0055, .0014), WROUGHT, 13327, 1);
            m.Stick(new[] { C(wide - .020, high - .044, .012), C(wide - .020, high - .044, .024), C(wide - .050, high - .044, .024) }, Even(3, .0032), WROUGHT, t => 1.6, 6);
        }
        // the trough that hangs on a door; the hay in it is drawn by itself (Troughhay)
        static void Barntrough(Sculpt m, double u, double back)
        {
            double y = Rooms.TROUGHY, w = Rooms.TROUGHW, h = .105; Beam(m, C(u, y, w), C(h, .0050, .0340), Lit(HONEYWOOD, .8), 13340, 2); foreach (int e in new[] { -1, 1 }) { Beam(m, C(u + e * h, y + .024, w), C(.0050, .0280, .0380), Lit(HONEYWOOD, .95), 13341 + e, 2); } Slat(m, C(u, y - .003, w + .032), C(u, y + .050, w + .046), C(0, 0, 1), h, .0050, Lit(HONEYWOOD, 1.02), 13344); Beam(m, C(u, y + .024, w - .036), C(h, .0270, .0045), Lit(HONEYWOOD, .85), 13345, 2);
        }
        public static void Troughhay(Sculpt m)
        {
            Turn(m, new[,] { { .0400, 0 }, { .0420, .0200 }, { .0340, .0360 }, { .0180, .0450 }, { 0, .0470 } }, 16, (k, w) => Lit(HAYGOLD, .60 + .10 * k), (k, w) => 1 + .06 * Math.Sin(w * 5 + k), .80); for (int k = 0; k < m.Count; k++) m.Pos[k * 3] *= 2.2;
            for (int k = 0; k < 70; k++) { double a = 6.28 * Sculpt.Dice(k, 13350), r = Math.Sqrt(Sculpt.Dice(k, 13351)), y = .044 * (1 - r * r * .55), t = 6.28 * Sculpt.Dice(k, 13352); Crowns.Blade(m, C(.084 * r * Math.Cos(a), y - .006, .030 * r * Math.Sin(a)), Sculpt.Unit(C(Math.Cos(t), .45, Math.Sin(t))), C(0, 1, .2), .026 + .022 * Sculpt.Dice(k, 13353), k % 3 == 0 ? HAYGREEN : HAYGOLD, .8 + .45 * Sculpt.Dice(k, 13354)); }
        }
        // the sign on the post left of each box: a daisy, a cornflower, a cloud on an oval board
        static void Boxsign(Sculpt m, int k)
        {
            double[] o = C(Rooms.BOXES[k] + (k == 0 ? .060 : 0), k == 0 ? .262 : .400, Rooms.BOXFRONT + (k == 0 ? .014 : .024)); if (k == 0) Beam(m, C(o[0], .232, Rooms.BOXFRONT), C(.0070, .0340, .0060), Lit(HONEYWOOD, .85), 13360, 2); Posed(m, o, C(0, 0, 1), C(0, 1, 0), q => { Turn(q, new[,] { { .0400, 0 }, { .0420, .0020 }, { .0420, .0050 }, { .0370, .0070 }, { .0370, .0070 }, { 0, .0070 } }, 26, (i, w) => i < 4 ? Lit(BARNROSE, 1.2) : SHEETED); }); double[] z = C(0, 0, 1), c = Plus(o, z, .0085);
            if (k == 0) { Posy(m, c, z, .0270, C(.960, .950, .900), C(.880, .560, .060), 11); } else if (k == 1) { Posy(m, c, z, .0270, CORNBLUE, C(.240, .100, .420), 9); } else { foreach (var (x, y, r) in new[] { (-.016, -.004, .0120), (-.002, .004, .0160), (.014, -.002, .0130), (0, -.008, .0110) }) Dab(m, C(c[0] + x, c[1] + y, c[2]), z, r, C(.300, .440, .620)); foreach (int e in new[] { -1, 0, 1 }) m.Stick(new[] { C(c[0] + e * .011, c[1] - .020, c[2]), C(c[0] + e * .011 - .003, c[1] - .028, c[2]) }, Even(2, .0016), C(.100, .260, .520), t => 1, 4); }
        }
        // a stable lantern: a glass between wires under a tin hood
        static void Barnlamp(Sculpt m, double[] o)
        {
            Turn(m, new[,] { { 0, 0 }, { .0230, 0 }, { .0240, .0080 }, { .0160, .0110 }, { .0160, .0110 }, { 0, .0110 } }, 14, (k, w) => Lit(TINNED, 1.1), o); Turn(m, new[,] { { .0125, .0110 }, { .0170, .0240 }, { .0165, .0380 }, { .0120, .0500 } }, 14, (k, w) => LAMPGLASS, o); Turn(m, new[,] { { .0170, .0495 }, { .0220, .0500 }, { .0130, .0600 }, { .0060, .0640 }, { .0060, .0680 }, { 0, .0680 } }, 14, (k, w) => Lit(TINNED, 1.2), o); for (int k = 0; k < 4; k++) { double a = Math.PI * k / 2 + .4; m.Stick(new[] { C(o[0] + .0200 * Math.Cos(a), o[1] + .008, o[2] + .0200 * Math.Sin(a)), C(o[0] + .0210 * Math.Cos(a), o[1] + .030, o[2] + .0210 * Math.Sin(a)), C(o[0] + .0180 * Math.Cos(a), o[1] + .052, o[2] + .0180 * Math.Sin(a)) }, Even(3, .0014), WROUGHT, t => 1.6, 4); }
        }
        // the loft over the right end: posts, a floor of boards, hay on it; below it the stack, bales and a chest of oats
        static void Barnloft(Sculpt m, Rooms.Plan p)
        {
            double y = Rooms.LOFTY, w1 = Rooms.LOFTW, u0 = Rooms.LOFTU, u1 = p.A - .004; int n = (int)Math.Round((u1 - u0) / .070); double half = (u1 - u0) / n / 2; for (int k = 0; k < n; k++) Beam(m, C(u0 + half * (2 * k + 1), y - .0080, (w1 - p.B) / 2), C(half - .0010, .0080, (w1 + p.B) / 2 - .004), Lit(HONEYWOOD, .95 + .25 * Sculpt.Dice(k, 13400)), 13401 + k, 2, .3);
            foreach (double w in new[] { w1 - .016, -p.B + .030 }) Beam(m, C((u0 + u1) / 2, y - .0270, w), C((u1 - u0) / 2, .0110, .0130), Lit(HONEYWOOD, .78), 13430, 3, .35); foreach (double u in new[] { u0 + .022, 1.000, u1 - .022 }) { Beam(m, C(u, (y - .038) / 2, w1 - .016), C(.0170, (y - .038) / 2, .0170), Lit(HONEYWOOD, .80), 13433, 3, .35); foreach (int e in new[] { -1, 1 }) if (u + e * .09 > u0 && u + e * .09 < u1) Slat(m, C(u + e * .010, y - .130, w1 - .016), C(u + e * .090, y - .040, w1 - .016), C(0, 0, 1), .0095, .0090, Lit(HONEYWOOD, .78), 13436 + e); }
            foreach (var (x, z, rx, rz, h, s) in new[] { (.560, -.440, .190, .120, .130, 1), (.900, -.420, .230, .140, .185, 2), (1.260, -.430, .230, .135, .150, 3), (1.440, -.300, .090, .110, .080, 4) }) Haymound(m, C(x, y, z), rx, rz, h, 13450 + 20 * s); Haymound(m, C(Rooms.HAYSTACK[0], 0, Rooms.HAYSTACK[1]), .180, .160, .200, 13560);
            for (int k = 0; k < 3; k++) Strawbale(m, C(1.170 + (k == 2 ? .10 : .215 * k), k == 2 ? .163 : .054, -.440), C(.098, .054, .064), .05 * (k - 1), 13600 + 10 * k); Beam(m, C(.850, .050, -.470), C(.0900, .0500, .0600), Lit(OAKEN, 1.4), 13640, 3, .4); Posed(m, C(.850, .1000, -.530), C(0, .35, 1), C(0, 1, -.35), q => Beam(q, C(0, .0040, .0620), C(.0930, .0040, .0620), Lit(OAKEN, 1.55), 13641, 3, .3)); Beam(m, C(.850, .0985, -.470), C(.0800, .0030, .0500), Lit(BARNSTRAW, .95), 13642, 5, .2); Beam(m, C(.850, .055, -.4085), C(.0120, .0140, .0020), WROUGHT, 13643, 1);
            // the ladder leans at the loft's left end
            double[] La(double t, double e) => C(.140 + (.318 - .140) * t, .430 * t, -.300 + e * .055); foreach (int e in new[] { -1, 1 }) m.Stick(new[] { La(0, e), La(1, e) }, new[] { .0085, .0070 }, HONEYWOOD, t => .95, 7); for (int k = 1; k < 7; k++) m.Stick(new[] { La(k / 7.0, -1.1), La(k / 7.0, 1.1) }, Even(2, .0058), HONEYWOOD, t => 1.15, 6);
        }
        // a heap of hay: round, with blades that lie over it on all sides
        static void Haymound(Sculpt m, double[] o, double rx, double rz, double high, int seed)
        {
            int from = m.Count; Turn(m, new[,] { { 1.00, 0 }, { 1.02, .10 }, { .90, .42 }, { .66, .74 }, { .34, .94 }, { 0, 1.00 } }, 20, (k, w) => Lit(k % 2 == 0 ? HAYGOLD : HAYGREEN, .58 + .10 * k), (k, w) => 1 + .07 * Math.Sin(w * 4 + k * 1.7 + seed) + .04 * Math.Sin(w * 9 + seed)); for (int k = from; k < m.Count; k++) { m.Pos[k * 3] = o[0] + m.Pos[k * 3] * rx; m.Pos[k * 3 + 1] = o[1] + m.Pos[k * 3 + 1] * high; m.Pos[k * 3 + 2] = o[2] + m.Pos[k * 3 + 2] * rz; }
            int n = (int)(560 * (rx * rz * 3.1 + (rx + rz) * high)) + 50; n = Math.Min(260, n * 3); for (int k = 0; k < n; k++) { double t = (k + .5) / n, a = k * 2.39996, r = Math.Sqrt(1 - t * t) * 1.01, y = Math.Pow(t, .85), s = 6.28 * Sculpt.Dice(k, seed + 1), l = .038 + .034 * Sculpt.Dice(k, seed + 2); double cx = Math.Cos(a), cz = Math.Sin(a); Crowns.Blade(m, C(o[0] + rx * r * cx, o[1] + high * y + .002, o[2] + rz * r * cz), Sculpt.Unit(C(.7 * cx + .8 * Math.Cos(s), .30 - .75 * r * r, .7 * cz + .8 * Math.Sin(s))), Sculpt.Unit(C(cx * r, .4 + y, cz * r)), l, k % 3 == 0 ? HAYGREEN : k % 7 == 0 ? BARNSTRAW : HAYGOLD, .78 + .48 * Sculpt.Dice(k, seed + 3)); }
        }

        // ---- what is in their hands: the fork points along +z, its tines begin at 0; an armful of hay on it; the brush lies on its bristles, which look along -z; an apple; the harness on the knees
        public static void Hayfork(Sculpt m)
        {
            m.Stick(new[] { C(0, 0, -.360), C(0, 0, -.180), C(0, 0, 0) }, new[] { .0058, .0062, .0052 }, HONEYWOOD, t => 1.15, 8); m.Stick(new[] { C(0, 0, -.030), C(0, 0, .006) }, Even(2, .0070), WROUGHT, t => 1.4, 8); m.Stick(new[] { C(-.0240, 0, .0100), C(0, 0, .0040), C(.0240, 0, .0100) }, Even(3, .0040), WROUGHT, t => 1.4, 6); foreach (int e in new[] { -1, 0, 1 }) m.Stick(new[] { C(e * .0240, 0, .0080), C(e * .0250, -.0050, .0400), C(e * .0240, -.0020, .0780) }, new[] { .0036, .0030, .0010 }, WROUGHT, t => 1.7, 6);
        }
        public static void Forkhay(Sculpt m) { Orb(m, C(0, .0200, .0420), .0480, .0280, .0440, y => Lit(HAYGOLD, .70 + 4 * y), 14, 8); for (int k = 0; k < 90; k++) { double t = 1 - 2 * (k + .5) / 90, a = k * 2.39996, r = Math.Sqrt(1 - t * t), s = 6.28 * Sculpt.Dice(k, 13701); var n = C(r * Math.Cos(a), t, r * Math.Sin(a)); Crowns.Blade(m, C(.0460 * n[0], .0200 + .0260 * n[1], .0420 + .0420 * n[2]), Sculpt.Unit(C(n[0] + .8 * Math.Cos(s), n[1] * .6 - .15, n[2] + .8 * Math.Sin(s))), n, .034 + .030 * Sculpt.Dice(k, 13702), k % 3 == 0 ? HAYGREEN : HAYGOLD, .8 + .45 * Sculpt.Dice(k, 13703)); } }
        public static void Bodybrush(Sculpt m) { Posed(m, C(0, 0, 0), C(0, 0, 1), C(0, 1, 0), q => { Turn(q, new[,] { { .0180, -.0030 }, { .0205, -.0020 }, { .0210, .0060 }, { .0180, .0095 }, { 0, .0105 } }, 18, (k, w) => Lit(HONEYWOOD, 1.25), (k, w) => 1, 1.55); Turn(q, new[,] { { .0175, -.0150 }, { .0180, -.0020 } }, 18, (k, w) => Lit(DARKWOOD, .7 + .5 * Sculpt.Dice((int)(w * 5), 13711)), (k, w) => 1, 1.55); Turn(q, new[,] { { 0, -.0150 }, { .0175, -.0150 } }, 18, (k, w) => Lit(DARKWOOD, .8), (k, w) => 1, 1.55); }); m.Stick(new[] { C(-.0200, 0, .0080), C(-.0100, 0, .0220), C(.0100, 0, .0220), C(.0200, 0, .0080) }, Even(4, .0050), LEATHER, t => 1.6, 6); }
        public static void Treatapple(Sculpt m) => Apple(m, C(0, 0, 0), .0165, C(.660, .055, .040), C(.880, .560, .140), 13720);
        public static void Kneeharness(Sculpt m)
        {
            var ring = new List<double[]>(); for (int k = 0; k <= 18; k++) { double a = 2 * Math.PI * (k % 18) / 18; ring.Add(C(.0560 * Math.Cos(a), .006 * Math.Sin(a * 2), .0640 * Math.Sin(a))); } m.Stick(ring, Even(19, .0110), LEATHER, t => 1.5, 8); m.Stick(new[] { C(.050, .002, .030), C(.072, -.030, .046), C(.074, -.072, .050) }, Even(3, .0040), BARNROSE, t => 1.3, 5); foreach (var q in new[] { C(.056, .010, 0), C(-.056, .010, 0), C(0, .010, .064) }) Orb(m, q, .0060, .0060, .0060, y => BRASSY, 8, 6);
        }
    }
}
