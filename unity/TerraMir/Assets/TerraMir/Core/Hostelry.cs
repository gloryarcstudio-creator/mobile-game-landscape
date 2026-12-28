// Step U1052: the inn and the great windmill. The page had wedges for the inn's roofs, a slanting board over its porch, a lamp like a box on a stick, a bare tower of eight flat sides with a hole for a window and a cone
// that turned on it. The inn's walls, windows, shutters and yard stay, and so do the mill's sails (Core/Fittings) and its floor. Here come tiles, gables, a porch with turned rails, a lamppost of cast iron, a painted
// sign, tables of boards, weatherboards row over row, white corner posts, glass, a door on hinges and a cap of shingles with its tail pole. In the model's own space (y up, the doors look to +z).
using System;

namespace TerraMir.Core
{
    public static partial class Herds
    {
        public const int INNTILE = 0xA45A3E, MILLTILE = 0x86603F; const int MILLBOARD = 0x8C6A48;      // MILLBOARD: the page's colour of the tower, by which a player's paint knows it

        // a table of boards on crossed legs; top: the height of its top
        static void Boardtable(Sculpt m, double x, double top, double z, double hx, double hz, int boards, int seed)
        {
            for (int k = 0; k < boards; k++) Beam(m, C(x, top - .0130, z - hz + hz * (2 * k + 1) / boards), C(hx + .008 * Sculpt.Dice(k, seed), .0130, hz / boards - .0015), Lit(PINEWOOD, .90 + .24 * Sculpt.Dice(k, seed + 1)), seed + 1 + k, 2, .4); double leg = hx * .72, w = hz * .82, y = top - .026;
            foreach (int s in new[] { -1, 1 }) { Slat(m, C(x + s * leg, y - .0110, z - w), C(x + s * leg, y - .0110, z + w), C(s, 0, 0), .0110, .0150, OAKEN, seed + 8 + s); Slat(m, C(x + s * (leg + .008), .0100, z - w - .010), C(x + s * (leg + .008), y - .010, z + w * .80), C(s, 0, 0), .0170, .0110, OAKEN, seed + 10 + s); Slat(m, C(x + s * (leg - .012), .0100, z + w + .010), C(x + s * (leg - .012), y - .010, z - w * .80), C(s, 0, 0), .0170, .0110, OAKEN, seed + 12 + s); }
            Slat(m, C(x - leg, top * .47, z), C(x + leg, top * .47, z), C(0, 1, 0), .0140, .0110, OAKEN, seed + 14);
        }
        // a bench to it, on splayed legs
        static void Boardbench(Sculpt m, double x, double top, double z, double hx, double hz, int seed)
        {
            foreach (int k in new[] { -1, 1 }) Beam(m, C(x, top - .0130, z + k * hz * .52), C(hx, .0130, hz * .50), Lit(PINEWOOD, 1.06 + .06 * k), seed + k, 2, .4); double leg = hx * .78; foreach (int s in new[] { -1, 1 }) { foreach (int b in new[] { -1, 1 }) Slat(m, C(x + s * (leg + .02), .0100, z + b * hz * .90), C(x + s * leg, top - .026, z + b * hz * .52), C(s, 0, 0), .0150, .0120, OAKEN, seed + 3 + s + b * 2); Slat(m, C(x + s * (leg + .01), top * .46, z - hz * .72), C(x + s * (leg + .01), top * .46, z + hz * .72), C(s, 0, 0), .0100, .0080, OAKEN, seed + 9 + s); }
        }

        // ---- what comes in the place of this part of the inn; false: it stays
        internal static bool Innhouse(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), y = q.Mid(1), z = q.Mid(2); int side = Math.Sign(x); bool At(double ax, double ay, double az, double e = .02) => Math.Abs(x - ax) < e && Math.Abs(y - ay) < e && Math.Abs(z - az) < e;
            if (q.Faces != 12) return false;
            if (At(0, 1.675, -1.1))
            {
                var r = new Roofing { AlongX = true, U0 = -1.500, U1 = 1.500, Mid = -1.100, Wide = .6850, Over = .155, End = .165, Eave = 1.2900, Top = 2.0650, Rgb = INNTILE, Bend = .15 }; Roofed(m, r, Laid.Beaver, 9, .150, LACEWOOD, 8901); foreach (int s in new[] { -1, 1 }) Gablewall(m, r, s, 1.3000, Lit(OAKEN, 1.15), LACEWOOD, 8905 + s);
                foreach (int s in new[] { -1, 1 }) Lace(m, C(-1.640, 1.2800, -1.100 + s * .8420), C(1.640, 1.2800, -1.100 + s * .8420), 34, .055, LACEWOOD); return true;
            }
            if (At(0, 1.855, -.55)) { var r = new Roofing { AlongX = false, U0 = -1.040, U1 = -.3000, Mid = 0, Wide = .2850, Over = .062, End = .0600, Eave = 1.6950, Top = 1.9850, Rgb = INNTILE, Bend = .10, Inner = true }; Roofed(m, r, Laid.Beaver, 4, .125, LACEWOOD, 8911); Gablewall(m, r, 1, 1.7080, Lit(OAKEN, 1.15), LACEWOOD, 8915); return true; }
            if (At(0, 2.06, -1.1) || At(0, 1.995, -.55) || At(.9, 2.14, -1.45)) return true;      // the page's ridges, its chimney's lid
            if (At(.9, 1.85, -1.45)) { Chimney(m, x, z, .0860, 1.560, 2.260, 8921); return true; }
            // the porch: tiles, rafters under them, posts with braces, rails with turned bars, two steps
            if (At(0, .78, -.14))
            {
                double[] On(double u, double t, double h) => C(u, .6920 + .1880 * t + h * .955, .1700 - .5950 * t + h * .30); Tiles(m, On, -1.6300, 1.6300, 5, 26, INNTILE, Laid.Beaver, 8931); foreach (int s in new[] { 1, -1 }) { var g = C(0, .955 * s, .30 * s); double h = s > 0 ? -.001 : -.014; var c = s > 0 ? Workshops.Tint(INNTILE, .5) : Lit(OAKEN, .75); for (int k = 0; k < 6; k++) { double a = -1.630 + 3.260 * k / 6, b = -1.630 + 3.260 * (k + 1) / 6; int f = m.Corner(On(a, 0, h), g, c); m.Corner(On(b, 0, h), g, c); m.Corner(On(a, 1, h), g, c); m.Corner(On(b, 1, h), g, c); m.Face(f, f + 1, f + 2); m.Face(f + 1, f + 3, f + 2); } }
                for (int k = 0; k < 13; k++) { double u = -1.560 + .2600 * k; Slat(m, On(u, -.01, -.0260), On(u, .94, -.0260), C(0, .955, .30), .0110, .0100, OAKEN, 8941 + k); } Slat(m, C(-1.6300, .6850, .1660), C(1.6300, .6850, .1660), C(0, 0, 1), .0150, .0085, LACEWOOD, 8955); foreach (int w in new[] { -1, 1 }) { Lace(m, C(w > 0 ? .330 : -1.630, .6740, .1740), C(w > 0 ? 1.630 : -.330, .6740, .1740), 16, .042, LACEWOOD); Slat(m, On(w * 1.630, 0, -.012), On(w * 1.630, 1, -.012), C(w, 0, 0), .0170, .0100, LACEWOOD, 8957 + w); }
                Beam(m, C(0, .6650, .0500), C(1.5200, .0200, .0250), OAKEN, 8960, 3, .3); Slat(m, C(-1.6000, .8860, -.4180), C(1.6000, .8860, -.4180), C(0, .4, 1), .0140, .0120, LACEWOOD, 8961); return true;
            }
            if (q.Faces == 12 && Math.Abs(y - .45) < .02 && Math.Abs(z - .05) < .01 && q.Half(1) > .2) { Beam(m, C(x, .4150, z), C(.0270, .2400, .0270), OAKEN, 8965 + side, 2, .3); foreach (double h in new[] { .2020, .6240 }) Beam(m, C(x, h, z), C(.0350, .0130, .0350), OAKEN, 8967 + side, 1, .3); foreach (int s in new[] { -1, 1 }) if (Math.Abs(x + s * .1) < 1.5) Slat(m, C(x + s * .014, .5500, z), C(x + s * .1050, .6460, z), C(0, 0, 1), .0110, .0110, OAKEN, 8969 + s); return true; }
            if (At(side * .875, .42, .06)) { double a = side * .300, b = side * 1.450; Slat(m, C(a, .4280, .0550), C(b, .4280, .0550), C(0, 1, 0), .0220, .0130, OAKEN, 8971 + side); Slat(m, C(a, .2130, .0550), C(b, .2130, .0550), C(0, 1, 0), .0140, .0110, OAKEN, 8973 + side); Beam(m, C(a, .3200, .0550), C(.0200, .1500, .0200), OAKEN, 8975 + side, 1, .3); Orb(m, C(a, .4860, .0550), .0240, .0220, .0240, t => Lit(OAKEN, 1.3), 10, 6); for (int k = 0; k < 13; k++) { double u = .3850 + .0840 * k; if (Math.Abs(u - .75) > .045 && u < 1.41) Turned(m, side * u, .0550, .2220, .4180, .0125, PINEWOOD, 6); } return true; }
            if (q.Faces == 12 && Math.Abs(y - .3) < .02 && Math.Abs(z - .06) < .01 && q.Half(0) < .02) return true;
            if (At(0, .06, .18)) { foreach (var (h, d) in new[] { (.0300, .2150), (.0880, .1350) }) Beam(m, C(0, h, d), C(.3000, .0320, h < .05 ? .0900 : .0560), Lit(FIELDSTONE, .86), 8981, 2, .5); return true; }
            // the table, its benches (what stands on it: Core/Strangers)
            if (At(0, .31, 1)) { Boardtable(m, 0, .330, 1, .860, .220, 4, 9001); return true; } if (At(0, .15, 1.33) || At(0, .15, .67)) { Boardbench(m, 0, .170, z, .800, .075, z > 1 ? 9021 : 9041); return true; }
            if (y < .15 && Math.Abs(Math.Abs(x) - .7) < .02 && (Math.Abs(z - 1.33) < .02 || Math.Abs(z - .67) < .02) || Math.Abs(y - .145) < .01 && Math.Abs(Math.Abs(x) - .76) < .02 && Math.Abs(Math.Abs(z - 1) - .16) < .02) return true;
            // the sign: a post with a brace, a round board with a mug that foams
            if (At(1.72, .52, .3))
            {
                Beam(m, C(x, .5300, z), C(.0300, .5300, .0300), OAKEN, 9061, 2, .3); Beam(m, C(x, .0350, z), C(.0560, .0400, .0560), FIELDSTONE, 9062, 1, .4); Coping(m, C(x, 1.0580, z), .0420, .0420, .0100, .0300, OAKEN); Slat(m, C(x + .010, 1.0000, z), C(1.3150, 1.0000, z), C(0, 0, 1), .0180, .0160, OAKEN, 9063); Slat(m, C(x - .010, .8300, z), C(1.5650, .9880, z), C(0, 0, 1), .0130, .0120, OAKEN, 9064); foreach (double u in new[] { 1.4500, 1.5900 }) m.Stick(new[] { C(u, .9850, z), C(u, .8950, z) }, Even(2, .0042), WROUGHT, t => 1.3, 5);
                foreach (int s in new[] { -1, 1 }) Posed(m, C(1.5200, .7850, z), C(0, 0, s), C(0, 1, 0), b => { if (s > 0) Turn(b, new[,] { { 0, -.0090 }, { .1080, -.0090 }, { .1100, -.0120 }, { .1220, -.0120 }, { .1290, -.0060 }, { .1290, .0060 }, { .1220, .0120 }, { .1100, .0120 }, { .1080, .0090 }, { 0, .0090 } }, 26, (k, w) => k < 2 || k > 7 ? CURTAINTEAL : OAKEN); Signmug(b, .0096); }); return true;
            }
            if (Math.Abs(z - .3) < .03 && x > 1.3) return true;
            // the lamppost (its glass stays), the rail to tie horses to with its trough, the split wood by the wall
            if (At(-1.72, .39, 1.15)) { Lamppost(m, x, z, .7750); return true; } if (At(-1.72, .945, 1.15)) { Lamphood(m, x, z, .9050); return true; }
            if (Math.Abs(z - 1.8) < .01 && Math.Abs(y - .2) < .01) { Beam(m, C(x, .2150, z), C(.0270, .2150, .0270), OAKEN, 9071 + (int)(x * 9), 2, .3); Coping(m, C(x, .4280, z), .0340, .0340, .0080, .0220, OAKEN); return true; }
            if (At(-1.42, .36, 1.8)) { m.Stick(new[] { C(-1.8000, .3560, z), C(-1.4300, .3480, z), C(-1.0500, .3580, z) }, new[] { .0210, .0230, .0200 }, PINEWOOD, t => .95, 8); return true; }
            if (At(-1.45, .06, 1.58)) { foreach (int s in new[] { -1, 1 }) { Beam(m, C(x, .0780, z + s * .0720), C(.2900, .0600, .0110), Lit(PINEWOOD, .95), 9081 + s, 2, .4); Beam(m, C(x + s * .2660, .0780, z), C(.0120, .0560, .0620), OAKEN, 9083 + s, 2, .3); Beam(m, C(x + s * .1700, .0140, z), C(.0190, .0180, .0920), OAKEN, 9085 + s, 1, .3); } return true; }
            if (At(-1.64, .18, -1.05)) { for (int row = 0; row < 4; row++) for (int k = 0; k < 8 - row % 2; k++) { int id = 90 + row * 9 + k; double a = -1.3650 + .0900 * k + .0450 * (row % 2), h = .0480 + .0790 * row; Cordwood(m, C(-1.7600 + .020 * Sculpt.Dice(id, 9091), h, a), C(-1.5300, h, a), .0420 + .0050 * Sculpt.Dice(id, 9092), id); } return true; }
            return false;
        }
        // on the round board: a mug of wood with two hoops, foam that runs over; d: how far before the board, z up
        static void Signmug(Sculpt b, double d)
        {
            var up = C(0, 1, 0); double[] P(double x, double y, double o = 0) => C(x, d + o, y); Inlay(b, up, SAILWHITE, 1, P(-.0520, -.0660), P(.0400, -.0660), P(.0440, .0340), P(-.0560, .0340)); var wood = C(.560, .300, .095); for (int k = 0; k < 4; k++) { double a = -.0480 + .0212 * k; Inlay(b, up, wood, .88 + .18 * (k % 2), P(a, -.0620, .0008), P(a + .0196, -.0620, .0008), P(a + .0204, .0280, .0008), P(a - .0008, .0280, .0008)); }
            foreach (double y in new[] { -.0440, .0100 }) Inlay(b, up, WROUGHT, 1.4, P(-.0530, y, .0014), P(.0410, y, .0014), P(.0415, y + .0100, .0014), P(-.0535, y + .0100, .0014)); foreach (var (x, y, r) in new[] { (-.0440, .0400, .0190), (-.0180, .0500, .0240), (.0120, .0480, .0230), (.0350, .0380, .0170) }) b.Stick(new[] { P(x, y, .0012), P(x, y, .0032) }, Even(2, r), SAILWHITE, t => 1.05, 10); b.Stick(new[] { P(.0420, .0120, .0030), P(.0720, .0100, .0030), P(.0780, -.0140, .0030), P(.0680, -.0400, .0030), P(.0410, -.0420, .0030) }, Even(5, .0062), SAILWHITE, t => 1, 6);
        }

        // ---- the great windmill: what stands (the cart, the sacks: Core/Millyard)
        internal static bool Smockmill(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), y = q.Mid(1), z = q.Mid(2); bool At(double ax, double ay, double az, double e = .02) => Math.Abs(x - ax) < e && Math.Abs(y - ay) < e && Math.Abs(z - az) < e; const double X = -.3, Z = -.4; double Wall(double h) => .7370 - .1167 * h;
            double[] Way(int s) => C(Math.Sin(s * Math.PI / 4), 0, Math.Cos(s * Math.PI / 4)); double[] On(int s, double u, double h, double o) { var n = Way(s); double r = Wall(h) + o; return C(X + n[0] * r + n[2] * u, h, Z + n[2] * r - n[0] * u); } double[] Lean(int s) { var n = Way(s); return Sculpt.Unit(C(n[0], .1167, n[2])); }
            if (q.Faces == 32 && At(X, .19, Z))
            {
                // weatherboards: each row lies over the one below; a white post on every corner, three belts
                const int ROWS = 17; double tan = Math.Tan(Math.PI / 8); for (int s = 0; s < 8; s++) for (int r = 0; r < ROWS; r++)
                    {
                        double y0 = .1600 + 1.8900 * r / ROWS, y1 = .1600 + 1.8900 * (r + 1) / ROWS, cut = (Sculpt.Dice(s * 7 + r, 9101) - .5) * .9; var n = Lean(s); var along = C(Way(s)[2], 0, -Way(s)[0]); foreach (int part in new[] { 0, 1 })
                        {
                            double[] U(double t, double h) => On(s, t * Wall(h) * tan, h, 0); double a = part == 0 ? -1.01 : cut + .004, b = part == 0 ? cut - .004 : 1.01, own = .88 + .20 * Sculpt.Dice(s * 31 + r * 2 + part, 9103); double[] c = Workshops.Tint(MILLBOARD, own), low = Workshops.Tint(MILLBOARD, own * .62), dim = Workshops.Tint(MILLBOARD, own * .70); double[] Off(double[] p, double o) => Plus(p, n, o);
                            int f = m.Corner(Off(U(a, y0 - .012), .0200), n, c, 1); m.Corner(Off(U(b, y0 - .012), .0200), n, c, 1); m.Corner(Off(U(b, y1), .0070), n, dim, 1); m.Corner(Off(U(a, y1), .0070), n, dim, 1); m.Face(f, f + 1, f + 2); m.Face(f, f + 2, f + 3); Planks.Board(m, f, along, C(0, 1, 0), On(s, 0, (y0 + y1) / 2, 0), s * 3.1 + r * 1.7 + part);
                            int e = m.Corner(Off(U(a, y0 - .012), .0200), C(0, -1, 0), low, 1); m.Corner(Off(U(b, y0 - .012), .0200), C(0, -1, 0), low, 1); m.Corner(Off(U(b, y0 - .012), .0020), C(0, -1, 0), low, 1); m.Corner(Off(U(a, y0 - .012), .0020), C(0, -1, 0), low, 1); m.Face(e, e + 2, e + 1); m.Face(e, e + 3, e + 2);
                        }
                    }
                for (int k = 0; k < 8; k++) { double a = (k + .5) * Math.PI / 4; double[] Edge(double h) { double r = Wall(h) / Math.Cos(Math.PI / 8) + .0080; return C(X + Math.Sin(a) * r, h, Z + Math.Cos(a) * r); } Slat(m, Edge(.1500), Edge(2.0300), C(Math.Sin(a), .12, Math.Cos(a)), .0270, .0190, LACEWOOD, 9110 + k); }
                foreach (var (h, w) in new[] { (.1800, .0320), (1.0000, .0230), (1.6900, .0200) }) for (int s = 0; s < 8; s++) { if (s == 0 && h < .5) continue; double half = Wall(h) * tan; Slat(m, On(s, -half, h, .0200), On(s, half, h, .0200), Lean(s), w, .0140, LACEWOOD, 9120 + s); }
                for (int s = 0; s < 8; s++) { double half = Wall(2.03) * tan + .012; Slat(m, On(s, -half, 2.0400, .0100), On(s, half, 2.0400, .0100), Way(s), .0340, .0220, OAKEN, 9130 + s); }
                Millwindow(m, On(2, 0, 1.320, .0060), Lean(2), .068, .088, 9140); Millwindow(m, On(4, 0, .660, .0060), Lean(4), .074, .096, 9145); Millwindow(m, On(6, 0, 1.320, .0060), Lean(6), .068, .088, 9150); Millwindow(m, On(3, 0, 1.840, .0060), Lean(3), .050, .058, 9155); Millwindow(m, On(7, 0, 1.840, .0060), Lean(7), .050, .058, 9160); return true;
            }
            if (q.Faces == 32 && Math.Abs(x - X) < .02 && Math.Abs(z - Z) < .02 && y > .9) return true;      // the page's belts
            // the door on its hinges with a small roof and a lantern beside it, two steps
            if (At(X, .42, .3, .03))
            {
                Hatchway(m, On(0, 0, .4250, .0140), Lean(0), .1200, .2350, 9170); double[] Hood(double u, double t, double h) => C(X + u, .7560 + .0850 * t + h * .92, .4700 - .1620 * t + h * .38); Tiles(m, Hood, -.2050, .2050, 2, 4, MILLTILE, Laid.Shake, 9181); foreach (int s in new[] { 1, -1 }) { var g = C(0, .92 * s, .38 * s); double h = s > 0 ? -.001 : -.013; var c = s > 0 ? Workshops.Tint(MILLTILE, .5) : Lit(OAKEN, .75); int f = m.Corner(Hood(-.205, 0, h), g, c); m.Corner(Hood(.205, 0, h), g, c); m.Corner(Hood(-.205, 1, h), g, c); m.Corner(Hood(.205, 1, h), g, c); m.Face(f, f + 1, f + 2); m.Face(f + 1, f + 3, f + 2); }
                Slat(m, Hood(-.205, 0, -.010), Hood(.205, 0, -.010), C(0, 0, 1), .0120, .0070, LACEWOOD, 9183); foreach (int s in new[] { -1, 1 }) { Slat(m, C(X + s * .1850, .6200, .2700), C(X + s * .1850, .7440, .4400), C(s, 0, 0), .0110, .0110, OAKEN, 9185 + s); Slat(m, Hood(s * .205, 0, -.010), Hood(s * .205, 1, -.010), C(s, 0, 0), .0140, .0080, LACEWOOD, 9187 + s); }
                m.Stick(new[] { C(X + .2350, .6600, .2600), C(X + .2350, .6900, .3100), C(X + .2350, .6850, .3400) }, Even(3, .0055), WROUGHT, t => 1.3, 6); Ornaments.Put(m, WatchLamp, C(X + .2350, .6820, .3400), 1.35, .4); return true;
            }
            if (At(X, .17, .42, .03)) { Beam(m, C(X, .1120, .4050), C(.1700, .0720, .0700), Lit(FIELDSTONE, .86), 9191, 2, .5); Beam(m, C(X, .0720, .5250), C(.1900, .0330, .0600), Lit(FIELDSTONE, .92), 9192, 2, .5); return true; }
            if (At(X, 1.41, .185, .03)) return true; if (At(X, 1.3, .19, .03)) { Millwindow(m, C(X, 1.300, .2060), C(0, 0, 1), .0800, .1010, 9195); return true; }      // the light behind this one: Fittings.Slits
            // the miller's store
            if (At(1.15, .73, .95)) { var r = new Roofing { AlongX = true, U0 = .6500, U1 = 1.6500, Mid = .9500, Wide = .4000, Over = .072, End = .0800, Eave = .5660, Top = .9000, Rgb = MILLTILE, Bend = .14 }; Roofed(m, r, Laid.Shake, 6, .095, LACEWOOD, 9201); foreach (int s in new[] { -1, 1 }) Gablewall(m, r, s, .5700, Lit(PINEWOOD, .95), LACEWOOD, 9205 + s); Framed(m, .6500, 1.6500, .5500, 1.3500, .0200, .5700, .0260, LACEWOOD, 9211); return true; }
            if (At(1.15, .22, 1.365)) { Hatchway(m, C(1.1500, .2400, 1.3560), C(0, 0, 1), .1500, .1850, 9221); return true; } return At(1.15, .6, 1.36);
        }
        // a small window with a cross of bars, a sill and a head; n: the way out of the wall
        static void Millwindow(Sculpt m, double[] at, double[] n, double w, double h, int seed) => Posed(m, at, C(0, 1, 0), n, q =>
        {
            Inlay(q, C(0, 0, 1), C(.070, .210, .270), 1, C(-w, -h, .0130), C(w, -h, .0130), C(w, h, .0130), C(-w, h, .0130)); foreach (int s in new[] { -1, 1 }) Beam(q, C(s * (w + .0100), 0, .0160), C(.0140, h + .0160, .0160), LACEWOOD, seed + s, 1, .3); Beam(q, C(0, h + .0180, .0190), C(w + .0360, .0140, .0210), LACEWOOD, seed + 2, 1, .3); Beam(q, C(0, -h - .0140, .0230), C(w + .0340, .0110, .0270), LACEWOOD, seed + 3, 1, .3); Tooth(q, C(0, 0, .0230), .0060, h, .0040, LACEWOOD); Tooth(q, C(0, h * .12, .0230), w, .0055, .0036, LACEWOOD);
        });

        // ---- its cap, which turns to the wind (+z looks into it): eight slopes of shingles, the house of the shaft, the tail pole by which it is turned
        internal static bool Millcap(Sculpt m, Sculpt.Part q)
        {
            if (q.Faces == 56)
            {
                Tented(m, C(0, 0, 0), 8, 0, .6200, .0060, .7400, .24, 8, .078, MILLTILE, LACEWOOD, 9301, Laid.Shake); Turn(m, new[,] { { .0900, .6500 }, { .0940, .6640 }, { .0560, .7000 }, { .0360, .7400 }, { .0560, .7640 }, { .0560, .7860 }, { .0300, .8120 }, { .0140, .8400 }, { .0100, .9300 }, { 0, .9400 } }, 14, (k, w) => k < 7 ? Lit(OAKEN, 1.1) : LEAFGOLD); return true;
            }
            if (q.Faces == 80) return true; double y = q.Mid(1), z = q.Mid(2); if (q.Faces != 12) return false;
            if (z > .2) { Tooth(m, C(0, .1900, .3600), .1200, .1300, .1900, Workshops.Tint(MILLBOARD, .95)); var r = new Roofing { AlongX = false, U0 = .1000, U1 = .5500, Mid = 0, Wide = .1250, Over = .045, End = .0420, Eave = .3080, Top = .4500, Rgb = MILLTILE, Bend = .08, Inner = true }; Roofed(m, r, Laid.Shake, 3, .080, LACEWOOD, 9311); Gablewall(m, r, 1, .3120, Lit(PINEWOOD, .95), LACEWOOD, 9315); foreach (int s in new[] { -1, 1 }) Beam(m, C(s * .1180, .1900, .5520), C(.0140, .1260, .0130), LACEWOOD, 9317 + s, 1, .3); Posed(m, C(0, .2200, .5300), C(0, 0, 1), C(0, 1, 0), b => { Turn(b, new[,] { { .0900, .0180 }, { .0900, .0290 }, { .0780, .0330 }, { .0560, .0330 }, { .0540, .1200 }, { 0, .1200 } }, 14, (k, w) => k < 3 ? OAKEN : Lit(WROUGHT, 1.3)); }); return true; }
            if (y > -.1) return true;                                                  // the page's brace
            // the pole comes down behind, two struts hold it, a wheel at its end winds it round
            double[] top = C(0, .0600, -.4300), foot = C(0, -1.9400, -1.3000), way = Sculpt.Less(foot, top); double[] On(double t) => Plus(top, way, t); m.Stick(new[] { On(0), On(.3), On(.7), On(1) }, new[] { .0340, .0330, .0290, .0250 }, OAKEN, t => 1, 8); foreach (int s in new[] { -1, 1 }) { m.Stick(new[] { C(s * .4200, .0200, -.3000), Plus(On(.74), C(s, 0, 0), .0220) }, new[] { .0200, .0170 }, PINEWOOD, t => .9, 7); Slat(m, C(0, .0200, -.4400), C(s * .4400, .0200, -.2900), C(0, 1, 0), .0200, .0160, OAKEN, 9321 + s); }
            Posed(m, On(.90), Sculpt.Unit(C(1, 0, 0)), way, b => { b.Stick(new[] { C(0, -.0600, .0300), C(0, .0800, .0300) }, Even(2, .0160), OAKEN, t => 1.1, 8); var rim = new double[15][]; for (int k = 0; k <= 14; k++) { double a = 2 * Math.PI * k / 14; rim[k] = C(Math.Cos(a) * .1050, .0720, .0300 + Math.Sin(a) * .1050); } b.Stick(rim, Even(15, .0095), PINEWOOD, t => 1, 6); for (int k = 0; k < 6; k++) { double a = Math.PI * k / 3; b.Stick(new[] { C(0, .0720, .0300), C(Math.Cos(a) * .1300, .0720, .0300 + Math.Sin(a) * .1300) }, Even(2, .0072), PINEWOOD, t => 1.05, 5); } }); return true;
        }
    }
}
