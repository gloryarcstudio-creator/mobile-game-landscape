// Step U1077: the harbour office at the foot of the pier, which was a few plain blocks: a timbered house under tiles laid row by row, a round tower of cut stone with a pointed roof and a ship for a vane, a balcony with
// turned balusters and a spyglass, stairs that lead up to it, real windows. The panes keep the colour that Core/Quayside knows, so that they are lit in the evening like those of the harbour's huts.
using System;

namespace TerraMir.Core
{
    public static class Customs
    {
        public const string NAME = "bld_office"; public const int TILE = 0xB65C44, CONE = 0x835054, PANE = 0xffdb86, STONE = 0xD8C6A4;
        public const double WIDE = .692, DEEP = .545, WALLS = 1.190, FLOOR = .850, TOWERX = .550, TOWERZ = -.290, TOWER = .330, CROWN = 1.420;      // the house's walls, the balcony, the round tower
    }

    public static partial class Herds
    {
        static Roofing Officeroof() => new Roofing { U0 = -Customs.DEEP, U1 = Customs.DEEP, Mid = 0, Wide = Customs.WIDE, Over = .1610, End = .1400, Eave = 1.1000, Top = 1.6900, Rgb = Customs.TILE, Bend = .20 };

        // a board of twelve triangles from a to b, for what is thin
        static void Lath(Sculpt m, double[] a, double[] b, double[] face, double wide, double deep, double[] c, int seed) { var d = Sculpt.Less(b, a); double l = Math.Sqrt(Rounding.Dot(d, d)); Posed(m, C((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, (a[2] + b[2]) / 2), d, face, q => Lightboard(q, C(0, 0, 0), C(wide, l / 2, deep), c, seed)); }
        // a window: the pane that shines in the evening, curtains, a white cross and frame, a sill; shutters of boards if there is room for them. at: its middle on the wall, n: outwards
        static void Officelight(Sculpt m, double[] at, double[] n, double w, double h, bool shutters, int seed)
        {
            var side = C(n[2], 0, -n[0]); double[] P(double u, double v, double o) => C(at[0] + side[0] * u + n[0] * o, at[1] + v, at[2] + side[2] * u + n[2] * o); const double GLAZED = .0080;
            Inlay(m, n, Workshops.Tint(Customs.PANE, 1), 1, P(-w, -h, GLAZED), P(w, -h, GLAZED), P(w, h, GLAZED), P(-w, h, GLAZED)); var o1 = P(0, 0, GLAZED); Joinery.Veil(m, new[] { o1[0], o1[1], o1[2], n[0], n[2], w, h }, seed);
            Lath(m, P(0, -h, .0150), P(0, h, .0150), n, .0050, .0045, LACEWOOD, seed + 1); Lath(m, P(-w, h * .20, .0150), P(w, h * .20, .0150), n, .0050, .0045, LACEWOOD, seed + 2);
            foreach (int s in new[] { -1, 1 }) Lath(m, P(s * (w + .0110), -h, .0140), P(s * (w + .0110), h, .0140), n, .0125, .0120, LACEWOOD, seed + 3); Slat(m, P(-w - .0260, h + .0120, .0160), P(w + .0260, h + .0120, .0160), n, .0140, .0150, LACEWOOD, seed + 4); Slat(m, P(-w - .0340, -h - .0110, .0230), P(w + .0340, -h - .0110, .0230), n, .0105, .0230, OAKEN, seed + 5);
            if (!shutters) return; double broad = Math.Min(.0400, w * .48); foreach (int s in new[] { -1, 1 })
            {
                double u = s * (w + .0290 + broad); foreach (int e in new[] { -1, 1 }) Lath(m, P(u + e * broad * .50, -h - .004, .0090), P(u + e * broad * .50, h + .004, .0090), n, broad * .47, .0070, Lit(CURTAINTEAL, e < 0 ? .95 : 1.12), seed + 6 + e); foreach (int e in new[] { -1, 1 }) Lath(m, P(u - broad * .94, e * h * .62, .0180), P(u + broad * .94, e * h * .62, .0180), n, .0090, .0040, Lit(CURTAINTEAL, .78), seed + 9);
            }
        }
        // the same for a round window
        static void Officeport(Sculpt m, double[] at, double[] n, double r)
        {
            var side = C(n[2], 0, -n[0]); Oculus(m, at, n, r); var disc = new double[16][]; for (int k = 0; k < 16; k++) { double w = 2 * Math.PI * k / 16; disc[k] = C(at[0] + side[0] * Math.Cos(w) * r + n[0] * .0092, at[1] + Math.Sin(w) * r, at[2] + side[2] * Math.Cos(w) * r + n[2] * .0092); } Inlay(m, n, Workshops.Tint(Customs.PANE, 1), 1, disc);
        }

        // the wall of the round tower: courses of cut stones that follow its round, each a little out of line; those inside the house are left out
        static void Towerstones(Sculpt m, double x, double z, double r, double low, double high, int courses, int around, Func<double, double, double, bool> hidden, int seed)
        {
            Ornaments.Put(m, q => Turn(q, new[,] { { r - .0060, low }, { r - .0060, high } }, 28, (k, w) => Workshops.Tint(Customs.STONE, .50)), C(x, 0, z), 1); double h = (high - low) / courses; double[] across = { 0, .08, .92, 1 }, up = { 0, .09, .91, 1 };
            for (int c = 0; c < courses; c++) for (int k = 0; k < around; k++)
                {
                    double a0 = 2 * Math.PI * (k + (c % 2) * .5 + .010) / around, a1 = a0 + 2 * Math.PI * .980 / around, mid = (a0 + a1) / 2, y0 = low + h * c + .0020, y1 = low + h * (c + 1) - .0020; if (hidden(x + Math.Sin(mid) * r, (y0 + y1) / 2, z + Math.Cos(mid) * r)) continue;
                    int own = c * around + k, f = m.Count; double proud = .0045 + .0060 * Sculpt.Dice(own, seed), light = .78 + .24 * Sculpt.Dice(own, seed + 1), warm = .07 * (Sculpt.Dice(own, seed + 2) - .5); var paint = Workshops.Tint(Customs.STONE, light); paint = C(paint[0] * (1 + warm), paint[1], paint[2] * (1 - warm * 1.6));
                    for (int j = 0; j < 4; j++) for (int i = 0; i < 4; i++) { double a = a0 + (a1 - a0) * across[i], y = y0 + (y1 - y0) * up[j]; bool rim = i == 0 || i == 3 || j == 0 || j == 3; double d = r + (rim ? -.0050 : proud), tilt = i == 0 ? -.8 : i == 3 ? .8 : 0, lift = j == 0 ? -.8 : j == 3 ? .8 : 0; m.Corner(C(x + Math.Sin(a) * d, y, z + Math.Cos(a) * d), Sculpt.Unit(C(Math.Sin(a) + Math.Cos(a) * tilt, lift, Math.Cos(a) - Math.Sin(a) * tilt)), paint, j == 0 ? .74 : j == 3 ? 1.12 : 1); }
                    for (int j = 0; j < 3; j++) for (int i = 0; i < 3; i++) { int g = f + j * 4 + i; m.Face(g, g + 1, g + 4); m.Face(g + 1, g + 5, g + 4); }
                }
        }

        static void Timbers(Sculpt m, bool x, double at, int way, int seed, params double[][] ends) { foreach (var e in ends) { double o = at + way * .0050; Lath(m, x ? C(o, e[1], e[0]) : C(e[0], e[1], o), x ? C(o, e[3], e[2]) : C(e[2], e[3], o), x ? C(way, 0, 0) : C(0, 0, way), .0175, .0105, TARRED, seed++); } }
        static void Officewalls(Sculpt m)
        {
            const double X = Customs.WIDE, Z = Customs.DEEP, MID = .800; Walled(m, C(-.7600, 0, -.6270), C(.7600, .1460, .6270), 1, .2100, FIELDSTONES, 9101, .0090); Framed(m, -X, X, -Z, Z, .1780, MID, .0300, TARRED, 9103); Framed(m, -X, X, -Z, Z, MID, Customs.WALLS, .0280, TARRED, 9107);
            Timbers(m, false, Z, 1, 9111, new[] { -.1650, .1800, -.1650, .7700 }, new[] { .1650, .1800, .1650, .7700 }, new[] { -.6150, .1900, -.4150, .4000 }, new[] { -.1900, .1900, -.3900, .4000 }, new[] { .6150, .1900, .4250, .4000 }, new[] { .1900, .1900, .4050, .4000 }, new[] { -.2550, .8300, -.2550, 1.1700 }, new[] { .2550, .8300, .2550, 1.1700 }, new[] { -.6400, .8400, -.2900, 1.1500 }, new[] { .6400, .8400, .2900, 1.1500 });
            Timbers(m, false, -Z, -1, 9131, new[] { -.4800, .2000, -.4800, .7700 }, new[] { -.0600, .2000, -.0600, .7700 }, new[] { -.6400, .2100, -.5000, .7500 }, new[] { .1800, .2100, -.0400, .7500 }, new[] { -.3000, .8300, -.3000, 1.1700 }, new[] { .0600, .8300, .0600, 1.1700 }, new[] { -.6400, .8400, -.3200, 1.1500 }, new[] { -.2800, 1.1500, .0400, .8400 });
            Timbers(m, true, -X, -1, 9151, new[] { -.3200, .2000, -.3200, .7700 }, new[] { .0600, .2000, .0600, .7700 }, new[] { -.5000, .2100, -.3400, .7500 }, new[] { .5000, .2100, .3400, .7500 }, new[] { .3200, .2000, .3200, .7700 }, new[] { -.1500, .8300, -.1500, 1.1700 }, new[] { .1500, .8300, .1500, 1.1700 }, new[] { -.5000, .8400, -.1700, 1.1500 }, new[] { .5000, .8400, .1700, 1.1500 });
            Timbers(m, true, X, 1, 9171, new[] { .4100, .2000, .4100, .7700 }, new[] { .2400, .8300, .2400, 1.1700 }, new[] { .5000, .8400, .2600, 1.1500 });
            Officelight(m, C(-.4020, .5700, Z), C(0, 0, 1), .0850, .1050, true, 9181); Officelight(m, C(.4150, .5700, Z), C(0, 0, 1), .0750, .1050, true, 9191); Officelight(m, C(X, .5600, .2300), C(1, 0, 0), .0750, .0950, true, 9201); Officelight(m, C(-X, .5600, -.1300), C(-1, 0, 0), .0750, .0950, true, 9211); Officelight(m, C(-.2700, .5600, -Z), C(0, 0, -1), .0850, .0950, true, 9221); Officelight(m, C(0, 1.0050, Z), C(0, 0, 1), .0950, .1400, true, 9231);
            Lifebuoy(m, C(-X - .0140, .5400, .4300), C(-1, 0, 0)); Oldanchor(m, (a, h, o) => C(-.7300 - o * .55 + h * .055, .1500 + h * .80, -.4200 + a * .70), .80);
        }

        // the front door between its posts: two leaves of boards with a porthole, straps of iron, a lantern beside it
        static void Portdoor(Sculpt m)
        {
            const double Z = Customs.DEEP, LOW = .1900, HIGH = .5950, HALF = .0960; foreach (int s in new[] { -1, 1 }) Beam(m, C(s * (HALF + .0160), (LOW + HIGH) / 2, Z + .0100), C(.0160, (HIGH - LOW) / 2, .0220), LACEWOOD, 9241 + s, 2, .3); Beam(m, C(0, HIGH + .0170, Z + .0140), C(HALF + .0480, .0180, .0280), LACEWOOD, 9244, 2, .3); Beam(m, C(0, LOW - .0060, Z + .0220), C(HALF + .0300, .0090, .0320), Lit(MARBLE, .9), 9245, 1, .3);
            for (int k = 0; k < 4; k++) Lightboard(m, C(-HALF + HALF * (k + .5) / 2, (LOW + HIGH) / 2, Z + .0060), C(HALF / 4 - .0012, (HIGH - LOW) / 2 - .003, .0085), Lit(HONEYWOOD, .95 + .22 * Sculpt.Dice(k, 9246)), 9247 + k); foreach (double y in new[] { LOW + .055, HIGH - .165 }) { Slat(m, C(-HALF, y, Z + .0160), C(HALF * .62, y, Z + .0160), C(0, 0, 1), .0070, .0028, WROUGHT, 9251); foreach (double x in new[] { -.070, -.020, .030 }) Orb(m, C(x, y, Z + .0190), .0040, .0040, .0030, v => Lit(WROUGHT, 1.7), 6, 4); }
            Officeport(m, C(0, HIGH - .0820, Z + .0140), C(0, 0, 1), .0400); m.Stick(Circle(10, w => C(.0680 + Math.Sin(w) * .0110, .3700 + Math.Cos(w) * .0110, Z + .0240)), Even(11, .0028), LEAFGOLD, t => 1.05, 5); Orb(m, C(.0680, .3810, Z + .0200), .0060, .0060, .0060, v => LEAFGOLD, 7, 5);
            double[] arm = C(.1950, .7000, Z + .1000); m.Stick(new[] { C(.1950, .7000, Z), arm }, new[] { .0070, .0055 }, WROUGHT, t => 1.3, 6); m.Stick(new[] { C(.1950, .6400, Z + .004), C(.1950, .6750, Z + .0400), C(.1950, .6980, Z + .0600) }, Even(3, .0042), WROUGHT, t => 1.3, 5); Ornaments.Put(m, WatchLamp, C(arm[0], arm[1] - .0040 - HANGS * 1.10, arm[2]), 1.10);
        }

        // the balcony over the door: boards on two beams and four braces, a rail on turned balusters, boxes of flowers, a spyglass that looks out to sea
        static void Balcony(Sculpt m)
        {
            const double Z = Customs.DEEP, TOP = Customs.FLOOR, L = -.5400, R = .4300, FRONT = .8550, RAIL = 1.0350; int n = 13; for (int k = 0; k < n; k++) { double w = (R - L) / n; Lightboard(m, C(L + w * (k + .5), TOP - .0120, (Z + FRONT) / 2 + .004 * (Sculpt.Dice(k, 9301) - .5)), C(w / 2 - .0014, .0120, (FRONT - Z) / 2), Lit(PINEWOOD, .74 + .22 * Sculpt.Dice(k, 9302)), 9303 + k); }
            foreach (double z in new[] { .6200, .8250 }) Slat(m, C(L + .01, TOP - .0420, z), C(R - .01, TOP - .0420, z), C(0, 1, 0), .0170, .0180, TARRED, 9331); foreach (var (x, u) in new[] { (-.6600, -.5250), (-.1650, -.1650), (.1650, .1650) }) { m.Stick(new[] { C(x, .5950, Z + .010), C(x + (u - x) * .25, .6700, Z + .0350), C(x + (u - x) * .65, .7500, Z + .1050), C(u, .8000, Z + .2400) }, new[] { .0150, .0165, .0165, .0150 }, TARRED, t => 1.05, 7); }
            Slat(m, C(L - .012, TOP - .0220, FRONT + .006), C(R + .012, TOP - .0220, FRONT + .006), C(0, 0, 1), .0240, .0080, OAKEN, 9341);
            void Rails(double[] a, double[] b, int count) { Slat(m, C(a[0], RAIL, a[2]), C(b[0], RAIL, b[2]), C(0, 1, 0), .0190, .0090, OAKEN, 9343 + count); Slat(m, C(a[0], TOP + .0260, a[2]), C(b[0], TOP + .0260, b[2]), C(0, 1, 0), .0110, .0070, OAKEN, 9344 + count); for (int k = 0; k < count; k++) { double t = (k + .5) / count; Turned(m, a[0] + (b[0] - a[0]) * t, a[2] + (b[2] - a[2]) * t, TOP + .0300, RAIL - .0070, .0105, LACEWOOD, 6); } }
            const double E = .8350; Rails(C(L + .02, 0, E), C(R - .02, 0, E), 11); Rails(C(L + .02, 0, Z + .02), C(L + .02, 0, E - .02), 3); Rails(C(R - .02, 0, Z + .125), C(R - .02, 0, E - .02), 2);
            foreach (var (x, z) in new[] { (L + .02, E), (R - .02, E), (R - .02, Z + .115) }) { Beam(m, C(x, (TOP + RAIL) / 2 + .010, z), C(.0165, (RAIL - TOP) / 2 + .014, .0165), OAKEN, 9361, 2, .3); Orb(m, C(x, RAIL + .0380, z), .0185, .0175, .0185, y => LACEWOOD, 10, 6); }
            foreach (double x in new[] { -.2900, .1600 }) { const double HALF = .1250; Beam(m, C(x, .9700, .8780), C(HALF, .0290, .0240), Lit(CURTAINTEAL, 1.05), 9371, 2, .25); for (int k = 0; k < 2; k++) Crowns.Clump(m, C(x + (k - .5) * .120, 1.0120, .8800), C(.0660, .0270, .0330), C(.085, .300, .050), 9372 + k + (int)(x * 40)); for (int k = 0; k < 5; k++) { double u = x + (k - 2) * .050, a = 2.4 * k; Shrubs.Bloom(m, C(u, 1.0350 + .012 * Sculpt.Dice(k, 9375), .8880 + .018 * Math.Sin(a)), Sculpt.Unit(C(.35 * Math.Sin(a), .80, .75)), .0300, 5, k % 3 == 0 ? BUTTERCUP : k % 3 == 1 ? CORALINK : ROSECREAM, LEAFGOLD, .5, a); } }
            // the spyglass on its three legs
            double[] foot = C(-.4150, TOP, .7000), head = C(-.4150, TOP + .1450, .7000); for (int k = 0; k < 3; k++) { double a = 2 * Math.PI * k / 3 + .5; m.Stick(new[] { C(foot[0] + Math.Sin(a) * .0560, TOP, foot[2] + Math.Cos(a) * .0560), C(head[0] + Math.Sin(a) * .0070, head[1], head[2] + Math.Cos(a) * .0070) }, new[] { .0058, .0064 }, OAKEN, t => 1.05, 6); } Orb(m, head, .0140, .0120, .0140, y => LEAFGOLD, 9, 6);
            Posed(m, C(head[0], head[1] + .0200, head[2]), C(-.42, .16, .90), C(0, 1, 0), q => Turn(q, new[,] { { 0, -.0980 }, { .0135, -.0980 }, { .0150, -.0920 }, { .0105, -.0840 }, { .0105, -.0300 }, { .0140, -.0290 }, { .0140, .0350 }, { .0180, .0360 }, { .0180, .1150 }, { .0205, .1160 }, { .0205, .1270 }, { .0160, .1280 }, { .0150, .1200 }, { 0, .1190 } }, 11, (k, w) => k == 5 || k == 6 ? CURTAINTEAL : k == 7 || k == 8 ? Lit(CURTAINTEAL, 1.3) : k > 11 ? C(.09, .20, .26) : LEAFGOLD));
        }

        // the stairs beside it, from the deck to the balcony
        static void Officestairs(Sculpt m)
        {
            const double X = .6050, HALF = .1550, TOP = Customs.FLOOR; for (int k = 0; k < 6; k++) Beam(m, C(X + .003 * (Sculpt.Dice(k, 9401) - .5), .1650 + .1150 * k, .9750 - .0750 * k), C(HALF, .0130, .0480), Lit(PINEWOOD, .74 + .20 * Sculpt.Dice(k, 9402)), 9403 + k, 2, .35);
            foreach (int s in new[] { -1, 1 }) Slat(m, C(X + s * (HALF - .022), .0300, 1.0420), C(X + s * (HALF - .022), .8000, .5820), C(s, 0, 0), .0260, .0120, TARRED, 9411 + s); for (int k = 0; k < 2; k++) Beam(m, C(X, TOP - .0120, .5710 + .0500 * k), C(HALF, .0120, .0236), Lit(PINEWOOD, .80 + .10 * k), 9415 + k, 2, .3);
            const double OUT = X + HALF - .012; Beam(m, C(OUT - .004, .4200, .6250), C(.0170, .4200, .0170), OAKEN, 9421, 2, .3); double[] At(double t, double up) => C(OUT, .1650 + .1150 * 6 * t + up, .9750 - .0750 * 6 * t); foreach (double t in new[] { 0, .48, .94 }) { var a = At(t, 0); Beam(m, C(a[0], a[1] + .0850, a[2]), C(.0120, .0900, .0120), OAKEN, 9423, 2, .3); } Slat(m, At(-.06, .1850), At(.97, .1850), C(0, 1, 0), .0165, .0095, OAKEN, 9427); Orb(m, C(OUT, At(0, .1850)[1] + .022, .9750), .0165, .0160, .0165, y => LACEWOOD, 9, 6);
        }

        // ---- what comes in the place of this part of the harbour office; false: it stays (the walls and the plinth under them)
        internal static bool Harbouroffice(Sculpt m, Sculpt.Part q)
        {
            double x = q.Mid(0), y = q.Mid(1), z = q.Mid(2); int side = Math.Sign(x); bool At(double ax, double ay, double az, double e = .015) => Math.Abs(x - ax) < e && Math.Abs(y - ay) < e && Math.Abs(z - az) < e; if (At(0, .07, 0) || At(0, .64, 0) || At(0, .163, 0)) return false;
            if (q.Faces == 80) { if (y < .10) Tuft(m, q); else Blossoms(m, q); return true; }
            if (q.Faces == 32)
            {
                var r = Officeroof(); Towerstones(m, Customs.TOWERX, Customs.TOWERZ, Customs.TOWER, 0, Customs.CROWN - .0300, 12, 15, (a, b, c) => a < Customs.WIDE - .03 && c > -Customs.DEEP + .03 && b < r.Y(a) - .07, 9501); double top = Customs.CROWN;
                Ornaments.Put(m, e => Turn(e, new[,] { { .3250, top - .0750 }, { .3480, top - .0700 }, { .3520, top - .0520 }, { .3720, top - .0420 }, { .3760, top - .0060 }, { .3400, top } }, 30, (k, w) => Lit(MARBLE, .92 + .06 * k / 5)), C(Customs.TOWERX, 0, Customs.TOWERZ), 1);
                foreach (var (a, h) in new[] { (Math.PI / 2, .6200), (Math.PI * .80, 1.0400), (Math.PI * .97, .5600) }) Officelight(m, C(Customs.TOWERX + Math.Sin(a) * (Customs.TOWER + .0010), h, Customs.TOWERZ + Math.Cos(a) * (Customs.TOWER + .0010)), C(Math.Sin(a), 0, Math.Cos(a)), .0480, .0850, false, 9511 + (int)(a * 10)); return true;
            }
            if (q.Faces == 24) { Tented(m, C(Customs.TOWERX, 0, Customs.TOWERZ), 8, Math.PI / 8, .4100, Customs.CROWN - .0150, 2.0400, .28, 6, .1000, Customs.CONE, TARRED, 9521); Shipvane(m, C(Customs.TOWERX, 2.0400, Customs.TOWERZ)); return true; }
            if (q.Faces == 8 && At(0, 1.412, 0))
            {
                var r = Officeroof(); Roofed(m, r, Laid.Point, 8, .0950, TARRED, 9531); foreach (int s in new[] { -1, 1 }) { Gablewall(m, r, s, 1.1750, Lit(CURTAINTEAL, 1.1), TARRED, 9535 + s); Officeport(m, C(0, 1.4000, s * (Customs.DEEP + .0200)), C(0, 0, s), .0780); } Officewalls(m); Portdoor(m); Balcony(m); Officestairs(m); return true;
            }
            if (At(-.402, 1.56, -.207)) { const double H = .0800, TOP = 1.8600; Walled(m, C(x - H, 1.3800, z - H), C(x + H, TOP, z + H), 6, .1100, BRICKWORK, 9541, .0040); Beam(m, C(x, TOP + .012, z), C(H * 1.24, .0130, H * 1.24), Lit(MARBLE, .92), 9542, 1, .3); Ornaments.Put(m, e => Turn(e, new[,] { { H * .56, .024 }, { H * .46, .088 }, { H * .60, .096 }, { H * .60, .106 }, { H * .40, .106 }, { 0, .070 } }, 12, (k, w) => k > 3 ? CHARRED : Lit(BAKED, k > 1 ? 1.1 : .92)), C(x, TOP, z), 1); return true; }
            if (q.Faces == 12 && Math.Abs(x) < .01 && z > .6 && y > .03 && y < .20 && q.Half(0) > .14) { Beam(m, C(x, y, z), C(q.Half(0), q.Half(1), q.Half(2)), Lit(MARBLE, .92 + .06 * Sculpt.Dice(y * 9, 9545)), 9546, 1, .35); return true; }      // the steps
            if (y < .03 && Math.Abs(x) < .01) return false;                                                                                                                                                                                     // the slabs of the path
            if (At(-.42, .20, .725)) { Boardbench(m, x, .2700, .7000, .2000, .0800, 9551); return true; }
            if (Math.Abs(Math.Abs(x) - .72) < .01 && z > .7 && y < .04) { if (z < .9) Posed(m, C(x, 0, .7850), C(0, 1, 0), C(0, 0, 1), e => { Boardframe(e, .1150, .1750, .0480, 9555 + side); Earthbed(e, .0900, .1500, .0380, .0160, 9557 + side); }); return true; }
            if (Math.Abs(Math.Abs(x) - .91) < .01) { if (q.Half(2) > .1) Slat(m, C(x, y, q.Lo[2] - .010), C(x, y, q.Hi[2] + .010), C(side, 0, 0), .0140, .0085, HONEYWOOD, 9561 + (int)(y * 50)); else { Beam(m, C(x - side * .0180, .1300, z), C(.0170, .1300, .0170), OAKEN, 9565, 2, .35); Orb(m, C(x - side * .0180, .2680, z), .0185, .0160, .0185, h => HONEYWOOD, 9, 6); } return true; }
            return true;
        }
    }
}
