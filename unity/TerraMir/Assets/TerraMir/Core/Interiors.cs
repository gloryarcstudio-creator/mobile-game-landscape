// Step U1187 (Core/Rooms): what stands in a house. The room's own frame: its middle on the floor, u to the right, y up, w to the front; A and B are half its width and depth between the walls, X the side the
// stove stands on, that of the chimney. The stove and the bed are at the back, the tea table with its two stools before the front window, a chest and a rug in between.
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        static readonly double[] LIMEWASH = { .800, .735, .600 }, STOVEWHITE = { .840, .800, .700 }, GLOWING = { 1.0, .300, .035 }, ASHY = { .050, .040, .036 }, ROOMTEAL = { .040, .290, .300 }, ROOMROSE = { .640, .150, .090 }, ROOMOCHRE = { .700, .400, .090 }, SHEETED = { .880, .850, .760 };
        static readonly double[] WALNUT = { .330, .180, .095 };
        static double[] Roompaint(int seed) => seed % 3 == 0 ? ROOMTEAL : seed % 3 == 1 ? C(.120, .300, .120) : C(.110, .200, .420);

        // the floor: boards along u, each with a joint somewhere
        public static void Roomfloor(Sculpt m, Rooms.Plan p)
        {
            if (p.Round) { Hutfloor(m, p); return; } if (p.Show) { Showfloor(m, p); return; } if (p.Bakes) { Breadfloor(m, p); return; } if (p.Horses) { Barnfloor(m, p); return; } if (p.Irons) { Smithfloor(m, p); return; }
            double a = p.A + .004, b = p.B + .004; int n = Math.Max(4, (int)Math.Round(2 * b / .078)); double half = b / n; int f = m.Count; foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) m.Corner(C(a * s, -.012, b * e), C(0, 1, 0), DARKWOOD, .5); m.Face(f, f + 1, f + 3); m.Face(f, f + 3, f + 2); if (p.Tap) Porchfloor(m, p);
            for (int k = 0; k < n; k++)
            {
                double z = -b + half * (2 * k + 1), joint = -a + 2 * a * (.25 + .5 * Sculpt.Dice(p.Seed + k * 5, 3)); for (int e = 0; e < 2; e++) { double from = e == 0 ? -a : joint, to = e == 0 ? joint : a; Beam(m, C((from + to) / 2, -.009, z), C((to - from) / 2 - .0008, .009, half - .0009), Lit(p.Tap ? WALNUT : p.Boards ? Mix(HONEYWOOD, SAPWOOD, .18) : HONEYWOOD, (p.Tills ? .50 : p.Stores ? .60 : .74) + .30 * Sculpt.Dice(p.Seed + k, e + 7)), p.Seed + k * 2 + e, 2, .16); }
            }
        }

        // the board on top of a wall that is cut: it lies at the height the wall has just now, a little wider than the wall and its boards
        public static void Roomcap(Sculpt m, Rooms.Plan p, int side)
        {
            if (p.Irons) { Smithcap(m, p, side); return; } if (p.Boards && side == 0) Wallbeam(m, p, 0, 0, 0, .0260, .1320, .0070, .0250, Lit(HONEYWOOD, .95), p.Seed + 91); double half = (side < 2 ? p.B : p.A) + Rooms.THICK + .012, t = Rooms.THICK / 2; int n = side < 2 ? 2 : 3; for (int k = 0; k < n; k++) Wallbeam(m, p, side, -half + 2 * half * (k + .5) / n, 0, -t - .003, half / n - .0004, .0070, t + .010, p.Logs || p.Stores || p.Tills ? Lit(HONEYWOOD, .95) : Lit(LIMEWASH, 1.05), p.Seed + side * 7 + k); if (side == 2 && (p.Stores || p.Tills)) Wallbeam(m, p, 2, p.Door, 0, .0140, .1300, .0066, .0110, Lit(HONEYWOOD, 1.02), p.Seed + 95);      // (step U1248: the door is thicker than the wall: what is cut of it stood out beside the cap)
        }

        // a post for a corner of the house, one high
        public static void Roompost(Sculpt m, Rooms.Plan p) => Beam(m, C(0, .46, 0), C(Rooms.THICK / 2 + .015, .54, Rooms.THICK / 2 + .015), p.Logs ? Lit(HONEYWOOD, .95) : Lit(LIMEWASH, 1.05), p.Seed + 60);

        // ---- the walls. On: a point of the inner face of a wall: s along it, y up, d into the room
        static double[] Onwall(Rooms.Plan p, int side, double s, double y, double d) => side == 0 ? C(p.A - d, y, s) : side == 1 ? C(-p.A + d, y, s) : side == 2 ? C(s, y, p.B - d) : C(s, y, -p.B + d);
        static double[] Inward(int side) => side == 0 ? C(-1, 0, 0) : side == 1 ? C(1, 0, 0) : side == 2 ? C(0, 0, -1) : C(0, 0, 1);
        // a beam at a wall: hs half its length along it, hd how thick
        static void Wallbeam(Sculpt m, Rooms.Plan p, int side, double s, double y, double d, double hs, double hy, double hd, double[] c, int seed, int grain = 2, double wear = .3) => Beam(m, Onwall(p, side, s, y, d), side < 2 ? C(hd, hy, hs) : C(hs, hy, hd), c, seed, grain, wear);
        static void Wallpiece(Sculpt m, Rooms.Plan p, int side, double s0, double s1, double y0, double y1, double d, Func<double, double, double[]> paint, double cell = .09)
        {
            if (s1 - s0 < 1e-4 || y1 - y0 < 1e-4) return; int ns = Math.Max(1, (int)Math.Ceiling((s1 - s0) / cell)), ny = Math.Max(1, (int)Math.Ceiling((y1 - y0) / cell)), f = m.Count; var n = Inward(side);
            for (int i = 0; i <= ns; i++) for (int j = 0; j <= ny; j++) { double s = s0 + (s1 - s0) * i / ns, y = y0 + (y1 - y0) * j / ny; m.Corner(Onwall(p, side, s, y, d), n, paint(s, y)); }
            for (int i = 0; i < ns; i++) for (int j = 0; j < ny; j++) { int a = f + i * (ny + 1) + j, b = a + ny + 1; m.Face(a, b, a + 1); m.Face(b, b + 1, a + 1); }
        }
        // the pieces of a wall round its windows
        static void Roundholes(Rooms.Plan p, int side, double y0, double y1, Action<double, double, double, double> piece)
        {
            double half = side < 2 ? p.B : p.A, at = -half; foreach (var h in p.Holes[side]) { piece(at, h[0], y0, y1); if (h[2] > y0) piece(h[0], h[1], y0, Math.Min(y1, h[2])); if (h[3] < y1) piece(h[0], h[1], Math.Max(y0, h[3]), y1); at = h[1]; } piece(at, half, y0, y1);
        }

        public static void Roomwall(Sculpt m, Rooms.Plan p, int side)
        {
            if (p.Horses) { Barnwall(m, p, side); return; } if (p.Irons) { Smithwall(m, p, side); return; } if (p.Stores) { Storewall(m, p, side); return; } if (p.Tills) { Bankwall(m, p, side); return; }      // step U1220
            double half = side < 2 ? p.B : p.A, tall = Rooms.TALL; int seed = p.Seed + side * 101; var dye = p.Plays ? Lit(PLUSH, 1.15) : p.Rule ? Lit(TEALCLOTH, 1.6) : p.Show ? Lit(OAKEN, 1.15) : Liked(p, Homestyle.Part.Panels, Roompaint(p.Seed)); var lime = Liked(p, Homestyle.Part.Walls, p.Lime); bool tinted = p.Logs && p.Lived && Homestyle.Get(p.Taste, Homestyle.Part.Walls) > 0;
            double Shade(double s, double y) => (.80 + .20 * Ease(0, .10, half - Math.Abs(s))) * (.84 + .16 * Ease(0, .16, y)) * (.97 + .06 * Sculpt.Dice(Math.Round(s * 40) + side, Math.Round(y * 40)));      // it is darker in the corners and at the floor
            if (p.Logs)
            {
                // logs, one over the other, with moss between them
                Roundholes(p, side, 0, tall, (s0, s1, y0, y1) => Wallpiece(m, p, side, s0, s1, y0, y1, 0, (s, y) => Lit(C(.150, .120, .045), Shade(s, y)))); int rows = 9; double high = tall / rows;
                for (int k = 0; k < rows; k++) { double y = high * (k + .5); int row = k; Roundholes(p, side, y - .001, y + .001, (s0, s1, y0, y1) => { if (s1 - s0 > .02 && !p.Holes[side].Exists(h => h[0] <= s0 + 1e-6 && h[1] >= s1 - 1e-6 && h[2] < y && h[3] > y)) m.Stick(new[] { Onwall(p, side, s0, y, -.012), Onwall(p, side, s0 + .3 * (s1 - s0), y, -.012), Onwall(p, side, s0 + .7 * (s1 - s0), y, -.012), Onwall(p, side, s1, y, -.012) }, Even(4, high * .53), tinted ? Lit(lime, .74 + .20 * Sculpt.Dice(seed + row, 5)) : Lit(HONEYWOOD, (p.Tap ? .88 : p.Boards ? .74 : .66) + .24 * Sculpt.Dice(seed + row, 5)), t => 1, 10); }); }
            }
            else
            {
                const double RAIL = .172; Roundholes(p, side, RAIL, tall, (s0, s1, y0, y1) => Wallpiece(m, p, side, s0, s1, y0, y1, 0, (s, y) => Lit(lime, Shade(s, y)))); Wallpattern(m, p, side, RAIL + .014, tall - .085, half, lime, dye, Shade);
                // boards painted in the house's colour, a rail over them, and a stencilled band under the ceiling
                Roundholes(p, side, 0, RAIL, (s0, s1, y0, y1) => Wallpiece(m, p, side, s0, s1, y0, y1, -.0030, (s, y) => Lit(dye, .55), .3));      // (behind them, or the grass shines through the seams)
                int n = (int)Math.Round(2 * half / .058); double wide = half / n; for (int k = 0; k < n; k++) Wallbeam(m, p, side, -half + wide * (2 * k + 1), RAIL / 2, .001, wide - .0010, RAIL / 2, .0045, Lit(dye, (.86 + .20 * Sculpt.Dice(seed + k, 2)) * (.80 + .20 * Ease(0, .1, half - Math.Abs(-half + wide * (2 * k + 1))))), seed + k, 2, .5);
                Wallbeam(m, p, side, 0, RAIL + .004, .004, half, .0065, .0095, Lit(dye, 1.25), seed + 71); int q = p.Class && side == 1 ? 0 : (int)Math.Round(2 * half / .062); for (int k = 0; k < q; k++)
                {
                    double s = -half + 2 * half * (k + .5) / q, y = tall - .055; if (p.Holes[side].Exists(h => s > h[0] - .02 && s < h[1] + .02 && h[3] > y - .05)) continue; var c = p.Show ? k % 2 == 0 ? LEAFGOLD : SHEETED : k % 2 == 0 ? ROOMROSE : dye; int f = m.Count; var g = Inward(side); double r = k % 2 == 0 ? .017 : .011;
                    m.Corner(Onwall(p, side, s - r, y, .0012), g, c, Shade(s, y)); m.Corner(Onwall(p, side, s, y + r * 1.15, .0012), g, c, Shade(s, y)); m.Corner(Onwall(p, side, s + r, y, .0012), g, c, Shade(s, y)); m.Corner(Onwall(p, side, s, y - r * 1.15, .0012), g, c, Shade(s, y)); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3);
                }
            }
            foreach (var h in p.Holes[side]) Roomwindow(m, p, side, h, dye, seed);
            if (side == 2 && !double.IsNaN(p.Door)) Roomdoor(m, p, dye); if (p.Class) Classhangings(m, p, side, dye); else if (p.Show) Showhangings(m, p, side); else if (p.Tap) Taphangings(m, p.Nearer(.024), side); else if (p.Rule) Councilhangings(m, p, side); else if (p.Plays) Concerthangings(m, p, side); else if (p.Bakes) Breadhangings(m, p, side); else if (p.Weaves) Loomhangings(m, p, side); else if (p.Carves) Joinhangings(m, p, side); else if (p.Boards) Sawhangings(m, p, side); else Roomhangings(m, p.Logs ? p.Nearer(.024) : p, side, dye);
        }

        // a window from within: the wall's thickness round it, a frame, a sill with a pot of flowers, two curtains on a rod
        static void Roomwindow(Sculpt m, Rooms.Plan p, int side, double[] h, double[] dye, int seed)
        {
            double s = (h[0] + h[1]) / 2, y = (h[2] + h[3]) / 2, hs = (h[1] - h[0]) / 2, hy = (h[3] - h[2]) / 2, pane = h.Length > 4 ? Math.Max(-.0190, Math.Min(-.0120, h[4] + .0025)) : -.0190, off = p.Logs ? .018 : .004; var along = side < 2 ? C(0, 0, 1) : C(1, 0, 0);
            void Reveal(double s0, double y0, double s1, double y1, double[] g, double light) { int f = m.Count; foreach (double d in new[] { 0, -Rooms.THICK }) { m.Corner(Onwall(p, side, s0, y0, d), g, STOVEWHITE, light); m.Corner(Onwall(p, side, s1, y1, d), g, STOVEWHITE, light); } m.Face(f, f + 1, f + 2); m.Face(f + 1, f + 3, f + 2); }
            Reveal(h[0], h[2], h[1], h[2], C(0, 1, 0), 1.1); Reveal(h[0], h[3], h[1], h[3], C(0, -1, 0), .7); Reveal(h[0], h[2], h[0], h[3], along, .9); Reveal(h[1], h[2], h[1], h[3], Lit(along, -1), .9);
            Planks.White(() =>
            {
                foreach (int e in new[] { -1, 1 }) Wallbeam(m, p, side, s + e * (hs + .008), y, .003, .0095, hy + .016, .0065, SHEETED, seed + 81 + e); Wallbeam(m, p, side, s, h[3] + .008, .004, hs + .022, .0095, .0075, SHEETED, seed + 83); Wallbeam(m, p, side, s, h[2] - .006, .014, hs + .028, .0060, .0200, SHEETED, seed + 84);
                Wallbeam(m, p, side, s, y, pane + .0055, .0045, hy, .0045, SHEETED, seed + 85, 1); Wallbeam(m, p, side, s, y + hy * .25, pane + .0055, hs, .0045, .0045, SHEETED, seed + 86, 1);
            }); Outlook(m, (a, b, d) => Onwall(p, side, a, b, d), h, pane, Inward(side), seed + (int)Math.Round(s * 50)); if (p.Horses || p.Irons || p.Boards || p.Stores || p.Tills) return;      // step U1225
            // (step U1225: before the logs, not in them)
            m.Stick(new[] { Onwall(p, side, h[0] - .040, h[3] + .030, .020 + off), Onwall(p, side, h[1] + .040, h[3] + .030, .020 + off) }, Even(2, .0032), GILDING, t => 1, 7); foreach (double e in new[] { h[0] - .042, h[1] + .042 }) Orb(m, Onwall(p, side, e, h[3] + .030, .020 + off), .0062, .0062, .0062, t => GILDING, 9, 6);
            var cloth = Liked(p, Homestyle.Part.Curtains, Owncurtain(p)); foreach (int e in new[] { -1, 1 })
            {
                // drawn aside: gathered by a band at half its height, fuller below
                double outer = e < 0 ? h[0] - .034 : h[1] + .034, wide = hs * .72 + .034, top = h[3] + .028, low = h[2] - (p.Carves ? .008 : .040); Sail(m, 16, 10, (a, t) => { double pinch = 1 - .52 * Math.Exp(-Math.Pow((t - .62) / .20, 2)), sway = Math.Sin(a * 26 + e) * (.0035 + .0030 * t); return Onwall(p, side, outer - e * wide * pinch * a, top + (low - top) * t, .017 + off + sway); }, (a, t) => .0008, (a, t, up) => t is > .90 and < .955 ? SHEETED : Lit(cloth, .92 + .16 * Math.Cos(a * 26 + e)));
                double w0 = wide * .48; Wallbeam(m, p, side, outer - e * w0 / 2, top + (low - top) * .62, .017 + off, w0 / 2 + .003, .0050, .0090, GILDING, seed + 90, 1, .6);
            }
            if (side == 2 || side == 3) Flowerpot(m, Onwall(p, side, s + hs * .30, h[2], .010), .024, seed);
        }
        static void Flowerpot(Sculpt m, double[] o, double r, int seed)
        {
            Turn(m, new[,] { { 0, 0 }, { r * .62, 0 }, { r * .86, r * 1.25 }, { r * .86, r * 1.25 }, { r, r * 1.25 }, { r, r * 1.60 }, { r * .84, r * 1.60 }, { r * .80, r * 1.40 }, { 0, r * 1.40 } }, 14, (k, w) => k > 6 ? POTEARTH : Lit(TERRACE, k > 3 ? 1.1 : .92), o); for (int k = 0; k < 5; k++) { double w = k * 1.2566 + seed, d = k == 0 ? 0 : r * .62; Keepflower(m, o[0] + d * Math.Cos(w), o[1] + r * (3.4 + .7 * Sculpt.Dice(k, seed)), o[2] + d * Math.Sin(w) * .8, r * .44, k % 2 == 0 ? PETALROSE : FUCHSIA, seed + k); }
        }

        // the door from within: five boards on two cross pieces, iron hinges, a handle; a mat before it is laid by the furniture
        static void Roomdoor(Sculpt m, Rooms.Plan p, double[] dye) => Roomdoor(m, p, dye, 2, p.Door);
        static void Roomdoor(Sculpt m, Rooms.Plan p, double[] dye, int side, double at)
        {
            const double HALF = .098, HIGH = .455; for (int k = 0; k < 5; k++) Wallbeam(m, p, side, at - HALF + HALF / 5 * (2 * k + 1), HIGH / 2, .010, HALF / 5 - .0008, HIGH / 2, .006, Lit(DOORWOOD, 1.25 + .5 * Sculpt.Dice(k, p.Seed)), 300 + k); foreach (double y in new[] { .10, .35 }) { Wallbeam(m, p, side, at, y, .019, HALF - .010, .017, .0045, Lit(DOORWOOD, 1.7), 310); Wallbeam(m, p, side, at - HALF * .45, y, .0245, HALF * .52, .0050, .0012, WROUGHT, 311, 1); }
            var trim = p.Boards ? Lit(HONEYWOOD, 1.3) : SHEETED; void Casing() { foreach (int e in new[] { -1, 1 }) Wallbeam(m, p, side, at + e * (HALF + .014), HIGH / 2 + .008, .010, .0135, HIGH / 2 + .008, .011, trim, 320 + e); Wallbeam(m, p, side, at, HIGH + .022, .011, HALF + .030, .0140, .0125, trim, 323); } if (p.Boards) Casing(); else Planks.White(Casing);
            m.Stick(new[] { Onwall(p, side, at + HALF * .72, .200, .016), Onwall(p, side, at + HALF * .72, .205, .034), Onwall(p, side, at + HALF * .72, .245, .034), Onwall(p, side, at + HALF * .72, .250, .016) }, Even(4, .0040), WROUGHT, t => 1.6, 7);
        }

        // what hangs on the walls: at the back between the stove and the bed a shelf with plates, by the table a clock, over the chest a picture of a ship, by the door a coat and a hat
        static void Roomhangings(Sculpt m, Rooms.Plan p, int side, double[] dye)
        {
            Homehanging(m, p, side);      // step U1200
            bool Free(double s, double hs) => !p.Holes[side].Exists(h => s + hs > h[0] - .045 && s - hs < h[1] + .045) && !(side == 2 && Math.Abs(s - p.Door) < hs + .13);
            double Find(double hs, double want) { double half = (side < 2 ? p.B : p.A) - hs - .02; for (double d = 0; d < 1; d += .02) foreach (int e in new[] { 1, -1 }) { double s = want + d * e; if (Math.Abs(s) <= half && Free(s, hs) && !(side == 3 && Math.Sign(s) == p.X && Math.Abs(s) + hs > p.A - Rooms.STOVE * 2 - .02)) return s; } return double.NaN; }
            if (side == 3 && Find(.10, 0) is var at && !double.IsNaN(at))
            {
                foreach (double y in new[] { .385, .495 }) { Wallbeam(m, p, 3, at, y, .034, .108, .0052, .034, Lit(OAKEN, 1.3), 331); foreach (int e in new[] { -1, 1 }) Wallbeam(m, p, 3, at + e * .088, y - .018, .016, .0050, .0150, .0160, Lit(OAKEN, 1.1), 333 + e); }
                for (int k = 0; k < 3; k++) { int own = k; Posed(m, Onwall(p, 3, at - .068 + .068 * k, .426, .016), C(0, .24, 1), C(0, 1, 0), q => Turn(q, new[,] { { .0170, 0 }, { .0230, .0010 }, { .0340, .0060 }, { .0355, .0076 }, { .0330, .0078 }, { .0230, .0036 }, { 0, .0032 } }, 18, (r, w) => r is 2 or 3 or 4 ? own == 1 ? ROOMROSE : Lit(LAGOON, 1.6) : r == 6 ? own == 1 ? GILDING : CORALINK : CHINA)); }
                Placed2(m, q => Potjug(q, 2), .42, Onwall(p, 3, at - .062, .5005, .036)); Placed2(m, q => Potjug(q, 0), .36, Onwall(p, 3, at + .006, .5005, .036)); Placed2(m, q => Potjug(q, 4), .40, Onwall(p, 3, at + .070, .5005, .036));
            }
            if (side == (p.X > 0 ? 1 : 0) && Find(.055, p.B * .55) is var by && !double.IsNaN(by))
            {
                // the clock with its weights
                Posed(m, Onwall(p, side, by, .470, 0), Inward(side), C(0, 1, 0), q => Turn(q, new[,] { { .0520, 0 }, { .0560, .0040 }, { .0560, .0150 }, { .0520, .0200 }, { .0460, .0200 }, { .0440, .0170 }, { .0440, .0170 }, { 0, .0170 } }, 26, (k, w) => k > 5 ? CHINA : Lit(k == 3 || k == 4 ? GILDING : OAKEN, 1.2)));
                for (int k = 0; k < 12; k++) { double w = Math.PI * k / 6; Dab(m, Plus(Onwall(p, side, by + .0360 * Math.Sin(w), .470 + .0360 * Math.Cos(w), 0), Inward(side), .0174), Inward(side), k % 3 == 0 ? .0042 : .0026, WROUGHT); } foreach (var (w, l) in new[] { (5.2, .022), (.9, .032) }) m.Stick(new[] { Onwall(p, side, by, .470, .0190), Onwall(p, side, by + l * Math.Sin(w), .470 + l * Math.Cos(w), .0190) }, new[] { .0024, .0012 }, WROUGHT, t => 1, 5);
                foreach (int e in new[] { -1, 1 }) { double low = e < 0 ? .335 : .300; m.Stick(new[] { Onwall(p, side, by + e * .018, .420, .010), Onwall(p, side, by + e * .018, low, .010) }, Even(2, .0014), WROUGHT, t => 2, 4); Orb(m, Onwall(p, side, by + e * .018, low - .012, .012), .0085, .0170, .0085, t => GILDING, 10, 7); }
            }
            if (!(p.Pic && Rooms.Picplace(p) != null) && side == (p.X > 0 ? 0 : 1) && Find(.075, p.B * .42) is var on && !double.IsNaN(on))
            {
                Wallpiece(m, p, side, on - .062, on + .062, .375, .465, .006, (s, y) => y < .405 ? Lit(LAGOON, 1.5) : Mix(C(.640, .780, .800), C(.930, .760, .520), Ease(.465, .405, y)), .016); double way = side == 0 ? 1 : -1; double[] V(double s, double y) => Onwall(p, side, on + s * way, y, .0068); int f = m.Count; var g = Inward(side);
                foreach (var v in new[] { V(-.030, .408), V(.030, .408), V(.022, .396), V(-.022, .396), V(-.002, .412), V(-.002, .452), V(-.026, .414), V(.003, .412), V(.003, .446), V(.024, .414) }) m.Corner(v, g, m.Count - f < 4 ? DARKWOOD : CHINA); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); m.Face(f + 4, f + 5, f + 6); m.Face(f + 7, f + 8, f + 9);
                foreach (int e in new[] { -1, 1 }) { Wallbeam(m, p, side, on + e * .068, .420, .007, .0070, .0590, .0070, Lit(GILDING, .95), 341 + e, 1); Wallbeam(m, p, side, on, .420 + e * .052, .007, .0750, .0070, .0072, Lit(GILDING, .95), 343 + e, 1); }
            }
            if (side == 2 && Find(.10, p.Door + p.X * .24) is var peg && !double.IsNaN(peg))
            {
                Wallbeam(m, p, 2, peg, .440, .006, .095, .0120, .0060, Lit(OAKEN, 1.3), 351); foreach (int e in new[] { -1, 1 }) m.Stick(new[] { Onwall(p, 2, peg + e * .055, .440, .010), Onwall(p, 2, peg + e * .055, .446, .034) }, new[] { .0050, .0062 }, Lit(OAKEN, 1.5), t => 1, 7);
                var coat = p.Seed % 2 == 0 ? C(.110, .200, .420) : C(.460, .110, .070); Sail(m, 14, 9, (a, t) => { double r = .020 + .026 * Math.Pow(t, .6), w = (a - .5) * 2.6; return Onwall(p, 2, peg - .055 + r * 1.25 * Math.Sin(w), .432 - .215 * t, .012 + r * .55 * Math.Cos(w) + .0025 * Math.Sin(a * 30) * t); }, (a, t) => .0012, (a, t, up) => t > .94 ? Lit(coat, .6) : Math.Abs(a - .5) < .035 ? Lit(coat, 1.8) : Lit(coat, .95 + .18 * Math.Cos(a * 30)));
                Posed(m, Onwall(p, 2, peg + .055, .432, .024), Plus(Inward(2), C(0, .6, 0), 1), C(0, 1, 0), q => Turn(q, new[,] { { .0480, .0020 }, { .0500, .0050 }, { .0310, .0090 }, { .0290, .0230 }, { .0220, .0330 }, { 0, .0350 } }, 20, (k, w) => k == 2 ? ROOMROSE : Lit(STRAWGOLD, .90 + .14 * Math.Sin(w * 9 + k))));
            }
        }
        static void Placed2(Sculpt m, Action<Sculpt> draw, double size, double[] at, double turn = 0) => Ornaments.Put(m, draw, at, size, turn);
    }
}
